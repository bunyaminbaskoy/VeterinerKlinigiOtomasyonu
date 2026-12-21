using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Personel ekleme / düzenleme penceresi.
    /// Yeni kayıtta şifre zorunludur; düzenlemede şifre kutuları boş bırakılırsa şifre değişmez.
    /// </summary>
    [DesignerCategory("Code")]
    public class PersonelDuzenleForm : BaseDuzenleForm
    {
        private readonly PersonelServisi _servis = new();
        private readonly Personel? _personel;

        private readonly TextEdit _txtAd;
        private readonly TextEdit _txtSoyad;
        private readonly TextEdit _txtTelefon;
        private readonly TextEdit _txtEposta;
        private readonly TextEdit _txtKullaniciAdi;
        private readonly ImageComboBoxEdit _cmbRol;
        private readonly TextEdit _txtSifre;
        private readonly TextEdit _txtSifreTekrar;

        public PersonelDuzenleForm(int? id)
            : base(id == null ? "Yeni Personel" : "Personeli Düzenle",
                   id == null
                       ? $"Şifre en az {PersonelServisi.EnAzSifreUzunlugu} karakter olmalı, harf ve rakam içermelidir."
                       : "Şifreyi değiştirmeyecekseniz şifre kutularını boş bırakın.",
                   Ikonlar.Personeller)
        {
            _txtAd = MetinKutusu("Örn. Selin", 50);
            _txtSoyad = MetinKutusu("Örn. Arslan", 50);
            _txtTelefon = MetinKutusu("05xx xxx xx xx", 20);
            _txtEposta = MetinKutusu("ornek@mail.com", 100);
            _txtKullaniciAdi = MetinKutusu("Giriş ekranında kullanılacak", 30);

            // Rol: ekranda Türkçe adı görünür, arka planda enum değeri tutulur.
            _cmbRol = EditorHazirla(new ImageComboBoxEdit());
            foreach (PersonelRolu rol in Enum.GetValues<PersonelRolu>())
                _cmbRol.Properties.Items.Add(new ImageComboBoxItem(Metinler.Rol(rol), rol));
            _cmbRol.EditValue = PersonelRolu.Veteriner;

            string sifreIpucu = id == null ? "" : "Değişmeyecekse boş bırakın";
            _txtSifre = MetinKutusu(sifreIpucu, 50);
            _txtSifre.Properties.UseSystemPasswordChar = true;
            _txtSifreTekrar = MetinKutusu(sifreIpucu, 50);
            _txtSifreTekrar.Properties.UseSystemPasswordChar = true;

            SatirEkle((nameof(Personel.Ad), "Ad *", _txtAd), (nameof(Personel.Soyad), "Soyad *", _txtSoyad));
            SatirEkle((nameof(Personel.Telefon), "Telefon *", _txtTelefon), (nameof(Personel.Eposta), "E-posta", _txtEposta));
            SatirEkle((nameof(Personel.KullaniciAdi), "Kullanıcı adı *", _txtKullaniciAdi), (nameof(Personel.Rol), "Rol *", _cmbRol));
            SatirEkle(("Sifre", id == null ? "Şifre *" : "Yeni şifre", _txtSifre),
                      ("SifreTekrar", id == null ? "Şifre (tekrar) *" : "Yeni şifre (tekrar)", _txtSifreTekrar));

            if (id != null)
            {
                _personel = _servis.Getir(id.Value)
                    ?? throw new InvalidOperationException("Personel bulunamadı.");

                _txtAd.Text = _personel.Ad;
                _txtSoyad.Text = _personel.Soyad;
                _txtTelefon.Text = Metinler.Telefon(_personel.Telefon);
                _txtEposta.Text = _personel.Eposta;
                _txtKullaniciAdi.Text = _personel.KullaniciAdi;
                _cmbRol.EditValue = _personel.Rol;
            }
        }

        protected override void Kaydet()
        {
            // İki kutunun aynı olması sadece arayüzü ilgilendirir; şifre kuralları Business'ta.
            if (_txtSifre.Text != _txtSifreTekrar.Text)
                throw new DogrulamaException("SifreTekrar", "Girilen şifreler birbiriyle aynı değil.");

            Personel personel = _personel ?? new Personel();
            personel.Ad = _txtAd.Text;
            personel.Soyad = _txtSoyad.Text;
            personel.Telefon = _txtTelefon.Text;
            personel.Eposta = BosIseNull(_txtEposta.Text);
            personel.KullaniciAdi = _txtKullaniciAdi.Text;
            personel.Rol = (PersonelRolu)_cmbRol.EditValue;

            if (_personel == null)
                _servis.Ekle(personel, _txtSifre.Text);
            else
                _servis.Guncelle(personel, _txtSifre.Text);

            KaydedilenId = personel.Id;
        }
    }
}
