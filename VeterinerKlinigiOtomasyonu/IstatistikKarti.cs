using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Ana sayfadaki sade sayı kartı (örn. "Bugünkü randevu: 5"): beyaz kart, solda renkli küçük ikon,
    /// yanında büyük sayı ve kısa açıklama. Renk sadece ikonda kullanılır; göz yormaz.
    /// Kendini çizen özel kontrol: Control'den türer, OnPaint'i override eder.
    /// Tek sınıf yazıp farklı başlık/ikon/renkle dört kez kullanıyoruz (yeniden kullanılabilirlik).
    ///
    /// Animasyonlar:
    ///  - Sayı 0'dan hedef değere doğru sayarak artar (SayiyiGoster).
    ///  - Fare üzerine gelince kenarlık kartın rengine döner (tıklanabilir olduğu anlaşılsın).
    /// </summary>
    public class IstatistikKarti : Control
    {
        private const int SayimSuresiMs = 900;
        private const int YukselmeSuresiMs = 180;

        private readonly string _baslik;
        private readonly string _aciklama;
        private readonly Color _renk;
        private readonly Image _ikon;
        private string _deger = "–";

        private readonly Animasyon _sayim;
        private readonly Animasyon _yukselme;
        private int _hedefSayi;
        private double _kalkma;            // 0 = normal, 1 = tamamen yükselmiş (fare üzerinde)
        private double _kalkmaBaslangic;
        private double _kalkmaHedef;

        /// <summary>Kartta gösterilen yazı. Dışarıdan sadece bu property ile değiştirilir (kapsülleme).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Deger
        {
            get => _deger;
            set { _sayim.Durdur(); _deger = value; Invalidate(); }
        }

        public IstatistikKarti(string baslik, string aciklama, SvgImage ikon, Color renk)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Margin = new Padding(this.Olcekle(8));
            Dock = DockStyle.Fill;
            Cursor = Cursors.Hand;

            _baslik = baslik;
            _aciklama = aciklama;
            _renk = renk;
            _ikon = Cizim.IkonuBoya(ikon, this.Olcekle(22), renk);

            _sayim = new Animasyon(SayimSuresiMs, ilerleme =>
            {
                _deger = ((int)Math.Round(_hedefSayi * ilerleme)).ToString("N0");
                Invalidate();
            });
            Tema.Degisti += TemaDegisti;
            _yukselme = new Animasyon(YukselmeSuresiMs, ilerleme =>
            {
                _kalkma = _kalkmaBaslangic + (_kalkmaHedef - _kalkmaBaslangic) * ilerleme;
                Invalidate();
            });
        }

        private void TemaDegisti(object? sender, EventArgs e) => Invalidate();

        /// <summary>Sayıyı 0'dan başlayıp hedefe doğru sayarak gösterir.</summary>
        public void SayiyiGoster(int sayi)
        {
            _hedefSayi = sayi;
            _sayim.Baslat();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            Yuksel(1);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            Yuksel(0);
        }

        private void Yuksel(double hedef)
        {
            _kalkmaBaslangic = _kalkma;
            _kalkmaHedef = hedef;
            _yukselme.Baslat();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var kart = new Rectangle(0, 0, Width - 1, Height - 1);
            int yaricap = this.Olcekle(14);

            // Diğer kartlarla aynı beyaz zemin; fare üzerindeyken kenarlık kartın rengine yaklaşır.
            using (var firca = new SolidBrush(Renkler.IcerikKarti))
                g.YuvarlakDoldur(firca, kart, yaricap);
            Color kenar = Karistir(Renkler.IcerikKartiKenar, _renk, 0.75 * _kalkma);
            using (var kalem = new Pen(kenar, 1f + (float)_kalkma))
                g.YuvarlakCiz(kalem, kart, yaricap);

            // Solda: kartın renginde, açık tonlu yuvarlak kare içinde ikon
            int kutu = this.Olcekle(46);
            int kenarBosluk = this.Olcekle(18);
            var ikonAlani = new Rectangle(kenarBosluk, (Height - kutu) / 2, kutu, kutu);
            using (var firca = new SolidBrush(Color.FromArgb(Tema.KoyuMu ? 55 : 28, _renk)))
                g.YuvarlakDoldur(firca, ikonAlani, this.Olcekle(12));
            g.DrawImage(_ikon, ikonAlani.X + (kutu - _ikon.Width) / 2, ikonAlani.Y + (kutu - _ikon.Height) / 2);

            // Sağda: başlık, büyük sayı, açıklama (alt alta)
            Color yazi = DevExpress.LookAndFeel.LookAndFeelHelper.GetSystemColor(DevExpress.LookAndFeel.UserLookAndFeel.Default, SystemColors.ControlText);
            Color soluk = DevExpress.LookAndFeel.LookAndFeelHelper.GetSystemColor(DevExpress.LookAndFeel.UserLookAndFeel.Default, SystemColors.GrayText);
            using var baslikFontu = new Font("Segoe UI Semibold", 9.5F);
            using var degerFontu = new Font("Segoe UI Semibold", 22F);
            using var aciklamaFontu = new Font("Segoe UI", 8.5F);

            int x = ikonAlani.Right + this.Olcekle(14);
            int genislik = Width - x - this.Olcekle(10);
            var bicim = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            int degerYuksekligi = TextRenderer.MeasureText("0", degerFontu).Height;
            int toplam = this.Olcekle(18) + degerYuksekligi + this.Olcekle(16);
            int y = (Height - toplam) / 2;

            TextRenderer.DrawText(g, _baslik, baslikFontu, new Rectangle(x, y, genislik, this.Olcekle(18)), soluk, bicim);
            TextRenderer.DrawText(g, _deger, degerFontu, new Rectangle(x - this.Olcekle(2), y + this.Olcekle(16), genislik, degerYuksekligi), yazi, bicim);
            TextRenderer.DrawText(g, _aciklama, aciklamaFontu, new Rectangle(x, y + this.Olcekle(16) + degerYuksekligi, genislik, this.Olcekle(16)), soluk, bicim);
        }

        /// <summary>İki rengi verilen oranda karıştırır (0 = a, 1 = b).</summary>
        private static Color Karistir(Color a, Color b, double oran) => Color.FromArgb(
            (int)(a.R + (b.R - a.R) * oran), (int)(a.G + (b.G - a.G) * oran), (int)(a.B + (b.B - a.B) * oran));

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Tema.Degisti -= TemaDegisti;
                _ikon.Dispose();
                _sayim.Dispose();
                _yukselme.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
