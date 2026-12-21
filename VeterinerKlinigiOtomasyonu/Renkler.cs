namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Uygulamanın renk sistemi. Bütün renkler tek yerde tanımlı; bir rengi değiştirmek
    /// için sadece burayı değiştirmek yeterli. Ana renk: turkuaz (teal) — sağlık ve güven hissi.
    /// </summary>
    public static class Renkler
    {
        // Marka (ana) renkleri
        public static readonly Color Marka = Renk("#0D9488");
        public static readonly Color MarkaKoyu = Renk("#0F766E");
        public static readonly Color MarkaAcik = Renk("#2DD4BF");

        // Sol menü
        public static readonly Color MenuArkaPlan = Renk("#0B3B38");
        public static readonly Color MenuUzerinde = Renk("#124B47");
        public static readonly Color MenuSecili = Renk("#17605A");
        public static readonly Color MenuYazi = Renk("#E3F2F0");
        public static readonly Color MenuSolukYazi = Renk("#7FAFA9");
        public static readonly Color MenuCizgi = Renk("#1A4F4B");

        // Ana sayfa kartlarının renkleri
        public static readonly Color KartTurkuaz = Renk("#0D9488");
        public static readonly Color KartMavi = Renk("#2563EB");
        public static readonly Color KartMor = Renk("#7C3AED");
        public static readonly Color KartTuruncu = Renk("#EA580C");

        // Durum renkleri
        public static readonly Color Basarili = Renk("#16A34A");
        public static readonly Color Uyari = Renk("#D97706");
        public static readonly Color Hata = Renk("#DC2626");

        /// <summary>Randevu durumunun rengi: Bekliyor turuncu, Tamamlandı yeşil, İptal kırmızı.</summary>
        public static Color DurumRengi(Entities.RandevuDurumu durum) => durum switch
        {
            Entities.RandevuDurumu.Tamamlandi => Basarili,
            Entities.RandevuDurumu.IptalEdildi => Hata,
            _ => Uyari,
        };

        // Temaya göre değişen renkler (açık / koyu)
        public static Color IcerikKarti => Tema.KoyuMu ? Renk("#2C2C2C") : Color.White;
        public static Color IcerikKartiKenar => Tema.KoyuMu ? Renk("#3A3A3A") : Renk("#E2E8E7");
        public static Color SeciliSatir => Tema.KoyuMu ? Renk("#1E3F3B") : Renk("#E3F4F1");

        private static Color Renk(string hex) => ColorTranslator.FromHtml(hex);
    }
}
