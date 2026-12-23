using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Veteriner ana sayfasındaki "Sıradaki Hasta" kartının içeriği:
    /// saat, hasta, sahibi, randevu notu ve "Muayeneye Başla" düğmesi.
    /// Bekleyen hasta yoksa bilgilendirme yazısı gösterir.
    /// </summary>
    [DesignerCategory("Code")]
    public class SiradakiHastaPaneli : Control
    {
        private readonly SimpleButton _btnBasla;
        private readonly SimpleButton _btnOzet;
        private Randevu? _randevu;
        private Randevu? _sonraki;

        /// <summary>"Muayeneye Başla"ya basılınca, o anki randevu ile tetiklenir.</summary>
        public event Action<Randevu>? MuayeneyeBaslaTiklandi;

        /// <summary>Yapay zeka özet düğmesine basılınca, o anki randevu ile tetiklenir.</summary>
        public event Action<Randevu>? OzetIstendi;

        public SiradakiHastaPaneli()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;

            _btnBasla = new SimpleButton { Text = "Muayeneye Başla", Size = new Size(this.Olcekle(168), this.Olcekle(38)) };
            _btnBasla.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            _btnBasla.Appearance.Font = new Font("Segoe UI Semibold", 10F);
            _btnBasla.Appearance.Options.UseBackColor = true;
            _btnBasla.Appearance.Options.UseFont = true;
            _btnBasla.ImageOptions.Image = Cizim.IkonuBoya(Ikonlar.Muayeneler, this.Olcekle(16), Color.White);
            _btnBasla.Click += (_, _) => { if (_randevu != null) MuayeneyeBaslaTiklandi?.Invoke(_randevu); };
            Controls.Add(_btnBasla);

            // Sadece ikon: yapay zeka ile hasta özeti
            _btnOzet = new SimpleButton { Size = new Size(this.Olcekle(42), this.Olcekle(38)) };
            _btnOzet.ImageOptions.Image = Cizim.IkonuBoya(Ikonlar.YapayZeka, this.Olcekle(20), Renkler.KartMor);
            _btnOzet.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.None;
            _btnOzet.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            _btnOzet.Click += (_, _) => { if (_randevu != null) OzetIstendi?.Invoke(_randevu); };
            DevExpress.Utils.ToolTipController.DefaultController.SetToolTip(_btnOzet, "Yapay zeka ile hasta özeti");
            Controls.Add(_btnOzet);

            Tema.Degisti += TemaDegisti;
        }

        private void TemaDegisti(object? sender, EventArgs e) => Invalidate();

        /// <summary>Sıradaki ve ondan sonraki randevuyu gösterir (ikisi de boş olabilir).</summary>
        public void Goster(Randevu? siradaki, Randevu? sonraki)
        {
            _randevu = siradaki;
            _sonraki = sonraki;
            _btnBasla.Visible = siradaki != null;
            _btnOzet.Visible = siradaki != null;
            Invalidate();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            _btnBasla.Location = new Point(0, Height - _btnBasla.Height - this.Olcekle(2));
            // Kurucuda ilk düğme eklenirken de yerleşim çalışır; o anda özet düğmesi henüz oluşturulmamıştır.
            _btnOzet?.Location = new Point(_btnBasla.Right + this.Olcekle(8), _btnBasla.Top);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color yazi = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
            Color soluk = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);

            if (_randevu == null)
            {
                BosDurumuCiz(g, yazi, soluk);
                return;
            }

            Hayvan hayvan = _randevu.Hayvan;

            // Solda: hasta adının baş harfi, renk geçişli daire içinde
            int avatar = this.Olcekle(64);
            var avatarAlani = new Rectangle(0, this.Olcekle(2), avatar, avatar);
            using (var firca = new LinearGradientBrush(avatarAlani, Renkler.MarkaAcik, Renkler.MarkaKoyu, 45f))
                g.FillEllipse(firca, avatarAlani);
            using (var harfFontu = new Font("Segoe UI Semibold", 22F))
                TextRenderer.DrawText(g, hayvan.Ad[..1].ToUpper(), harfFontu, avatarAlani, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // Sağ üstte: saat rozeti ve "x dk sonra / şimdi / gecikti"
            string saat = _randevu.TarihSaat.ToString("HH:mm");
            (string zamanYazisi, Color zamanRengi) = ZamanDurumu(_randevu.TarihSaat);
            using var rozetFontu = new Font("Segoe UI Semibold", 11F);
            using var kucukFont = new Font("Segoe UI", 8.5F);
            Size saatBoyutu = TextRenderer.MeasureText(saat, rozetFontu);
            var rozet = new Rectangle(Width - saatBoyutu.Width - this.Olcekle(22), this.Olcekle(4),
                                      saatBoyutu.Width + this.Olcekle(20), this.Olcekle(30));
            using (var firca = new SolidBrush(Color.FromArgb(Tema.KoyuMu ? 60 : 30, Renkler.Marka)))
                g.YuvarlakDoldur(firca, rozet, rozet.Height / 2);
            TextRenderer.DrawText(g, saat, rozetFontu, rozet, Tema.KoyuMu ? Renkler.MarkaAcik : Renkler.MarkaKoyu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, zamanYazisi, kucukFont,
                new Rectangle(rozet.X - this.Olcekle(40), rozet.Bottom + this.Olcekle(4), rozet.Width + this.Olcekle(40), this.Olcekle(18)),
                zamanRengi, TextFormatFlags.Right);

            // Ortada: hasta adı, tür/cins/yaş, sahibi
            int x = avatarAlani.Right + this.Olcekle(16);
            int genislik = rozet.X - x - this.Olcekle(8);
            using var adFontu = new Font("Segoe UI Semibold", 16F);
            using var bilgiFontu = new Font("Segoe UI", 9.5F);
            var sol = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;

            string tur = string.Join(" · ", new[] { hayvan.Tur?.Ad, hayvan.Cins, Metinler.Yas(hayvan.DogumTarihi) }
                .Where(s => !string.IsNullOrWhiteSpace(s) && s != "—"));
            TextRenderer.DrawText(g, hayvan.Ad, adFontu, new Rectangle(x, 0, genislik, this.Olcekle(32)), yazi, sol);
            TextRenderer.DrawText(g, tur, bilgiFontu, new Rectangle(x, this.Olcekle(33), genislik, this.Olcekle(20)), soluk, sol);
            TextRenderer.DrawText(g, $"{hayvan.Musteri.AdSoyad}  ·  {Metinler.Telefon(hayvan.Musteri.Telefon)}", bilgiFontu,
                new Rectangle(x, this.Olcekle(53), Width - x, this.Olcekle(20)), soluk, sol);

            // Randevu notu (şikâyet) — açık turkuaz kutu içinde
            int notY = avatarAlani.Bottom + this.Olcekle(16);
            int notYukseklik = Math.Max(0, _btnBasla.Top - notY - this.Olcekle(12));
            if (notYukseklik >= this.Olcekle(30))
            {
                var notAlani = new Rectangle(0, notY, Width - 1, Math.Min(notYukseklik, this.Olcekle(56)));
                using (var firca = new SolidBrush(Color.FromArgb(Tema.KoyuMu ? 40 : 18, Renkler.Marka)))
                    g.YuvarlakDoldur(firca, notAlani, this.Olcekle(10));
                using (var kalem = new Pen(Renkler.Marka, this.Olcekle(3)))
                    g.DrawLine(kalem, notAlani.X + this.Olcekle(2), notAlani.Y + this.Olcekle(8),
                                      notAlani.X + this.Olcekle(2), notAlani.Bottom - this.Olcekle(8));
                string not = string.IsNullOrWhiteSpace(_randevu.Not) ? "Randevu notu girilmemiş." : _randevu.Not;
                TextRenderer.DrawText(g, "Randevu notu: " + not, bilgiFontu,
                    Rectangle.Inflate(notAlani, -this.Olcekle(14), -this.Olcekle(6)), yazi,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
            }

            // Düğmenin sağında: ondan sonraki hasta
            string sonra = _sonraki == null
                ? "Başka bekleyen hasta yok"
                : $"Sonra: {_sonraki.TarihSaat:HH:mm}  {_sonraki.Hayvan.Ad} ({_sonraki.Hayvan.Tur?.Ad})";
            TextRenderer.DrawText(g, sonra, kucukFont,
                new Rectangle(_btnOzet.Right + this.Olcekle(12), _btnBasla.Top, Width - _btnOzet.Right - this.Olcekle(12), _btnBasla.Height),
                soluk, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void BosDurumuCiz(Graphics g, Color yazi, Color soluk)
        {
            int daire = this.Olcekle(56);
            var alan = new Rectangle((Width - daire) / 2, Height / 2 - daire, daire, daire);
            using (var firca = new SolidBrush(Color.FromArgb(Tema.KoyuMu ? 50 : 26, Renkler.Basarili)))
                g.FillEllipse(firca, alan);
            using (Image ikon = Cizim.IkonuBoya(Ikonlar.Kaydet, this.Olcekle(26), Renkler.Basarili))
                g.DrawImage(ikon, alan.X + (daire - ikon.Width) / 2, alan.Y + (daire - ikon.Height) / 2);

            using var baslikFontu = new Font("Segoe UI Semibold", 11F);
            using var aciklamaFontu = new Font("Segoe UI", 9F);
            var orta = TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(g, "Bugün bekleyen hastanız kalmadı", baslikFontu,
                new Rectangle(0, alan.Bottom + this.Olcekle(12), Width, this.Olcekle(24)), yazi, orta);
            TextRenderer.DrawText(g, "Yeni randevular burada ve takvimde görünecek.", aciklamaFontu,
                new Rectangle(0, alan.Bottom + this.Olcekle(36), Width, this.Olcekle(20)), soluk, orta);
        }

        /// <summary>Randevu saatine göre "25 dk sonra", "Şimdi" veya "15 dk gecikti" yazısı ve rengi.</summary>
        private static (string, Color) ZamanDurumu(DateTime saat)
        {
            int dakika = (int)Math.Round((saat - DateTime.Now).TotalMinutes);
            if (dakika > 90) return ($"{dakika / 60} sa {dakika % 60} dk sonra", Renkler.Marka);
            if (dakika > 2) return ($"{dakika} dk sonra", Renkler.Marka);
            if (dakika >= -5) return ("Şimdi", Renkler.Basarili);
            return ($"{-dakika} dk gecikti", Renkler.Uyari);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Tema.Degisti -= TemaDegisti;
            base.Dispose(disposing);
        }
    }
}
