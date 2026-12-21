using System.ComponentModel;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Aşı ekleme / düzenleme penceresi.</summary>
    [DesignerCategory("Code")]
    public class AsiDuzenleForm : BaseDuzenleForm
    {
        /// <summary>Sık yapılan aşılar (listeden seçilebilir, istenirse farklı bir ad da yazılabilir).</summary>
        private static readonly string[] SikKullanilanAsilar =
        {
            "Karma aşı", "Kuduz aşısı", "Lösemi (FeLV) aşısı", "Bronşin aşısı", "Lyme aşısı",
            "Leptospiroz aşısı", "Corona aşısı", "İç parazit", "Dış parazit",
        };

        private readonly AsiServisi _servis = new();
        private readonly Asi? _asi;

        private readonly LookUpEdit _lkpHayvan;
        private readonly ComboBoxEdit _cmbAsi;
        private readonly DateEdit _dtYapilma;
        private readonly DateEdit _dtSonraki;

        public AsiDuzenleForm(int? id)
            : base(id == null ? "Yeni Aşı" : "Aşıyı Düzenle",
                   "Sonraki doz tarihi girilirse aşı, zamanı yaklaşınca ana sayfada hatırlatılır.", Ikonlar.Asilar)
        {
            _lkpHayvan = HayvanSecici();

            _cmbAsi = EditorHazirla(new ComboBoxEdit());
            _cmbAsi.Properties.Items.AddRange(SikKullanilanAsilar);
            _cmbAsi.Properties.MaxLength = 100;
            _cmbAsi.Properties.NullValuePrompt = "Listeden seçin veya yazın";

            _dtYapilma = EditorHazirla(new DateEdit());
            _dtYapilma.Properties.MaxValue = DateTime.Today;
            _dtYapilma.EditValue = DateTime.Today;

            _dtSonraki = EditorHazirla(new DateEdit());
            _dtSonraki.Properties.NullValuePrompt = "Yoksa boş bırakın";
            _dtSonraki.EditValue = null;

            // Listeden aşı seçilince, sonraki doz boşsa 1 yıl sonrası önerilir (çoğu aşı yıllık tekrarlanır).
            _cmbAsi.SelectedIndexChanged += (_, _) =>
            {
                if (_dtSonraki.EditValue == null && _dtYapilma.EditValue is DateTime yapilma)
                    _dtSonraki.EditValue = yapilma.AddYears(1);
            };

            SatirEkle((nameof(Asi.HayvanId), "Hasta *", _lkpHayvan));
            SatirEkle((nameof(Asi.AsiAdi), "Aşı *", _cmbAsi));
            SatirEkle((nameof(Asi.YapilmaTarihi), "Yapıldığı tarih *", _dtYapilma),
                      (nameof(Asi.SonrakiTarih), "Sonraki doz", _dtSonraki));

            if (id != null)
            {
                _asi = _servis.Getir(id.Value) ?? throw new InvalidOperationException("Aşı kaydı bulunamadı.");
                _lkpHayvan.EditValue = _asi.HayvanId;
                _cmbAsi.Text = _asi.AsiAdi;
                _dtYapilma.EditValue = _asi.YapilmaTarihi;
                _dtSonraki.EditValue = _asi.SonrakiTarih;
            }
        }

        protected override void Kaydet()
        {
            if (_dtYapilma.EditValue is not DateTime yapilma)
                throw new DogrulamaException(nameof(Asi.YapilmaTarihi), "Lütfen aşının yapıldığı tarihi seçiniz.");

            Asi asi = _asi ?? new Asi();
            asi.HayvanId = SeciliId(_lkpHayvan);
            asi.AsiAdi = _cmbAsi.Text;
            asi.YapilmaTarihi = yapilma.Date;
            asi.SonrakiTarih = (_dtSonraki.EditValue as DateTime?)?.Date;

            if (_asi == null)
                _servis.Ekle(asi);
            else
                _servis.Guncelle(asi);

            KaydedilenId = asi.Id;
        }
    }
}
