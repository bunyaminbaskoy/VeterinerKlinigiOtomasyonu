using System.ComponentModel;
using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Gelir raporundaki bir satır.</summary>
    public record GelirRaporSatiri(string Veteriner, DateTime Tarih, string Hasta, string Sahibi, string? Tani, decimal Ucret);

    /// <summary>
    /// Muayene ve gelir raporu: muayeneler veterinere göre gruplanır,
    /// her grubun altında ara toplam, raporun sonunda genel toplam yazılır.
    /// </summary>
    [DesignerCategory("Code")]
    public class GelirRaporu : BaseRapor
    {
        public GelirRaporu(List<Muayene> muayeneler, DateTime baslangic, DateTime bitis)
            : base("Muayene ve Gelir Raporu", RaporAraligi.Metin(baslangic, bitis))
        {
            TabloOlustur(
                new RaporSutunu("Tarih", nameof(GelirRaporSatiri.Tarih), 1.1f, "{0:dd.MM.yyyy HH:mm}"),
                new RaporSutunu("Hasta", nameof(GelirRaporSatiri.Hasta), 1.5f),
                new RaporSutunu("Sahibi", nameof(GelirRaporSatiri.Sahibi), 1.3f),
                new RaporSutunu("Tanı", nameof(GelirRaporSatiri.Tani), 1.8f),
                new RaporSutunu("Ücret", nameof(GelirRaporSatiri.Ucret), 0.9f, "{0:c2}", Sag: true));

            // Veterinere göre gruplama: grup başlığında veteriner adı, grup sonunda ara toplam.
            var grupBasligi = new GroupHeaderBand { HeightF = 34 };
            grupBasligi.GroupFields.Add(new GroupField(nameof(GelirRaporSatiri.Veteriner)));
            var veterinerEtiketi = Etiket("", 0, 8, SayfaGenisligi, 22, 10.5f, kalin: true, renk: MarkaRengi);
            veterinerEtiketi.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "'Veteriner: ' + [Veteriner]"));
            grupBasligi.Controls.Add(veterinerEtiketi);

            var grupSonu = new GroupFooterBand { HeightF = 28 };
            grupSonu.Controls.Add(ToplamEtiketi("Ara toplam:", SummaryRunning.Group, 10f, 2));

            Bands.Add(grupBasligi);
            Bands.Add(grupSonu);

            DataSource = muayeneler
                .OrderBy(m => m.Personel.AdSoyad).ThenBy(m => m.Tarih)
                .Select(m => new GelirRaporSatiri(m.Personel.AdSoyad, m.Tarih, $"{m.Hayvan.Ad} ({m.Hayvan.Tur.Ad})",
                                                  m.Hayvan.Musteri.AdSoyad, m.Tani, m.Ucret))
                .ToList();

            if (muayeneler.Count == 0)
            {
                BosMesajiEkle("Seçilen tarih aralığında muayene kaydı bulunmuyor.");
                return;
            }

            OzetEkle($"{muayeneler.Count} muayene  ·  Ortalama ücret: {muayeneler.Average(m => m.Ucret):c2}");
            RaporAltligi.Controls.Add(ToplamEtiketi("Genel toplam:", SummaryRunning.Report, 12f, RaporAltligi.HeightF + 4));
            RaporAltligi.HeightF += 34;
        }

        /// <summary>
        /// Ücretleri toplayan etiket. XRSummary: Running = Group ise her veterinerin toplamı,
        /// Report ise bütün raporun toplamı hesaplanır (DevExpress kendisi hesaplar).
        /// </summary>
        private static XRLabel ToplamEtiketi(string metin, SummaryRunning kapsam, float punto, float y)
        {
            var etiket = Etiket("", 0, y, SayfaGenisligi, 24, punto, kalin: true,
                                hizalama: TextAlignment.MiddleRight);
            etiket.Summary = new XRSummary { Running = kapsam };
            etiket.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "sumSum([Ucret])"));
            etiket.TextFormatString = metin + " {0:c2}";
            etiket.Font = new DXFont(YaziTipi, punto, DXFontStyle.Bold);
            if (kapsam == SummaryRunning.Report) etiket.ForeColor = MarkaRengi;
            return etiket;
        }
    }
}
