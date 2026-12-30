using System.ComponentModel;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Layout;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler.Views;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Takvimde (DevExpress SchedulerControl) gösterilecek randevu bilgisi.
    /// Takvim bu sınıfın property'lerini "Mappings" ile kendi alanlarına bağlar
    /// (Baslangic -> Start, Konu -> Subject ...).
    /// </summary>
    public record TakvimOgesi(int Id, DateTime Baslangic, DateTime Bitis, string Konu,
                              string Veteriner, string? Aciklama, int DurumNo, int PersonelId);

    /// <summary>Takvimdeki bir "kaynak" (sütun): günlük görünümde her veteriner ayrı sütundur.</summary>
    public record TakvimKaynagi(int Id, string Ad);

    /// <summary>
    /// Randevular sayfası: solda küçük takvim ve seçili randevunun bilgileri,
    /// sağda gün / hafta / ay görünümlü büyük takvim.
    /// Sayfa günlük görünümle açılır; günlük görünümde her veteriner ayrı bir sütundur
    /// (kim, hangi saatte, hangi hastaya bakıyor tek bakışta görünür).
    /// </summary>
    [DesignerCategory("Code")]
    public class RandevuSayfasi : BaseSayfa
    {
        private readonly RandevuServisi _servis = new();
        private readonly PersonelServisi _personelServisi = new();

        private readonly SchedulerControl _takvim;
        private readonly SchedulerDataStorage _depo;
        private readonly RandevuDetayPaneli _detay;
        private readonly KartPanel _takvimKarti;
        private readonly LabelControl _lblAralik;
        private readonly CheckButton _btnGun;
        private readonly CheckButton _btnHafta;
        private readonly CheckButton _btnAy;
        private readonly CheckButton _btnBenim;

        /// <summary>Muayene kaydı (randevuyu tamamlama) bu kullanıcıya açık mı?</summary>
        private readonly bool _tamamlayabilir = Oturum.Yetkisi(Yetki.MuayeneKaydi);

        /// <summary>Veteriner "Sadece benim" seçiliyse yalnızca kendi randevularını görür.</summary>
        private bool SadeceBenim => Oturum.VeterinerMi && _btnBenim.Checked;

        /// <summary>Yüklenen randevular. Anahtar: randevu Id'si.</summary>
        private Dictionary<int, Randevu> _randevular = new();
        private int? _seciliId;

        public override string Baslik => "Randevular";

        public RandevuSayfasi()
        {
            Padding = new Padding(this.Olcekle(28), this.Olcekle(20), this.Olcekle(28), this.Olcekle(24));

            var baslik = new SayfaBasligi("Randevular", "Randevuları takvim üzerinde planlayın ve takip edin.",
                                          Ikonlar.Randevular, "Yeni Randevu");
            baslik.Dugme.Click += (_, _) => YeniRandevu(null);

            // ---------- Büyük takvim ----------
            _depo = new SchedulerDataStorage();
            _takvim = new SchedulerControl { DataStorage = _depo, Dock = DockStyle.Fill };
            TakvimiAyarla();

            // ---------- Takvim üstündeki araç çubuğu ----------
            var aracCubugu = new Panel { Dock = DockStyle.Top, Height = this.Olcekle(52), BackColor = Color.Transparent };

            _btnGun = GorunumDugmesi("Gün", SchedulerViewType.Day);
            _btnHafta = GorunumDugmesi("Hafta", SchedulerViewType.FullWeek);
            _btnAy = GorunumDugmesi("Ay", SchedulerViewType.Month);

            var btnBugun = new SimpleButton { Text = "Bugün", Size = new Size(this.Olcekle(80), this.Olcekle(34)) };
            btnBugun.Click += (_, _) => _takvim.GoToToday();
            var btnGeri = new SimpleButton { Text = "‹", Size = new Size(this.Olcekle(34), this.Olcekle(34)) };
            btnGeri.Click += (_, _) => _takvim.Services.DateTimeNavigation.NavigateBackward();
            var btnIleri = new SimpleButton { Text = "›", Size = new Size(this.Olcekle(34), this.Olcekle(34)) };
            btnIleri.Click += (_, _) => _takvim.Services.DateTimeNavigation.NavigateForward();
            foreach (var d in new[] { btnGeri, btnIleri }) d.Appearance.Font = new Font("Segoe UI Semibold", 13F);

            // Sadece veterinerde görünür; varsayılan olarak açıktır (doktor önce kendi gününü görür).
            _btnBenim = new CheckButton
            {
                Text = "Sadece benim randevularım",
                Checked = Oturum.VeterinerMi,
                Visible = Oturum.VeterinerMi,
                Size = new Size(this.Olcekle(226), baslik.Dugme.Height),
            };
            _btnBenim.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
            // Başlık şeridinde, "Yeni Randevu" düğmesinin solunda durur.
            baslik.EkKontrolEkle(_btnBenim);
            _btnBenim.ImageOptions.SvgImage = Ikonlar.Musteriler;
            _btnBenim.ImageOptions.SvgImageSize = new Size(16, 16);
            _btnBenim.CheckedChanged += (_, _) => Yenile();

            _lblAralik = new LabelControl();
            _lblAralik.Appearance.Font = new Font("Segoe UI Semibold", 12F);

            // Soldan sağa dizilim.
            int x = 0;
            foreach (Control c in new Control[] { btnBugun, btnGeri, btnIleri })
            {
                c.Location = new Point(x, 0);
                x = c.Right + this.Olcekle(6);
            }
            _lblAralik.Location = new Point(x + this.Olcekle(10), this.Olcekle(6));
            aracCubugu.Controls.AddRange(new Control[] { btnBugun, btnGeri, btnIleri, _lblAralik, _btnGun, _btnHafta, _btnAy });
            aracCubugu.Resize += (_, _) =>
            {
                _btnAy.Location = new Point(aracCubugu.Width - _btnAy.Width, 0);
                _btnHafta.Location = new Point(_btnAy.Left - _btnHafta.Width, 0);
                _btnGun.Location = new Point(_btnHafta.Left - _btnGun.Width, 0);
            };

            var takvimIcerik = new Panel { BackColor = Color.Transparent };
            takvimIcerik.Controls.Add(_takvim);
            takvimIcerik.Controls.Add(aracCubugu);
            _takvimKarti = new KartPanel("Randevu takvimi", takvimIcerik);

            // ---------- Sol sütun: küçük takvim + seçili randevu ----------
            var kucukTakvim = new DateNavigator { SchedulerControl = _takvim, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            var navigatorKarti = new KartPanel("Tarih seç", kucukTakvim);

            _detay = new RandevuDetayPaneli { TamamlayabilirMi = _tamamlayabilir };
            _detay.TamamlaTiklandi += Tamamla;
            _detay.IptalTiklandi += () => DurumDegistir(RandevuDurumu.IptalEdildi);
            _detay.DuzenleTiklandi += SeciliyiDuzenle;
            var detayKarti = new KartPanel("Seçili randevu", _detay);

            // ---------- Yerleşim ----------
            var tablo = new TablePanel { Dock = DockStyle.Fill };
            tablo.Columns.AddRange(new[]
            {
                new TablePanelColumn(TablePanelEntityStyle.Absolute, this.Olcekle(272)),
                new TablePanelColumn(TablePanelEntityStyle.Relative, 1F),
            });
            tablo.Rows.AddRange(new[]
            {
                new TablePanelRow(TablePanelEntityStyle.Absolute, this.Olcekle(300)),
                new TablePanelRow(TablePanelEntityStyle.Relative, 1F),
            });
            tablo.Controls.AddRange(new Control[] { navigatorKarti, detayKarti, _takvimKarti });
            tablo.SetCell(navigatorKarti, 0, 0);
            tablo.SetCell(detayKarti, 1, 0);
            tablo.SetCell(_takvimKarti, 0, 1);
            tablo.SetRowSpan(_takvimKarti, 2);

            Controls.Add(tablo);
            Controls.Add(baslik);

            _btnGun.Checked = true;
        }

        /// <summary>Takvimin görünüm ayarları, renkleri ve olayları.</summary>
        private void TakvimiAyarla()
        {
            // Randevu sınıfımızın (TakvimOgesi) alanlarını takvimin alanlarına bağla.
            var eslesme = _depo.Appointments.Mappings;
            eslesme.AppointmentId = nameof(TakvimOgesi.Id);
            eslesme.Start = nameof(TakvimOgesi.Baslangic);
            eslesme.End = nameof(TakvimOgesi.Bitis);
            eslesme.Subject = nameof(TakvimOgesi.Konu);
            eslesme.Location = nameof(TakvimOgesi.Veteriner);
            eslesme.Description = nameof(TakvimOgesi.Aciklama);
            eslesme.Label = nameof(TakvimOgesi.DurumNo);
            eslesme.ResourceId = nameof(TakvimOgesi.PersonelId);

            // Kaynaklar = veterinerler. Günlük görünüm veterinere göre sütunlara ayrılır.
            _depo.Resources.Mappings.Id = nameof(TakvimKaynagi.Id);
            _depo.Resources.Mappings.Caption = nameof(TakvimKaynagi.Ad);
            _takvim.DayView.GroupType = SchedulerGroupType.Resource;
            _takvim.FullWeekView.GroupType = SchedulerGroupType.None;
            _takvim.MonthView.GroupType = SchedulerGroupType.None;
            _takvim.DayView.ShowDayHeaders = false;                                   // tarih zaten üstte yazıyor
            _takvim.ResourceNavigator.Visibility = ResourceNavigatorVisibility.Never;  // iki-üç veteriner hep sığar
            KaynakRenkleriniAyarla();
            Tema.Degisti += (_, _) => KaynakRenkleriniAyarla();

            // Etiketler = randevu durumları. Numara, RandevuDurumu enum değeriyle aynı.
            _depo.Appointments.Labels.Clear();
            foreach (RandevuDurumu durum in Enum.GetValues<RandevuDurumu>())
            {
                Color renk = Renkler.DurumRengi(durum);
                Color arkaPlan = Color.FromArgb(255, (renk.R + 255 * 3) / 4, (renk.G + 255 * 3) / 4, (renk.B + 255 * 3) / 4);
                _depo.Appointments.Labels.Add((int)durum, Metinler.Durum(durum), Metinler.Durum(durum), arkaPlan);
            }

            // Takvim üzerinde sürükle-bırak, yeniden boyutlandırma ve hazır (İngilizce) pencereler kapalı.
            // Ekleme / düzenleme kendi pencerelerimizle ve Business kurallarıyla yapılır.
            var izin = _takvim.OptionsCustomization;
            izin.AllowAppointmentCreate = UsedAppointmentType.None;
            izin.AllowAppointmentEdit = UsedAppointmentType.None;
            izin.AllowAppointmentDelete = UsedAppointmentType.None;
            izin.AllowAppointmentDrag = UsedAppointmentType.None;
            izin.AllowAppointmentResize = UsedAppointmentType.None;
            izin.AllowAppointmentCopy = UsedAppointmentType.None;
            izin.AllowInplaceEditor = UsedAppointmentType.None;
            izin.AllowAppointmentMultiSelect = false;
            izin.AllowDisplayAppointmentForm = AllowDisplayAppointmentForm.Never;

            // Gün ve hafta görünümü: 30 dakikalık dilimler, sadece mesai saatleri.
            var mesai = new TimeOfDayInterval(RandevuDuzenleForm.IlkSaat, RandevuDuzenleForm.SonSaat.Add(TimeSpan.FromMinutes(30)));
            foreach (DayView gorunum in new DayView[] { _takvim.DayView, _takvim.FullWeekView })
            {
                gorunum.TimeScale = TimeSpan.FromMinutes(RandevuServisi.RandevuSuresiDakika);
                gorunum.WorkTime = mesai;
                gorunum.ShowWorkTimeOnly = true;
                gorunum.ShowAllDayArea = false;
            }
            _takvim.FullWeekView.Enabled = true;
            _takvim.DateNavigationBar.Visible = false;   // kendi araç çubuğumuz var
            _takvim.MonthView.WeekCount = 5;

            // Randevu kutularında yer kazanmak için: soldaki durum şeridi ve ay görünümündeki saatler gizli.
            // (Renk zaten durumu gösteriyor; saat de takvimdeki konumundan belli.)
            _takvim.DayView.AppointmentDisplayOptions.StatusDisplayType = AppointmentStatusDisplayType.Never;
            _takvim.FullWeekView.AppointmentDisplayOptions.StatusDisplayType = AppointmentStatusDisplayType.Never;
            _takvim.MonthView.AppointmentDisplayOptions.StatusDisplayType = AppointmentStatusDisplayType.Never;
            _takvim.MonthView.AppointmentDisplayOptions.StartTimeVisibility = AppointmentTimeVisibility.Never;
            _takvim.MonthView.AppointmentDisplayOptions.EndTimeVisibility = AppointmentTimeVisibility.Never;

            _takvim.Start = DateTime.Today;
            _takvim.ActiveViewType = SchedulerViewType.Day;   // sade başlangıç: bugünün programı

            _takvim.SelectionChanged += (_, _) => SecimDegisti();
            _takvim.VisibleIntervalChanged += (_, _) => AraligiGuncelle();
            _takvim.ActiveViewChanged += (_, _) => AraligiGuncelle();
            _takvim.DoubleClick += (_, _) => CiftTiklama();
            _takvim.PopupMenuShowing += SagTikMenusu;
            _takvim.InitAppointmentDisplayText += RandevuYazisi;
        }

        /// <summary>Veteriner sütun başlıkları renkli değil, temaya uygun sakin tek renk olsun.</summary>
        private void KaynakRenkleriniAyarla()
        {
            var sema = new SchedulerColorSchema(Tema.KoyuMu ? Color.FromArgb(52, 60, 60) : Color.FromArgb(230, 242, 240));
            _takvim.ResourceColorSchemas.Clear();
            _takvim.ResourceColorSchemas.Add(sema);
        }

        /// <summary>
        /// Takvimde randevunun üzerinde yazacak metin. Hafta ve ay görünümünde sütunlar dar olduğu için
        /// sadece hayvanın adı, gün görünümünde ise sahip, veteriner ve not da yazılır.
        /// </summary>
        private void RandevuYazisi(object sender, AppointmentDisplayTextEventArgs e)
        {
            if (e.Appointment.Id is not int id || !_randevular.TryGetValue(id, out Randevu? r)) return;

            if (_takvim.ActiveViewType == SchedulerViewType.Day)
            {
                // Veteriner zaten sütun başlığında yazıyor; kutuda hasta, sahibi ve not.
                e.Text = $"{r.Hayvan.Ad} ({r.Hayvan.Tur.Ad}) · {r.Hayvan.Musteri.AdSoyad}";
                e.Description = r.Not ?? "";
            }
            else
            {
                e.Text = r.Hayvan.Ad;
                e.Description = "";
            }
        }

        // ================= Veri =================

        /// <summary>BaseSayfa.Yenile override: randevuları veritabanından yeniden yükler.</summary>
        public override void Yenile()
        {
            try
            {
                int benimId = Oturum.AktifPersonel?.Id ?? 0;
                _randevular = _servis.Listele()
                    .Where(r => !SadeceBenim || r.PersonelId == benimId)
                    .ToDictionary(r => r.Id);

                _depo.Appointments.DataSource = _randevular.Values.Select(r => new TakvimOgesi(
                    r.Id,
                    r.TarihSaat,
                    r.TarihSaat.AddMinutes(RandevuServisi.RandevuSuresiDakika),
                    $"{r.Hayvan.Ad} ({r.Hayvan.Tur.Ad}) · {r.Hayvan.Musteri.AdSoyad}",
                    r.Personel.AdSoyad,
                    r.Not,
                    (int)r.Durum,
                    r.PersonelId)).ToList();

                // Sütunlar: veterinerler ("Sadece benim" açıksa yalnızca kendisi).
                _depo.Resources.DataSource = _personelServisi.VeterinerleriListele()
                    .Where(p => !SadeceBenim || p.Id == benimId)
                    .Select(p => new TakvimKaynagi(p.Id, p.AdSoyad))
                    .ToList();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Randevular yüklenemedi.\n\nAyrıntı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            RandevuyuSec(_seciliId);
            AraligiGuncelle();
        }

        private Randevu? SeciliRandevu =>
            _seciliId.HasValue && _randevular.TryGetValue(_seciliId.Value, out Randevu? r) ? r : null;

        // ================= Olaylar =================

        private void SecimDegisti()
        {
            Appointment? secili = _takvim.SelectedAppointments.Count > 0 ? _takvim.SelectedAppointments[0] : null;
            _seciliId = secili?.Id as int?;
            _detay.Goster(SeciliRandevu);
        }

        /// <summary>Yükleme sonrası daha önce seçili olan randevuyu tekrar seçer.</summary>
        private void RandevuyuSec(int? id)
        {
            Appointment? randevu = id.HasValue
                ? _depo.Appointments.Items.FirstOrDefault(a => a.Id is int i && i == id.Value)
                : null;
            if (randevu != null)
                _takvim.ActiveView.SelectAppointment(randevu);
            else
                _seciliId = null;
            _detay.Goster(SeciliRandevu);
        }

        /// <summary>Başlıktaki tarih aralığını ve görünen randevu sayısını günceller.</summary>
        private void AraligiGuncelle()
        {
            TimeInterval aralik = _takvim.ActiveView.GetVisibleIntervals().Interval;
            DateTime bas = aralik.Start, son = aralik.End.AddDays(-1);

            _lblAralik.Text = _takvim.ActiveViewType switch
            {
                SchedulerViewType.Day => bas.ToString("d MMMM yyyy, dddd"),
                SchedulerViewType.Month => _takvim.Start.AddDays(7).ToString("MMMM yyyy"),
                _ => bas.Month == son.Month
                    ? $"{bas.Day} – {son:d MMMM yyyy}"
                    : $"{bas:d MMMM} – {son:d MMMM yyyy}",
            };

            int sayi = _randevular.Values.Count(r => r.TarihSaat >= aralik.Start && r.TarihSaat < aralik.End);
            _takvimKarti.Aciklama = $"Bu aralıkta {sayi} randevu{(SadeceBenim ? "nuz" : "")}";

            _btnGun.Checked = _takvim.ActiveViewType == SchedulerViewType.Day;
            _btnHafta.Checked = _takvim.ActiveViewType == SchedulerViewType.FullWeek;
            _btnAy.Checked = _takvim.ActiveViewType == SchedulerViewType.Month;
        }

        /// <summary>Randevuya çift tıklanırsa düzenle, boş saate çift tıklanırsa o saate yeni randevu.</summary>
        private void CiftTiklama()
        {
            if (SeciliRandevu != null)
                SeciliyiDuzenle();
            else
                YeniRandevu(SecilenBaslangic());
        }

        /// <summary>Sağ tık menüsünü DevExpress'in hazır (İngilizce) menüsü yerine kendi menümüzle değiştirir.</summary>
        private void SagTikMenusu(object sender, PopupMenuShowingEventArgs e)
        {
            e.Menu.Items.Clear();

            if (e.MenuType == SchedulerMenuType.AppointmentMenu && SeciliRandevu is { } randevu)
            {
                bool bekliyor = randevu.Durum == RandevuDurumu.Bekliyor;
                e.Menu.Items.Add(MenuOgesi("Düzenle", Ikonlar.Duzenle, SeciliyiDuzenle, bekliyor));
                e.Menu.Items.Add(MenuOgesi("Muayeneyi kaydet ve tamamla", Ikonlar.Kaydet, Tamamla, bekliyor && _tamamlayabilir));
                e.Menu.Items.Add(MenuOgesi("Randevuyu iptal et", Ikonlar.Sil,
                    () => DurumDegistir(RandevuDurumu.IptalEdildi), bekliyor));
            }
            else
            {
                DateTime? baslangic = SecilenBaslangic();
                string metin = baslangic.HasValue ? $"{baslangic:d MMMM HH:mm} için yeni randevu" : "Yeni randevu";
                e.Menu.Items.Add(MenuOgesi(metin, Ikonlar.Ekle, () => YeniRandevu(baslangic), true));
                e.Menu.Items.Add(MenuOgesi("Bugüne git", Ikonlar.Bugun, () => _takvim.GoToToday(), true));
            }
        }

        // ================= İşlemler =================

        private void YeniRandevu(DateTime? baslangic)
        {
            // İş kuralı: randevu için hayvan ve veteriner gerekir; yoksa kullanıcıyı bilgilendir.
            if (_personelServisi.VeterinerleriListele().Count == 0)
            {
                XtraMessageBox.Show("Randevu verebilmek için sistemde en az bir veteriner kayıtlı olmalıdır.\n\n" +
                                    "Veterinerler \"Personeller\" sayfasından eklenir.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (new HayvanServisi().Listele().Count == 0)
            {
                XtraMessageBox.Show("Randevu verebilmek için önce bir hayvan kaydetmelisiniz.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new RandevuDuzenleForm(null, baslangic);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            _seciliId = form.KaydedilenId;
            Yenile();
        }

        private void SeciliyiDuzenle()
        {
            if (SeciliRandevu is not { } randevu) return;
            if (randevu.Durum != RandevuDurumu.Bekliyor)
            {
                XtraMessageBox.Show("Tamamlanmış veya iptal edilmiş randevu düzenlenemez.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new RandevuDuzenleForm(randevu.Id);
            if (form.ShowDialog(this) == DialogResult.OK)
                Yenile();
        }

        /// <summary>
        /// Randevuyu tamamlamak = muayene kaydını girmek. Muayene penceresi randevu bilgileriyle açılır;
        /// kaydedilirse randevu da "Tamamlandı" olur (ikisi birlikte, Business katmanında).
        /// </summary>
        private void Tamamla()
        {
            if (!_tamamlayabilir || SeciliRandevu is not { } randevu || randevu.Durum != RandevuDurumu.Bekliyor) return;

            using var form = new MuayeneDuzenleForm(null, randevu);
            if (form.ShowDialog(this) == DialogResult.OK)
                Yenile();
        }

        private void DurumDegistir(RandevuDurumu yeniDurum)
        {
            if (SeciliRandevu is not { } randevu) return;

            string soru = yeniDurum == RandevuDurumu.Tamamlandi
                ? $"{randevu.Hayvan.Ad} adlı hastanın randevusu tamamlandı olarak işaretlensin mi?"
                : $"{randevu.Hayvan.Ad} adlı hastanın {randevu.TarihSaat:d MMMM HH:mm} randevusu iptal edilsin mi?";
            if (XtraMessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _servis.DurumGuncelle(randevu.Id, yeniDurum);
                Yenile();
            }
            catch (DogrulamaException ex)
            {
                XtraMessageBox.Show(ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Durum değiştirilemedi.\n\nAyrıntı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= Yardımcılar =================

        /// <summary>Takvimde seçili boş saat (ay görünümünde sadece gün seçilir, saat 09:00 kabul edilir).</summary>
        private DateTime? SecilenBaslangic()
        {
            DateTime bas = _takvim.SelectedInterval.Start;
            if (_takvim.ActiveViewType == SchedulerViewType.Month)
                bas = bas.Date.AddHours(9);
            return bas;
        }

        private CheckButton GorunumDugmesi(string metin, SchedulerViewType gorunum)
        {
            // GroupIndex aynı olan CheckButton'lardan sadece biri basılı olabilir (radyo düğmesi gibi).
            var dugme = new CheckButton { Text = metin, GroupIndex = 1, Size = new Size(this.Olcekle(72), this.Olcekle(34)) };
            dugme.CheckedChanged += (_, _) =>
            {
                if (dugme.Checked) _takvim.ActiveViewType = gorunum;
            };
            return dugme;
        }

        private static DXMenuItem MenuOgesi(string metin, DevExpress.Utils.Svg.SvgImage ikon, Action tiklaninca, bool etkin)
        {
            var oge = new DXMenuItem(metin, (_, _) => tiklaninca()) { Enabled = etkin };
            oge.ImageOptions.SvgImage = ikon;
            oge.ImageOptions.SvgImageSize = new Size(16, 16);
            return oge;
        }
    }
}
