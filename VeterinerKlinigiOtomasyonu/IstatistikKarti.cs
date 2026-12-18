using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Ana sayfadaki renkli sayı kartı (örn. "Bugünkü randevu: 5").
    /// Kendini çizen özel kontrol: Control'den türer, OnPaint'i override eder.
    /// Tek sınıf yazıp farklı başlık/ikon/renkle dört kez kullanıyoruz (yeniden kullanılabilirlik).
    /// </summary>
    public class IstatistikKarti : Control
    {
        private readonly string _baslik;
        private readonly string _aciklama;
        private readonly Color _renk;
        private readonly Image _ikon;
        private string _deger = "–";

        /// <summary>Kartta gösterilen sayı. Dışarıdan sadece bu property ile değiştirilir (kapsülleme).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Deger
        {
            get => _deger;
            set { _deger = value; Invalidate(); }
        }

        public IstatistikKarti(string baslik, string aciklama, SvgImage ikon, Color renk)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Margin = new Padding(this.Olcekle(8));
            Dock = DockStyle.Fill;

            _baslik = baslik;
            _aciklama = aciklama;
            _renk = renk;
            _ikon = Cizim.IkonuBoya(ikon, this.Olcekle(26), Color.White);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            var kart = new Rectangle(0, 0, Width - 1, Height - 1);
            int yaricap = this.Olcekle(14);

            // Hafif çapraz renk geçişli (gradient) arka plan
            using (var firca = new LinearGradientBrush(kart, _renk, ControlPaint.Dark(_renk, 0.12f), 35f))
                g.YuvarlakDoldur(firca, kart, yaricap);

            // Sağ üstte yarı saydam daire içinde beyaz ikon
            int daire = this.Olcekle(48);
            var ikonAlani = new Rectangle(Width - daire - this.Olcekle(18), this.Olcekle(18), daire, daire);
            using (var firca = new SolidBrush(Color.FromArgb(45, Color.White)))
                g.FillEllipse(firca, ikonAlani);
            g.DrawImage(_ikon, ikonAlani.X + (daire - _ikon.Width) / 2, ikonAlani.Y + (daire - _ikon.Height) / 2);

            // Dekoratif büyük yarı saydam daire (sağ altta)
            int buyuk = this.Olcekle(120);
            using (var firca = new SolidBrush(Color.FromArgb(18, Color.White)))
            using (var yol = Cizim.YuvarlakDikdortgen(kart, yaricap))
            {
                g.SetClip(yol);
                g.FillEllipse(firca, Width - buyuk / 2 - this.Olcekle(10), Height - buyuk / 2, buyuk, buyuk);
                g.ResetClip();
            }

            int x = this.Olcekle(20);
            using var baslikFontu = new Font("Segoe UI Semibold", 10F);
            using var degerFontu = new Font("Segoe UI Semibold", 26F);
            using var aciklamaFontu = new Font("Segoe UI", 8.5F);
            using var beyaz = new SolidBrush(Color.White);
            using var soluk = new SolidBrush(Color.FromArgb(205, Color.White));

            g.DrawString(_baslik, baslikFontu, soluk, x, this.Olcekle(18));
            g.DrawString(_deger, degerFontu, beyaz, x - this.Olcekle(3), this.Olcekle(40));
            g.DrawString(_aciklama, aciklamaFontu, soluk, x, Height - this.Olcekle(30));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _ikon.Dispose();
            base.Dispose(disposing);
        }
    }
}
