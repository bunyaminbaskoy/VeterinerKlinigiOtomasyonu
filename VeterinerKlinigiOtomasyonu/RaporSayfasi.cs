using System.ComponentModel;
using System.Diagnostics;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Layout;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraReports.UI;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Raporlar sayfasındaki rapor türleri.</summary>
    public enum RaporTuru
    {
        Randevu,
        Gelir,
        AsiTakvimi,
        HastaGecmisi,
    }

    /// <summary>
    /// Raporlar sayfası: solda rapor türü ve ayarlar (tarih aralığı / hasta),
    /// sağda raporun önizlemesi; yazdırma, PDF ve Excel'e aktarma.
    /// </summary>
    [DesignerCategory("Code")]
    public class RaporSayfasi : BaseSayfa
    {
        private readonly Dictionary<RaporTuru, RaporSecenegi> _secenekler = new();
        private readonly Panel _ayarlar;
        private readonly DateEdit _dtBaslangic;
        private readonly DateEdit _dtBitis;
        private readonly LookUpEdit _lkpHasta;
        private readonly Control[] _tarihKontrolleri;
        private readonly Control[] _hastaKontrolleri;
        private readonly DocumentViewer _onizleme;
        private readonly KartPanel _onizlemeKarti;
        private readonly SimpleButton _btnYazdir;
        private readonly SimpleButton _btnExcel;
        private readonly SimpleButton _btnPdf;

        private RaporTuru _seciliTur = RaporTuru.Randevu;
        private BaseRapor? _rapor;   // ekranda gösterilen rapor (hangi türde olursa olsun BaseRapor)

        public override string Baslik => "Raporlar";

        public RaporSayfasi()
        {
            Padding = new Padding(this.Olcekle(28), this.Olcekle(20), this.Olcekle(28), this.Olcekle(24));

            var baslik = new SayfaBasligi("Raporlar", "Raporları önizleyin, yazdırın veya PDF / Excel olarak kaydedin.",
                                          Ikonlar.Raporlar, "PDF Olarak Kaydet", Ikonlar.Pdf);
            _btnPdf = baslik.Dugme;
            _btnPdf.Click += (_, _) => DisaAktar(pdf: true);

            // ---------- Sol: rapor türleri ve ayarlar ----------
            _ayarlar = new Panel { BackColor = Color.Transparent };

            SecenekEkle(RaporTuru.Randevu, "Randevu Listesi", "Tarih aralığındaki randevular", Ikonlar.Randevular, Renkler.KartTurkuaz);
            if (Oturum.Yetkisi(Yetki.GelirGoruntuleme))   // gelir raporu sadece yetkisi olana görünür
                SecenekEkle(RaporTuru.Gelir, "Muayene ve Gelir", "Veterinere göre ücret toplamları", Ikonlar.Gelir, Renkler.KartMavi);
            SecenekEkle(RaporTuru.AsiTakvimi, "Aşı Takvimi", "Sonraki dozu gelen aşılar", Ikonlar.Asilar, Renkler.KartTuruncu);
            SecenekEkle(RaporTuru.HastaGecmisi, "Hasta Geçmişi", "Bir hastanın muayene ve aşıları", Ikonlar.Gecmis, Renkler.KartMor);

            _dtBaslangic = TarihKutusu();
            _dtBitis = TarihKutusu();
            var btnBugun = KucukDugme("Bugün", () => AralikAyarla(DateTime.Today, DateTime.Today));
            var btnHafta = KucukDugme("Bu hafta", () =>
            {
                DateTime pazartesi = DateTime.Today.AddDays(-(((int)DateTime.Today.DayOfWeek + 6) % 7));
                AralikAyarla(pazartesi, pazartesi.AddDays(6));
            });
            var btnAy = KucukDugme("Bu ay", () =>
            {
                var ilkGun = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                AralikAyarla(ilkGun, ilkGun.AddMonths(1).AddDays(-1));
            });

            _lkpHasta = new LookUpEdit();
            _lkpHasta.Properties.DisplayMember = "Gorunen";
            _lkpHasta.Properties.ValueMember = "Id";
            _lkpHasta.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Gorunen", "Hasta"));
            _lkpHasta.Properties.ShowHeader = false;
            _lkpHasta.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoFilter;
            _lkpHasta.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            _lkpHasta.Properties.NullText = "";
            _lkpHasta.Properties.NullValuePrompt = "Hasta veya sahip adı yazın";
            _lkpHasta.Properties.AutoHeight = false;
            _lkpHasta.Height = this.Olcekle(36);
            _lkpHasta.EditValueChanged += (_, _) => RaporuOlustur();

            var lblBaslangic = AlanEtiketi("Başlangıç");
            var lblBitis = AlanEtiketi("Bitiş");
            var lblHasta = AlanEtiketi("Hasta");

            var btnOlustur = new SimpleButton { Text = "Raporu Oluştur", Height = this.Olcekle(40) };
            btnOlustur.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            btnOlustur.Appearance.Font = new Font("Segoe UI Semibold", 10F);
            btnOlustur.Appearance.Options.UseBackColor = true;
            btnOlustur.Appearance.Options.UseFont = true;
            btnOlustur.Click += (_, _) => RaporuOlustur();

            _tarihKontrolleri = new Control[] { lblBaslangic, _dtBaslangic, lblBitis, _dtBitis, btnBugun, btnHafta, btnAy };
            _hastaKontrolleri = new Control[] { lblHasta, _lkpHasta };
            _ayarlar.Controls.AddRange(_tarihKontrolleri);
            _ayarlar.Controls.AddRange(_hastaKontrolleri);
            _ayarlar.Controls.Add(btnOlustur);
            _ayarlar.Layout += (_, _) => AyarlariDiz(btnOlustur);

            var ayarKarti = new KartPanel("Rapor seçin", _ayarlar);

            // ---------- Sağ: önizleme ----------
            _onizleme = new DocumentViewer { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None };
            // Pencere boyutu değişince sayfa yine önizleme genişliğine sığsın
            _onizleme.SizeChanged += (_, _) => SayfaGenisliginiSigdir();

            var aracCubugu = new Panel { Dock = DockStyle.Top, Height = this.Olcekle(48), BackColor = Color.Transparent };
            _btnYazdir = AracDugmesi("Yazdır", Ikonlar.Yazdir);
            _btnYazdir.Click += (_, _) => Yazdir();
            _btnExcel = AracDugmesi("Excel", Ikonlar.Excel);
            _btnExcel.Click += (_, _) => DisaAktar(pdf: false);
            var lblIpucu = new LabelControl { Text = "Yakınlaştırmak için Ctrl + fare tekerleği", Location = new Point(0, this.Olcekle(10)) };
            lblIpucu.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            aracCubugu.Controls.AddRange(new Control[] { lblIpucu, _btnYazdir, _btnExcel });
            aracCubugu.Resize += (_, _) =>
            {
                _btnExcel.Location = new Point(aracCubugu.Width - _btnExcel.Width, 0);
                _btnYazdir.Location = new Point(_btnExcel.Left - _btnYazdir.Width - this.Olcekle(8), 0);
            };

            var onizlemeIcerik = new Panel { BackColor = Color.Transparent };
            onizlemeIcerik.Controls.Add(_onizleme);
            onizlemeIcerik.Controls.Add(aracCubugu);
            _onizlemeKarti = new KartPanel("Önizleme", onizlemeIcerik);

            // ---------- Yerleşim ----------
            var tablo = new TablePanel { Dock = DockStyle.Fill };
            tablo.Columns.AddRange(new[]
            {
                new TablePanelColumn(TablePanelEntityStyle.Absolute, this.Olcekle(300)),
                new TablePanelColumn(TablePanelEntityStyle.Relative, 1F),
            });
            tablo.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 1F));
            tablo.Controls.AddRange(new Control[] { ayarKarti, _onizlemeKarti });
            tablo.SetCell(ayarKarti, 0, 0);
            tablo.SetCell(_onizlemeKarti, 0, 1);

            Controls.Add(tablo);
            Controls.Add(baslik);

            TurSec(RaporTuru.Randevu, olustur: false);
        }

        /// <summary>Sayfa her açıldığında hasta listesi tazelenir ve seçili rapor yeniden oluşturulur.</summary>
        public override void Yenile()
        {
            try
            {
                _lkpHasta.Properties.DataSource = new HayvanServisi().Listele()
                    .Select(h => new { h.Id, Gorunen = $"{h.Ad} ({h.Tur.Ad}) · {h.Musteri.AdSoyad}" })
                    .ToList();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hasta listesi yüklenemedi.\n\nAyrıntı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            RaporuOlustur();
        }

        // ================= Rapor oluşturma =================

        /// <summary>Seçilen türe göre raporu oluşturur ve önizlemede gösterir.</summary>
        private void RaporuOlustur()
        {
            try
            {
                BaseRapor? yeniRapor = RaporHazirla();
                _rapor?.Dispose();
                _rapor = yeniRapor;

                if (_rapor != null)
                {
                    _rapor.CreateDocument();
                    _onizleme.DocumentSource = _rapor;
                    SayfaGenisliginiSigdir();
                    _onizlemeKarti.Aciklama = $"{_rapor.Pages.Count} sayfa";
                }
                else
                {
                    _onizleme.DocumentSource = null;
                    _onizlemeKarti.Aciklama = "";
                }
            }
            catch (DogrulamaException ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Rapor oluşturulamadı.\n\nAyrıntı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            bool raporVar = _rapor != null;
            _btnPdf.Enabled = _btnExcel.Enabled = _btnYazdir.Enabled = raporVar;
        }

        /// <summary>Önizlemedeki sayfayı, tablonun sağı kesilmeyecek şekilde genişliğe sığdırır.</summary>
        private void SayfaGenisliginiSigdir()
        {
            if (_rapor != null && _onizleme.Width > 0)
                _onizleme.ExecCommand(PrintingSystemCommand.ZoomToPageWidth);
        }

        /// <summary>
        /// Rapor türüne göre veriyi Business katmanından alır ve uygun rapor nesnesini oluşturur.
        /// Dönüş tipi BaseRapor: önizleme, yazdırma ve dışa aktarma hangi rapor olursa olsun aynı çalışır (polimorfizm).
        /// </summary>
        private BaseRapor? RaporHazirla()
        {
            if (_seciliTur == RaporTuru.HastaGecmisi)
            {
                if (_lkpHasta.EditValue is not int hayvanId) return null;   // henüz hasta seçilmedi
                var hayvan = new HayvanServisi().IliskileriyleGetir(hayvanId)
                    ?? throw new DogrulamaException("Hasta bulunamadı.");
                return new HastaGecmisiRaporu(hayvan,
                    new MuayeneServisi().HayvanGecmisi(hayvanId),
                    new AsiServisi().HayvaninAsilari(hayvanId));
            }

            if (_dtBaslangic.EditValue is not DateTime bas || _dtBitis.EditValue is not DateTime bit)
                throw new DogrulamaException("Lütfen başlangıç ve bitiş tarihlerini seçiniz.");
            if (bit.Date < bas.Date)
                throw new DogrulamaException("Bitiş tarihi, başlangıç tarihinden önce olamaz.");

            DateTime baslangic = bas.Date, bitisHaric = bit.Date.AddDays(1);   // bitiş günü dahil
            return _seciliTur switch
            {
                RaporTuru.Randevu => new RandevuRaporu(new RandevuServisi().TarihAraligindaListele(baslangic, bitisHaric), bas, bit),
                RaporTuru.Gelir => new GelirRaporu(new MuayeneServisi().TarihAraligindaListele(baslangic, bitisHaric), bas, bit),
                RaporTuru.AsiTakvimi => new AsiTakvimiRaporu(new AsiServisi().SonrakiDozAraligi(baslangic, bitisHaric), bas, bit),
                _ => null,
            };
        }

        private void TurSec(RaporTuru tur, bool olustur = true)
        {
            _seciliTur = tur;
            foreach (var (t, secenek) in _secenekler)
                secenek.Secili = t == tur;

            bool hasta = tur == RaporTuru.HastaGecmisi;
            foreach (Control c in _tarihKontrolleri) c.Visible = !hasta;
            foreach (Control c in _hastaKontrolleri) c.Visible = hasta;

            // Her rapor için mantıklı varsayılan tarih aralığı.
            DateTime bugun = DateTime.Today;
            if (tur == RaporTuru.Randevu)
                AralikAyarla(bugun, bugun.AddDays(6), olustur: false);
            else if (tur == RaporTuru.Gelir)
                AralikAyarla(new DateTime(bugun.Year, bugun.Month, 1), bugun, olustur: false);
            else if (tur == RaporTuru.AsiTakvimi)
                AralikAyarla(bugun.AddDays(-30), bugun.AddDays(30), olustur: false);

            _ayarlar.PerformLayout();
            if (olustur) RaporuOlustur();
        }

        private void AralikAyarla(DateTime baslangic, DateTime bitis, bool olustur = true)
        {
            _dtBaslangic.EditValue = baslangic;
            _dtBitis.EditValue = bitis;
            if (olustur) RaporuOlustur();
        }

        // ================= Yazdırma ve dışa aktarma =================

        private void Yazdir()
        {
            if (_rapor == null) return;
            using var yazdirmaAraci = new ReportPrintTool(_rapor);
            yazdirmaAraci.PrintDialog();
        }

        private void DisaAktar(bool pdf)
        {
            if (_rapor == null) return;

            using var dialog = new SaveFileDialog
            {
                Filter = pdf ? "PDF dosyası (*.pdf)|*.pdf" : "Excel dosyası (*.xlsx)|*.xlsx",
                FileName = $"{_rapor.DisplayName} {DateTime.Now:yyyy-MM-dd}",
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                if (pdf)
                    _rapor.ExportToPdf(dialog.FileName);
                else
                    _rapor.ExportToXlsx(dialog.FileName, new XlsxExportOptions { SheetName = "Rapor" });

                var cevap = XtraMessageBox.Show("Dosya kaydedildi. Şimdi açılsın mı?", "Bilgi",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (cevap == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Dosya kaydedilemedi. Dosya başka bir programda açık olabilir.\n\nAyrıntı: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= Yerleşim ve yardımcılar =================

        /// <summary>Sol paneldeki kontrolleri yukarıdan aşağıya dizer.</summary>
        private void AyarlariDiz(Control btnOlustur)
        {
            int w = _ayarlar.Width, y = 0, bosluk = this.Olcekle(8);

            foreach (RaporSecenegi secenek in _secenekler.Values)
            {
                secenek.SetBounds(0, y, w, secenek.Height);
                y = secenek.Bottom + bosluk;
            }
            y += this.Olcekle(12);

            void Yerlestir(Control c, int yukseklik = -1)
            {
                c.SetBounds(0, y, w, yukseklik < 0 ? c.Height : yukseklik);
                y = c.Bottom + this.Olcekle(4);
            }

            if (_seciliTur == RaporTuru.HastaGecmisi)
            {
                Yerlestir(_hastaKontrolleri[0]);
                Yerlestir(_lkpHasta);
            }
            else
            {
                // Başlangıç ve bitiş yan yana.
                int yarim = (w - bosluk) / 2;
                _tarihKontrolleri[0].SetBounds(0, y, yarim, _tarihKontrolleri[0].Height);
                _tarihKontrolleri[2].SetBounds(yarim + bosluk, y, yarim, _tarihKontrolleri[2].Height);
                y = _tarihKontrolleri[0].Bottom + this.Olcekle(4);
                _dtBaslangic.SetBounds(0, y, yarim, _dtBaslangic.Height);
                _dtBitis.SetBounds(yarim + bosluk, y, yarim, _dtBitis.Height);
                y = _dtBaslangic.Bottom + bosluk;

                // Hızlı seçim düğmeleri: Bugün / Bu hafta / Bu ay
                int ucte = (w - 2 * bosluk) / 3;
                for (int i = 0; i < 3; i++)
                    _tarihKontrolleri[4 + i].SetBounds(i * (ucte + bosluk), y, ucte, _tarihKontrolleri[4 + i].Height);
                y = _tarihKontrolleri[4].Bottom;
            }

            btnOlustur.SetBounds(0, y + this.Olcekle(16), w, btnOlustur.Height);
        }

        private void SecenekEkle(RaporTuru tur, string baslik, string aciklama, SvgImage ikon, Color renk)
        {
            var secenek = new RaporSecenegi(baslik, aciklama, ikon, renk);
            secenek.Click += (_, _) => TurSec(tur);
            _secenekler.Add(tur, secenek);
            _ayarlar.Controls.Add(secenek);
        }

        private DateEdit TarihKutusu()
        {
            var tarih = new DateEdit { Height = this.Olcekle(36) };
            tarih.Properties.AutoHeight = false;
            return tarih;
        }

        private LabelControl AlanEtiketi(string metin)
        {
            var etiket = new LabelControl { Text = metin };
            etiket.Appearance.Font = new Font("Segoe UI Semibold", 9F);
            etiket.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            return etiket;
        }

        private SimpleButton KucukDugme(string metin, Action tiklaninca)
        {
            var dugme = new SimpleButton { Text = metin, Height = this.Olcekle(30) };
            dugme.Click += (_, _) => tiklaninca();
            return dugme;
        }

        private SimpleButton AracDugmesi(string metin, SvgImage ikon)
        {
            var dugme = new SimpleButton { Text = metin, Size = new Size(this.Olcekle(110), this.Olcekle(36)) };
            dugme.ImageOptions.SvgImage = ikon;
            dugme.ImageOptions.SvgImageSize = new Size(16, 16);
            return dugme;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _rapor?.Dispose();
            base.Dispose(disposing);
        }
    }
}
