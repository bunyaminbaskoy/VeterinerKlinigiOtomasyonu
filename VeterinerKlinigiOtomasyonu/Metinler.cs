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

        /// <summary>"05321234567" -> "0532 123 45 67" (10 haneliyse başına 0 eklenmiş gibi gruplanır).</summary>
        public static string Telefon(string? telefon)
        {
            if (string.IsNullOrEmpty(telefon)) return "";
            string t = telefon.Length == 10 ? "0" + telefon : telefon;
            return t.Length == 11 ? $"{t[..4]} {t[4..7]} {t[7..9]} {t[9..]}" : telefon;
        }

        /// <summary>Doğum tarihinden okunabilir yaş: "3 yaş", "5 aylık", "Bilinmiyor".</summary>
        public static string Yas(DateTime? dogumTarihi)
        {
            if (!dogumTarihi.HasValue) return "Bilinmiyor";

            DateTime d = dogumTarihi.Value.Date;
            int ay = (DateTime.Today.Year - d.Year) * 12 + DateTime.Today.Month - d.Month;
            if (DateTime.Today.Day < d.Day) ay--;

            if (ay < 1) return "1 aydan küçük";
            if (ay < 12) return $"{ay} aylık";
            return $"{ay / 12} yaş";
        }
    }
}
