namespace VeterinerKlinigiOtomasyonu.Business
{
    // Ana sayfa grafikleri için servislerin döndürdüğü küçük veri tipleri.
    // record: sadece veri taşıyan, değeri değişmeyen (immutable) kısa sınıf tanımı.

    /// <summary>Bir ayın toplam muayene geliri (örn. Aralık 2026 → 1.850 ₺).</summary>
    public record AylikTutar(DateTime Ay, decimal Tutar);

    /// <summary>Bir hayvan türündeki kayıtlı hasta sayısı (örn. Kedi → 12).</summary>
    public record TurAdedi(string Tur, int Adet);
}
