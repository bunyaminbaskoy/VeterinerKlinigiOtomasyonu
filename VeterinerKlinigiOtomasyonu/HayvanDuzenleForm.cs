using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Hayvan ekleme / düzenleme penceresi. id null ise yeni kayıt, değilse düzenleme.</summary>
    [DesignerCategory("Code")]
    public class HayvanDuzenleForm : BaseDuzenleForm
    {
        private readonly HayvanServisi _servis = new();
        private readonly Hayvan? _hayvan;

        private readonly TextEdit _txtAd;
        private readonly LookUpEdit _lkpTur;
        private readonly LookUpEdit _lkpSahibi;
        private readonly TextEdit _txtCins;
        private readonly RadioGroup _rdCinsiyet;
        private readonly DateEdit _dtDogum;
        private readonly SpinEdit _spnKilo;
        private readonly TextEdit _txtCipNo;

        public HayvanDuzenleForm(int? id)
            : base(id == null ? "Yeni Hayvan" : "Hayvanı Düzenle",
                   "Yıldızlı (*) alanların doldurulması zorunludur.", Ikonlar.Hayvanlar)
        {
            _txtAd = MetinKutusu("Örn. Pamuk", 50);

            // Açılır listeler (LookUpEdit): ekranda ad görünür, arka planda Id tutulur.
            _lkpTur = EditorHazirla(new LookUpEdit());
            _lkpTur.Properties.DataSource = new TurServisi().Listele().OrderBy(t => t.Ad).ToList();
            _lkpTur.Properties.DisplayMember = nameof(Tur.Ad);
            _lkpTur.Properties.ValueMember = nameof(Tur.Id);
            _lkpTur.Properties.Columns.Add(new LookUpColumnInfo(nameof(Tur.Ad), "Tür"));
            _lkpTur.Properties.ShowHeader = false;
            _lkpTur.Properties.ShowFooter = false;
            _lkpTur.Properties.NullText = "";
            _lkpTur.Properties.NullValuePrompt = "Tür seçin";

            _lkpSahibi = EditorHazirla(new LookUpEdit());
            _lkpSahibi.Properties.DataSource = new MusteriServisi().Listele()
                .Select(m => new { m.Id, m.AdSoyad, Telefon = Metinler.Telefon(m.Telefon) })
                .ToList();
            _lkpSahibi.Properties.DisplayMember = "AdSoyad";
            _lkpSahibi.Properties.ValueMember = "Id";
            _lkpSahibi.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Ad Soyad"));
            _lkpSahibi.Properties.Columns.Add(new LookUpColumnInfo("Telefon", "Telefon"));
            _lkpSahibi.Properties.SearchMode = SearchMode.AutoFilter;   // yazdıkça listeyi süzer
            _lkpSahibi.Properties.TextEditStyle = TextEditStyles.Standard;
            _lkpSahibi.Properties.NullText = "";
            _lkpSahibi.Properties.NullValuePrompt = "Sahibini seçin veya adını yazın";

            _txtCins = MetinKutusu("Örn. Tekir, Golden Retriever", 50);

            _rdCinsiyet = EditorHazirla(new RadioGroup());
            _rdCinsiyet.Properties.Items.Add(new RadioGroupItem(Cinsiyet.Disi, "Dişi"));
            _rdCinsiyet.Properties.Items.Add(new RadioGroupItem(Cinsiyet.Erkek, "Erkek"));
            _rdCinsiyet.Properties.BorderStyle = BorderStyles.NoBorder;
            _rdCinsiyet.Properties.Appearance.BackColor = Color.Transparent;
            _rdCinsiyet.Properties.Appearance.Options.UseBackColor = true;
            _rdCinsiyet.EditValue = Cinsiyet.Disi;

            _dtDogum = EditorHazirla(new DateEdit());
            _dtDogum.Properties.MaxValue = DateTime.Today;
            _dtDogum.Properties.NullValuePrompt = "Bilinmiyorsa boş bırakın";
            _dtDogum.EditValue = null;

            _spnKilo = EditorHazirla(new SpinEdit());
            _spnKilo.Properties.IsFloatValue = true;
            _spnKilo.Properties.Increment = 0.1m;
            _spnKilo.Properties.MinValue = 0;
            _spnKilo.Properties.MaxValue = 999.99m;
            _spnKilo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            _spnKilo.Properties.DisplayFormat.FormatString = "0.## kg";

            _txtCipNo = MetinKutusu("15 haneli mikroçip numarası (isteğe bağlı)", 15);

            SatirEkle((nameof(Hayvan.Ad), "Adı *", _txtAd), (nameof(Hayvan.TurId), "Türü *", _lkpTur));
            SatirEkle((nameof(Hayvan.MusteriId), "Sahibi *", _lkpSahibi));
            SatirEkle((nameof(Hayvan.Cins), "Cinsi", _txtCins), (nameof(Hayvan.Cinsiyet), "Cinsiyeti *", _rdCinsiyet));
            SatirEkle((nameof(Hayvan.DogumTarihi), "Doğum tarihi", _dtDogum), (nameof(Hayvan.Kilo), "Kilo *", _spnKilo));
            SatirEkle((nameof(Hayvan.CipNo), "Çip numarası", _txtCipNo));

            if (id != null)
            {
                _hayvan = _servis.Getir(id.Value)
                    ?? throw new InvalidOperationException("Hayvan bulunamadı.");

                _txtAd.Text = _hayvan.Ad;
                _lkpTur.EditValue = _hayvan.TurId;
                _lkpSahibi.EditValue = _hayvan.MusteriId;
                _txtCins.Text = _hayvan.Cins;
                _rdCinsiyet.EditValue = _hayvan.Cinsiyet;
                _dtDogum.EditValue = _hayvan.DogumTarihi;
                _spnKilo.Value = _hayvan.Kilo;
                _txtCipNo.Text = _hayvan.CipNo;
            }
        }

        protected override void Kaydet()
        {
            Hayvan hayvan = _hayvan ?? new Hayvan();
            hayvan.Ad = _txtAd.Text;
            hayvan.TurId = _lkpTur.EditValue is int turId ? turId : 0;
            hayvan.MusteriId = _lkpSahibi.EditValue is int musteriId ? musteriId : 0;
            hayvan.Cins = BosIseNull(_txtCins.Text);
            hayvan.Cinsiyet = (Cinsiyet)_rdCinsiyet.EditValue;
            hayvan.DogumTarihi = _dtDogum.EditValue as DateTime?;
            hayvan.Kilo = _spnKilo.Value;
            hayvan.CipNo = BosIseNull(_txtCipNo.Text);

            if (_hayvan == null)
                _servis.Ekle(hayvan);
            else
                _servis.Guncelle(hayvan);

            KaydedilenId = hayvan.Id;
        }
    }
}
