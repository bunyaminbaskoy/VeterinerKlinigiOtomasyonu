using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Uygulama açılınca ilk gelen giriş ekranı.
    /// Giriş başarılı olursa DialogResult.OK ile kapanır, Program.cs ana formu açar.
    /// </summary>
    public partial class GirisForm : XtraForm
    {
        // Form, veritabanına doğrudan değil Business katmanındaki servis üzerinden erişir.
        private readonly PersonelServisi _personelServisi = new PersonelServisi();

        public GirisForm()
        {
            InitializeComponent();
        }

        private void GirisForm_Shown(object sender, EventArgs e)
        {
            txtKullaniciAdi.Focus();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            HataGizle();

            try
            {
                Cursor = Cursors.WaitCursor;
                btnGiris.Enabled = false;

                Personel personel = _personelServisi.GirisYap(txtKullaniciAdi.Text, txtSifre.Text);
                Oturum.Baslat(personel);

                // DialogResult atanınca ShowDialog ile açılmış form kendiliğinden kapanır.
                DialogResult = DialogResult.OK;
            }
            catch (DogrulamaException ex)
            {
                // Bizim fırlattığımız iş kuralı hatası: kullanıcıya formda gösteriyoruz.
                HataGoster(ex.Message);
                txtSifre.EditValue = null;
                txtSifre.Focus();
            }
            catch (Exception ex)
            {
                // Beklenmeyen hata (örn. SQL Server kapalı, appsettings.json yok).
                XtraMessageBox.Show(
                    "Veritabanına bağlanılamadı. SQL Server'ın çalıştığından ve appsettings.json " +
                    "dosyasındaki bağlantı bilgisinin doğru olduğundan emin olun.\n\nAyrıntı: " + ex.Message,
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnGiris.Enabled = true;
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.Properties.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void HataGoster(string mesaj)
        {
            lblHata.Text = mesaj;
            lblHata.Visible = true;
        }

        private void HataGizle()
        {
            lblHata.Visible = false;
        }
    }
}
