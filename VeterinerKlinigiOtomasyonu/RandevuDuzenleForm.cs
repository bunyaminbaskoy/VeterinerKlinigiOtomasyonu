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
            // Hayvan listesi: "Pamuk (Kedi) · Ayşe Yılmaz" şeklinde görünür, yazdıkça süzülür.
            _lkpHayvan = EditorHazirla(new LookUpEdit());
            _lkpHayvan.Properties.DataSource = new HayvanServisi().Listele()
                .Select(h => new
                {
                    h.Id,
                    Gorunen = $"{h.Ad} ({h.Tur.Ad}) · {h.Musteri.AdSoyad}",
                    Hayvan = h.Ad,
                    Tur = h.Tur.Ad,
                    Sahibi = h.Musteri.AdSoyad,
                    Telefon = Metinler.Telefon(h.Musteri.Telefon),
                })
                .ToList();
            _lkpHayvan.Properties.DisplayMember = "Gorunen";
            _lkpHayvan.Properties.ValueMember = "Id";
            _lkpHayvan.Properties.Columns.Add(new LookUpColumnInfo("Hayvan", "Hayvan"));
            _lkpHayvan.Properties.Columns.Add(new LookUpColumnInfo("Tur", "Tür"));
            _lkpHayvan.Properties.Columns.Add(new LookUpColumnInfo("Sahibi", "Sahibi"));
            _lkpHayvan.Properties.Columns.Add(new LookUpColumnInfo("Telefon", "Telefon"));
            _lkpHayvan.Properties.SearchMode = SearchMode.AutoFilter;
            _lkpHayvan.Properties.TextEditStyle = TextEditStyles.Standard;
            _lkpHayvan.Properties.PopupWidth = this.Olcekle(520);
            _lkpHayvan.Properties.NullText = "";
            _lkpHayvan.Properties.NullValuePrompt = "Hayvan veya sahip adı yazın";

            _lkpVeteriner = EditorHazirla(new LookUpEdit());
            _lkpVeteriner.Properties.DataSource = new PersonelServisi().VeterinerleriListele()
                .Select(p => new { p.Id, p.AdSoyad })
                .ToList();
            _lkpVeteriner.Properties.DisplayMember = "AdSoyad";
            _lkpVeteriner.Properties.ValueMember = "Id";
            _lkpVeteriner.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Veteriner"));
            _lkpVeteriner.Properties.ShowHeader = false;
            _lkpVeteriner.Properties.ShowFooter = false;
            _lkpVeteriner.Properties.NullText = "";
            _lkpVeteriner.Properties.NullValuePrompt = "Veteriner seçin";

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

            // Tek veteriner varsa onu seçili getir (kullanıcı bir tık kazanır).
            if (_lkpVeteriner.EditValue == null && _lkpVeteriner.Properties.DataSource is System.Collections.IList { Count: 1 })
                _lkpVeteriner.ItemIndex = 0;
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
            randevu.HayvanId = _lkpHayvan.EditValue is int hayvanId ? hayvanId : 0;
            randevu.PersonelId = _lkpVeteriner.EditValue is int personelId ? personelId : 0;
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
