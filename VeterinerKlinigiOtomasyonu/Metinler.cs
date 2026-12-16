using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Enum değerlerinin ekranda görünecek Türkçe karşılıkları.
    /// (Enum adlarında Türkçe karakter kullanmadığımız için: Yonetici -> "Yönetici")
    /// </summary>
    public static class Metinler
    {
        public static string Rol(PersonelRolu rol) => rol switch
        {
            PersonelRolu.Yonetici => "Yönetici",
            PersonelRolu.Veteriner => "Veteriner",
            PersonelRolu.Sekreter => "Sekreter",
            _ => rol.ToString(),
        };

        public static string Durum(RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Bekliyor => "Bekliyor",
            RandevuDurumu.Tamamlandi => "Tamamlandı",
            RandevuDurumu.IptalEdildi => "İptal edildi",
            _ => durum.ToString(),
        };

        public static string Cinsiyet(Cinsiyet cinsiyet) => cinsiyet switch
        {
            Entities.Cinsiyet.Erkek => "Erkek",
            Entities.Cinsiyet.Disi => "Dişi",
            _ => cinsiyet.ToString(),
        };
    }
}
