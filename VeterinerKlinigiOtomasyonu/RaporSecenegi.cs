using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Raporlar sayfasındaki seçilebilir rapor kutucuğu: renkli ikon, başlık ve kısa açıklama.
    /// Seçili olan turkuaz çerçeveyle gösterilir.
    /// </summary>
    public class RaporSecenegi : Control
    {
        private readonly Image _ikon;
        private readonly Color _renk;
        private readonly string _aciklama;
        private bool _secili;
        private bool _fareUstunde;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Secili
        {
            get => _secili;
            set { _secili = value; Invalidate(); }
        }

        public RaporSecenegi(string baslik, string aciklama, SvgImage ikon, Color renk)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Text = baslik;
            _aciklama = aciklama;
            _renk = renk;
            Height = this.Olcekle(64);
            _ikon = Cizim.IkonuBoya(ikon, this.Olcekle(18), Color.White);
            Tema.Degisti += TemaDegisti;
        }

        private void TemaDegisti(object? sender, EventArgs e) => Invalidate();

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _fareUstunde = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _fareUstunde = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var alan = new Rectangle(0, 0, Width - 1, Height - 1);
            int yaricap = this.Olcekle(10);

            // Arka plan: seçiliyse hafif turkuaz, fare üstündeyse hafif gri.
            if (_secili || _fareUstunde)
            {
                Color dolgu = _secili ? Color.FromArgb(Tema.KoyuMu ? 50 : 26, Renkler.Marka)
                                      : Color.FromArgb(Tema.KoyuMu ? 30 : 12, Color.Gray);
                using var firca = new SolidBrush(dolgu);
                g.YuvarlakDoldur(firca, alan, yaricap);
            }
            using (var kalem = new Pen(_secili ? Renkler.Marka : Renkler.IcerikKartiKenar, _secili ? 1.5f : 1f))
                g.YuvarlakCiz(kalem, alan, yaricap);

            // Renkli ikon kutusu
            int kutu = this.Olcekle(36);
            var ikonAlani = new Rectangle(this.Olcekle(12), (Height - kutu) / 2, kutu, kutu);
            using (var firca = new SolidBrush(_renk))
                g.YuvarlakDoldur(firca, ikonAlani, this.Olcekle(9));
            g.DrawImage(_ikon, ikonAlani.X + (kutu - _ikon.Width) / 2, ikonAlani.Y + (kutu - _ikon.Height) / 2);

            // Başlık ve açıklama
            Color yazi = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
            Color soluk = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);
            int x = ikonAlani.Right + this.Olcekle(12);
            using var baslikFontu = new Font("Segoe UI Semibold", 10F);
            using var aciklamaFontu = new Font("Segoe UI", 8.5F);
            var flags = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            // Yazılar dikeyde ortalanır; kutucuk hangi yükseklikte kullanılırsa kullanılsın düzgün durur.
            int orta = Height / 2;
            TextRenderer.DrawText(g, Text, baslikFontu,
                new Rectangle(x, orta - this.Olcekle(20), Width - x - this.Olcekle(8), this.Olcekle(20)), yazi, flags);
            TextRenderer.DrawText(g, _aciklama, aciklamaFontu,
                new Rectangle(x, orta + this.Olcekle(1), Width - x - this.Olcekle(8), this.Olcekle(18)), soluk, flags);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Tema.Degisti -= TemaDegisti;
                _ikon.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
