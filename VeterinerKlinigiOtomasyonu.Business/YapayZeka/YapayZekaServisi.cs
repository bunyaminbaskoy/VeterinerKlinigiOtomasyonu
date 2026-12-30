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
        /// fotograf: isteğe bağlı yara / deri / göz fotoğrafı; model görüntüyü de yorumlar.
        /// </summary>
        public Task<MuayeneDegerlendirmesi> MuayeneDegerlendirAsync(int hayvanId, string sikayet,
                                                                    int? haricMuayeneId = null,
                                                                    CancellationToken iptal = default,
                                                                    Gorsel? fotograf = null)
        {
            Oturum.YetkiGerekli(Yetki.MuayeneKaydi);   // klinik karar desteği sadece muayene yapabilenlere
            if (hayvanId <= 0)
                throw new DogrulamaException(nameof(Muayene.HayvanId), "Önce hastayı seçiniz.");
            if (fotograf != null) GorseliDogrula(fotograf);

            sikayet = (sikayet ?? "").Trim();
            if (sikayet.Length < 5)
            {
                // Fotoğraf varsa şikâyet yazılmadan da değerlendirilebilir.
                if (fotograf == null)
                    throw new DogrulamaException(nameof(Muayene.Sikayet), "Değerlendirme için şikâyeti biraz daha ayrıntılı yazınız.");
                sikayet = "Şikâyet yazılmadı; eklenen fotoğrafa göre değerlendir.";
            }

            string talimat =
                "Sen bir veteriner kliniğinde hekime yardımcı olan klinik karar destek asistanısın. " +
                "Hekim sana hastanın bilgilerini ve bugünkü şikâyeti veriyor. Türkçe, kısa ve meslektaşa hitap eder gibi yaz. " +
                "Hastanın türünü, yaşını, kilosunu, geçmiş muayenelerini ve aşı durumunu mutlaka hesaba kat; " +
                "geçmişle bağlantı görüyorsan Gerekce içinde belirt. " +
                "OlasiTanilar en olasıdan başlayarak 2-4 tanı içersin; Olasilik yalnızca Yüksek, Orta veya Düşük olsun. " +
                "OnerilenTetkikler 2-5 kısa madde olsun. AcilUyarilar sadece gerçekten acil bir risk varsa dolsun, yoksa boş liste. " +
                "TedaviOnerisi kısa bir başlangıç planı olsun; ilaç adı verirsen doz için 'hekim değerlendirmesine göre' de. " +
                "Ozet tek cümle olsun. Markdown (**, #) kullanma. " +
                (fotograf == null
                    ? "Fotoğraf eklenmedi; GorselBulgu boş metin olsun."
                    : "Hekim bir fotoğraf ekledi. GorselBulgu alanında fotoğrafta gördüklerini 1-3 cümleyle, nesnel bir " +
                      "muayene bulgusu gibi tarif et (yer, renk, şekil, sınır, akıntı vb.) ve tanıları bu bulguyla birlikte değerlendir. " +
                      "Fotoğraf bir hayvana ait değilse veya klinik olarak değerlendirilemiyorsa bunu GorselBulgu'da açıkça söyle.");

            var mesaj = new StringBuilder(HastaBilgisi(hayvanId, haricMuayeneId));
            mesaj.AppendLine().Append("BUGÜNKÜ ŞİKÂYET: ").AppendLine(sikayet);
            if (fotograf != null) mesaj.AppendLine("EK: Hekimin çektiği fotoğraf bu mesaja eklidir.");

            var sema = Nesne(
                ("Ozet", Metin()),
                ("OlasiTanilar", Liste(Nesne(
                    ("Tani", Metin()),
                    ("Olasilik", new JsonObject { ["type"] = "string", ["enum"] = new JsonArray("Yüksek", "Orta", "Düşük") }),
                    ("Gerekce", Metin())))),
                ("OnerilenTetkikler", Liste(Metin())),
                ("AcilUyarilar", Liste(Metin())),
                ("TedaviOnerisi", Metin()),
                ("GorselBulgu", Metin()));

            return _model.JsonUretAsync<MuayeneDegerlendirmesi>(talimat, mesaj.ToString(), sema, iptal,
                fotograf == null ? null : new[] { fotograf });
        }

        /// <summary>Gönderilecek fotoğrafın türünü ve boyutunu kontrol eder.</summary>
        private static void GorseliDogrula(Gorsel g)
        {
            string[] izinli = { "image/jpeg", "image/png", "image/webp" };
            if (!izinli.Contains(g.MimeTipi))
                throw new DogrulamaException("Fotoğraf JPEG, PNG veya WEBP biçiminde olmalıdır.");
            if (g.Veri.Length == 0 || g.Veri.Length > EnBuyukGorsel)
                throw new DogrulamaException("Fotoğraf boyutu en fazla 7 MB olabilir.");
        }

        private const int EnBuyukGorsel = 7 * 1024 * 1024;

        // ================= İlaç Güvenlik Kontrolü =================

        /// <summary>
        /// Hekimin yazdığı tedavideki ilaçları hastanın türü, kilosu, yaşı ve geçmiş tanılarıyla karşılaştırır.
        /// Türe özgü zehirlenmeler (kedide parasetamol gibi), kronik hastalıkla çelişen ilaçlar,
        /// ilaç etkileşimleri ve bariz doz hataları için uyarı döner.
        /// </summary>
        public async Task<IlacKontrolu> IlacKontroluAsync(int hayvanId, string tedavi, string? tani = null,
                                                          int? haricMuayeneId = null, CancellationToken iptal = default)
        {
            Oturum.YetkiGerekli(Yetki.MuayeneKaydi);
            if (hayvanId <= 0)
                throw new DogrulamaException(nameof(Muayene.HayvanId), "Önce hastayı seçiniz.");
            if (string.IsNullOrWhiteSpace(tedavi))
                throw new DogrulamaException(nameof(Muayene.Tedavi), "Kontrol edilecek bir tedavi yazılmadı.");

            string talimat =
                "Sen veteriner farmakolojisi konusunda uzman bir klinik eczacısın ve hekimin yazdığı tedaviyi kaydetmeden önce kontrol ediyorsun. " +
                "Tedavideki ilaçları hastanın türü, kilosu, yaşı ve geçmiş tanılarıyla (özellikle böbrek, karaciğer, kalp hastalığı) karşılaştır. " +
                "Türe özgü zehirlenmeleri mutlaka yakala (örneğin kedide parasetamol ve permetrin, köpek ve kedide ibuprofen/naproksen gibi insan ağrı kesicileri). " +
                "İlaç-ilaç etkileşimlerine bak. Doz yazılmışsa hastanın kilosuna göre makul olup olmadığını değerlendir; bariz aşırı doz Kritik'tir. " +
                "Seviye: hayati risk veya kesin kontrendikasyon = Kritik; doz ayarı, izlem veya göreli kontrendikasyon = Dikkat; faydalı küçük not = Bilgi. " +
                "Yalnızca klinik olarak anlamlı uyarılar ver, genel bilgi verme ve uydurma. " +
                "Metinde ilaç yoksa (sadece pansuman, kontrol, tetkik gibi) veya risk yoksa Durum=Guvenli ve Uyarilar boş liste olsun. " +
                "Ozet hastaya göre tek kısa cümle olsun (örn. '4,2 kg kedi için yazılan tedavide ölümcül bir ilaç var.'). " +
                "Aciklama 1-2 cümle, Oneri kısa ve somut olsun (alternatif ilaç veya doz ayarı). Türkçe yaz, markdown kullanma.";

            var mesaj = new StringBuilder(HastaBilgisi(hayvanId, haricMuayeneId));
            if (!string.IsNullOrWhiteSpace(tani)) mesaj.AppendLine().Append("BU MUAYENEDEKİ TANI: ").AppendLine(tani.Trim());
            mesaj.AppendLine().Append("HEKİMİN YAZDIĞI TEDAVİ: ").AppendLine(tedavi.Trim());

            var sema = Nesne(
                ("Durum", Secenek("Guvenli", "Dikkat", "Tehlikeli")),
                ("Ozet", Metin()),
                ("Uyarilar", Liste(Nesne(
                    ("Ilac", Metin()),
                    ("Seviye", Secenek("Kritik", "Dikkat", "Bilgi")),
                    ("Aciklama", Metin()),
                    ("Oneri", Metin())))));

            IlacKontrolu sonuc = await _model.JsonUretAsync<IlacKontrolu>(talimat, mesaj.ToString(), sema, iptal);

            // İş kuralı: genel durum uyarılarla tutarlı olmalı (modelin söylediğine körü körüne güvenmeyiz).
            var uyarilar = sonuc.Uyarilar ?? new List<IlacUyarisi>();
            IlacRiskDurumu durum =
                uyarilar.Any(u => u.Seviye == UyariSeviyesi.Kritik) ? IlacRiskDurumu.Tehlikeli :
                uyarilar.Any(u => u.Seviye == UyariSeviyesi.Dikkat) ? IlacRiskDurumu.Dikkat :
                IlacRiskDurumu.Guvenli;
            return sonuc with
            {
                Durum = durum,
                Uyarilar = uyarilar.OrderBy(u => u.Seviye).ToList(),   // önce Kritik, sonra Dikkat, Bilgi
            };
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

        private static JsonObject Secenek(params string[] degerler)
        {
            var liste = new JsonArray();
            foreach (string d in degerler) liste.Add(d);
            return new JsonObject { ["type"] = "string", ["enum"] = liste };
        }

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
