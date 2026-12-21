using System.ComponentModel;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Müşteri ekleme / düzenleme penceresi. id null ise yeni kayıt, değilse düzenleme.</summary>
    [DesignerCategory("Code")]
    public class MusteriDuzenleForm : BaseDuzenleForm
    {
        private readonly MusteriServisi _servis = new();
        private readonly Musteri? _musteri;   // düzenlenen kayıt (yeni kayıtta null)

        private readonly TextEdit _txtAd;
        private readonly TextEdit _txtSoyad;
        private readonly TextEdit _txtTelefon;
        private readonly TextEdit _txtEposta;
        private readonly MemoEdit _txtAdres;

        public MusteriDuzenleForm(int? id)
            : base(id == null ? "Yeni Müşteri" : "Müşteriyi Düzenle",
                   "Yıldızlı (*) alanların doldurulması zorunludur.", Ikonlar.Musteriler)
        {
            _txtAd = MetinKutusu("Örn. Ayşe", 50);
            _txtSoyad = MetinKutusu("Örn. Yılmaz", 50);
            _txtTelefon = MetinKutusu("05xx xxx xx xx", 20);
            _txtEposta = MetinKutusu("ornek@mail.com", 100);
            _txtAdres = EditorHazirla(new MemoEdit(), 80);
            _txtAdres.Properties.MaxLength = 250;
            _txtAdres.Properties.NullValuePrompt = "Mahalle, sokak, ilçe / il";

            SatirEkle((nameof(Musteri.Ad), "Ad *", _txtAd), (nameof(Musteri.Soyad), "Soyad *", _txtSoyad));
            SatirEkle((nameof(Musteri.Telefon), "Telefon *", _txtTelefon), (nameof(Musteri.Eposta), "E-posta", _txtEposta));
            SatirEkle((nameof(Musteri.Adres), "Adres", _txtAdres));

            if (id != null)
            {
                _musteri = _servis.Getir(id.Value)
                    ?? throw new InvalidOperationException("Müşteri bulunamadı.");

                _txtAd.Text = _musteri.Ad;
                _txtSoyad.Text = _musteri.Soyad;
                _txtTelefon.Text = Metinler.Telefon(_musteri.Telefon);
                _txtEposta.Text = _musteri.Eposta;
                _txtAdres.Text = _musteri.Adres;
            }
        }

        protected override void Kaydet()
        {
            // Property'lerin set bloğu hatalı değeri kabul etmez (kapsülleme); hata olursa
            // DogrulamaException fırlar ve BaseDuzenleForm ilgili kutuyu işaretler.
            Musteri musteri = _musteri ?? new Musteri();
            musteri.Ad = _txtAd.Text;
            musteri.Soyad = _txtSoyad.Text;
            musteri.Telefon = _txtTelefon.Text;
            musteri.Eposta = BosIseNull(_txtEposta.Text);
            musteri.Adres = BosIseNull(_txtAdres.Text);

            if (_musteri == null)
                _servis.Ekle(musteri);
            else
                _servis.Guncelle(musteri);

            KaydedilenId = musteri.Id;
        }
    }
}
