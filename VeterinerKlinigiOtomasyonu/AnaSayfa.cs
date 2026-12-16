using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Girişten sonra ilk görünen özet ekran (dashboard):
    /// selamlama, sayı kartları, bugünkü randevular ve yaklaşan aşılar.
    /// </summary>
    public class AnaSayfa : BaseSayfa
    {
        // Veriler Business katmanındaki servislerden gelir.
        private readonly RandevuServisi _randevuServisi = new();
        private readonly MusteriServisi _musteriServisi = new();
        private readonly HayvanServisi _hayvanServisi = new();
        private readonly AsiServisi _asiServisi = new();

        private const int YaklasanAsiGunSayisi = 7;

        private readonly LabelControl _lblSelam;
        private readonly LabelControl _lblTarih;
        private readonly IstatistikKarti _kartRandevu;
        private readonly IstatistikKarti _kartMusteri;
        private readonly IstatistikKarti _kartHayvan;
        private readonly IstatistikKarti _kartAsi;
        private readonly GridControl _gridRandevular;
        private readonly GridControl _gridAsilar;

        public override string Baslik => "Ana Sayfa";

        public AnaSayfa()
        {
            Padding = new Padding(24, 16, 24, 24);

            _lblSelam = new LabelControl();
            _lblSelam.Appearance.Font = new Font("Segoe UI Semibold", 22F);

            _lblTarih = new LabelControl();
            _lblTarih.Appearance.Font = new Font("Segoe UI", 11F);
            _lblTarih.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            _lblTarih.Margin = new Padding(3, 0, 3, 12);

            // Aynı sınıftan, farklı başlık/ikon/renkle dört kart.
            _kartRandevu = new IstatistikKarti("Bugünkü randevu", Ikonlar.Bugun, DXSkinColors.FillColors.Primary);
            _kartMusteri = new IstatistikKarti("Müşteri", Ikonlar.Musteriler, DXSkinColors.FillColors.Success);
            _kartHayvan = new IstatistikKarti("Hayvan", Ikonlar.Hayvanlar, DXSkinColors.FillColors.Question);
            _kartAsi = new IstatistikKarti($"Yaklaşan aşı ({YaklasanAsiGunSayisi} gün)", Ikonlar.Asilar, DXSkinColors.FillColors.Warning);

            _gridRandevular = ListeOlustur("Bugün için randevu bulunmuyor.");
            _gridAsilar = ListeOlustur($"Önümüzdeki {YaklasanAsiGunSayisi} günde aşısı gelen hayvan yok.");

            // Yerleşim: DevExpress TablePanel ile satır/sütun düzeni.
            var tablo = new TablePanel { Dock = DockStyle.Fill };
            tablo.Columns.AddRange(new[]
            {
                new TablePanelColumn(TablePanelEntityStyle.Relative, 1F),
                new TablePanelColumn(TablePanelEntityStyle.Relative, 1F),
                new TablePanelColumn(TablePanelEntityStyle.Relative, 1F),
                new TablePanelColumn(TablePanelEntityStyle.Relative, 1F),
            });
            tablo.Rows.AddRange(new[]
            {
                new TablePanelRow(TablePanelEntityStyle.AutoSize, 0F),   // selam
                new TablePanelRow(TablePanelEntityStyle.AutoSize, 0F),   // tarih
                new TablePanelRow(TablePanelEntityStyle.Absolute, 120F), // kartlar
                new TablePanelRow(TablePanelEntityStyle.AutoSize, 0F),   // liste başlıkları
                new TablePanelRow(TablePanelEntityStyle.Relative, 1F),   // listeler
            });

            tablo.Controls.AddRange(new Control[]
            {
                _lblSelam, _lblTarih, _kartRandevu, _kartMusteri, _kartHayvan, _kartAsi, _gridRandevular, _gridAsilar
            });
            var lblRandevuBaslik = BolumBasligi("Bugünkü Randevular");
            var lblAsiBaslik = BolumBasligi("Yaklaşan Aşılar");
            tablo.Controls.Add(lblRandevuBaslik);
            tablo.Controls.Add(lblAsiBaslik);

            tablo.SetCell(_lblSelam, 0, 0); tablo.SetColumnSpan(_lblSelam, 4);
            tablo.SetCell(_lblTarih, 1, 0); tablo.SetColumnSpan(_lblTarih, 4);
            tablo.SetCell(_kartRandevu, 2, 0);
            tablo.SetCell(_kartMusteri, 2, 1);
            tablo.SetCell(_kartHayvan, 2, 2);
            tablo.SetCell(_kartAsi, 2, 3);
            tablo.SetCell(lblRandevuBaslik, 3, 0); tablo.SetColumnSpan(lblRandevuBaslik, 2);
            tablo.SetCell(lblAsiBaslik, 3, 2); tablo.SetColumnSpan(lblAsiBaslik, 2);
            tablo.SetCell(_gridRandevular, 4, 0); tablo.SetColumnSpan(_gridRandevular, 2);
            tablo.SetCell(_gridAsilar, 4, 2); tablo.SetColumnSpan(_gridAsilar, 2);

            Controls.Add(tablo);
        }

        /// <summary>BaseSayfa'daki Yenile'yi ezer: sayfa her açıldığında veriler tazelenir.</summary>
        public override void Yenile()
        {
            _lblSelam.Text = $"{Selamlama()}, {Oturum.AktifPersonel?.Ad}";
            _lblTarih.Text = DateTime.Today.ToString("d MMMM yyyy, dddd");

            try
            {
                List<Randevu> bugunkuler = _randevuServisi.GunlukListele(DateTime.Today);
                List<Asi> yaklasanAsilar = _asiServisi.YaklasanAsilar(YaklasanAsiGunSayisi);

                _kartRandevu.Deger = bugunkuler.Count(r => r.Durum == RandevuDurumu.Bekliyor).ToString();
                _kartMusteri.Deger = _musteriServisi.Listele().Count.ToString();
                _kartHayvan.Deger = _hayvanServisi.Listele().Count.ToString();
                _kartAsi.Deger = yaklasanAsilar.Count.ToString();

                // Grid'de sadece gerekli sütunlar görünsün diye anonim tiplere dönüştürüyoruz (LINQ Select).
                _gridRandevular.DataSource = bugunkuler.Select(r => new
                {
                    Saat = r.TarihSaat.ToString("HH:mm"),
                    Hayvan = r.Hayvan.Ad,
                    Sahibi = r.Hayvan.Musteri.AdSoyad,
                    Veteriner = r.Personel.AdSoyad,
                    Durum = Metinler.Durum(r.Durum),
                }).ToList();

                _gridAsilar.DataSource = yaklasanAsilar.Select(a => new
                {
                    Tarih = a.SonrakiTarih!.Value.ToString("dd.MM.yyyy"),
                    Hayvan = a.Hayvan.Ad,
                    Asi = a.AsiAdi,
                    Telefon = a.Hayvan.Musteri.Telefon,
                }).ToList();

                // Anonim tipte "ş" kullanmadığımız için sütun başlığını elle düzeltiyoruz.
                var asiSutunu = ((GridView)_gridAsilar.MainView).Columns["Asi"];
                if (asiSutunu != null) asiSutunu.Caption = "Aşı";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Ana sayfa verileri yüklenemedi.\n\nAyrıntı: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string Selamlama()
        {
            int saat = DateTime.Now.Hour;
            if (saat < 12) return "Günaydın";
            if (saat < 18) return "İyi günler";
            return "İyi akşamlar";
        }

        private static LabelControl BolumBasligi(string metin)
        {
            var lbl = new LabelControl { Text = metin, Margin = new Padding(8, 20, 8, 4) };
            lbl.Appearance.Font = new Font("Segoe UI Semibold", 13F);
            return lbl;
        }

        /// <summary>Sade, modern görünümlü salt okunur bir liste (GridControl) oluşturur.</summary>
        private static GridControl ListeOlustur(string bosMesaj)
        {
            var grid = new GridControl { Margin = new Padding(8), Dock = DockStyle.Fill };
            var view = new GridView(grid);
            grid.MainView = view;

            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
            view.OptionsCustomization.AllowGroup = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.FocusRectStyle = DrawFocusRectStyle.None;
            view.RowHeight = 36;
            view.ColumnPanelRowHeight = 34;

            // Liste boşken ortaya bilgilendirme yazısı çiz.
            view.CustomDrawEmptyForeground += (sender, e) =>
            {
                if (view.RowCount > 0) return;
                e.Appearance.Font = new Font("Segoe UI", 10.5F);
                e.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
                e.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
                e.Appearance.TextOptions.VAlignment = VertAlignment.Center;
                e.Appearance.DrawString(e.Cache, bosMesaj, e.Bounds);
                e.Handled = true;
            };

            return grid;
        }
    }
}
