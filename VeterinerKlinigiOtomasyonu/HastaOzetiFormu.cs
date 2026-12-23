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
    /// Yapay zeka ile hasta özeti penceresi. Hekim hastayı içeri almadan önce,
    /// hastanın bütün geçmişini birkaç saniyede okunabilecek bir özete çevirir.
    /// Sıradaki Hasta kartından ve Hayvanlar sayfasından açılır.
    /// </summary>
    [DesignerCategory("Code")]
    public class HastaOzetiFormu : XtraForm
    {
        private readonly int _hayvanId;
        private readonly Hayvan? _hayvan;
        private readonly YapayZekaSonucAlani _sonucAlani;
        private readonly SimpleButton _btnKopyala;
        private readonly CancellationTokenSource _iptal = new();
        private HastaOzeti? _ozet;

        public HastaOzetiFormu(int hayvanId)
        {
            _hayvanId = hayvanId;
            _hayvan = new HayvanServisi().IliskileriyleGetir(hayvanId);

            Text = "Hasta Özeti";
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            IconOptions.ShowIcon = false;
            ClientSize = new Size(this.Olcekle(520), this.Olcekle(560));
            Padding = new Padding(this.Olcekle(26), this.Olcekle(112), this.Olcekle(24), this.Olcekle(18));
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _sonucAlani = new YapayZekaSonucAlani { Dock = DockStyle.Fill };
            _sonucAlani.TekrarDenendi += OzetiYukle;

            var alt = new Panel { Dock = DockStyle.Bottom, Height = this.Olcekle(58), BackColor = Color.Transparent };
            var lblNot = new LabelControl
            {
                Text = "Google Gemini ile hazırlandı.\nSahip bilgileri gönderilmez.",
                AutoSizeMode = LabelAutoSizeMode.Vertical,
            };
            lblNot.Appearance.Font = new Font("Segoe UI", 8.25F);
            lblNot.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

            var btnKapat = new SimpleButton { Text = "Kapat", Size = new Size(this.Olcekle(100), this.Olcekle(38)), DialogResult = DialogResult.Cancel };
            _btnKopyala = new SimpleButton { Text = "Kopyala", Size = new Size(this.Olcekle(110), this.Olcekle(38)), Enabled = false };
            _btnKopyala.ImageOptions.SvgImage = Ikonlar.Duzenle;
            _btnKopyala.ImageOptions.SvgImageSize = new Size(16, 16);
            _btnKopyala.Click += (_, _) => Kopyala();
            alt.Controls.AddRange(new Control[] { lblNot, _btnKopyala, btnKapat });
            alt.Resize += (_, _) =>
            {
                int y = alt.Height - btnKapat.Height;
                btnKapat.Location = new Point(alt.Width - btnKapat.Width, y);
                _btnKopyala.Location = new Point(btnKapat.Left - _btnKopyala.Width - this.Olcekle(8), y);
                lblNot.Width = _btnKopyala.Left - this.Olcekle(12);
                lblNot.Location = new Point(0, y + (btnKapat.Height - lblNot.Height) / 2);
            };

            Controls.Add(_sonucAlani);
            Controls.Add(alt);
            CancelButton = btnKapat;

            Shown += (_, _) => OzetiYukle();
            FormClosed += (_, _) => _iptal.Cancel();
        }

        private async void OzetiYukle()
        {
            _btnKopyala.Enabled = false;
            _sonucAlani.YukleniyorGoster("Özet hazırlanıyor", "Muayene geçmişi ve aşı kartı okunuyor...");
            try
            {
                _ozet = await new YapayZekaServisi().HastaOzetiAsync(_hayvanId, _iptal.Token);
                if (IsDisposed) return;

                var bloklar = new List<YzBlok> { new ParagrafBlok(_ozet.Ozet, vurgulu: true) };
                if (_ozet.Dikkat.Count > 0)
                {
                    bloklar.Add(new BaslikBlok("Dikkat", Renkler.Uyari));
                    bloklar.Add(new UyariBlok(_ozet.Dikkat, Renkler.Uyari));
                }
                if (_ozet.OneCikanlar.Count > 0)
                {
                    bloklar.Add(new BaslikBlok("Öne çıkanlar"));
                    bloklar.Add(new MaddeBlok(_ozet.OneCikanlar, Renkler.Marka));
                }
                _sonucAlani.SonucGoster(bloklar);
                _btnKopyala.Enabled = true;
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex) when (ex is YapayZekaException or DogrulamaException)
            {
                if (!IsDisposed) _sonucAlani.HataGoster(ex.Message);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) _sonucAlani.HataGoster("Beklenmeyen bir hata oluştu: " + ex.Message);
            }
        }

        private void Kopyala()
        {
            if (_ozet == null) return;
            var metin = new List<string> { $"{_hayvan?.Ad} - Hasta özeti", _ozet.Ozet };
            if (_ozet.Dikkat.Count > 0) metin.Add("Dikkat: " + string.Join("; ", _ozet.Dikkat));
            if (_ozet.OneCikanlar.Count > 0) metin.Add("Öne çıkanlar: " + string.Join("; ", _ozet.OneCikanlar));
            Clipboard.SetText(string.Join(Environment.NewLine, metin));
            Bildirim.Goster(this, "Kopyalandı", "Özet panoya kopyalandı.", BildirimTuru.Basarili);
        }

        /// <summary>Üst kısım: renk geçişli şerit, hasta avatarı, adı, türü ve "Yapay zeka özeti" rozeti.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var serit = new Rectangle(0, 0, ClientSize.Width, this.Olcekle(4));
            using (var gecis = new LinearGradientBrush(serit, Renkler.KartMor, Renkler.Marka, 0f))
                g.FillRectangle(gecis, serit);

            int x = Padding.Left, y = this.Olcekle(28);
            int avatar = this.Olcekle(56);
            var avatarAlani = new Rectangle(x, y, avatar, avatar);
            using (var gecis = new LinearGradientBrush(avatarAlani, Renkler.MarkaAcik, Renkler.MarkaKoyu, 45f))
                g.FillEllipse(gecis, avatarAlani);
            using (var harfFont = new Font("Segoe UI Semibold", 20F))
                TextRenderer.DrawText(g, (_hayvan?.Ad ?? "?")[..1].ToUpper(), harfFont, avatarAlani, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // Parıltı rozeti avatarın sağ altında
            int kucuk = this.Olcekle(24);
            var parilti = new Rectangle(avatarAlani.Right - kucuk + this.Olcekle(4), avatarAlani.Bottom - kucuk + this.Olcekle(4), kucuk, kucuk);
            using (var gecis = new LinearGradientBrush(parilti, Renkler.KartMor, Renkler.Marka, 45f))
                g.FillEllipse(gecis, parilti);
            using (Image ikon = Cizim.IkonuBoya(Ikonlar.YapayZeka, this.Olcekle(14), Color.White))
                g.DrawImage(ikon, parilti.X + (kucuk - ikon.Width) / 2, parilti.Y + (kucuk - ikon.Height) / 2);

            Color yazi = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
            Color soluk = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);
            int tx = avatarAlani.Right + this.Olcekle(16);
            using var adFont = new Font("Segoe UI Semibold", 16F);
            using var bilgiFont = new Font("Segoe UI", 9.5F);
            TextRenderer.DrawText(g, _hayvan?.Ad ?? "Hasta", adFont, new Point(tx, y - this.Olcekle(2)), yazi);
            if (_hayvan != null)
            {
                string bilgi = string.Join(" · ", new[] { _hayvan.Tur?.Ad, _hayvan.Cins, Metinler.Yas(_hayvan.DogumTarihi), $"{_hayvan.Kilo:0.##} kg" }
                    .Where(s => !string.IsNullOrWhiteSpace(s) && s != "—"));
                TextRenderer.DrawText(g, bilgi, bilgiFont, new Point(tx + this.Olcekle(1), y + this.Olcekle(32)), soluk);
            }

            // Ayırıcı çizgi
            using var kalem = new Pen(Renkler.IcerikKartiKenar);
            int cy = Padding.Top - this.Olcekle(14);
            g.DrawLine(kalem, Padding.Left, cy, ClientSize.Width - Padding.Right, cy);
        }
    }
}
