namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Kliniğe getirilen hayvan (hasta). Bir müşteriye ve bir türe bağlıdır.
    /// </summary>
    public class Hayvan : BaseEntity
    {
        private string _ad = string.Empty;
        private string? _cins;
        private DateTime? _dogumTarihi;
        private decimal _kilo;
        private string? _cipNo;

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DogrulamaException(nameof(Ad), "Hayvan adı boş bırakılamaz.");
                if (value.Trim().Length > 50)
                    throw new DogrulamaException(nameof(Ad), "Hayvan adı en fazla 50 karakter olabilir.");
                _ad = value.Trim();
            }
        }

        /// <summary>Irk bilgisi (örn. Tekir, Golden Retriever). Zorunlu değil.</summary>
        public string? Cins
        {
            get => _cins;
            set
            {
                if (value != null && value.Trim().Length > 50)
                    throw new DogrulamaException(nameof(Cins), "Cins en fazla 50 karakter olabilir.");
                _cins = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }

        public DateTime? DogumTarihi
        {
            get => _dogumTarihi;
            set
            {
                if (value.HasValue && value.Value.Date > DateTime.Today)
                    throw new DogrulamaException(nameof(DogumTarihi), "Doğum tarihi bugünden ileri olamaz.");
                _dogumTarihi = value?.Date;
            }
        }

        public Cinsiyet Cinsiyet { get; set; }

        /// <summary>Kilogram cinsinden ağırlık. Veritabanında decimal(6,2).</summary>
        public decimal Kilo
        {
            get => _kilo;
            set
            {
                if (value <= 0 || value > 1000)
                    throw new DogrulamaException(nameof(Kilo), "Kilo 0'dan büyük ve 1000'den küçük olmalıdır.");
                _kilo = value;
            }
        }

        /// <summary>Mikroçip numarası. Zorunlu değil; girilirse 15 haneli rakam olmalı (ISO standardı).</summary>
        public string? CipNo
        {
            get => _cipNo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _cipNo = null;
                    return;
                }
                string c = value.Trim();
                if (c.Length != 15 || !c.All(char.IsDigit))
                    throw new DogrulamaException(nameof(CipNo), "Çip numarası 15 haneli rakamlardan oluşmalıdır.");
                _cipNo = c;
            }
        }

        // Foreign key + navigation property: Hayvan bir türe aittir.
        public int TurId { get; set; }
        public Tur Tur { get; set; } = null!;

        // Foreign key + navigation property: Hayvan bir müşteriye aittir.
        public int MusteriId { get; set; }
        public Musteri Musteri { get; set; } = null!;

        // Koleksiyonlar: Bir hayvanın birden çok randevusu, muayenesi ve aşısı olabilir.
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
        public ICollection<Muayene> Muayeneler { get; set; } = new List<Muayene>();
        public ICollection<Asi> Asilar { get; set; } = new List<Asi>();

        /// <summary>Doğum tarihinden hesaplanan yaş (veritabanına kaydedilmez).</summary>
        public int? Yas
        {
            get
            {
                if (!DogumTarihi.HasValue) return null;
                int yas = DateTime.Today.Year - DogumTarihi.Value.Year;
                if (DogumTarihi.Value.Date > DateTime.Today.AddYears(-yas)) yas--;
                return yas;
            }
        }

        public override string ToString() => Ad;
    }
}
