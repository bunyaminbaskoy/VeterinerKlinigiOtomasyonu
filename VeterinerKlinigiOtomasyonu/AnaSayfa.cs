using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraCharts;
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
    /// selamlama, sayarak artan renkli kartlar, animasyonlu grafikler (DevExpress ChartControl),
    /// bugünkü randevular ve yaklaşan aşılar.
    /// </summary>
    public class AnaSayfa : BaseSayfa
    {
        // Veriler Business katmanındaki servislerden gelir.
        private readonly RandevuServisi _randevuServisi = new();
        private readonly MusteriServisi _musteriServisi = new();
        private readonly HayvanServisi _hayvanServisi = new();
        private readonly AsiServisi _asiServisi = new();
        private readonly MuayeneServisi _muayeneServisi = new();

        private const int YaklasanAsiGunSayisi = 7;
        private const int GelirAySayisi = 6;

        /// <summary>Halka grafikteki türlerin renkleri (sırayla kullanılır).</summary>
        private static readonly Color[] TurRenkleri =
        {
            Renkler.KartTurkuaz, Renkler.KartMavi, Renkler.KartMor, Renkler.KartTuruncu,
            ColorTranslator.FromHtml("#DB2777"), ColorTranslator.FromHtml("#65A30D"), ColorTranslator.FromHtml("#64748B"),
        };

        private readonly LabelControl _lblSelam;
        private readonly LabelControl _lblTarih;
        private readonly IstatistikKarti _kartRandevu;
        private readonly IstatistikKarti _kartMusteri;
        private readonly IstatistikKarti _kartHayvan;
        private readonly IstatistikKarti _kartAsi;
        private readonly ChartControl _grafikGelir;
        private readonly ChartControl _grafikTurler;
        private readonly ChartControl _grafikHafta;
        private readonly KartPanel _panelGelir;
        private readonly KartPanel _panelTurler;
        private readonly KartPanel _panelHafta;
        private readonly GridControl _gridRandevular;
        private readonly GridControl _gridAsilar;
        private readonly KartPanel _panelRandevular;
        private readonly KartPanel _panelAsilar;

        // Kartlarda sayarak gösterilecek değerler (Yenile'de hesaplanır, GorunurOldu'da canlandırılır).
        private int _bekleyenRandevu, _musteriSayisi, _hayvanSayisi, _yaklasanAsi;
        private bool _grafiklerIlkKezGosteriliyor = true;

        public override string Baslik => "Ana Sayfa";

        /// <summary>Hoş geldin bildiriminde gösterilen tek cümlelik günlük özet.</summary>
        public string GunlukOzet =>
            $"Bugün {_bekleyenRandevu} bekleyen randevu ve {YaklasanAsiGunSayisi} gün içinde {_yaklasanAsi} yaklaşan aşı var.";

        public AnaSayfa()
        {
            Padding = new Padding(this.Olcekle(28), this.Olcekle(20), this.Olcekle(28), this.Olcekle(24));

            _lblSelam = new LabelControl { Margin = new Padding(this.Olcekle(8), 0, 0, 0) };
            _lblSelam.Appearance.Font = new Font("Segoe UI Semibold", 22F);

            _lblTarih = new LabelControl { Margin = new Padding(this.Olcekle(10), 0, 0, this.Olcekle(12)) };
            _lblTarih.Appearance.Font = new Font("Segoe UI", 10.5F);
            _lblTarih.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

            // Aynı sınıftan, farklı başlık/ikon/renkle dört kart. Karta tıklanınca ilgili sayfa açılır.
            _kartRandevu = new IstatistikKarti("Bugünkü Randevular", "Bekleyen randevu sayısı", Ikonlar.Bugun, Renkler.KartTurkuaz);
            _kartMusteri = new IstatistikKarti("Müşteriler", "Kayıtlı hayvan sahibi", Ikonlar.Musteriler, Renkler.KartMavi);
            _kartHayvan = new IstatistikKarti("Hayvanlar", "Kayıtlı hasta", Ikonlar.Hayvanlar, Renkler.KartMor);
            _kartAsi = new IstatistikKarti("Yaklaşan Aşılar", $"Önümüzdeki {YaklasanAsiGunSayisi} gün", Ikonlar.Asilar, Renkler.KartTuruncu);
            _kartRandevu.Click += (_, _) => SayfayaGit("Randevular");
            _kartMusteri.Click += (_, _) => SayfayaGit("Musteriler");
            _kartHayvan.Click += (_, _) => SayfayaGit("Hayvanlar");
            _kartAsi.Click += (_, _) => SayfayaGit("Asilar");

            // Grafikler
            _grafikGelir = GelirGrafigiOlustur();
            _grafikTurler = TurGrafigiOlustur();
            _grafikHafta = HaftaGrafigiOlustur();
            _panelGelir = new KartPanel("Aylık Gelir", _grafikGelir);
            _panelTurler = new KartPanel("Hasta Dağılımı", _grafikTurler);
            _panelHafta = new KartPanel("Bu Hafta", _grafikHafta);

            // Listeler
            _gridRandevular = GridStili.ListeOlustur(this, "Bugün için randevu bulunmuyor.");
            _gridAsilar = GridStili.ListeOlustur(this, $"Önümüzdeki {YaklasanAsiGunSayisi} günde aşısı gelen hayvan yok.");
            ((GridView)_gridRandevular.MainView).RowCellStyle += RandevuDurumRengi;
            _panelRandevular = new KartPanel("Bugünkü Randevular", _gridRandevular);
            _panelAsilar = new KartPanel("Yaklaşan Aşılar", _gridAsilar);

            // Yerleşim: DevExpress TablePanel ile 4 sütunlu satır/sütun düzeni.
            var tablo = new TablePanel { Dock = DockStyle.Fill };
            for (int i = 0; i < 4; i++)
                tablo.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 1F));
            tablo.Rows.AddRange(new[]
            {
                new TablePanelRow(TablePanelEntityStyle.AutoSize, 0F),                 // selam
                new TablePanelRow(TablePanelEntityStyle.AutoSize, 0F),                 // tarih
                new TablePanelRow(TablePanelEntityStyle.Absolute, this.Olcekle(158)),  // kartlar
                new TablePanelRow(TablePanelEntityStyle.Relative, 1.1F),               // grafikler
                new TablePanelRow(TablePanelEntityStyle.Relative, 1F),                 // listeler
            });

            // Grafik satırının sütun genişlikleri farklı: gelir geniş, halka grafik dar.
            var grafikSatiri = new TablePanel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            grafikSatiri.Columns.AddRange(new[]
            {
                new TablePanelColumn(TablePanelEntityStyle.Relative, 1.75F),
                new TablePanelColumn(TablePanelEntityStyle.Relative, 1F),
                new TablePanelColumn(TablePanelEntityStyle.Relative, 1.25F),
            });
            grafikSatiri.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 1F));
            grafikSatiri.Controls.AddRange(new Control[] { _panelGelir, _panelTurler, _panelHafta });
            grafikSatiri.SetCell(_panelGelir, 0, 0);
            grafikSatiri.SetCell(_panelTurler, 0, 1);
            grafikSatiri.SetCell(_panelHafta, 0, 2);

            tablo.Controls.AddRange(new Control[]
            {
                _lblSelam, _lblTarih, _kartRandevu, _kartMusteri, _kartHayvan, _kartAsi,
                grafikSatiri, _panelRandevular, _panelAsilar,
            });

            tablo.SetCell(_lblSelam, 0, 0); tablo.SetColumnSpan(_lblSelam, 4);
            tablo.SetCell(_lblTarih, 1, 0); tablo.SetColumnSpan(_lblTarih, 4);
            tablo.SetCell(_kartRandevu, 2, 0);
            tablo.SetCell(_kartMusteri, 2, 1);
            tablo.SetCell(_kartHayvan, 2, 2);
            tablo.SetCell(_kartAsi, 2, 3);
            tablo.SetCell(grafikSatiri, 3, 0); tablo.SetColumnSpan(grafikSatiri, 4);
            tablo.SetCell(_panelRandevular, 4, 0); tablo.SetColumnSpan(_panelRandevular, 2);
            tablo.SetCell(_panelAsilar, 4, 2); tablo.SetColumnSpan(_panelAsilar, 2);

            Controls.Add(tablo);
        }

        /// <summary>BaseSayfa'daki Yenile'yi ezer: sayfa her açıldığında veriler tazelenir.</summary>
        public override void Yenile()
        {
            _lblSelam.Text = $"{Selamlama()}, {Oturum.AktifPersonel?.Ad}";
            _lblTarih.Text = DateTime.Today.ToString("d MMMM yyyy, dddd") + "  ·  Kliniğinizin bugünkü özeti";

            try
            {
                List<Randevu> bugunkuler = _randevuServisi.GunlukListele(DateTime.Today);
                List<Asi> yaklasanAsilar = _asiServisi.YaklasanAsilar(YaklasanAsiGunSayisi);

                _bekleyenRandevu = bugunkuler.Count(r => r.Durum == RandevuDurumu.Bekliyor);
                _musteriSayisi = _musteriServisi.Listele().Count;
                _hayvanSayisi = _hayvanServisi.Listele().Count;
                _yaklasanAsi = yaklasanAsilar.Count;

                // Sayılar sayfa göründükten sonra 0'dan sayarak gelecek (GorunurOldu).
                foreach (IstatistikKarti kart in new[] { _kartRandevu, _kartMusteri, _kartHayvan, _kartAsi })
                    kart.Deger = "0";

                GelirGrafiginiDoldur();
                TurGrafiginiDoldur();
                HaftaGrafiginiDoldur();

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
                    Telefon = Metinler.Telefon(a.Hayvan.Musteri.Telefon),
                }).ToList();

                // Anonim tipte "ş" kullanmadığımız için sütun başlığını elle düzeltiyoruz.
                var asiSutunu = ((GridView)_gridAsilar.MainView).Columns["Asi"];
                if (asiSutunu != null) asiSutunu.Caption = "Aşı";

                _panelRandevular.Aciklama = $"{bugunkuler.Count} randevu";
                _panelAsilar.Aciklama = $"{yaklasanAsilar.Count} aşı";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Ana sayfa verileri yüklenemedi.\n\nAyrıntı: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Sayfa ekranda göründüğünde: kartlar sayar, grafikler baştan çizilir.</summary>
        public override void GorunurOldu()
        {
            _kartRandevu.SayiyiGoster(_bekleyenRandevu);
            _kartMusteri.SayiyiGoster(_musteriSayisi);
            _kartHayvan.SayiyiGoster(_hayvanSayisi);
            _kartAsi.SayiyiGoster(_yaklasanAsi);

            // İlk açılışta grafikler zaten kendiliğinden canlanır (AnimationStartMode.OnLoad).
            if (_grafiklerIlkKezGosteriliyor)
            {
                _grafiklerIlkKezGosteriliyor = false;
                return;
            }
            _grafikGelir.Animate();
            _grafikTurler.Animate();
            _grafikHafta.Animate();
        }

        private void SayfayaGit(string anahtar) => (FindForm() as AnaForm)?.SayfayaGit(anahtar);

        // ================= Aylık gelir: yumuşak çizgili alan grafiği =================

        private static ChartControl GelirGrafigiOlustur()
        {
            ChartControl grafik = GrafikStili.Olustur();

            var seri = new Series("Gelir", ViewType.SplineArea)
            {
                ArgumentScaleType = ScaleType.Qualitative,
                ToolTipPointPattern = "{A}: {V:c0}",
            };
            var gorunum = (SplineAreaSeriesView)seri.View;
            gorunum.Color = Color.FromArgb(150, Renkler.Marka);
            gorunum.FillStyle.FillMode = FillMode.Gradient;
            var gecis = (PolygonGradientFillOptions)gorunum.FillStyle.Options;
            gecis.GradientMode = PolygonGradientMode.TopToBottom;
            gecis.Color2 = Color.FromArgb(0, Renkler.MarkaAcik);
            gorunum.Border.Visibility = DefaultBoolean.True;
            gorunum.Border.Color = Renkler.Marka;
            gorunum.Border.Thickness = 3;
            gorunum.MarkerVisibility = DefaultBoolean.True;
            gorunum.MarkerOptions.Size = 9;
            gorunum.MarkerOptions.Color = Color.White;
            gorunum.MarkerOptions.BorderColor = Renkler.Marka;
            gorunum.MarkerOptions.BorderVisible = true;

            // Çizgi soldan sağa "açılarak" gelir, noktalar ardından belirir.
            gorunum.SeriesAnimation = new XYSeriesUnwindAnimation
            {
                Duration = GrafikStili.AnimasyonSuresi,
                EasingFunction = new CubicEasingFunction { EasingMode = EasingMode.Out },
            };

            grafik.Series.Add(seri);
            var diyagram = (XYDiagram)grafik.Diagram;
            diyagram.AxisY.Label.TextPattern = "{V:c0}";
            diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = true;
            diyagram.AxisX.Label.TextPattern = "{A}";
            GrafikStili.EksenleriHazirla(grafik);
            return grafik;
        }

        private void GelirGrafiginiDoldur()
        {
            List<AylikTutar> aylar = _muayeneServisi.AylikGelir(GelirAySayisi);
            Series seri = _grafikGelir.Series[0];
            seri.Points.Clear();
            foreach (AylikTutar ay in aylar)
                seri.Points.Add(new SeriesPoint(ay.Ay.ToString("MMM"), (double)ay.Tutar));

            // Kartın sağ üstünde: bu ayın geliri ve geçen aya göre değişim.
            decimal buAy = aylar[^1].Tutar, gecenAy = aylar[^2].Tutar;
            string degisim = gecenAy > 0
                ? $"  ·  geçen aya göre {(buAy >= gecenAy ? "▲" : "▼")} %{Math.Abs((buAy - gecenAy) / gecenAy * 100):0}"
                : "";
            _panelGelir.Aciklama = $"Bu ay {buAy:c0}{degisim}";
        }

        // ================= Hasta dağılımı: halka (doughnut) grafik =================

        private static ChartControl TurGrafigiOlustur()
        {
            ChartControl grafik = GrafikStili.Olustur();
            grafik.Legend.Visibility = DefaultBoolean.True;
            grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            grafik.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            grafik.Legend.Direction = LegendDirection.LeftToRight;

            var seri = new Series("Türler", ViewType.Doughnut)
            {
                ArgumentScaleType = ScaleType.Qualitative,
                LabelsVisibility = DefaultBoolean.False,
                LegendTextPattern = "{A} {V}",
                ToolTipPointPattern = "{A}: {V} hasta ({VP:p0})",
            };
            var gorunum = (DoughnutSeriesView)seri.View;
            gorunum.HoleRadiusPercent = 62;
            gorunum.ExplodedDistancePercentage = 6;
            gorunum.Border.Visibility = DefaultBoolean.True;
            gorunum.Border.Color = Renkler.IcerikKarti;
            gorunum.Border.Thickness = 2;

            // Ortada toplam hasta sayısı
            gorunum.TotalLabel.Visible = true;
            gorunum.TotalLabel.TextPattern = "{TV}\nhasta";
            gorunum.TotalLabel.Font = new Font("Segoe UI Semibold", 13F);

            // Dilimler sırayla dönerek büyür.
            gorunum.Animation = new PieSpinGrowUpAnimation
            {
                Duration = GrafikStili.AnimasyonSuresi,
                PointDelay = TimeSpan.FromMilliseconds(90),
                EasingFunction = new CubicEasingFunction { EasingMode = EasingMode.Out },
            };

            grafik.Series.Add(seri);

            // Fare bir dilimin üzerine gelince o dilim dışarı doğru kayar.
            grafik.ObjectHotTracked += (_, e) =>
            {
                gorunum.ExplodedPoints.Clear();
                if (e.HitInfo.SeriesPoint is SeriesPoint nokta)
                    gorunum.ExplodedPoints.Add(nokta);
            };
            grafik.MouseLeave += (_, _) => gorunum.ExplodedPoints.Clear();

            GrafikStili.EksenleriHazirla(grafik);
            Tema.Degisti += (_, _) => gorunum.Border.Color = Renkler.IcerikKarti;
            return grafik;
        }

        private void TurGrafiginiDoldur()
        {
            Series seri = _grafikTurler.Series[0];
            seri.Points.Clear();
            List<TurAdedi> turler = _hayvanServisi.TurDagilimi();
            for (int i = 0; i < turler.Count; i++)
            {
                var nokta = new SeriesPoint(turler[i].Tur, turler[i].Adet) { Color = TurRenkleri[i % TurRenkleri.Length] };
                seri.Points.Add(nokta);
            }
            _panelTurler.Aciklama = $"{turler.Count} tür";
        }

        // ================= Bu haftanın randevuları: yığılmış sütun grafik =================

        private static ChartControl HaftaGrafigiOlustur()
        {
            ChartControl grafik = GrafikStili.Olustur();
            grafik.Legend.Visibility = DefaultBoolean.True;
            grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            grafik.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            grafik.Legend.Direction = LegendDirection.LeftToRight;

            // Her durum ayrı seri; sütunlar üst üste yığılır (Bekliyor + Tamamlandı + İptal).
            foreach (RandevuDurumu durum in new[] { RandevuDurumu.Tamamlandi, RandevuDurumu.Bekliyor, RandevuDurumu.IptalEdildi })
            {
                var seri = new Series(Metinler.Durum(durum), ViewType.StackedBar)
                {
                    ArgumentScaleType = ScaleType.Qualitative,
                    ToolTipPointPattern = "{S} · {A}: {V} randevu",
                    Tag = durum,
                };
                var gorunum = (StackedBarSeriesView)seri.View;
                gorunum.Color = Renkler.DurumRengi(durum);
                gorunum.BarWidth = 0.55;
                gorunum.FillStyle.FillMode = FillMode.Solid;
                gorunum.Border.Visibility = DefaultBoolean.False;

                // Sütunlar gün gün, sırayla aşağıdan yukarı büyür.
                gorunum.Animation = new BarGrowUpAnimation
                {
                    Duration = GrafikStili.AnimasyonSuresi,
                    PointDelay = TimeSpan.FromMilliseconds(70),
                    EasingFunction = new BackEasingFunction { EasingMode = EasingMode.Out },
                };
                grafik.Series.Add(seri);
            }

            var diyagram = (XYDiagram)grafik.Diagram;
            diyagram.AxisY.Label.TextPattern = "{V:0}";
            GrafikStili.EksenleriHazirla(grafik);

            // Dar grafikte bile 7 günün hepsi yazılsın (sığmayanı gizleme).
            diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
            diyagram.AxisX.Label.ResolveOverlappingOptions.AllowStagger = false;
            diyagram.AxisX.QualitativeScaleOptions.AutoGrid = false;
            diyagram.AxisX.QualitativeScaleOptions.GridSpacing = 1;
            diyagram.AxisX.Label.Font = new Font("Segoe UI", 7.5F);
            grafik.Legend.Font = new Font("Segoe UI", 8.5F);
            return grafik;
        }

        private void HaftaGrafiginiDoldur()
        {
            // Haftanın başı: pazartesi
            DateTime haftaBasi = DateTime.Today.AddDays(-(((int)DateTime.Today.DayOfWeek + 6) % 7));
            List<Randevu> randevular = _randevuServisi.TarihAraligindaListele(haftaBasi, haftaBasi.AddDays(7));

            int enCok = 0;
            foreach (Series seri in _grafikHafta.Series)
            {
                var durum = (RandevuDurumu)seri.Tag!;
                seri.Points.Clear();
                for (int gun = 0; gun < 7; gun++)
                {
                    DateTime tarih = haftaBasi.AddDays(gun);
                    int adet = randevular.Count(r => r.TarihSaat.Date == tarih && r.Durum == durum);
                    seri.Points.Add(new SeriesPoint(tarih.ToString("ddd"), adet));
                }
            }
            for (int gun = 0; gun < 7; gun++)
                enCok = Math.Max(enCok, randevular.Count(r => r.TarihSaat.Date == haftaBasi.AddDays(gun)));

            // Az randevu varken eksende 0,5 gibi küsuratlar görünmesin: 1'er 1'er artsın.
            var diyagram = (XYDiagram)_grafikHafta.Diagram;
            diyagram.AxisY.NumericScaleOptions.AutoGrid = enCok > 6;
            diyagram.AxisY.NumericScaleOptions.GridSpacing = 1;

            _panelHafta.Aciklama = $"{randevular.Count} randevu";
        }

        // ================= Yardımcılar =================

        private static string Selamlama()
        {
            int saat = DateTime.Now.Hour;
            if (saat < 12) return "Günaydın";
            if (saat < 18) return "İyi günler";
            return "İyi akşamlar";
        }

        /// <summary>Randevu durumunu renkli göster: Bekliyor turuncu, Tamamlandı yeşil, İptal kırmızı.</summary>
        private static void RandevuDurumRengi(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "Durum") return;

            string? durum = e.CellValue as string;
            e.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
            e.Appearance.ForeColor = durum switch
            {
                "Bekliyor" => Renkler.Uyari,
                "Tamamlandı" => Renkler.Basarili,
                "İptal edildi" => Renkler.Hata,
                _ => e.Appearance.ForeColor,
            };
        }
    }
}
