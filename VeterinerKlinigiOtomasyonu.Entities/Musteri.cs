namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Hayvan sahibi. Kisi sınıfından türer; Ad, Soyad, Telefon, Eposta, Id vb. kalıtımla gelir.
    /// </summary>
    public class Musteri : Kisi
    {
        private string? _adres;

        public string? Adres
        {
            get => _adres;
            set
            {
                if (value != null && value.Trim().Length > 250)
                    throw new DogrulamaException(nameof(Adres), "Adres en fazla 250 karakter olabilir.");
                _adres = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }

        /// <summary>
        /// Navigation property (koleksiyon): Bir müşterinin birden çok hayvanı olabilir (1-N ilişki).
        /// </summary>
        public ICollection<Hayvan> Hayvanlar { get; set; } = new List<Hayvan>();

        // Kisi'deki abstract property'nin bu sınıfa özel uygulaması (override).
        public override string KisiTipi => "Müşteri";
    }
}
