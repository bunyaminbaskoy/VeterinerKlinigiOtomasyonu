using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business.YapayZeka;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Yapay zeka asistanının üstündeki fotoğraf alanı.
    ///
    /// - Fotoğraf yokken: kesik çizgili bir kutu ("Fotoğraf ekleyin"); tıklayınca dosya seçilir,
    ///   ya da fotoğraf sürüklenip bırakılabilir.
    /// - Fotoğraf varken: küçük önizleme, dosya adı ve sağda kaldırma (X) düğmesi.
    ///
    /// Fotoğraf göndermeden önce küçültülür (uzun kenar en fazla 1280 piksel, JPEG) — hem hızlı gider
    /// hem de ücretsiz kotayı az kullanır.
    /// </summary>
    [DesignerCategory("Code")]
    public class FotografSeridi : Control
    {
        private const int EnBuyukKenar = 1280;
        private static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png", ".bmp", ".webp" };

        private Image? _onizleme;
        private string? _dosyaAdi;
        private Size _orijinalBoyut;
        private bool _uzerinde;
        private bool _kapatUzerinde;

        /// <summary>Yapay zekaya gönderilecek, küçültülmüş fotoğraf. Fotoğraf yoksa null.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Gorsel? Fotograf { get; private set; }

        /// <summary>Fotoğraf eklendiğinde veya kaldırıldığında tetiklenir.</summary>
        public event EventHandler? Degisti;

        public FotografSeridi()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            AllowDrop = true;
            Height = this.Olcekle(86);
            Tema.Degisti += TemaDegisti;
        }

        private void TemaDegisti(object? sender, EventArgs e) => Invalidate();

        // ================= Fotoğraf ekleme / kaldırma =================

        /// <summary>Dosya seçme penceresini açar.</summary>
        public void FotografSec()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Muayene fotoğrafı seçin",
                Filter = "Resim dosyaları (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp",
            };
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
                DosyadanYukle(dlg.FileName);
        }

        /// <summary>Dosyayı okur, küçültür ve önizlemeyi hazırlar.</summary>
        public void DosyadanYukle(string yol)
        {
            try
            {
                using var kaynak = Image.FromFile(yol);
                YonuDuzelt(kaynak);
                _orijinalBoyut = kaynak.Size;

                using Bitmap kucuk = Kucult(kaynak, EnBuyukKenar);
                using var akis = new MemoryStream();
                JpegOlarakKaydet(kucuk, akis, 85);

                _onizleme?.Dispose();
                _onizleme = Kucult(kaynak, this.Olcekle(140));
                _dosyaAdi = Path.GetFileName(yol);
                Fotograf = new Gorsel(akis.ToArray(), "image/jpeg");
            }
            catch (Exception ex) when (ex is OutOfMemoryException or ArgumentException or IOException or ExternalException)
            {
                // Image.FromFile bozuk/desteklenmeyen dosyada OutOfMemoryException fırlatır.
                XtraMessageBox.Show(FindForm(), "Bu dosya açılamadı. Lütfen JPEG veya PNG biçiminde bir fotoğraf seçin.",
                    "Fotoğraf", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Invalidate();
            Degisti?.Invoke(this, EventArgs.Empty);
        }

        public void Kaldir()
        {
            _onizleme?.Dispose();
            _onizleme = null;
            _dosyaAdi = null;
            Fotograf = null;
            Invalidate();
            Degisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Telefonla çekilen fotoğraflar yan durabilir; EXIF yön bilgisine göre döndürür.</summary>
        private static void YonuDuzelt(Image resim)
        {
            const int YonEtiketi = 0x0112;
            if (!resim.PropertyIdList.Contains(YonEtiketi)) return;
            int yon = resim.GetPropertyItem(YonEtiketi)?.Value?[0] ?? 1;
            RotateFlipType donus = yon switch
            {
                3 => RotateFlipType.Rotate180FlipNone,
                6 => RotateFlipType.Rotate90FlipNone,
                8 => RotateFlipType.Rotate270FlipNone,
                _ => RotateFlipType.RotateNoneFlipNone,
            };
            if (donus != RotateFlipType.RotateNoneFlipNone) resim.RotateFlip(donus);
        }

        /// <summary>Oranı koruyarak uzun kenarı en fazla verilen boyuta indirir.</summary>
        private static Bitmap Kucult(Image kaynak, int enBuyuk)
        {
            double oran = Math.Min(1.0, (double)enBuyuk / Math.Max(kaynak.Width, kaynak.Height));
            int w = Math.Max(1, (int)(kaynak.Width * oran)), h = Math.Max(1, (int)(kaynak.Height * oran));
            var bmp = new Bitmap(w, h);
            using Graphics g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Color.White);   // saydam PNG'ler JPEG'de siyah olmasın
            g.DrawImage(kaynak, 0, 0, w, h);
            return bmp;
        }

        private static void JpegOlarakKaydet(Image resim, Stream akis, long kalite)
        {
            ImageCodecInfo jpeg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
            using var ayarlar = new EncoderParameters(1);
            ayarlar.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, kalite);
            resim.Save(akis, jpeg, ayarlar);
        }

        // ================= Sürükle-bırak =================

        private static string? SurukleneDosya(DragEventArgs e) =>
            e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } dosyalar &&
            Uzantilar.Contains(Path.GetExtension(dosyalar[0]).ToLowerInvariant())
                ? dosyalar[0]
                : null;

        protected override void OnDragEnter(DragEventArgs e)
        {
            base.OnDragEnter(e);
            e.Effect = SurukleneDosya(e) != null ? DragDropEffects.Copy : DragDropEffects.None;
            _uzerinde = e.Effect == DragDropEffects.Copy;
            Invalidate();
        }

        protected override void OnDragLeave(EventArgs e)
        {
            base.OnDragLeave(e);
            _uzerinde = false;
            Invalidate();
        }

        protected override void OnDragDrop(DragEventArgs e)
        {
            base.OnDragDrop(e);
            _uzerinde = false;
            if (SurukleneDosya(e) is string yol) DosyadanYukle(yol);
        }

        // ================= Fare =================

        private Rectangle KutuAlani => new(0, 0, Width - 1, Height - this.Olcekle(12) - 1);

        private Rectangle KapatAlani
        {
            get
            {
                int boyut = this.Olcekle(28);
                Rectangle k = KutuAlani;
                return new Rectangle(k.Right - boyut - this.Olcekle(10), k.Y + (k.Height - boyut) / 2, boyut, boyut);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool kapat = Fotograf != null && KapatAlani.Contains(e.Location);
            bool uzerinde = KutuAlani.Contains(e.Location);
            if (kapat != _kapatUzerinde || uzerinde != _uzerinde)
            {
                _kapatUzerinde = kapat;
                _uzerinde = uzerinde;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _uzerinde = _kapatUzerinde = false;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left || !KutuAlani.Contains(e.Location)) return;
            if (Fotograf != null && KapatAlani.Contains(e.Location)) Kaldir();
            else FotografSec();   // fotoğraf varken tıklamak değiştirir
        }

        // ================= Çizim =================

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle kutu = KutuAlani;
            int yaricap = this.Olcekle(12);

            Color yazi = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
            Color soluk = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);
            Color vurgu = Renkler.KartMor;

            // Zemin ve kenarlık: fotoğraf yokken kesik çizgili, varken düz.
            Color zemin = Tema.KoyuMu ? Color.FromArgb(_uzerinde ? 52 : 44, 44, 52) : (_uzerinde ? Color.FromArgb(240, 236, 253) : Color.White);
            using (var firca = new SolidBrush(zemin)) g.YuvarlakDoldur(firca, kutu, yaricap);
            using (var kalem = new Pen(_uzerinde || Fotograf != null ? Color.FromArgb(160, vurgu) : Renkler.IcerikKartiKenar, this.Olcekle(1) + 0.5f))
            {
                if (Fotograf == null) kalem.DashPattern = new[] { 4f, 3f };
                g.YuvarlakCiz(kalem, kutu, yaricap);
            }

            int ic = this.Olcekle(10);
            using var baslikFont = new Font("Segoe UI Semibold", 9.75F);
            using var altFont = new Font("Segoe UI", 8.5F);

            if (Fotograf == null || _onizleme == null)
            {
                // Kamera rozeti + açıklama
                int rozet = this.Olcekle(42);
                var rozetAlani = new Rectangle(kutu.X + ic + this.Olcekle(4), kutu.Y + (kutu.Height - rozet) / 2, rozet, rozet);
                using (var firca = new SolidBrush(Color.FromArgb(Tema.KoyuMu ? 60 : 28, vurgu)))
                    g.YuvarlakDoldur(firca, rozetAlani, this.Olcekle(10));
                using (Image ikon = Cizim.IkonuBoya(Ikonlar.Fotograf, this.Olcekle(22), vurgu))
                    g.DrawImage(ikon, rozetAlani.X + (rozet - ikon.Width) / 2, rozetAlani.Y + (rozet - ikon.Height) / 2);

                int tx = rozetAlani.Right + this.Olcekle(12);
                int cy = kutu.Y + kutu.Height / 2;
                TextRenderer.DrawText(g, "Fotoğraf ekleyin (isteğe bağlı)", baslikFont, new Point(tx, cy - this.Olcekle(20)), yazi);
                TextRenderer.DrawText(g, "Yara, deri, göz... Tıklayın ya da sürükleyip bırakın.", altFont, new Point(tx, cy + this.Olcekle(1)), soluk);
                return;
            }

            // Önizleme: kutunun yüksekliğine sığan, köşeleri yuvarlatılmış küçük resim
            int ph = kutu.Height - 2 * ic;
            int pw = Math.Min((int)(ph * (_onizleme.Width / (double)_onizleme.Height)), this.Olcekle(110));
            var resimAlani = new Rectangle(kutu.X + ic, kutu.Y + ic, pw, ph);
            using (GraphicsPath yol = Cizim.YuvarlakDikdortgen(resimAlani, this.Olcekle(8)))
            {
                Region eski = g.Clip;
                g.SetClip(yol);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                // Resmi alanı dolduracak şekilde ortadan kırp
                double oran = Math.Max(pw / (double)_onizleme.Width, ph / (double)_onizleme.Height);
                int dw = (int)(_onizleme.Width * oran), dh = (int)(_onizleme.Height * oran);
                g.DrawImage(_onizleme, resimAlani.X + (pw - dw) / 2, resimAlani.Y + (ph - dh) / 2, dw, dh);
                g.Clip = eski;
            }

            int x = resimAlani.Right + this.Olcekle(12);
            int metinGenisligi = KapatAlani.Left - x - this.Olcekle(8);
            int orta = kutu.Y + kutu.Height / 2;
            var bicim = TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(g, "Fotoğraf eklendi", baslikFont,
                new Rectangle(x, orta - this.Olcekle(22), metinGenisligi, this.Olcekle(20)), Renkler.KartMor, bicim);
            TextRenderer.DrawText(g, _dosyaAdi ?? "", altFont,
                new Rectangle(x, orta - this.Olcekle(2), metinGenisligi, this.Olcekle(18)), yazi, bicim);
            TextRenderer.DrawText(g, $"{_orijinalBoyut.Width}×{_orijinalBoyut.Height}  ·  değiştirmek için tıklayın", altFont,
                new Rectangle(x, orta + this.Olcekle(15), metinGenisligi, this.Olcekle(18)), soluk, bicim);

            // Kaldır (X) düğmesi
            Rectangle k = KapatAlani;
            if (_kapatUzerinde)
                using (var firca = new SolidBrush(Color.FromArgb(Tema.KoyuMu ? 70 : 30, Renkler.Hata)))
                    g.FillEllipse(firca, k);
            using (Image ikon = Cizim.IkonuBoya(Ikonlar.Kapat, this.Olcekle(14), _kapatUzerinde ? Renkler.Hata : soluk))
                g.DrawImage(ikon, k.X + (k.Width - ikon.Width) / 2, k.Y + (k.Height - ikon.Height) / 2);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Tema.Degisti -= TemaDegisti;
                _onizleme?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
