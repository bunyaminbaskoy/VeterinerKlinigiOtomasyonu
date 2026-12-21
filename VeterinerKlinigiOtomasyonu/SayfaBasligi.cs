using DevExpress.LookAndFeel;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Sayfaların en üstündeki başlık alanı: turkuaz ikon, büyük başlık, açıklama
    /// ve sağda ana işlem düğmesi (örn. "Yeni Müşteri"). Bütün sayfalar aynı başlığı kullanır.
    /// </summary>
    public class SayfaBasligi : Panel
    {
        /// <summary>Sağdaki ana işlem düğmesi. Tıklanınca ne olacağını sayfa belirler.</summary>
        public SimpleButton Dugme { get; }

        public SayfaBasligi(string baslik, string aciklama, SvgImage ikon, string dugmeMetni, SvgImage? dugmeIkonu = null)
        {
            BackColor = Color.Transparent;

            var rozet = new IkonRozeti(ikon, 52, Renkler.Marka) { Location = new Point(this.Olcekle(8), this.Olcekle(10)) };

            var lblBaslik = new LabelControl { Text = baslik };
            lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 20F);
            lblBaslik.Location = new Point(rozet.Right + this.Olcekle(14), this.Olcekle(4));

            var lblAciklama = new LabelControl { Text = aciklama };
            lblAciklama.Appearance.Font = new Font("Segoe UI", 10F);
            lblAciklama.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            lblAciklama.Location = new Point(lblBaslik.Left + this.Olcekle(2), this.Olcekle(44));

            Dugme = new SimpleButton { Text = dugmeMetni, Size = new Size(this.Olcekle(190), this.Olcekle(42)) };
            Dugme.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            Dugme.Appearance.Font = new Font("Segoe UI Semibold", 10F);
            Dugme.Appearance.Options.UseBackColor = true;
            Dugme.Appearance.Options.UseFont = true;
            Dugme.ImageOptions.Image = Cizim.IkonuBoya(dugmeIkonu ?? Ikonlar.Ekle, this.Olcekle(16), Color.White);

            Controls.AddRange(new Control[] { rozet, lblBaslik, lblAciklama, Dugme });

            // Boyut en sonda verilir: OnResize çalıştığında düğme oluşturulmuş olmalı.
            Dock = DockStyle.Top;
            Height = this.Olcekle(84);
        }

        /// <summary>Genişlik değişince düğme hep sağda kalsın.</summary>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Dugme.Location = new Point(Width - Dugme.Width - this.Olcekle(8), this.Olcekle(14));
        }
    }
}
