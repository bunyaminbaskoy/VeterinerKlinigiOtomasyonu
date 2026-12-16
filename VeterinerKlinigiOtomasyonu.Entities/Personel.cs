namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Klinik çalışanı (yönetici, veteriner, sekreter). Kisi sınıfından türer.
    /// </summary>
    public class Personel : Kisi
    {
        private string _kullaniciAdi = string.Empty;
        private string _sifreHash = string.Empty;

        public string KullaniciAdi
        {
            get => _kullaniciAdi;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new DogrulamaException(nameof(KullaniciAdi), "Kullanıcı adı en az 3 karakter olmalıdır.");
                if (value.Trim().Length > 30)
                    throw new DogrulamaException(nameof(KullaniciAdi), "Kullanıcı adı en fazla 30 karakter olabilir.");
                _kullaniciAdi = value.Trim();
            }
        }

        /// <summary>
        /// Şifrenin kendisi değil, hash'lenmiş (özetlenmiş) hali saklanır.
        /// Hash'leme işi ileride Business katmanında yapılacak.
        /// </summary>
        public string SifreHash
        {
            get => _sifreHash;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DogrulamaException(nameof(SifreHash), "Şifre bilgisi boş olamaz.");
                _sifreHash = value;
            }
        }

        public PersonelRolu Rol { get; set; }

        // Koleksiyonlar: Bir personelin (veterinerin) birden çok randevusu ve muayenesi olabilir.
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
        public ICollection<Muayene> Muayeneler { get; set; } = new List<Muayene>();

        public override string KisiTipi => Rol.ToString();
    }
}
