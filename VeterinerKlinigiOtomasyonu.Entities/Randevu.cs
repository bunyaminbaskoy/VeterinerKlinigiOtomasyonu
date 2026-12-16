namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Bir hayvanın bir veterinere verilen randevusu.
    /// </summary>
    public class Randevu : BaseEntity
    {
        private string? _not;

        public DateTime TarihSaat { get; set; }

        public string? Not
        {
            get => _not;
            set
            {
                if (value != null && value.Trim().Length > 500)
                    throw new DogrulamaException(nameof(Not), "Not en fazla 500 karakter olabilir.");
                _not = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }

        /// <summary>Yeni randevu varsayılan olarak "Bekliyor" durumunda başlar.</summary>
        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        public int HayvanId { get; set; }
        public Hayvan Hayvan { get; set; } = null!;

        /// <summary>Randevuyu alan veteriner.</summary>
        public int PersonelId { get; set; }
        public Personel Personel { get; set; } = null!;
    }
}
