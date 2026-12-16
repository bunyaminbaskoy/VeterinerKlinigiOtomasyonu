using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Henüz yazılmamış ekranlar için geçici sayfa.
    /// Sonraki adımlarda Müşteriler, Hayvanlar gibi gerçek sayfalar bunun yerini alacak.
    /// </summary>
    public class YapimAsamasindaSayfa : BaseSayfa
    {
        private readonly string _baslik;

        // override: BaseSayfa'daki Baslik'ı, constructor'da verilen değerle ezer.
        public override string Baslik => _baslik;

        public YapimAsamasindaSayfa(string baslik, SvgImage ikon)
        {
            _baslik = baslik;

            var lblIkon = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(96, 96),
                ImageAlignToText = ImageAlignToText.None,
            };
            lblIkon.ImageOptions.SvgImage = ikon;
            lblIkon.ImageOptions.SvgImageSize = new Size(96, 96);

            var lblBaslik = new LabelControl { Text = baslik };
            lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 20F);

            var lblAciklama = new LabelControl { Text = "Bu ekran projenin sonraki adımlarında eklenecek." };
            lblAciklama.Appearance.Font = new Font("Segoe UI", 11F);
            lblAciklama.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

            Controls.AddRange(new Control[] { lblIkon, lblBaslik, lblAciklama });

            // Pencere boyutu değişince içerik ortada kalsın.
            Resize += (_, _) =>
            {
                int toplamYukseklik = lblIkon.Height + 16 + lblBaslik.Height + 8 + lblAciklama.Height;
                int y = (Height - toplamYukseklik) / 2;
                lblIkon.Location = new Point((Width - lblIkon.Width) / 2, y);
                lblBaslik.Location = new Point((Width - lblBaslik.Width) / 2, lblIkon.Bottom + 16);
                lblAciklama.Location = new Point((Width - lblAciklama.Width) / 2, lblBaslik.Bottom + 8);
            };
        }
    }
}
