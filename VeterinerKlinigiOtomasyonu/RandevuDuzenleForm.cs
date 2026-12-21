using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Randevu ekleme / düzenleme penceresi.
    /// id null ise yeni randevu; baslangic verilirse takvimde tıklanan gün ve saat hazır gelir.
    /// </summary>
    [DesignerCategory("Code")]
    public class RandevuDuzenleForm : BaseDuzenleForm
    {
        // Kliniğin randevu verdiği saat aralığı (30 dakikalık dilimler).
        public static readonly TimeSpan IlkSaat = new(8, 0, 0);
        public static readonly TimeSpan SonSaat = new(19, 30, 0);

        private readonly RandevuServisi _servis = new();
        private readonly Randevu? _randevu;

        private readonly LookUpEdit _lkpHayvan;
        private readonly LookUpEdit _lkpVeteriner;
        private readonly DateEdit _dtTarih;
        private readonly ComboBoxEdit _cmbSaat;
        private readonly MemoEdit _txtNot;

        public RandevuDuzenleForm(int? id, DateTime? baslangic = null)
            : base(id == null ? "Yeni Randevu" : "Randevuyu Düzenle",
                   $"Her randevu {RandevuServisi.RandevuSuresiDakika} dakika sürer. Yıldızlı (*) alanlar zorunludur.",
                   Ikonlar.Randevular)
        {
            _lkpHayvan = HayvanSecici();         // BaseDuzenleForm'daki ortak yardımcılar
            _lkpVeteriner = VeterinerSecici();

            _dtTarih = EditorHazirla(new DateEdit());
            _dtTarih.Properties.NullValuePrompt = "Gün seçin";

            // Saat: 08:00, 08:30, ... 19:30 seçeneklerinden biri seçilir.
            _cmbSaat = EditorHazirla(new ComboBoxEdit());
            _cmbSaat.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            for (TimeSpan s = IlkSaat; s <= SonSaat; s = s.Add(TimeSpan.FromMinutes(RandevuServisi.RandevuSuresiDakika)))
                _cmbSaat.Properties.Items.Add(s.ToString(@"hh\:mm"));
            _cmbSaat.Properties.NullValuePrompt = "Saat seçin";

            _txtNot = EditorHazirla(new MemoEdit(), 80);
            _txtNot.Properties.MaxLength = 500;
            _txtNot.Properties.NullValuePrompt = "Örn. Karma aşı, kontrol muayenesi, tüy dökülmesi şikâyeti...";

            SatirEkle((nameof(Randevu.HayvanId), "Hayvan *", _lkpHayvan));
            SatirEkle((nameof(Randevu.PersonelId), "Veteriner *", _lkpVeteriner));
            SatirEkle((nameof(Randevu.TarihSaat), "Tarih *", _dtTarih), ("Saat", "Saat *", _cmbSaat));
            SatirEkle((nameof(Randevu.Not), "Not", _txtNot));

            if (id != null)
            {
                _randevu = _servis.Getir(id.Value)
                    ?? throw new InvalidOperationException("Randevu bulunamadı.");

                _lkpHayvan.EditValue = _randevu.HayvanId;
                _lkpVeteriner.EditValue = _randevu.PersonelId;
                TarihSaatiGoster(_randevu.TarihSaat);
                _txtNot.Text = _randevu.Not;
            }
            else if (baslangic.HasValue)
            {
                TarihSaatiGoster(baslangic.Value);
            }
            else
            {
                _dtTarih.EditValue = DateTime.Today;
            }
        }

        private void TarihSaatiGoster(DateTime tarihSaat)
        {
            _dtTarih.EditValue = tarihSaat.Date;
            string saat = tarihSaat.ToString("HH:mm");
            if (!_cmbSaat.Properties.Items.Contains(saat))
                _cmbSaat.Properties.Items.Add(saat);   // listede olmayan bir saatse (örn. 10:15) ekle
            _cmbSaat.EditValue = saat;
        }

        protected override void Kaydet()
        {
            if (_dtTarih.EditValue is not DateTime tarih)
                throw new DogrulamaException(nameof(Randevu.TarihSaat), "Lütfen randevu gününü seçiniz.");
            if (_cmbSaat.EditValue is not string saatMetni || !TimeSpan.TryParse(saatMetni, out TimeSpan saat))
                throw new DogrulamaException("Saat", "Lütfen randevu saatini seçiniz.");

            Randevu randevu = _randevu ?? new Randevu();
            randevu.HayvanId = SeciliId(_lkpHayvan);
            randevu.PersonelId = SeciliId(_lkpVeteriner);
            randevu.TarihSaat = tarih.Date + saat;
            randevu.Not = BosIseNull(_txtNot.Text);

            if (_randevu == null)
                _servis.Ekle(randevu);
            else
                _servis.Guncelle(randevu);

            KaydedilenId = randevu.Id;
        }
    }
}
