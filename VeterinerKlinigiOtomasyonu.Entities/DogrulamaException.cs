namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Kendi yazdığımız özel hata sınıfı (custom exception).
    /// Bir property'ye geçersiz değer atanmak istendiğinde fırlatılır.
    /// Exception sınıfından türediği için (kalıtım) try-catch ile yakalanabilir.
    /// </summary>
    public class DogrulamaException : Exception
    {
        /// <summary>Hatanın hangi alanla ilgili olduğu (örn. "Ad", "Kilo").</summary>
        public string? AlanAdi { get; }

        public DogrulamaException(string mesaj) : base(mesaj)
        {
        }

        public DogrulamaException(string alanAdi, string mesaj) : base(mesaj)
        {
            AlanAdi = alanAdi;
        }
    }
}
