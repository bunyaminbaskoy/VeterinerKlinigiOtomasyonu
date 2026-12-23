using VeterinerKlinigiOtomasyonu.DataAccess;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>Personel işlemleri, giriş (login) ve şifre kuralları.</summary>
    public class PersonelServisi : BaseServis<Personel>
    {
        public const int EnAzSifreUzunlugu = 6;

        /// <summary>
        /// Overload (aşırı yükleme): Aynı isimde ama farklı parametreli ikinci bir Ekle metodu.
        /// Açık şifreyi alır, hash'leyip personeli kaydeder.
        /// </summary>
        public void Ekle(Personel personel, string sifre)
        {
            ArgumentNullException.ThrowIfNull(personel);
            SifreKurallariniKontrolEt(sifre);

            personel.SifreHash = SifreHasher.Hashle(sifre);
            Ekle(personel); // BaseServis'teki Ekle -> Dogrula + kaydet
        }

        /// <summary>
        /// Overload: Personel bilgilerini günceller. yeniSifre doluysa yönetici, eski şifreyi
        /// bilmeden şifreyi de yeniler (örn. personel şifresini unuttuysa). Boşsa şifre aynı kalır.
        /// </summary>
        public void Guncelle(Personel personel, string? yeniSifre)
        {
            ArgumentNullException.ThrowIfNull(personel);
            if (!string.IsNullOrEmpty(yeniSifre))
            {
                SifreKurallariniKontrolEt(yeniSifre);
                personel.SifreHash = SifreHasher.Hashle(yeniSifre);
            }
            Guncelle(personel); // BaseServis'teki Guncelle -> Dogrula + kaydet
        }

        /// <summary>
        /// Kullanıcı adı ve şifre doğruysa personeli döner, değilse DogrulamaException fırlatır.
        /// Güvenlik için hangisinin yanlış olduğu söylenmez.
        /// </summary>
        public Personel GirisYap(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(sifre))
                throw new DogrulamaException("Kullanıcı adı ve şifre giriniz.");

            using var context = ContextOlustur();
            Personel? personel = new Repository<Personel>(context)
                .Listele(p => p.KullaniciAdi == kullaniciAdi.Trim())
                .FirstOrDefault();

            if (personel == null || !SifreHasher.Dogrula(sifre, personel.SifreHash))
                throw new DogrulamaException("Kullanıcı adı veya şifre hatalı.");

            return personel;
        }

        public void SifreDegistir(int personelId, string eskiSifre, string yeniSifre)
        {
            SifreKurallariniKontrolEt(yeniSifre);

            using var context = ContextOlustur();
            var repo = new Repository<Personel>(context);
            Personel personel = repo.Getir(personelId)
                ?? throw new DogrulamaException("Personel bulunamadı.");

            if (!SifreHasher.Dogrula(eskiSifre, personel.SifreHash))
                throw new DogrulamaException("Mevcut şifre hatalı.");

            personel.SifreHash = SifreHasher.Hashle(yeniSifre);
            repo.Guncelle(personel);
        }

        /// <summary>override: Personelleri ada göre sıralı getirir.</summary>
        protected override Yetki? DegistirmeYetkisi => Yetki.PersonelYonetimi;

        public override List<Personel> Listele()
        {
            return base.Listele().OrderBy(p => p.Ad).ThenBy(p => p.Soyad).ToList();
        }

        /// <summary>Randevu ve muayene ekranlarındaki veteriner seçimi için.</summary>
        public List<Personel> VeterinerleriListele()
        {
            using var context = ContextOlustur();
            return new Repository<Personel>(context)
                .Listele(p => p.Rol == PersonelRolu.Veteriner)
                .OrderBy(p => p.Ad).ThenBy(p => p.Soyad)
                .ToList();
        }

        private static void SifreKurallariniKontrolEt(string? sifre)
        {
            if (string.IsNullOrEmpty(sifre) || sifre.Length < EnAzSifreUzunlugu)
                throw new DogrulamaException("Sifre", $"Şifre en az {EnAzSifreUzunlugu} karakter olmalıdır.");
            if (!sifre.Any(char.IsLetter) || !sifre.Any(char.IsDigit))
                throw new DogrulamaException("Sifre", "Şifre en az bir harf ve bir rakam içermelidir.");
        }

        protected override void Dogrula(Personel personel, VeterinerKlinigiContext context, bool yeniKayit)
        {
            ZorunluAlan(personel.Ad, nameof(Personel.Ad), "Ad");
            ZorunluAlan(personel.Soyad, nameof(Personel.Soyad), "Soyad");
            ZorunluAlan(personel.Telefon, nameof(Personel.Telefon), "Telefon");
            ZorunluAlan(personel.KullaniciAdi, nameof(Personel.KullaniciAdi), "Kullanıcı adı");
            ZorunluAlan(personel.SifreHash, "Sifre", "Şifre");

            if (!Enum.IsDefined(personel.Rol))
                throw new DogrulamaException(nameof(Personel.Rol), "Geçerli bir rol seçiniz.");

            // Kullanıcı adı için benzersiz index var; pasif kayıtlar da dahil kontrol ediyoruz.
            if (context.Personeller.Any(p => p.KullaniciAdi == personel.KullaniciAdi && p.Id != personel.Id))
                throw new DogrulamaException(nameof(Personel.KullaniciAdi), "Bu kullanıcı adı zaten kullanılıyor.");

            // Son yöneticinin rolü değiştirilirse sisteme yönetici olarak kimse giremez.
            if (!yeniKayit && personel.Rol != PersonelRolu.Yonetici)
            {
                bool eskidenYoneticiydi = context.Personeller
                    .Any(p => p.Id == personel.Id && p.Rol == PersonelRolu.Yonetici);
                if (eskidenYoneticiydi && AktifYoneticiSayisi(context) <= 1)
                    throw new DogrulamaException(nameof(Personel.Rol), "Sistemde en az bir yönetici kalmalıdır.");
            }
        }

        protected override void SilmeKontrolu(int id, VeterinerKlinigiContext context)
        {
            bool yoneticiMi = context.Personeller.Any(p => p.Id == id && p.Rol == PersonelRolu.Yonetici);
            if (yoneticiMi && AktifYoneticiSayisi(context) <= 1)
                throw new DogrulamaException("Sistemdeki son yönetici silinemez.");

            if (context.Randevular.Any(r => r.PersonelId == id && r.AktifMi && r.Durum == RandevuDurumu.Bekliyor))
                throw new DogrulamaException("Personelin bekleyen randevuları var. Önce randevuları iptal ediniz veya başka veterinere aktarınız.");
        }

        private static int AktifYoneticiSayisi(VeterinerKlinigiContext context)
        {
            return context.Personeller.Count(p => p.AktifMi && p.Rol == PersonelRolu.Yonetici);
        }
    }
}
