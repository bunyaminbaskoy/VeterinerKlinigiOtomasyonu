using DevExpress.XtraBars.Ribbon;

namespace VeterinerKlinigiOtomasyonu
{
    public partial class Form1 : RibbonForm
    {
        public Form1()
        {
            InitializeComponent();

            // Başlık çubuğunda giriş yapan personeli göster.
            if (Oturum.AktifPersonel != null)
                Text = $"Veteriner Kliniği Otomasyonu - {Oturum.AktifPersonel.AdSoyad} ({Oturum.AktifPersonel.Rol})";
        }
    }
}