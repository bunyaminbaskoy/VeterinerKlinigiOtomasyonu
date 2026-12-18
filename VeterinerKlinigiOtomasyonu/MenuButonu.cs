using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Sol menüdeki tek bir öğe (ikon + yazı). Kendi kendini çizen özel bir kontrol:
    /// Control sınıfından türer ve OnPaint metodunu override ederek görünümünü kendisi belirler.
    /// </summary>
    public class MenuButonu : Control
    {
        private readonly Image _ikon;
        private bool _secili;
        private bool _fareUstunde;

        /// <summary>Seçili öğe vurgulu çizilir. Değişince kontrol kendini yeniden çizer.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Secili
        {
            get => _secili;
            set
            {
                if (_secili == value) return;
                _secili = value;
                Invalidate();
            }
        }

        public MenuButonu(string metin, SvgImage ikon)
        {
            // Titremesiz, tamamen bizim çizdiğimiz bir kontrol olsun.
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            Text = metin;
            Font = new Font("Segoe UI", 10F);
            BackColor = Renkler.MenuArkaPlan;
            Cursor = Cursors.Hand;
            Height = this.Olcekle(42);
            _ikon = Cizim.IkonuBoya(ikon, this.Olcekle(20), Renkler.MenuYazi);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _fareUstunde = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _fareUstunde = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(BackColor);

            int kenar = this.Olcekle(12);
            var alan = new Rectangle(kenar, this.Olcekle(2), Width - kenar * 2, Height - this.Olcekle(4));

            // Arka plan: seçiliyse koyu turkuaz, fare üstündeyse hafif vurgu
            if (_secili || _fareUstunde)
            {
                using var firca = new SolidBrush(_secili ? Renkler.MenuSecili : Renkler.MenuUzerinde);
                g.YuvarlakDoldur(firca, alan, this.Olcekle(8));
            }

            // Seçili öğenin solunda ince parlak çubuk
            if (_secili)
            {
                var cubuk = new Rectangle(alan.X, alan.Y + this.Olcekle(11), this.Olcekle(3), alan.Height - this.Olcekle(22));
                using var firca = new SolidBrush(Renkler.MarkaAcik);
                g.YuvarlakDoldur(firca, cubuk, this.Olcekle(1));
            }

            // İkon
            int ikonX = alan.X + this.Olcekle(16);
            int ikonY = alan.Y + (alan.Height - _ikon.Height) / 2;
            g.DrawImage(_ikon, ikonX, ikonY, _ikon.Width, _ikon.Height);

            // Yazı
            var yaziAlani = new Rectangle(ikonX + _ikon.Width + this.Olcekle(14), alan.Y,
                                          alan.Right - ikonX - _ikon.Width - this.Olcekle(14), alan.Height);
            using var yaziFontu = _secili ? new Font(Font, FontStyle.Bold) : new Font(Font, FontStyle.Regular);
            TextRenderer.DrawText(g, Text, yaziFontu, yaziAlani,
                _secili ? Color.White : Renkler.MenuYazi,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _ikon.Dispose();
            base.Dispose(disposing);
        }
    }
}
