using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Giriş yapan personelin bilgisini uygulama açık kaldığı sürece tutar.
    /// static sınıf: Nesnesi oluşturulmaz, her formdan Oturum.AktifPersonel şeklinde erişilir.
    /// </summary>
    public static class Oturum
    {
        /// <summary>
        /// KAPSÜLLEME: "private set" sayesinde dışarıdan Oturum.AktifPersonel = ... yazılamaz.
        /// Değer sadece Baslat() ve Kapat() metotlarıyla değişir.
        /// </summary>
        public static Personel? AktifPersonel { get; private set; }

        public static DateTime? GirisZamani { get; private set; }

        public static bool GirisYapildiMi => AktifPersonel != null;

        // Rol kontrolleri: Menüleri role göre göstermek/gizlemek için kullanılacak.
        public static bool YoneticiMi => AktifPersonel?.Rol == PersonelRolu.Yonetici;
        public static bool VeterinerMi => AktifPersonel?.Rol == PersonelRolu.Veteriner;
        public static bool SekreterMi => AktifPersonel?.Rol == PersonelRolu.Sekreter;

        public static void Baslat(Personel personel)
        {
            ArgumentNullException.ThrowIfNull(personel);
            AktifPersonel = personel;
            GirisZamani = DateTime.Now;
        }

        public static void Kapat()
        {
            AktifPersonel = null;
            GirisZamani = null;
        }
    }
}
