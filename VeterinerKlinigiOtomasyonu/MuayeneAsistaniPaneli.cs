using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business.YapayZeka;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Muayene penceresinin sağına açılan "Yapay Zeka Asistanı" paneli.
    /// Şikâyeti hastanın geçmişiyle birlikte yapay zekaya değerlendirtir; olası tanıları,
    /// tetkikleri, acil uyarıları ve tedavi önerisini gösterir. "Forma Aktar" ile seçilen tanı
    /// ve tedavi önerisi muayene formuna yazılır; son karar her zaman hekimindir.
    /// Üstteki fotoğraf alanına yara / deri fotoğrafı eklenirse yapay zeka onu da yorumlar.
    /// </summary>
    [DesignerCategory("Code")]
    public class MuayeneAsistaniPaneli : Panel
    {
        private readonly Func<Gorsel?, CancellationToken, Task<MuayeneDegerlendirmesi>> _degerlendir;
        private readonly FotografSeridi _fotograf;
        private readonly YapayZekaSonucAlani _sonucAlani;
        private readonly SimpleButton _btnDegerlendir;
        private readonly SimpleButton _btnAktar;
        private readonly LabelControl _lblNot;
        private CancellationTokenSource? _iptal;
        private MuayeneDegerlendirmesi? _sonuc;
        private TaniOnerisi? _seciliTani;

        /// <summary>"Forma Aktar"a basılınca: seçilen tanı ve değerlendirmenin tamamı.</summary>
        public event Action<TaniOnerisi, MuayeneDegerlendirmesi>? FormaAktarTiklandi;

        /// <param name="degerlendir">Değerlendirmeyi yapan metot (form, servisi kendi alanlarıyla ve fotoğrafla çağırır).</param>
        public MuayeneAsistaniPaneli(Func<Gorsel?, CancellationToken, Task<MuayeneDegerlendirmesi>> degerlendir)
        {
            _degerlendir = degerlendir;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Padding = new Padding(this.Olcekle(22), this.Olcekle(88), this.Olcekle(20), this.Olcekle(16));

            _sonucAlani = new YapayZekaSonucAlani { Dock = DockStyle.Fill };
            _sonucAlani.TekrarDenendi += Degerlendir;
            _sonucAlani.Icerik.TaniSecildi += blok => _seciliTani = blok.Tani;
            _sonucAlani.BosGoster("Şikâyeti yazıp \"Değerlendir\"e basın.\n\nHastanın türü, yaşı, kilosu, geçmiş muayeneleri " +
                                  "ve aşı kartı birlikte değerlendirilir. Fotoğraf eklerseniz yapay zeka onu da inceler.");

            // Üst kısım: fotoğraf alanı (isteğe bağlı)
            _fotograf = new FotografSeridi { Dock = DockStyle.Top };

            // Alt kısım: uyarı notu + düğmeler
            var alt = new Panel
            {
                Dock = DockStyle.Bottom, Height = this.Olcekle(104), BackColor = Color.Transparent,
                Padding = new Padding(0, this.Olcekle(10), 0, 0),
            };

            _lblNot = new LabelControl
            {
                Text = "Karar destek amaçlıdır; son karar hekime aittir. Sahip bilgileri yapay zekaya gönderilmez.",
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Dock = DockStyle.Top,
            };
            _lblNot.Appearance.Font = new Font("Segoe UI", 8.25F);
            _lblNot.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            _lblNot.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

            _btnDegerlendir = new SimpleButton { Text = "Değerlendir", Height = this.Olcekle(40) };
            _btnDegerlendir.Appearance.Font = new Font("Segoe UI Semibold", 9.75F);
            _btnDegerlendir.Appearance.Options.UseFont = true;
            _btnDegerlendir.ImageOptions.SvgImage = Ikonlar.YapayZeka;
            _btnDegerlendir.ImageOptions.SvgImageSize = new Size(18, 18);
            _btnDegerlendir.Click += (_, _) => Degerlendir();
            _fotograf.Degisti += (_, _) =>
            {
                if (_sonuc != null) _btnDegerlendir.Text = "Yeniden Değerlendir";
            };

            _btnAktar = new SimpleButton { Text = "Forma Aktar", Height = this.Olcekle(40), Enabled = false };
            _btnAktar.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            _btnAktar.Appearance.Font = new Font("Segoe UI Semibold", 9.75F);
            _btnAktar.Appearance.Options.UseBackColor = true;
            _btnAktar.Appearance.Options.UseFont = true;
            _btnAktar.ImageOptions.Image = Cizim.IkonuBoya(Ikonlar.Kaydet, this.Olcekle(16), Color.White);
            _btnAktar.Click += (_, _) =>
            {
                if (_sonuc != null && _seciliTani != null) FormaAktarTiklandi?.Invoke(_seciliTani, _sonuc);
            };
            DevExpress.Utils.ToolTipController.DefaultController.SetToolTip(_btnAktar,
                "Seçili tanıyı ve tedavi önerisini forma yazar. Başka bir tanı seçmek için karta tıklayın.");

            alt.Controls.AddRange(new Control[] { _btnDegerlendir, _btnAktar, _lblNot });
            alt.Resize += (_, _) =>
            {
                int bosluk = this.Olcekle(10);
                int w = (alt.Width - bosluk) / 2;
                _btnDegerlendir.Bounds = new Rectangle(0, alt.Height - _btnDegerlendir.Height, w, _btnDegerlendir.Height);
                _btnAktar.Bounds = new Rectangle(w + bosluk, alt.Height - _btnAktar.Height, alt.Width - w - bosluk, _btnAktar.Height);
            };

            Controls.Add(_sonucAlani);
            Controls.Add(alt);
            Controls.Add(_fotograf);
            Tema.Degisti += TemaDegisti;
        }

        private void TemaDegisti(object? sender, EventArgs e) => Invalidate(true);

        /// <summary>Değerlendirmeyi başlatır (önceki istek sürüyorsa iptal eder).</summary>
        public async void Degerlendir()
        {
            _iptal?.Cancel();
            var iptal = _iptal = new CancellationTokenSource();

            _sonuc = null;
            _seciliTani = null;
            _btnAktar.Enabled = false;
            _btnDegerlendir.Enabled = false;
            Gorsel? fotograf = _fotograf.Fotograf;
            _sonucAlani.YukleniyorGoster(fotograf == null ? "Yapay zeka değerlendiriyor" : "Fotoğraf inceleniyor",
                fotograf == null
                    ? "Şikâyet, hastanın geçmişi ve aşı kartıyla karşılaştırılıyor..."
                    : "Fotoğraf, şikâyet ve hastanın geçmişi birlikte değerlendiriliyor...");
            try
            {
                MuayeneDegerlendirmesi sonuc = await _degerlendir(fotograf, iptal.Token);
                if (iptal.IsCancellationRequested || IsDisposed) return;
                SonucuGoster(sonuc);
            }
            catch (OperationCanceledException)
            {
                // Yeni istek başladı veya pencere kapandı: bir şey yapma.
            }
            catch (DogrulamaException ex)
            {
                if (!IsDisposed) _sonucAlani.HataGoster(ex.Message, tekrarDenenebilir: false);
            }
            catch (YapayZekaException ex)
            {
                if (!IsDisposed) _sonucAlani.HataGoster(ex.Message);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) _sonucAlani.HataGoster("Beklenmeyen bir hata oluştu: " + ex.Message);
            }
            finally
            {
                if (!IsDisposed && iptal == _iptal)
                {
                    _btnDegerlendir.Enabled = true;
                    _btnDegerlendir.Text = _sonuc == null ? "Değerlendir" : "Yeniden Değerlendir";
                }
            }
        }

        private void SonucuGoster(MuayeneDegerlendirmesi d)
        {
            _sonuc = d;
            var bloklar = new List<YzBlok> { new ParagrafBlok(d.Ozet, vurgulu: true) };

            if (!string.IsNullOrWhiteSpace(d.GorselBulgu))
            {
                bloklar.Add(new BaslikBlok("Fotoğraftaki bulgular", Renkler.KartMor));
                bloklar.Add(new ParagrafBlok(d.GorselBulgu));
            }

            if (d.AcilUyarilar.Count > 0)
                bloklar.Add(new UyariBlok(d.AcilUyarilar, Renkler.Hata));

            if (d.OlasiTanilar.Count > 0)
            {
                bloklar.Add(new BaslikBlok("Olası tanılar  ·  forma aktarmak için seçin"));
                var taniBloklari = d.OlasiTanilar.Select(t => new TaniBlok(t)).ToList();
                taniBloklari[0].Secili = true;          // en olası tanı seçili gelir
                _seciliTani = taniBloklari[0].Tani;
                bloklar.AddRange(taniBloklari);
            }

            if (d.OnerilenTetkikler.Count > 0)
            {
                bloklar.Add(new BaslikBlok("Önerilen tetkikler"));
                bloklar.Add(new MaddeBlok(d.OnerilenTetkikler, Renkler.KartMavi));
            }

            if (!string.IsNullOrWhiteSpace(d.TedaviOnerisi))
            {
                bloklar.Add(new BaslikBlok("Tedavi önerisi"));
                bloklar.Add(new ParagrafBlok(d.TedaviOnerisi));
            }

            _sonucAlani.SonucGoster(bloklar);
            _btnAktar.Enabled = _seciliTani != null;
        }

        // ---------------- Görünüm: açık mor-turkuaz zemin, solda ince çizgi, üstte başlık ----------------

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color zemin = Tema.KoyuMu ? Color.FromArgb(36, 36, 42) : Color.FromArgb(247, 246, 253);
            using (var firca = new SolidBrush(zemin)) g.FillRectangle(firca, ClientRectangle);
            using (var kalem = new Pen(Renkler.IcerikKartiKenar)) g.DrawLine(kalem, 0, 0, 0, Height);

            // Üst şerit: mor → turkuaz geçişli ince çizgi
            var serit = new Rectangle(0, 0, Width, this.Olcekle(4));
            using (var gecis = new LinearGradientBrush(serit, Renkler.KartMor, Renkler.Marka, 0f))
                g.FillRectangle(gecis, serit);

            // Başlık: parıltı rozeti + "Yapay Zeka Asistanı" + alt yazı
            int x = Padding.Left, y = this.Olcekle(26);
            int rozet = this.Olcekle(42);
            var rozetAlani = new Rectangle(x, y, rozet, rozet);
            using (var gecis = new LinearGradientBrush(rozetAlani, Renkler.KartMor, Renkler.Marka, 45f))
                g.YuvarlakDoldur(gecis, rozetAlani, this.Olcekle(12));
            using (Image ikon = Cizim.IkonuBoya(Ikonlar.YapayZeka, this.Olcekle(24), Color.White))
                g.DrawImage(ikon, rozetAlani.X + (rozet - ikon.Width) / 2, rozetAlani.Y + (rozet - ikon.Height) / 2);

            Color yazi = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
            Color soluk = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);
            using var baslikFont = new Font("Segoe UI Semibold", 13F);
            using var altFont = new Font("Segoe UI", 8.75F);
            int tx = rozetAlani.Right + this.Olcekle(12);
            TextRenderer.DrawText(g, "Yapay Zeka Asistanı", baslikFont, new Point(tx, y - this.Olcekle(2)), yazi);
            TextRenderer.DrawText(g, "Google Gemini  ·  klinik karar desteği", altFont, new Point(tx + this.Olcekle(1), y + this.Olcekle(24)), soluk);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Tema.Degisti -= TemaDegisti;
                _iptal?.Cancel();
                _iptal?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
