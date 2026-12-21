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
    ///
    /// Animasyonlar:
    ///  - Sayı 0'dan hedef değere doğru sayarak artar (SayiyiGoster).
    ///  - Fare üzerine gelince kart hafifçe yükselir ve renkli gölgesi belirginleşir.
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
            _ikon = Cizim.IkonuBoya(ikon, this.Olcekle(26), Color.White);

            _sayim = new Animasyon(SayimSuresiMs, ilerleme =>
            {
                _deger = ((int)Math.Round(_hedefSayi * ilerleme)).ToString("N0");
                Invalidate();
            });
            _yukselme = new Animasyon(YukselmeSuresiMs, ilerleme =>
            {
                _kalkma = _kalkmaBaslangic + (_kalkmaHedef - _kalkmaBaslangic) * ilerleme;
                Invalidate();
            });
        }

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
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            // Altta gölge için boşluk bırakılır; fare üzerindeyken kart birkaç piksel yukarı kalkar.
            int golgeAlani = this.Olcekle(10);
            int kalkma = (int)Math.Round(this.Olcekle(4) * _kalkma);
            var kart = new Rectangle(0, this.Olcekle(4) - kalkma, Width - 1, Height - 1 - golgeAlani);
            int yaricap = this.Olcekle(16);

            GolgeCiz(g, kart, yaricap);

            // Çapraz renk geçişli (gradient) arka plan
            using (var firca = new LinearGradientBrush(kart, ControlPaint.Light(_renk, 0.15f), ControlPaint.Dark(_renk, 0.1f), 35f))
                g.YuvarlakDoldur(firca, kart, yaricap);

            using (var yol = Cizim.YuvarlakDikdortgen(kart, yaricap))
            {
                g.SetClip(yol);

                // Dekoratif yarı saydam daireler (sağ altta büyük, sağ üstte küçük)
                int buyuk = this.Olcekle(130);
                using (var firca = new SolidBrush(Color.FromArgb(22, Color.White)))
                {
                    g.FillEllipse(firca, kart.Right - buyuk / 2 - this.Olcekle(14), kart.Bottom - buyuk / 2, buyuk, buyuk);
                    int kucuk = this.Olcekle(70);
                    g.FillEllipse(firca, kart.Right - kucuk / 2, kart.Top - kucuk / 2, kucuk, kucuk);
                }

                // Üstte ince parlama şeridi: cam efekti
                var parlama = new Rectangle(kart.X, kart.Y, kart.Width, kart.Height / 2);
                using (var firca = new LinearGradientBrush(parlama, Color.FromArgb(38, Color.White), Color.FromArgb(0, Color.White), 90f))
                    g.FillRectangle(firca, parlama);

                g.ResetClip();
            }

            // Sağ üstte yarı saydam daire içinde beyaz ikon
            int daire = this.Olcekle(48);
            var ikonAlani = new Rectangle(kart.Right - daire - this.Olcekle(18), kart.Top + this.Olcekle(18), daire, daire);
            using (var firca = new SolidBrush(Color.FromArgb(50, Color.White)))
                g.FillEllipse(firca, ikonAlani);
            g.DrawImage(_ikon, ikonAlani.X + (daire - _ikon.Width) / 2, ikonAlani.Y + (daire - _ikon.Height) / 2);

            int x = this.Olcekle(20);
            using var baslikFontu = new Font("Segoe UI Semibold", 10F);
            using var degerFontu = new Font("Segoe UI Semibold", 26F);
            using var aciklamaFontu = new Font("Segoe UI", 8.5F);
            using var beyaz = new SolidBrush(Color.White);
            using var soluk = new SolidBrush(Color.FromArgb(215, Color.White));

            g.DrawString(_baslik, baslikFontu, soluk, x, kart.Top + this.Olcekle(16));
            g.DrawString(_deger, degerFontu, beyaz, x - this.Olcekle(3), kart.Top + this.Olcekle(36));
            g.DrawString(_aciklama, aciklamaFontu, soluk, x, kart.Bottom - this.Olcekle(28));
        }

        /// <summary>
        /// Kartın renginde yumuşak gölge: üst üste binen, giderek büyüyen ve saydamlaşan
        /// yuvarlak dikdörtgenlerle bulanıklık taklit edilir. Fare üzerindeyken gölge koyulaşır.
        /// </summary>
        private void GolgeCiz(Graphics g, Rectangle kart, int yaricap)
        {
            int katman = this.Olcekle(8);
            double guc = 0.45 + 0.55 * _kalkma;
            for (int i = katman; i >= 1; i--)
            {
                int alfa = (int)(guc * 26 * (1 - (double)i / (katman + 1)));
                var r = new Rectangle(kart.X + this.Olcekle(6) - i, kart.Y + this.Olcekle(5) + i / 2,
                                      kart.Width - this.Olcekle(12) + 2 * i, kart.Height);
                using var firca = new SolidBrush(Color.FromArgb(alfa, _renk));
                g.YuvarlakDoldur(firca, r, yaricap + i);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _ikon.Dispose();
                _sayim.Dispose();
                _yukselme.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
