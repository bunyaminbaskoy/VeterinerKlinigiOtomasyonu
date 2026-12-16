using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Ana sayfadaki sayı kartı (örn. "Bugünkü randevu: 5").
    /// Tek bir sınıf yazıp farklı başlık/ikon/renkle defalarca kullanıyoruz (yeniden kullanılabilirlik).
    /// PanelControl'den türediği için kalıtım örneğidir: panelin bütün özelliklerini devralır.
    /// </summary>
    public class IstatistikKarti : PanelControl
    {
        private readonly LabelControl _lblBaslik;
        private readonly LabelControl _lblDeger;
        private readonly LabelControl _lblIkon;

        /// <summary>Kartta gösterilen sayı. Dışarıdan sadece bu property ile değiştirilir (kapsülleme).</summary>
        // Tasarımcıya: bu değer çalışma anında doldurulur, Designer dosyasına yazma.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Deger
        {
            get => _lblDeger.Text;
            set => _lblDeger.Text = value;
        }

        public IstatistikKarti(string baslik, SvgImage ikon, Color vurguRengi)
        {
            Margin = new Padding(8);
            Dock = DockStyle.Fill;

            _lblIkon = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(40, 40),
                ImageAlignToText = ImageAlignToText.None,
            };
            _lblIkon.ImageOptions.SvgImage = ikon;
            _lblIkon.ImageOptions.SvgImageSize = new Size(36, 36);

            _lblBaslik = new LabelControl
            {
                Text = baslik,
                Location = new Point(20, 18),
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 20,
            };
            _lblBaslik.Appearance.Font = new Font("Segoe UI", 10F);
            _lblBaslik.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            _lblBaslik.Appearance.TextOptions.Trimming = Trimming.EllipsisCharacter;

            _lblDeger = new LabelControl { Text = "–", Location = new Point(18, 42) };
            _lblDeger.Appearance.Font = new Font("Segoe UI Semibold", 26F);
            _lblDeger.Appearance.ForeColor = vurguRengi;

            Controls.AddRange(new Control[] { _lblIkon, _lblBaslik, _lblDeger });
            Resize += (_, _) => YerlesimiGuncelle();
        }

        /// <summary>Kart boyutu değişince ikon sağ üstte kalsın, başlık ikonun altına taşmasın.</summary>
        private void YerlesimiGuncelle()
        {
            _lblIkon.Location = new Point(Width - _lblIkon.Width - 16, 16);
            _lblBaslik.Width = Math.Max(40, _lblIkon.Left - _lblBaslik.Left - 8);
        }
    }
}
