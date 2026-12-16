namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Bütün varlıkların ortak atası (abstract sınıf).
    /// abstract olduğu için doğrudan "new BaseEntity()" yazılamaz; sadece türetilerek kullanılır.
    /// Ortak alanlar burada bir kez yazılır, alt sınıflar kalıtımla bunları devralır.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        /// <summary>Kaydın oluşturulduğu tarih. Nesne oluşturulurken otomatik atanır.</summary>
        public DateTime KayitTarihi { get; set; }

        /// <summary>Kayıt silinmek yerine pasif yapılabilir (soft delete).</summary>
        public bool AktifMi { get; set; }

        // protected: sadece bu sınıf ve alt sınıflar erişebilir.
        protected BaseEntity()
        {
            KayitTarihi = DateTime.Now;
            AktifMi = true;
        }
    }
}
