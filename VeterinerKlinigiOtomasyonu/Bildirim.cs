using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Bildirimin türü; rengi ve ikonu buna göre seçilir.</summary>
    public enum BildirimTuru
    {
        Bilgi,
        Basarili,
        Uyari,
    }

    /// <summary>
    /// Ana pencerenin sağ üst köşesinde beliren, kayarak ve solarak gelen kısa bildirim ("toast").
    /// Birkaç saniye sonra kendiliğinden kaybolur; alttaki ince çubuk kalan süreyi gösterir.
    /// Kullanım: Bildirim.Goster(this, "Kaydedildi", "Müşteri eklendi.", BildirimTuru.Basarili);
    /// </summary>
    public class Bildirim : XtraForm
    {
        private const int GirisSuresiMs = 320;
        private const int BeklemeSuresiMs = 4500;
        private const int CikisSuresiMs = 250;

        private static Bildirim? _aktif;   // aynı anda tek bildirim gösterilir

        private readonly Form _sahip;
        private readonly string _baslik;
        private readonly string _mesaj;
        private readonly Color _renk;
        private readonly Image _ikon;
        private readonly Animasyon _giris;
        private readonly Animasyon _bekleme;
        private readonly Animasyon _cikis;
        private double _kalanSure = 1;     // alttaki çubuk: 1 = dolu, 0 = boş
        private int _kayma;                // giriş sırasında sağdan sola kayma miktarı (piksel)

        /// <summary>Verilen pencerenin üzerinde bildirim gösterir.</summary>
        public static void Goster(Control? kaynak, string baslik, string mesaj, BildirimTuru tur = BildirimTuru.Bilgi)
        {
            Form? sahip = kaynak as Form ?? kaynak?.FindForm();
            // Açık bir düzenleme penceresinden çağrıldıysa bildirimi ana pencerede göster.
            while (sahip?.Owner != null) sahip = sahip.Owner;
            if (sahip == null || !sahip.Visible) return;

            _aktif?.Close();
            _aktif = new Bildirim(sahip, baslik, mesaj, tur);
            _aktif.Show(sahip);
        }

        private Bildirim(Form sahip, string baslik, string mesaj, BildirimTuru tur)
        {
            _sahip = sahip;
            _baslik = baslik;
            _mesaj = mesaj;
            (_renk, SvgImage ikon) = tur switch
            {
                BildirimTuru.Basarili => (Renkler.Basarili, Ikonlar.Kaydet),
                BildirimTuru.Uyari => (Renkler.Uyari, Ikonlar.Asilar),
                _ => (Renkler.Marka, Ikonlar.Bugun),
            };
            _ikon = Cizim.IkonuBoya(ikon, this.Olcekle(20), Color.White);

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(this.Olcekle(370), this.Olcekle(86));
            Opacity = 0;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);

            int kaymaMesafesi = this.Olcekle(40);
            _giris = new Animasyon(GirisSuresiMs, i =>
            {
                Opacity = i;
                _kayma = (int)(kaymaMesafesi * (1 - i));
                KonumuAyarla();
            }, () => _bekleme!.Baslat());

            _bekleme = new Animasyon(BeklemeSuresiMs, i => { _kalanSure = 1 - i; Invalidate(); }, Kapat);
            _cikis = new Animasyon(CikisSuresiMs, i => Opacity = 1 - i, Close);

            Click += (_, _) => Kapat();
            _sahip.Move += SahipHareketEtti;
            _sahip.Resize += SahipHareketEtti;
        }

        /// <summary>Pencere odağını çalmadan gösterilir (kullanıcı yazmaya devam edebilir).</summary>
        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x00020000;
                CreateParams p = base.CreateParams;
                p.ClassStyle |= CS_DROPSHADOW;   // pencerenin altında Windows gölgesi
                return p;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            // Windows 11'de köşeleri yuvarlatılmış pencere (daha eski Windows'ta etkisizdir).
            int yuvarlak = 2; // DWMWCP_ROUND
            _ = DwmSetWindowAttribute(Handle, 33 /* DWMWA_WINDOW_CORNER_PREFERENCE */, ref yuvarlak, sizeof(int));
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            KonumuAyarla();
            _giris.Baslat();
        }

        private void SahipHareketEtti(object? sender, EventArgs e) => KonumuAyarla();

        /// <summary>
        /// Ana pencerenin sağ alt köşesine yerleşir; böylece sayfa başlığındaki düğmelerin üstünü kapatmaz.
        /// </summary>
        private void KonumuAyarla()
        {
            if (_sahip.IsDisposed) return;
            Rectangle alan = _sahip.RectangleToScreen(_sahip.ClientRectangle);
            int bosluk = this.Olcekle(20);
            Location = new Point(alan.Right - Width - bosluk + _kayma, alan.Bottom - Height - bosluk);
        }

        private void Kapat()
        {
            if (_cikis.CalisiyorMu) return;
            _giris.Durdur();
            _bekleme.Durdur();
            _cikis.Baslat();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(Renkler.IcerikKarti);
            using (var kalem = new Pen(Renkler.IcerikKartiKenar))
                g.DrawRectangle(kalem, 0, 0, Width - 1, Height - 1);

            // Solda renkli daire içinde ikon
            int daire = this.Olcekle(40);
            var ikonAlani = new Rectangle(this.Olcekle(18), (Height - daire) / 2 - this.Olcekle(2), daire, daire);
            using (var firca = new LinearGradientBrush(ikonAlani, ControlPaint.Light(_renk, 0.2f), _renk, 45f))
                g.FillEllipse(firca, ikonAlani);
            g.DrawImage(_ikon, ikonAlani.X + (daire - _ikon.Width) / 2, ikonAlani.Y + (daire - _ikon.Height) / 2);

            Color yazi = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
            Color soluk = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);
            int x = ikonAlani.Right + this.Olcekle(14);
            int genislik = Width - x - this.Olcekle(16);

            using var baslikFontu = new Font("Segoe UI Semibold", 10.5F);
            using var mesajFontu = new Font("Segoe UI", 9F);
            TextRenderer.DrawText(g, _baslik, baslikFontu, new Rectangle(x, this.Olcekle(16), genislik, this.Olcekle(22)),
                yazi, TextFormatFlags.EndEllipsis);
            // DrawString kelimeleri bölmeden alt satıra geçirir.
            using (var firca = new SolidBrush(soluk))
            using (var bicim = new StringFormat { Trimming = StringTrimming.EllipsisWord })
                g.DrawString(_mesaj, mesajFontu, firca,
                    new RectangleF(x + 1, this.Olcekle(39), genislik, this.Olcekle(36)), bicim);

            // Altta kalan süreyi gösteren ince çubuk
            int cubuk = this.Olcekle(3);
            using (var firca = new SolidBrush(_renk))
                g.FillRectangle(firca, 0, Height - cubuk, (int)(Width * _kalanSure), cubuk);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _sahip.Move -= SahipHareketEtti;
            _sahip.Resize -= SahipHareketEtti;
            if (_aktif == this) _aktif = null;
            base.OnFormClosed(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _ikon.Dispose();
                _giris.Dispose();
                _bekleme.Dispose();
                _cikis.Dispose();
            }
            base.Dispose(disposing);
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
    }
}
