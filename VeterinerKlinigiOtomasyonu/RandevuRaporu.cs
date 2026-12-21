using System.ComponentModel;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Randevu raporundaki bir satır.</summary>
    public record RandevuRaporSatiri(DateTime Tarih, string Saat, string Hasta, string Sahibi, string Telefon,
                                     string Veteriner, string Durum);

    /// <summary>Seçilen tarih aralığındaki randevuların listesi.</summary>
    [DesignerCategory("Code")]
    public class RandevuRaporu : BaseRapor
    {
        public RandevuRaporu(List<Randevu> randevular, DateTime baslangic, DateTime bitis)
            : base("Randevu Listesi", RaporAraligi.Metin(baslangic, bitis))
        {
            TabloOlustur(
                new RaporSutunu("Tarih", nameof(RandevuRaporSatiri.Tarih), 1.3f, "{0:dd.MM.yyyy ddd}"),
                new RaporSutunu("Saat", nameof(RandevuRaporSatiri.Saat), 0.6f),
                new RaporSutunu("Hasta", nameof(RandevuRaporSatiri.Hasta), 1.6f),
                new RaporSutunu("Sahibi", nameof(RandevuRaporSatiri.Sahibi), 1.4f),
                new RaporSutunu("Telefon", nameof(RandevuRaporSatiri.Telefon), 1.2f),
                new RaporSutunu("Veteriner", nameof(RandevuRaporSatiri.Veteriner), 1.3f),
                new RaporSutunu("Durum", nameof(RandevuRaporSatiri.Durum), 1f));

            DataSource = randevular.Select(r => new RandevuRaporSatiri(
                r.TarihSaat.Date, r.TarihSaat.ToString("HH:mm"), $"{r.Hayvan.Ad} ({r.Hayvan.Tur.Ad})",
                r.Hayvan.Musteri.AdSoyad, Metinler.Telefon(r.Hayvan.Musteri.Telefon), r.Personel.AdSoyad,
                Metinler.Durum(r.Durum))).ToList();

            if (randevular.Count == 0)
            {
                BosMesajiEkle("Seçilen tarih aralığında randevu bulunmuyor.");
                return;
            }

            // Duruma göre sayılar (LINQ GroupBy ile).
            string dagilim = string.Join("  ·  ", randevular
                .GroupBy(r => r.Durum)
                .OrderBy(g => g.Key)
                .Select(g => $"{Metinler.Durum(g.Key)}: {g.Count()}"));
            OzetEkle(dagilim);
            OzetEkle($"Toplam {randevular.Count} randevu", vurgulu: true);
        }
    }

    /// <summary>Raporlarda "1 – 31 Aralık 2026" gibi tarih aralığı yazısı.</summary>
    public static class RaporAraligi
    {
        /// <param name="bitis">Dahil olan son gün.</param>
        public static string Metin(DateTime baslangic, DateTime bitis)
        {
            if (baslangic.Date == bitis.Date) return baslangic.ToString("d MMMM yyyy, dddd");
            if (baslangic.Year == bitis.Year && baslangic.Month == bitis.Month)
                return $"{baslangic.Day} – {bitis:d MMMM yyyy}";
            return $"{baslangic:d MMMM yyyy} – {bitis:d MMMM yyyy}";
        }
    }
}
