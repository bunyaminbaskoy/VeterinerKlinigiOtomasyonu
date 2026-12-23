using System.Globalization;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business.YapayZeka
{
    /// <summary>
    /// Sohbet eden Klinik Asistanı. Sohbet geçmişini tutar (kapsülleme: liste dışarıya kapalıdır).
    ///
    /// Kullanıcı "Yarın kaç randevu var?" diye sorar; model randevulari_getir aracını çağırır,
    /// araç RandevuServisi'ni çalıştırır, model gelen veriye bakarak cevabı yazar.
    /// </summary>
    public class KlinikAsistani
    {
        private const int EnFazlaMesaj = 20;   // modele gönderilen geçmiş sınırı

        private readonly IYapayZekaModeli _model;
        private readonly List<SohbetMesaji> _gecmis = new();
        private readonly List<YapayZekaAraci> _araclar = KlinikAraclari.Hepsi();

        public KlinikAsistani(IYapayZekaModeli? model = null)
        {
            _model = model ?? new GeminiModeli();
        }

        public string ModelAdi => _model.Ad;

        /// <summary>Soruyu sorar, cevabı ve kullanılan araçları döner.</summary>
        public async Task<AsistanYaniti> SorAsync(string soru, CancellationToken iptal = default)
        {
            if (string.IsNullOrWhiteSpace(soru))
                throw new DogrulamaException("Lütfen bir soru yazın.");

            var soruMesaji = new SohbetMesaji(SohbetRolu.Kullanici, soru.Trim());
            _gecmis.Add(soruMesaji);
            var kullanilanlar = new List<string>();
            try
            {
                string cevap = await _model.AraclarlaYanitlaAsync(Talimat(), _gecmis.TakeLast(EnFazlaMesaj).ToList(),
                    _araclar, arac => { if (!kullanilanlar.Contains(arac.EkranAdi)) kullanilanlar.Add(arac.EkranAdi); }, iptal);

                cevap = MetniTemizle(cevap);
                if (cevap.Length == 0) cevap = "Bu soruya bir cevap üretemedim, farklı şekilde sorabilir misiniz?";
                _gecmis.Add(new SohbetMesaji(SohbetRolu.Asistan, cevap));
                return new AsistanYaniti(cevap, kullanilanlar);
            }
            catch
            {
                _gecmis.RemoveAll(m => ReferenceEquals(m, soruMesaji));   // cevapsız kalan soruyu geçmişten çıkar (sohbet temizlendiyse zaten yoktur)
                throw;
            }
        }

        /// <summary>Yeni sohbet: geçmişi siler.</summary>
        public void Temizle() => _gecmis.Clear();

        /// <summary>Modelin rolünü, bugünün tarihini ve konuşan kişiyi anlatan talimat.</summary>
        private static string Talimat()
        {
            var tr = CultureInfo.GetCultureInfo("tr-TR");
            Personel? ben = Oturum.AktifPersonel;
            string rol = ben?.Rol switch
            {
                PersonelRolu.Yonetici => "yönetici",
                PersonelRolu.Veteriner => "veteriner hekim",
                PersonelRolu.Sekreter => "sekreter",
                _ => "kullanıcı",
            };

            return
                "Sen VetKlinik veteriner kliniği otomasyonunun içindeki Klinik Asistanı'sın. " +
                $"Bugün {DateTime.Now.ToString("d MMMM yyyy dddd, HH:mm", tr)} (ISO: {DateTime.Today:yyyy-MM-dd}). " +
                $"Seninle konuşan kişi: {ben?.AdSoyad} ({rol}). " +
                "Klinikle ilgili sorularda ASLA tahmin yürütme veya veri uydurma; her zaman araçları kullan ve " +
                "sadece araçlardan dönen verilere dayan. Araçlara tarihleri yyyy-MM-dd biçiminde ver. " +
                "Bir araç 'yetkiYok' dönerse kullanıcıya bu bilgiyi görme yetkisinin olmadığını kibarca söyle " +
                "ve yöneticiye başvurmasını öner; veriyi başka yoldan elde etmeye çalışma. " +
                "Hayvan sahiplerinin kişisel bilgileri (ad, telefon) sende yok; sorulursa programdaki Müşteriler " +
                "sayfasına yönlendir. Genel veteriner hekimliği sorularına kısa bilgi verebilirsin ama kesin tanı için " +
                "muayene gerektiğini belirt. Klinikle ilgisi olmayan konularda kibarca yardımcı olamayacağını söyle. " +
                "Cevapların Türkçe, kısa ve düz metin olsun. Liste gerekiyorsa her maddeyi yeni satırda '• ' ile başlat. " +
                "Markdown kullanma (**, #, tablo yok).";
        }

        /// <summary>Model yine de markdown kullanırsa ekranda düzgün görünsün diye temizler.</summary>
        private static string MetniTemizle(string metin)
        {
            var satirlar = metin.Replace("**", "").Replace("__", "").Replace("\r", "").Split('\n')
                .Select(s =>
                {
                    string t = s.TrimStart();
                    if (t.StartsWith("#")) return t.TrimStart('#').Trim();
                    if (t.StartsWith("* ") || t.StartsWith("- ")) return "• " + t[2..];
                    return s.TrimEnd();
                });
            return string.Join("\n", satirlar).Trim();
        }
    }
}
