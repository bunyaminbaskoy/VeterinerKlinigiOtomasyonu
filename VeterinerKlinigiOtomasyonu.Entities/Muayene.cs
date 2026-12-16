namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Veterinerin bir hayvanı muayene kaydı.
    /// </summary>
    public class Muayene : BaseEntity
    {
        private string _sikayet = string.Empty;
        private string? _tani;
        private string? _tedavi;
        private decimal _ucret;

        public DateTime Tarih { get; set; } = DateTime.Now;

        public string Sikayet
        {
            get => _sikayet;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DogrulamaException(nameof(Sikayet), "Şikayet boş bırakılamaz.");
                if (value.Trim().Length > 500)
                    throw new DogrulamaException(nameof(Sikayet), "Şikayet en fazla 500 karakter olabilir.");
                _sikayet = value.Trim();
            }
        }

        public string? Tani
        {
            get => _tani;
            set
            {
                if (value != null && value.Trim().Length > 500)
                    throw new DogrulamaException(nameof(Tani), "Tanı en fazla 500 karakter olabilir.");
                _tani = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }

        public string? Tedavi
        {
            get => _tedavi;
            set
            {
                if (value != null && value.Trim().Length > 1000)
                    throw new DogrulamaException(nameof(Tedavi), "Tedavi en fazla 1000 karakter olabilir.");
                _tedavi = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }

        /// <summary>Muayene ücreti (TL). Veritabanında decimal(10,2).</summary>
        public decimal Ucret
        {
            get => _ucret;
            set
            {
                if (value < 0)
                    throw new DogrulamaException(nameof(Ucret), "Ücret negatif olamaz.");
                _ucret = value;
            }
        }

        public int HayvanId { get; set; }
        public Hayvan Hayvan { get; set; } = null!;

        /// <summary>Muayeneyi yapan veteriner.</summary>
        public int PersonelId { get; set; }
        public Personel Personel { get; set; } = null!;
    }
}
