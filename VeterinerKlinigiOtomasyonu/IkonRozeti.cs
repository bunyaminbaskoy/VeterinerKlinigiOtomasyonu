using System.Drawing.Drawing2D;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Sayfa ve pencere başlıklarının solundaki turkuaz, köşeleri yuvarlak kare ikon.
    /// (Örn. "Müşteriler" sayfasının başındaki kişi ikonu.)
    /// </summary>
    public class IkonRozeti : Control
    {
        private readonly Image _ikon;
        private readonly Color _renk;

        public IkonRozeti(SvgImage ikon, int boyut, Color renk)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            _renk = renk;
            Size = new Size(this.Olcekle(boyut), this.Olcekle(boyut));
            _ikon = Cizim.IkonuBoya(ikon, Width / 2, Color.White);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var alan = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var firca = new LinearGradientBrush(alan, ControlPaint.Light(_renk, 0.15f), _renk, 45f))
                g.YuvarlakDoldur(firca, alan, Width / 4);

            g.DrawImage(_ikon, (Width - _ikon.Width) / 2, (Height - _ikon.Height) / 2);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _ikon.Dispose();
            base.Dispose(disposing);
        }
    }
}
