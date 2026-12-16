namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Hayvana yapılan aşı kaydı. SonrakiTarih ile aşı hatırlatması yapılabilir.
    /// </summary>
    public class Asi : BaseEntity
    {
        private string _asiAdi = string.Empty;

        public string AsiAdi
        {
            get => _asiAdi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DogrulamaException(nameof(AsiAdi), "Aşı adı boş bırakılamaz.");
                if (value.Trim().Length > 100)
                    throw new DogrulamaException(nameof(AsiAdi), "Aşı adı en fazla 100 karakter olabilir.");
                _asiAdi = value.Trim();
            }
        }

        public DateTime YapilmaTarihi { get; set; } = DateTime.Today;

        /// <summary>
        /// Bir sonraki doz tarihi (zorunlu değil).
        /// "YapilmaTarihi'nden sonra olmalı" gibi iki alanı birlikte kontrol eden
        /// kurallar Business katmanında yazılacak.
        /// </summary>
        public DateTime? SonrakiTarih { get; set; }

        public int HayvanId { get; set; }
        public Hayvan Hayvan { get; set; } = null!;
    }
}
