using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>
    /// Giriş yapan personelin bilgisini uygulama açık kaldığı sürece tutar.
    /// static sınıf: Nesnesi oluşturulmaz, her yerden Oturum.AktifPersonel şeklinde erişilir.
    ///
    /// Business katmanında durur, çünkü servisler de "işlemi kim yapıyor?" sorusunu sorup
    /// yetki kontrolü yapar. Böylece arayüzde bir düğme unutulsa bile yetkisiz işlem engellenir.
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

        // Rol kontrolleri: ekranları role göre şekillendirmek için.
        public static bool YoneticiMi => AktifPersonel?.Rol == PersonelRolu.Yonetici;
        public static bool VeterinerMi => AktifPersonel?.Rol == PersonelRolu.Veteriner;
        public static bool SekreterMi => AktifPersonel?.Rol == PersonelRolu.Sekreter;

        /// <summary>Giriş yapan kişinin bu işleme yetkisi var mı? (menü/düğme göstermek için)</summary>
        public static bool Yetkisi(Yetki yetki) =>
            AktifPersonel != null && YetkiPolitikasi.IzinVarMi(AktifPersonel.Rol, yetki);

        /// <summary>Yetki yoksa YetkisizIslemException fırlatır (servislerde işlemden önce çağrılır).</summary>
        public static void YetkiGerekli(Yetki yetki)
        {
            if (!Yetkisi(yetki))
                throw new YetkisizIslemException(YetkiPolitikasi.RetMesaji(yetki));
        }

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
