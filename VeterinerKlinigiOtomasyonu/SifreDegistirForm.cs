using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Giriş yapan personelin kendi şifresini değiştirdiği pencere.</summary>
    public partial class SifreDegistirForm : XtraForm
    {
        private readonly PersonelServisi _personelServisi = new();

        public SifreDegistirForm()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            lblHata.Visible = false;

            try
            {
                if (Oturum.AktifPersonel == null)
                    throw new DogrulamaException("Oturum bulunamadı. Lütfen tekrar giriş yapın.");

                // Bu kontrol sadece arayüzle ilgili (iki kutu aynı mı), o yüzden formda yapılıyor.
                if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
                    throw new DogrulamaException("Yeni şifreler birbiriyle aynı değil.");

                // Şifre kuralları ve eski şifre kontrolü Business katmanında.
                _personelServisi.SifreDegistir(Oturum.AktifPersonel.Id, txtEskiSifre.Text, txtYeniSifre.Text);

                XtraMessageBox.Show("Şifreniz başarıyla değiştirildi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (DogrulamaException ex)
            {
                lblHata.Text = ex.Message;
                lblHata.Visible = true;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Şifre değiştirilemedi.\n\nAyrıntı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
