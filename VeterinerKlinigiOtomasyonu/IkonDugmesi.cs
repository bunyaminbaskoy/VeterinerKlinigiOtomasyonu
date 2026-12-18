using System.Drawing.Drawing2D;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Sadece ikondan oluşan küçük yuvarlak düğme (profil kartındaki şifre / çıkış düğmeleri).
    /// Fare üzerine gelince hafif vurgulanır ve ipucu (tooltip) gösterir.
    /// </summary>
    public class IkonDugmesi : Control
    {
        private readonly Image _ikon;
        private readonly ToolTip _ipucu = new();
        private bool _fareUstunde;

        public IkonDugmesi(SvgImage ikon, string ipucu)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Renkler.MenuArkaPlan;
            Cursor = Cursors.Hand;
            Size = new Size(this.Olcekle(34), this.Olcekle(34));
            _ikon = Cizim.IkonuBoya(ikon, this.Olcekle(18), Renkler.MenuYazi);
            _ipucu.SetToolTip(this, ipucu);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _fareUstunde = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _fareUstunde = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            if (_fareUstunde)
            {
                using var firca = new SolidBrush(Renkler.MenuSecili);
                g.YuvarlakDoldur(firca, new Rectangle(0, 0, Width - 1, Height - 1), this.Olcekle(8));
            }
            g.DrawImage(_ikon, (Width - _ikon.Width) / 2, (Height - _ikon.Height) / 2);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _ikon.Dispose();
                _ipucu.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
