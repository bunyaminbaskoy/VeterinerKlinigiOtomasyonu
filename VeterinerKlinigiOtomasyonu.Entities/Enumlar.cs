namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>Randevunun durumu. Veritabanında sayı (int) olarak saklanır.</summary>
    public enum RandevuDurumu
    {
        Bekliyor = 0,
        Tamamlandi = 1,
        IptalEdildi = 2
    }

    /// <summary>Personelin sistemdeki yetki rolü.</summary>
    public enum PersonelRolu
    {
        Yonetici = 0,
        Veteriner = 1,
        Sekreter = 2
    }

    /// <summary>Hayvanın cinsiyeti.</summary>
    public enum Cinsiyet
    {
        Erkek = 0,
        Disi = 1
    }
}
