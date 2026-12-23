using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Business.YapayZeka;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Ana pencerenin sağından kayarak açılan Klinik Asistanı (yapay zeka sohbet) paneli.
    /// Üstte koyu turkuaz başlık, ortada mesajlar (SohbetGorunumu), altta soru kutusu.
    ///
    /// Asıl iş Business katmanındaki KlinikAsistani sınıfındadır; bu panel sadece gösterir.
    /// </summary>
    [DesignerCategory("Code")]
    public class AsistanPaneli : Panel
    {
        private readonly SohbetGorunumu _sohbet;
        private readonly XtraScrollableControl _kaydirma;
        private readonly TextEdit _txtSoru;
        private readonly SimpleButton _btnGonder;
        private KlinikAsistani? _asistan;          // ilk soruda oluşturulur
        private CancellationTokenSource? _iptal;
        private Animasyon? _kayma;

        /// <summary>Panel kapatıldığında (çarpı veya Esc).</summary>
        public event Action? Kapandi;

        public bool AcikMi { get; private set; }

        public AsistanPaneli()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Width = this.Olcekle(400);
            Visible = false;

            // ---------- Başlık: koyu turkuaz, sol menüyle aynı renk ----------
            var baslik = new Panel { Dock = DockStyle.Top, Height = this.Olcekle(74), BackColor = Renkler.MenuArkaPlan };
            baslik.Paint += BaslikCiz;
            var btnKapat = new IkonDugmesi(Ikonlar.Kapat, "Kapat (Esc)");
            btnKapat.Click += (_, _) => Kapat();
            var btnYeni = new IkonDugmesi(Ikonlar.Ekle, "Yeni sohbet");
            btnYeni.Click += (_, _) => YeniSohbet();
            baslik.Controls.AddRange(new Control[] { btnKapat, btnYeni });
            baslik.Resize += (_, _) =>
            {
                int y = (baslik.Height - btnKapat.Height) / 2;
                btnKapat.Location = new Point(baslik.Width - btnKapat.Width - this.Olcekle(12), y);
                btnYeni.Location = new Point(btnKapat.Left - btnYeni.Width - this.Olcekle(4), y);
            };

            // ---------- Mesajlar ----------
            _kaydirma = new XtraScrollableControl { Dock = DockStyle.Fill };
            _sohbet = new SohbetGorunumu { Location = Point.Empty, KullaniciAdi = Oturum.AktifPersonel?.Ad ?? "" };
            _sohbet.OnerileriAyarla(Oneriler());
            _sohbet.OneriSecildi += Sor;
            _kaydirma.Controls.Add(_sohbet);
            _kaydirma.Resize += (_, _) =>
            {
                _sohbet.Width = Math.Max(100, _kaydirma.ClientSize.Width - this.Olcekle(14));
                _sohbet.OnerileriAyarla(Oneriler());   // yüksekliği yeniden hesaplat
            };

            // ---------- Soru kutusu ----------
            var alt = new Panel { Dock = DockStyle.Bottom, Height = this.Olcekle(70), Padding = new Padding(this.Olcekle(14)) };
            alt.Paint += (_, e) =>
            {
                using var kalem = new Pen(Renkler.IcerikKartiKenar);
                e.Graphics.DrawLine(kalem, 0, 0, alt.Width, 0);
            };

            _txtSoru = new TextEdit();
            _txtSoru.Properties.AutoHeight = false;
            _txtSoru.Properties.NullValuePrompt = "Bir soru sorun… (örn. yarın kaç randevu var?)";
            _txtSoru.Properties.Appearance.Font = new Font("Segoe UI", 10F);
            _txtSoru.Properties.MaxLength = 500;
            _txtSoru.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Sor(_txtSoru.Text); }
                else if (e.KeyCode == Keys.Escape) { e.SuppressKeyPress = true; Kapat(); }
            };

            _btnGonder = new SimpleButton { Width = this.Olcekle(44) };
            _btnGonder.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            _btnGonder.Appearance.Options.UseBackColor = true;
            _btnGonder.ImageOptions.Image = Cizim.IkonuBoya(Ikonlar.Gonder, this.Olcekle(18), Color.White);
            _btnGonder.ImageOptions.Location = ImageLocation.MiddleCenter;
            _btnGonder.Click += (_, _) => Sor(_txtSoru.Text);
            DevExpress.Utils.ToolTipController.DefaultController.SetToolTip(_btnGonder, "Gönder (Enter)");

            alt.Controls.AddRange(new Control[] { _txtSoru, _btnGonder });
            alt.Resize += (_, _) =>
            {
                int h = alt.Height - alt.Padding.Vertical;
                _btnGonder.Bounds = new Rectangle(alt.Width - alt.Padding.Right - _btnGonder.Width, alt.Padding.Top, _btnGonder.Width, h);
                _txtSoru.Bounds = new Rectangle(alt.Padding.Left, alt.Padding.Top, _btnGonder.Left - alt.Padding.Left - this.Olcekle(8), h);
            };

            Controls.Add(_kaydirma);
            Controls.Add(alt);
            Controls.Add(baslik);
            Tema.Degisti += TemaDegisti;
        }

        private void TemaDegisti(object? sender, EventArgs e) => Invalidate(true);

        /// <summary>Role göre öneri soruları (sekreterin gelir sorusu görmemesi gibi).</summary>
        private static IReadOnlyList<string> Oneriler()
        {
            var liste = new List<string> { "Bugün kaç randevu var, kimler bekliyor?" };
            if (Oturum.VeterinerMi) liste.Add("Yarınki randevularım neler?");
            liste.Add("Aşısı gecikmiş veya yaklaşan hastalar hangileri?");
            liste.Add("Kliniğimizde en çok hangi türden hasta var?");
            if (Oturum.Yetkisi(Yetki.GelirGoruntuleme)) liste.Add("Bu ay ne kadar gelir elde ettik?");
            else liste.Add("Pamuk'un geçmiş muayeneleri neler?");
            return liste;
        }

        // ================= Soru sorma =================

        private async void Sor(string soru)
        {
            soru = soru.Trim();
            if (soru.Length == 0 || _sohbet.Dusunuyor) return;

            _txtSoru.Text = "";
            _sohbet.KullaniciMesajiEkle(soru);
            _sohbet.Dusunuyor = true;
            AltaKaydir();
            GirisEtkin(false);

            _iptal?.Dispose();
            var iptal = _iptal = new CancellationTokenSource();
            try
            {
                _asistan ??= new KlinikAsistani();
                AsistanYaniti yanit = await _asistan.SorAsync(soru, iptal.Token);
                if (IsDisposed || iptal.IsCancellationRequested) return;
                _sohbet.Dusunuyor = false;
                _sohbet.AsistanMesajiEkle(yanit.Metin, yanit.KullanilanAraclar);
            }
            catch (OperationCanceledException)
            {
                return;   // "Yeni sohbet" denildi
            }
            catch (Exception ex) when (ex is YapayZekaException or DogrulamaException)
            {
                if (IsDisposed) return;
                _sohbet.Dusunuyor = false;
                _sohbet.HataEkle(ex.Message);
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                _sohbet.Dusunuyor = false;
                _sohbet.HataEkle("Beklenmeyen bir hata oluştu: " + ex.Message);
            }
            finally
            {
                if (!IsDisposed && iptal == _iptal)
                {
                    GirisEtkin(true);
                    if (AcikMi) _txtSoru.Focus();
                }
            }
            AltaKaydir();
        }

        private void GirisEtkin(bool etkin)
        {
            _txtSoru.Enabled = etkin;
            _btnGonder.Enabled = etkin;
        }

        private void AltaKaydir()
        {
            _kaydirma.PerformLayout();
            _kaydirma.VerticalScroll.Value = Math.Max(0, _kaydirma.VerticalScroll.Maximum - _kaydirma.VerticalScroll.LargeChange + 1);
            _kaydirma.PerformLayout();
        }

        private void YeniSohbet()
        {
            _iptal?.Cancel();
            _asistan?.Temizle();
            _sohbet.Temizle();
            GirisEtkin(true);
            _txtSoru.Text = "";
            _txtSoru.Focus();
        }

        // ================= Açma / kapama (kayma animasyonu) =================

        /// <summary>Paneli sağdan kaydırarak açar. hedefSol: panelin açıkken duracağı X konumu.</summary>
        public void Ac(int hedefSol)
        {
            if (AcikMi) return;
            AcikMi = true;
            Kay(Parent!.ClientSize.Width, hedefSol, () => _txtSoru.Focus());
        }

        public void Kapat()
        {
            if (!AcikMi) return;
            AcikMi = false;
            Kay(Left, Parent!.ClientSize.Width, () => { Visible = false; Kapandi?.Invoke(); });
        }

        private void Kay(int baslangic, int bitis, Action bitti)
        {
            _kayma?.Dispose();
            Left = baslangic;
            Visible = true;
            BringToFront();
            _kayma = new Animasyon(260, t => Left = baslangic + (int)((bitis - baslangic) * t), bitti);
            _kayma.Baslat();
        }

        // ================= Görünüm =================

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using var zemin = new SolidBrush(Renkler.IcerikKarti);
            e.Graphics.FillRectangle(zemin, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Sol kenarda ince çizgi: panel sayfanın üstünde "kart" gibi dursun
            using var kalem = new Pen(Renkler.IcerikKartiKenar);
            e.Graphics.DrawLine(kalem, 0, 0, 0, Height);
        }

        private void BaslikCiz(object? sender, PaintEventArgs e)
        {
            var baslik = (Control)sender!;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Alt kenarda mor → turkuaz şerit
            var serit = new Rectangle(0, baslik.Height - this.Olcekle(3), baslik.Width, this.Olcekle(3));
            using (var gecis = new LinearGradientBrush(serit, Renkler.KartMor, Renkler.MarkaAcik, 0f))
                g.FillRectangle(gecis, serit);

            int rozet = this.Olcekle(40);
            var rozetAlani = new Rectangle(this.Olcekle(16), (baslik.Height - rozet) / 2 - this.Olcekle(1), rozet, rozet);
            using (var gecis = new LinearGradientBrush(rozetAlani, Renkler.KartMor, Renkler.Marka, 45f))
                g.YuvarlakDoldur(gecis, rozetAlani, this.Olcekle(12));
            using (Image ikon = Cizim.IkonuBoya(Ikonlar.YapayZeka, this.Olcekle(22), Color.White))
                g.DrawImage(ikon, rozetAlani.X + (rozet - ikon.Width) / 2, rozetAlani.Y + (rozet - ikon.Height) / 2);

            int x = rozetAlani.Right + this.Olcekle(12);
            using var baslikFont = new Font("Segoe UI Semibold", 12.5F);
            using var altFont = new Font("Segoe UI", 8.5F);
            TextRenderer.DrawText(g, "Klinik Asistanı", baslikFont, new Point(x, rozetAlani.Y - this.Olcekle(2)), Renkler.MenuYazi);

            // Yeşil "çevrimiçi" noktası + alt yazı
            int ny = rozetAlani.Y + this.Olcekle(26);
            using (var nokta = new SolidBrush(Renkler.MarkaAcik))
                g.FillEllipse(nokta, x + this.Olcekle(1), ny + this.Olcekle(5), this.Olcekle(7), this.Olcekle(7));
            TextRenderer.DrawText(g, "Google Gemini · yetkilerinize göre yanıt verir", altFont,
                new Point(x + this.Olcekle(12), ny), Renkler.MenuSolukYazi);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Tema.Degisti -= TemaDegisti;
                _iptal?.Cancel();
                _iptal?.Dispose();
                _kayma?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
