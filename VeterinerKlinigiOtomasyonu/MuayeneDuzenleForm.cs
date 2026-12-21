using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Muayene ekleme / düzenleme penceresi.
    /// Randevudan açılırsa hayvan, veteriner ve randevu notu hazır gelir.
    /// </summary>
    [DesignerCategory("Code")]
    public class MuayeneDuzenleForm : BaseDuzenleForm
    {
        private readonly MuayeneServisi _servis = new();
        private readonly Muayene? _muayene;
        private readonly int? _randevuId;     // randevudan açıldıysa

        private readonly LookUpEdit _lkpHayvan;
        private readonly LookUpEdit _lkpVeteriner;
        private readonly DateEdit _dtTarih;
        private readonly SpinEdit _spnUcret;
        private readonly MemoEdit _txtSikayet;
        private readonly MemoEdit _txtTani;
        private readonly MemoEdit _txtTedavi;

        public MuayeneDuzenleForm(int? id, Randevu? randevu = null)
            : base(id == null ? "Yeni Muayene" : "Muayeneyi Düzenle",
                   randevu == null
                       ? "Yıldızlı (*) alanların doldurulması zorunludur."
                       : $"{randevu.TarihSaat:d MMMM HH:mm} randevusu için muayene kaydı. Kaydedince randevu tamamlanır.",
                   Ikonlar.Muayeneler)
        {
            _lkpHayvan = HayvanSecici();
            _lkpVeteriner = VeterinerSecici();

            // Tarih ve saat birlikte seçilir.
            _dtTarih = EditorHazirla(new DateEdit());
            _dtTarih.Properties.CalendarTimeEditing = DefaultBoolean.True;
            _dtTarih.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            _dtTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            _dtTarih.Properties.EditFormat.FormatType = FormatType.DateTime;
            _dtTarih.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
            _dtTarih.Properties.MaxValue = DateTime.Today.AddDays(1).AddTicks(-1);
            _dtTarih.EditValue = DateTime.Now;

            _spnUcret = EditorHazirla(new SpinEdit());
            _spnUcret.Properties.IsFloatValue = true;
            _spnUcret.Properties.Increment = 50;
            _spnUcret.Properties.MinValue = 0;
            _spnUcret.Properties.MaxValue = 1_000_000;
            _spnUcret.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            _spnUcret.Properties.DisplayFormat.FormatString = "c2";

            _txtSikayet = EditorHazirla(new MemoEdit(), 64);
            _txtSikayet.Properties.MaxLength = 500;
            _txtSikayet.Properties.NullValuePrompt = "Hasta sahibinin anlattığı şikâyet (örn. iştahsızlık, kusma)";

            _txtTani = EditorHazirla(new MemoEdit(), 64);
            _txtTani.Properties.MaxLength = 500;
            _txtTani.Properties.NullValuePrompt = "Konulan tanı";

            _txtTedavi = EditorHazirla(new MemoEdit(), 80);
            _txtTedavi.Properties.MaxLength = 1000;
            _txtTedavi.Properties.NullValuePrompt = "Uygulanan tedavi, yazılan ilaçlar ve dozları";

            SatirEkle((nameof(Muayene.HayvanId), "Hasta *", _lkpHayvan));
            SatirEkle((nameof(Muayene.PersonelId), "Veteriner *", _lkpVeteriner), (nameof(Muayene.Tarih), "Tarih ve saat *", _dtTarih));
            SatirEkle((nameof(Muayene.Sikayet), "Şikâyet *", _txtSikayet));
            SatirEkle((nameof(Muayene.Tani), "Tanı", _txtTani));
            SatirEkle((nameof(Muayene.Tedavi), "Tedavi", _txtTedavi));
            SatirEkle((nameof(Muayene.Ucret), "Ücret (₺)", _spnUcret));

            if (id != null)
            {
                _muayene = _servis.Getir(id.Value)
                    ?? throw new InvalidOperationException("Muayene bulunamadı.");

                _lkpHayvan.EditValue = _muayene.HayvanId;
                _lkpVeteriner.EditValue = _muayene.PersonelId;
                _dtTarih.EditValue = _muayene.Tarih;
                _txtSikayet.Text = _muayene.Sikayet;
                _txtTani.Text = _muayene.Tani;
                _txtTedavi.Text = _muayene.Tedavi;
                _spnUcret.Value = _muayene.Ucret;
            }
            else if (randevu != null)
            {
                _randevuId = randevu.Id;
                _lkpHayvan.EditValue = randevu.HayvanId;
                _lkpVeteriner.EditValue = randevu.PersonelId;
                _txtSikayet.Text = randevu.Not;
            }
        }

        protected override void Kaydet()
        {
            if (_dtTarih.EditValue is not DateTime tarih)
                throw new DogrulamaException(nameof(Muayene.Tarih), "Lütfen muayene tarihini seçiniz.");

            Muayene muayene = _muayene ?? new Muayene();
            muayene.HayvanId = SeciliId(_lkpHayvan);
            muayene.PersonelId = SeciliId(_lkpVeteriner);
            muayene.Tarih = tarih;
            muayene.Sikayet = _txtSikayet.Text;
            muayene.Tani = BosIseNull(_txtTani.Text);
            muayene.Tedavi = BosIseNull(_txtTedavi.Text);
            muayene.Ucret = _spnUcret.Value;

            if (_randevuId.HasValue)
                _servis.RandevudanEkle(muayene, _randevuId.Value);   // muayene + randevu tamamlandı
            else if (_muayene == null)
                _servis.Ekle(muayene);
            else
                _servis.Guncelle(muayene);

            KaydedilenId = muayene.Id;
        }
    }
}
