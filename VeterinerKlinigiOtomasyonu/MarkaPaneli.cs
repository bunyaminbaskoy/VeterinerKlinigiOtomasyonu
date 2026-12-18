using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Giriş ekranının solundaki turkuaz tanıtım paneli: logo, uygulama adı, slogan ve özellikler.
    /// Tamamen kendini çizen bir kontrol (OnPaint override).
    /// </summary>
    public class MarkaPaneli : Control
    {
        private readonly string[] _ozellikler =
        {
            "Randevu ve muayene takibi",
            "Aşı hatırlatmaları",
            "Hasta geçmişi ve raporlar",
        };

        private Image? _logoIkonu;

        public MarkaPaneli()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            // Çapraz renk geçişli arka plan
            using (var firca = new LinearGradientBrush(ClientRectangle, Renkler.Marka, Renkler.MenuArkaPlan, 60f))
                g.FillRectangle(firca, ClientRectangle);

            // Dekoratif yarı saydam daireler
            using (var firca = new SolidBrush(Color.FromArgb(22, Color.White)))
            {
                int d1 = this.Olcekle(260), d2 = this.Olcekle(180);
                g.FillEllipse(firca, Width - d1 / 2, -d1 / 3, d1, d1);
                g.FillEllipse(firca, -d2 / 3, Height - d2 / 2, d2, d2);
            }

            int x = this.Olcekle(40);
            int y = this.Olcekle(64);

            // Logo: beyaz yuvarlak kare içinde turkuaz pati
            int logo = this.Olcekle(64);
            _logoIkonu ??= Cizim.IkonuBoya(Ikonlar.Hayvanlar, this.Olcekle(36), Renkler.Marka);
            using (var firca = new SolidBrush(Color.White))
                g.YuvarlakDoldur(firca, new Rectangle(x, y, logo, logo), this.Olcekle(16));
            g.DrawImage(_logoIkonu, x + (logo - _logoIkonu.Width) / 2, y + (logo - _logoIkonu.Height) / 2);

            y += logo + this.Olcekle(28);
            using var baslikFontu = new Font("Segoe UI Semibold", 26F);
            using var sloganFontu = new Font("Segoe UI", 11.5F);
            using var ozellikFontu = new Font("Segoe UI", 10.5F);
            using var altFont = new Font("Segoe UI", 8.5F);
            using var beyaz = new SolidBrush(Color.White);
            using var soluk = new SolidBrush(Color.FromArgb(210, Color.White));

            g.DrawString("VetKlinik", baslikFontu, beyaz, x - this.Olcekle(4), y);
            y += this.Olcekle(52);
            g.DrawString("Dostlarımız için akıllı\nklinik yönetimi.", sloganFontu, soluk, x - this.Olcekle(2), y);
            y += this.Olcekle(72);

            // Özellik listesi: yuvarlak onay işaretleri
            foreach (string ozellik in _ozellikler)
            {
                int daire = this.Olcekle(22);
                var isaret = new Rectangle(x, y, daire, daire);
                using (var firca = new SolidBrush(Color.FromArgb(55, Color.White)))
                    g.FillEllipse(firca, isaret);
                using (var kalem = new Pen(Color.White, this.Olcekle(2)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawLines(kalem, new[]
                    {
                        new Point(isaret.X + daire * 28 / 100, isaret.Y + daire * 52 / 100),
                        new Point(isaret.X + daire * 44 / 100, isaret.Y + daire * 68 / 100),
                        new Point(isaret.X + daire * 72 / 100, isaret.Y + daire * 36 / 100),
                    });
                }
                g.DrawString(ozellik, ozellikFontu, beyaz, isaret.Right + this.Olcekle(12), y + this.Olcekle(1));
                y += this.Olcekle(38);
            }

            g.DrawString($"© {DateTime.Today.Year} VetKlinik · Veteriner Kliniği Otomasyonu", altFont, soluk,
                x, Height - this.Olcekle(40));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _logoIkonu?.Dispose();
            base.Dispose(disposing);
        }
    }
}
