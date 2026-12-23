using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business.YapayZeka
{
    /// <summary>
    /// Muayene Asistanı ve Hasta Özeti özelliklerinin iş mantığı.
    ///
    /// Hastanın bilgilerini veritabanından toplar, yapay zekaya uygun bir metin haline getirir,
    /// modelden belirli bir şemada (JSON) cevap ister ve C# nesnesi olarak döner.
    ///
    /// Bağımlılık: Hangi modelin kullanılacağı dışarıdan verilebilir (IYapayZekaModeli).
    /// Verilmezse Gemini kullanılır. Böylece servis belirli bir firmaya bağımlı değildir.
    ///
    /// Gizlilik: Modele hayvan sahibinin adı, telefonu, adresi ve hayvanın çip numarası GÖNDERİLMEZ.
    /// </summary>
    public class YapayZekaServisi
    {
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        private readonly IYapayZekaModeli _model;
        private readonly HayvanServisi _hayvanServisi = new();
        private readonly MuayeneServisi _muayeneServisi = new();
        private readonly AsiServisi _asiServisi = new();

        public YapayZekaServisi(IYapayZekaModeli? model = null)
        {
            _model = model ?? new GeminiModeli();
        }

        /// <summary>Kullanılan modelin adı (ekranda "Google Gemini ile" yazmak için).</summary>
        public string ModelAdi => _model.Ad;

        // ================= Muayene Asistanı =================

        /// <summary>
        /// Şikâyeti, hastanın türü, yaşı, kilosu, geçmiş muayeneleri ve aşılarıyla birlikte değerlendirir.
        /// haricMuayeneId: düzenlenen muayenenin kendisi geçmişte tekrar görünmesin diye.
        /// </summary>
        public Task<MuayeneDegerlendirmesi> MuayeneDegerlendirAsync(int hayvanId, string sikayet,
                                                                    int? haricMuayeneId = null,
                                                                    CancellationToken iptal = default)
        {
            Oturum.YetkiGerekli(Yetki.MuayeneKaydi);   // klinik karar desteği sadece muayene yapabilenlere
            if (hayvanId <= 0)
                throw new DogrulamaException(nameof(Muayene.HayvanId), "Önce hastayı seçiniz.");
            if (string.IsNullOrWhiteSpace(sikayet) || sikayet.Trim().Length < 5)
                throw new DogrulamaException(nameof(Muayene.Sikayet), "Değerlendirme için şikâyeti biraz daha ayrıntılı yazınız.");

            string talimat =
                "Sen bir veteriner kliniğinde hekime yardımcı olan klinik karar destek asistanısın. " +
                "Hekim sana hastanın bilgilerini ve bugünkü şikâyeti veriyor. Türkçe, kısa ve meslektaşa hitap eder gibi yaz. " +
                "Hastanın türünü, yaşını, kilosunu, geçmiş muayenelerini ve aşı durumunu mutlaka hesaba kat; " +
                "geçmişle bağlantı görüyorsan Gerekce içinde belirt. " +
                "OlasiTanilar en olasıdan başlayarak 2-4 tanı içersin; Olasilik yalnızca Yüksek, Orta veya Düşük olsun. " +
                "OnerilenTetkikler 2-5 kısa madde olsun. AcilUyarilar sadece gerçekten acil bir risk varsa dolsun, yoksa boş liste. " +
                "TedaviOnerisi kısa bir başlangıç planı olsun; ilaç adı verirsen doz için 'hekim değerlendirmesine göre' de. " +
                "Ozet tek cümle olsun. Markdown (**, #) kullanma.";

            var mesaj = new StringBuilder(HastaBilgisi(hayvanId, haricMuayeneId));
            mesaj.AppendLine().Append("BUGÜNKÜ ŞİKÂYET: ").AppendLine(sikayet.Trim());

            var sema = Nesne(
                ("Ozet", Metin()),
                ("OlasiTanilar", Liste(Nesne(
                    ("Tani", Metin()),
                    ("Olasilik", new JsonObject { ["type"] = "string", ["enum"] = new JsonArray("Yüksek", "Orta", "Düşük") }),
                    ("Gerekce", Metin())))),
                ("OnerilenTetkikler", Liste(Metin())),
                ("AcilUyarilar", Liste(Metin())),
                ("TedaviOnerisi", Metin()));

            return _model.JsonUretAsync<MuayeneDegerlendirmesi>(talimat, mesaj.ToString(), sema, iptal);
        }

        // ================= Hasta Özeti =================

        /// <summary>Hastanın tüm geçmişini hekimin 10 saniyede okuyabileceği bir özete çevirir.</summary>
        public Task<HastaOzeti> HastaOzetiAsync(int hayvanId, CancellationToken iptal = default)
        {
            string talimat =
                "Sen bir veteriner kliniğinin asistanısın. Hekim hastayı muayeneye almadan önce hızlıca tanımak istiyor. " +
                "Türkçe ve kısa yaz. Ozet 2-3 cümlelik akıcı bir paragraf olsun (tür, yaş, öne çıkan sağlık geçmişi). " +
                "OneCikanlar 2-4 kısa madde: tekrarlayan şikâyetler, kronik durumlar, son tedaviler. " +
                "Dikkat 0-3 madde: gecikmiş veya yaklaşan aşı, tekrarlayan sorun, kontrol gerektiren durum; yoksa boş liste. " +
                "Sadece verilen bilgilere dayan, tahmin yürütme. Muayene kaydı yoksa bunu açıkça söyle. Markdown kullanma.";

            var sema = Nesne(
                ("Ozet", Metin()),
                ("OneCikanlar", Liste(Metin())),
                ("Dikkat", Liste(Metin())));

            return _model.JsonUretAsync<HastaOzeti>(talimat, HastaBilgisi(hayvanId, null), sema, iptal);
        }

        // ================= Hasta bilgisini metne çevirme =================

        /// <summary>
        /// Hastanın bilgilerini yapay zekaya gönderilecek düz metne çevirir.
        /// Sahip bilgisi ve çip numarası bilerek eklenmez.
        /// </summary>
        private string HastaBilgisi(int hayvanId, int? haricMuayeneId)
        {
            Hayvan h = _hayvanServisi.IliskileriyleGetir(hayvanId)
                ?? throw new DogrulamaException(nameof(Muayene.HayvanId), "Hasta bulunamadı.");

            var sb = new StringBuilder();
            sb.AppendLine($"Bugünün tarihi: {DateTime.Today.ToString("dd.MM.yyyy", Tr)}");
            sb.AppendLine("HASTA:");
            sb.AppendLine($"- Adı: {h.Ad}");
            sb.AppendLine($"- Tür: {h.Tur?.Ad}{(h.Cins != null ? ", cins: " + h.Cins : "")}");
            sb.AppendLine($"- Cinsiyet: {KlinikAraclari.CinsiyetAdi(h.Cinsiyet)}");
            sb.AppendLine($"- Yaş: {KlinikAraclari.YasMetni(h.DogumTarihi)}");
            sb.AppendLine($"- Kilo: {h.Kilo.ToString("0.##", Tr)} kg");

            List<Muayene> muayeneler = _muayeneServisi.HayvanGecmisi(hayvanId)
                .Where(m => m.Id != haricMuayeneId)
                .Take(12)
                .ToList();
            sb.AppendLine().AppendLine("GEÇMİŞ MUAYENELER (yeniden eskiye):");
            if (muayeneler.Count == 0) sb.AppendLine("- Kayıtlı muayene yok.");
            foreach (Muayene m in muayeneler)
            {
                sb.Append($"- {m.Tarih.ToString("dd.MM.yyyy", Tr)}: şikâyet: {m.Sikayet}");
                if (m.Tani != null) sb.Append($"; tanı: {m.Tani}");
                if (m.Tedavi != null) sb.Append($"; tedavi: {m.Tedavi}");
                sb.AppendLine();
            }

            List<Asi> asilar = _asiServisi.HayvaninAsilari(hayvanId);
            sb.AppendLine().AppendLine("AŞI KARTI:");
            if (asilar.Count == 0) sb.AppendLine("- Kayıtlı aşı yok.");
            foreach (Asi a in asilar)
            {
                sb.Append($"- {a.AsiAdi}: {a.YapilmaTarihi.ToString("dd.MM.yyyy", Tr)} tarihinde yapıldı");
                if (a.SonrakiTarih is DateTime s)
                    sb.Append($", sonraki doz {s.ToString("dd.MM.yyyy", Tr)}{(s < DateTime.Today ? " (GECİKMİŞ)" : "")}");
                sb.AppendLine();
            }
            return sb.ToString();
        }

        // ================= JSON şeması yardımcıları =================
        // Modelden istenen cevabın biçimi (JSON Schema). Alan adları record'larla aynıdır.

        private static JsonObject Metin() => new() { ["type"] = "string" };

        private static JsonObject Liste(JsonObject eleman) => new() { ["type"] = "array", ["items"] = eleman };

        private static JsonObject Nesne(params (string Ad, JsonObject Tip)[] alanlar)
        {
            var ozellikler = new JsonObject();
            var zorunlu = new JsonArray();
            foreach (var (ad, tip) in alanlar)
            {
                ozellikler[ad] = tip;
                zorunlu.Add(ad);
            }
            return new JsonObject { ["type"] = "object", ["properties"] = ozellikler, ["required"] = zorunlu };
        }
    }
}
