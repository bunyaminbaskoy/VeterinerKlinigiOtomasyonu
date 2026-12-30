using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.LookAndFeel;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// İçine başka kontroller (örn. liste) konulan, köşeleri yuvarlatılmış beyaz kart.
    /// Üstünde başlık ve isteğe bağlı açıklama yazısı bulunur (başlık boşsa başlıksız, sade kart).
    /// Koyu temada rengi koyulaşır.
    /// </summary>
    public class KartPanel : Control
    {
        private string _aciklama = "";

        public string Baslik { get; }

        /// <summary>Başlığın sağında görünen küçük bilgi yazısı (örn. "3 kayıt").</summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string Aciklama
        {
            get => _aciklama;
            set { _aciklama = value; Invalidate(); }
        }

        public KartPanel(string baslik, Control icerik)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Baslik = baslik;
            Margin = new Padding(this.Olcekle(8));
            Dock = DockStyle.Fill;

            // Başlık için üstte boşluk bırak; içerik kalan alanı doldursun.
            Padding = new Padding(this.Olcekle(16), this.Olcekle(string.IsNullOrEmpty(baslik) ? 14 : 56), this.Olcekle(16), this.Olcekle(16));
            icerik.Dock = DockStyle.Fill;
            Controls.Add(icerik);

            // Tema değişince yeniden çiz (açık temada beyaz, koyu temada koyu gri).
            Tema.Degisti += TemaDegisti;
        }

        private void TemaDegisti(object? sender, EventArgs e) => Invalidate();

        /// <summary>
        /// İçerik yerleşimi için kullanılan alan. Temel Control sınıfı Padding'i hesaba katmaz;
        /// override ederek iç boşlukları düşüyoruz, böylece liste başlığın altına yerleşir.
        /// </summary>
        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle r = ClientRectangle;
                return new Rectangle(r.X + Padding.Left, r.Y + Padding.Top,
                    Math.Max(0, r.Width - Padding.Horizontal), Math.Max(0, r.Height - Padding.Vertical));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var kart = new Rectangle(0, 0, Width - 1, Height - 1);
            int yaricap = this.Olcekle(14);
            using (var firca = new SolidBrush(Renkler.IcerikKarti))
                g.YuvarlakDoldur(firca, kart, yaricap);
            using (var kalem = new Pen(Renkler.IcerikKartiKenar))
                g.YuvarlakCiz(kalem, kart, yaricap);

            Color yaziRengi = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
            Color solukRenk = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);

            if (string.IsNullOrEmpty(Baslik)) return;   // başlıksız kart

            using var baslikFontu = new Font("Segoe UI Semibold", 12.5F);
            using var aciklamaFontu = new Font("Segoe UI", 9F);
            TextRenderer.DrawText(g, Baslik, baslikFontu, new Point(this.Olcekle(18), this.Olcekle(16)), yaziRengi);
            if (!string.IsNullOrEmpty(_aciklama))
            {
                var alan = new Rectangle(0, this.Olcekle(20), Width - this.Olcekle(20), this.Olcekle(20));
                TextRenderer.DrawText(g, _aciklama, aciklamaFontu, alan, solukRenk, TextFormatFlags.Right);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Tema.Degisti -= TemaDegisti;
            base.Dispose(disposing);
        }
    }
}
