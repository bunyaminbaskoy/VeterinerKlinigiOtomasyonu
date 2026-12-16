namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Hayvan türü (Kedi, Köpek, Kuş...). Ayrı tablo olduğu için listeden seçilebilir (LookUpEdit).
    /// </summary>
    public class Tur : BaseEntity
    {
        private string _ad = string.Empty;

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DogrulamaException(nameof(Ad), "Tür adı boş bırakılamaz.");
                if (value.Trim().Length > 50)
                    throw new DogrulamaException(nameof(Ad), "Tür adı en fazla 50 karakter olabilir.");
                _ad = value.Trim();
            }
        }

        /// <summary>Bu türe ait hayvanlar (1-N).</summary>
        public ICollection<Hayvan> Hayvanlar { get; set; } = new List<Hayvan>();

        public override string ToString() => Ad;
    }
}
