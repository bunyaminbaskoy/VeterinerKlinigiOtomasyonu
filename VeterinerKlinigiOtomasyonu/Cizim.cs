using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Kendi çizdiğimiz kontrollerin (menü, kartlar) ortak kullandığı çizim yardımcıları.
    /// Extension method'lar: "g.YuvarlakDoldur(...)" şeklinde, sanki Graphics'in kendi metoduymuş gibi çağrılır.
    /// </summary>
    public static class Cizim
    {
        // ---------------- Çok satırlı metin ----------------
        // TextRenderer (GDI), satır sığmayınca kelimeyi bazen Türkçe bir harfin yanından ikiye böler
        // ("hakkı / nda"). GDI+ DrawString ise sadece kelime aralarından alt satıra geçer.
        // Bu yüzden çok satırlı metinler bu iki yardımcıyla ölçülür ve çizilir.

        private static readonly StringFormat SarmaBicimi = new(StringFormat.GenericDefault) { Trimming = StringTrimming.Word };
        private static readonly StringFormat OrtaSarmaBicimi = new(StringFormat.GenericDefault)
        {
            Trimming = StringTrimming.Word,
            Alignment = StringAlignment.Center,
        };

        /// <summary>Metnin verilen genişliğe sarıldığında kaplayacağı alan (kontrolün ekran ölçeğiyle).</summary>
        public static Size SarMetinOlc(Control kontrol, string metin, Font font, int genislik)
        {
            using Graphics g = kontrol.CreateGraphics();
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            SizeF boyut = g.MeasureString(metin, font, Math.Max(1, genislik), SarmaBicimi);
            return new Size((int)Math.Ceiling(boyut.Width), (int)Math.Ceiling(boyut.Height));
        }

        /// <summary>Metni alana kelime bölmeden sararak çizer. Ölçerken kullanılan genişlikle aynı alan verilmelidir.</summary>
        public static void SarMetinCiz(this Graphics g, string metin, Font font, Rectangle alan, Color renk, bool ortala = false)
        {
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using var firca = new SolidBrush(renk);
            g.DrawString(metin, font, firca, alan, ortala ? OrtaSarmaBicimi : SarmaBicimi);
        }

        /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu.</summary>
        public static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
        {
            int cap = Math.Max(1, yaricap * 2);
            var yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
            yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
            yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static void YuvarlakDoldur(this Graphics g, Brush firca, Rectangle r, int yaricap)
        {
            using GraphicsPath yol = YuvarlakDikdortgen(r, yaricap);
            g.FillPath(firca, yol);
        }

        public static void YuvarlakCiz(this Graphics g, Pen kalem, Rectangle r, int yaricap)
        {
            using GraphicsPath yol = YuvarlakDikdortgen(r, yaricap);
            g.DrawPath(kalem, yol);
        }

        /// <summary>Tasarım ölçüsünü ekranın DPI (ölçek) ayarına göre büyütür. %150 ekranda 10 -> 15 olur.</summary>
        public static int Olcekle(this Control kontrol, int deger)
        {
            return (int)Math.Round(deger * kontrol.DeviceDpi / 96.0);
        }

        /// <summary>
        /// SVG ikonu istenen renge boyayıp resim (bitmap) olarak verir.
        /// İkonun ana çizgileri verilen renkte olur; içindeki beyaz alanlar saydamlaşır.
        /// </summary>
        public static Image IkonuBoya(SvgImage ikon, int boyut, Color renk)
        {
            var palet = new SvgPalette();
            foreach (string sinif in new[] { "Black", "Blue", "Red", "Yellow", "Green", "Gray", "Purple" })
                palet.Colors.Add(new SvgColor(sinif, renk));
            palet.Colors.Add(new SvgColor("White", Color.Transparent));

            return ikon.Render(palet, boyut / ikon.Width)!;
        }
    }
}
