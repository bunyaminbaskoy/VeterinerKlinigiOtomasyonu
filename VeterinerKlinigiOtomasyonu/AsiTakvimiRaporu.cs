using System.ComponentModel;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Aşı takvimi raporundaki bir satır.</summary>
    public record AsiRaporSatiri(DateTime SonrakiTarih, string Durum, string Hasta, string Asi, string Sahibi, string Telefon);

    /// <summary>
    /// Aşı takvimi: sonraki dozu seçilen aralığa düşen aşılar.
    /// Klinik bu listeyle hasta sahiplerini arayıp aşı randevusu verebilir.
    /// </summary>
    [DesignerCategory("Code")]
    public class AsiTakvimiRaporu : BaseRapor
    {
        public AsiTakvimiRaporu(List<Asi> asilar, DateTime baslangic, DateTime bitis)
            : base("Aşı Takvimi", RaporAraligi.Metin(baslangic, bitis) + "  ·  Sonraki dozu bu aralıkta olan aşılar")
        {
            TabloOlustur(
                new RaporSutunu("Sonraki Doz", nameof(AsiRaporSatiri.SonrakiTarih), 1.1f, "{0:dd.MM.yyyy}"),
                new RaporSutunu("Durum", nameof(AsiRaporSatiri.Durum), 0.9f),
                new RaporSutunu("Hasta", nameof(AsiRaporSatiri.Hasta), 1.5f),
                new RaporSutunu("Aşı", nameof(AsiRaporSatiri.Asi), 1.4f),
                new RaporSutunu("Sahibi", nameof(AsiRaporSatiri.Sahibi), 1.3f),
                new RaporSutunu("Telefon", nameof(AsiRaporSatiri.Telefon), 1.1f));

            DataSource = asilar.Select(a => new AsiRaporSatiri(
                a.SonrakiTarih!.Value, AsiSayfasi.AsiDurumu(a.SonrakiTarih), $"{a.Hayvan.Ad} ({a.Hayvan.Tur.Ad})",
                a.AsiAdi, a.Hayvan.Musteri.AdSoyad, Metinler.Telefon(a.Hayvan.Musteri.Telefon))).ToList();

            if (asilar.Count == 0)
            {
                BosMesajiEkle("Seçilen aralıkta sonraki dozu gelen aşı bulunmuyor.");
                return;
            }

            int geciken = asilar.Count(a => a.SonrakiTarih!.Value.Date < DateTime.Today);
            if (geciken > 0) OzetEkle($"Gecikmiş: {geciken}");
            OzetEkle($"Toplam {asilar.Count} aşı", vurgulu: true);
        }
    }
}
