using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraCharts;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Ana sayfadaki DevExpress grafiklerinin (ChartControl) ortak görünümü:
    /// çerçevesiz, kart rengiyle aynı arka plan, ince ızgara çizgileri, Segoe UI yazılar.
    /// Tema (açık/koyu) değişince renkler kendiliğinden güncellenir.
    /// </summary>
    public static class GrafikStili
    {
        /// <summary>Grafiklerin açılış animasyonu süresi.</summary>
        public static readonly TimeSpan AnimasyonSuresi = TimeSpan.FromMilliseconds(1200);

        private static readonly Font EksenYazisi = new("Segoe UI", 8.5F);

        /// <summary>Ortak ayarları yapılmış boş bir grafik oluşturur.</summary>
        public static ChartControl Olustur()
        {
            var grafik = new ChartControl
            {
                Dock = DockStyle.Fill,
                // Grafik ilk görüntülendiğinde çizgiler/dilimler/sütunlar animasyonla gelir.
                AnimationStartMode = ChartAnimationMode.OnLoad,
                CrosshairEnabled = DefaultBoolean.False,
                ToolTipEnabled = DefaultBoolean.True,
                RuntimeHitTesting = true,
                // Küçük grafiklerde eksen yazılarını/lejantı kendiliğinden gizlemesin.
                AutoLayout = false,
            };
            grafik.BorderOptions.Visibility = DefaultBoolean.False;
            grafik.Legend.Visibility = DefaultBoolean.False;
            grafik.Legend.Border.Visibility = DefaultBoolean.False;
            grafik.Legend.BackColor = Color.Transparent;
            grafik.Legend.Font = new Font("Segoe UI", 9F);
            grafik.EmptyChartText.Text = "Henüz veri yok";
            grafik.EmptyChartText.Font = new Font("Segoe UI", 10F);

            // Tema değişince renkleri yenile; grafik kapanınca olaydan ayrıl.
            EventHandler temaDegisti = (_, _) => TemayaUyarla(grafik);
            Tema.Degisti += temaDegisti;
            grafik.Disposed += (_, _) => Tema.Degisti -= temaDegisti;
            return grafik;
        }

        /// <summary>
        /// Eksenleri sade hale getirir ve renkleri uygular. Eksenler seri eklenince oluştuğu için
        /// seriler eklendikten sonra bir kez çağrılır.
        /// </summary>
        public static void EksenleriHazirla(ChartControl grafik)
        {
            if (grafik.Diagram is XYDiagram diyagram)
            {
                diyagram.DefaultPane.BorderVisible = false;
                foreach (Axis eksen in new Axis[] { diyagram.AxisX, diyagram.AxisY })
                {
                    eksen.Label.Font = EksenYazisi;
                    eksen.Tickmarks.Visible = false;
                    eksen.Tickmarks.MinorVisible = false;
                }
                diyagram.AxisX.GridLines.Visible = false;
                diyagram.AxisY.GridLines.Visible = true;
                diyagram.AxisY.GridLines.LineStyle.DashStyle = DashStyle.Dash;
            }
            TemayaUyarla(grafik);
        }

        /// <summary>Renkleri o anki temaya (açık/koyu) göre ayarlar.</summary>
        public static void TemayaUyarla(ChartControl grafik)
        {
            Color yazi = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
            Color soluk = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);

            grafik.BackColor = Renkler.IcerikKarti;
            grafik.Legend.TextColor = yazi;
            grafik.EmptyChartText.TextColor = soluk;

            if (grafik.Diagram is XYDiagram diyagram)
            {
                diyagram.DefaultPane.BackColor = Renkler.IcerikKarti;
                diyagram.AxisX.Label.TextColor = soluk;
                diyagram.AxisY.Label.TextColor = soluk;
                diyagram.AxisX.Color = Renkler.IcerikKartiKenar;
                diyagram.AxisY.Color = Color.Transparent;      // dikey eksen çizgisi gizli, sadece yazılar
                diyagram.AxisY.GridLines.Color = Renkler.IcerikKartiKenar;
            }

            foreach (Series seri in grafik.Series)
            {
                if (seri.View is DoughnutSeriesView halka)
                    halka.TotalLabel.TextColor = yazi;
            }
        }
    }
}
