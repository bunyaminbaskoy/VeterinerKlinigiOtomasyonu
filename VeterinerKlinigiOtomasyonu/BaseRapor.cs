using System.ComponentModel;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using VeterinerKlinigiOtomasyonu.Business;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Rapordaki bir sütun: başlık, verideki alan adı, göreli genişlik ve isteğe bağlı biçim.
    /// Örn. new RaporSutunu("Ücret", "Ucret", 1.2f, "{0:c2}", Sag: true)
    /// </summary>
    public record RaporSutunu(string Baslik, string Alan, float Genislik, string? Bicim = null, bool Sag = false);

    /// <summary>
    /// Bütün raporların ortak atası (DevExpress XtraReport'tan türer).
    /// Ortak kısımlar BİR KEZ burada çizilir:
    ///   - Üst bilgi: klinik adı, rapor başlığı, açıklama, oluşturulma tarihi, hazırlayan
    ///   - Alt bilgi: sayfa numarası
    ///   - Tablo oluşturma: sütun listesinden başlık satırı + veri satırı (zebra renkli)
    /// Alt sınıflar (RandevuRaporu, GelirRaporu...) sadece kendi sütunlarını ve verisini verir.
    /// </summary>
    [DesignerCategory("Code")]
    public abstract class BaseRapor : XtraReport
    {
        /// <summary>A4 dikey sayfada kullanılabilir genişlik (1/100 inç; kenar boşlukları düşülmüş).</summary>
        protected const float SayfaGenisligi = 747f;

        protected const string YaziTipi = "Segoe UI";
        protected static readonly Color MarkaRengi = Renkler.Marka;
        protected static readonly Color SolukYazi = Color.FromArgb(100, 116, 139);
        protected static readonly Color CizgiRengi = Color.FromArgb(226, 232, 231);

        protected ReportHeaderBand RaporBasligi { get; }
        protected PageHeaderBand SayfaUstu { get; }
        protected DetailBand Detay { get; }
        protected ReportFooterBand RaporAltligi { get; }

        /// <summary>Üst bilginin bittiği yer; alt sınıflar ek bilgiyi (örn. hasta kartı) buradan itibaren ekler.</summary>
        protected float BaslikSonuY { get; private set; }

        protected BaseRapor(string baslik, string aciklama)
        {
            PaperKind = DXPaperKind.A4;
            Margins = new DXMargins(40, 40, 40, 40);
            Font = new DXFont(YaziTipi, 9f);
            DisplayName = baslik;   // PDF / Excel dosyasının varsayılan adı

            // Zebra satırlar için stil: tek numaralı satırlar hafif gri.
            StyleSheet.Add(new XRControlStyle { Name = "TekSatir", BackColor = Color.FromArgb(247, 250, 249) });
            StyleSheet.Add(new XRControlStyle { Name = "CiftSatir", BackColor = Color.White });

            RaporBasligi = new ReportHeaderBand();
            SayfaUstu = new PageHeaderBand { HeightF = 0 };
            Detay = new DetailBand { HeightF = 0 };
            RaporAltligi = new ReportFooterBand { HeightF = 0 };
            var sayfaAlti = new PageFooterBand { HeightF = 30 };

            Bands.AddRange(new Band[]
            {
                new TopMarginBand { HeightF = 40 }, RaporBasligi, SayfaUstu, Detay, RaporAltligi,
                sayfaAlti, new BottomMarginBand { HeightF = 40 },
            });

            UstBilgiyiCiz(baslik, aciklama);
            AltBilgiyiCiz(sayfaAlti);
        }

        // ================= Ortak çizimler =================

        private void UstBilgiyiCiz(string baslik, string aciklama)
        {
            RaporBasligi.Controls.Add(Etiket("VetKlinik", 0, 0, 300, 20, 12, kalin: true, renk: MarkaRengi));
            RaporBasligi.Controls.Add(Etiket("Klinik Yönetim Sistemi", 0, 20, 300, 16, 8, renk: SolukYazi));

            string hazirlayan = Oturum.AktifPersonel?.AdSoyad ?? "-";
            RaporBasligi.Controls.Add(Etiket($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}", 400, 0, 347, 18, 8,
                                             renk: SolukYazi, hizalama: TextAlignment.MiddleRight));
            RaporBasligi.Controls.Add(Etiket($"Hazırlayan: {hazirlayan}", 400, 18, 347, 18, 8,
                                             renk: SolukYazi, hizalama: TextAlignment.MiddleRight));

            RaporBasligi.Controls.Add(Etiket(baslik, 0, 48, SayfaGenisligi, 32, 18, kalin: true));
            RaporBasligi.Controls.Add(Etiket(aciklama, 0, 80, SayfaGenisligi, 20, 10, renk: SolukYazi));
            RaporBasligi.Controls.Add(new XRLine
            {
                LocationF = new PointF(0, 104), SizeF = new SizeF(SayfaGenisligi, 4),
                LineWidth = 2, ForeColor = MarkaRengi,
            });

            BaslikSonuY = 118;
            RaporBasligi.HeightF = BaslikSonuY;
        }

        private static void AltBilgiyiCiz(PageFooterBand band)
        {
            band.Controls.Add(new XRLine
            {
                LocationF = new PointF(0, 0), SizeF = new SizeF(SayfaGenisligi, 2), ForeColor = CizgiRengi,
            });
            band.Controls.Add(Etiket("VetKlinik · Klinik Yönetim Sistemi", 0, 6, 400, 18, 8, renk: SolukYazi));
            band.Controls.Add(new XRPageInfo
            {
                PageInfo = PageInfo.NumberOfTotal,
                TextFormatString = "Sayfa {0} / {1}",
                LocationF = new PointF(547, 6), SizeF = new SizeF(200, 18),
                Font = new DXFont(YaziTipi, 8f), ForeColor = SolukYazi,
                TextAlignment = TextAlignment.MiddleRight,
            });
        }

        // ================= Alt sınıfların kullandığı yardımcılar =================

        /// <summary>
        /// Tablo oluşturur: baslikBandi'na turkuaz sütun başlıkları, satirBandi'na veriye bağlı satır.
        /// Satır her kayıt için bir kez tekrarlanır ([Alan] ifadesiyle veriden doldurulur).
        /// </summary>
        protected static void TabloOlustur(Band baslikBandi, Band satirBandi, float baslikY, params RaporSutunu[] sutunlar)
        {
            float toplamOran = sutunlar.Sum(s => s.Genislik);

            var baslikSatiri = new XRTableRow();
            var veriSatiri = new XRTableRow();
            foreach (RaporSutunu sutun in sutunlar)
            {
                float genislik = SayfaGenisligi * sutun.Genislik / toplamOran;
                TextAlignment hizalama = sutun.Sag ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft;

                baslikSatiri.Cells.Add(new XRTableCell
                {
                    Text = sutun.Baslik, WidthF = genislik, TextAlignment = hizalama,
                    Font = new DXFont(YaziTipi, 8.5f, DXFontStyle.Bold), ForeColor = Color.White,
                    Padding = new PaddingInfo(6, 6, 0, 0),
                });

                var hucre = new XRTableCell
                {
                    WidthF = genislik, TextAlignment = hizalama, Padding = new PaddingInfo(6, 6, 0, 0),
                    CanGrow = true, WordWrap = true,
                };
                hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{sutun.Alan}]"));
                if (sutun.Bicim != null) hucre.TextFormatString = sutun.Bicim;
                veriSatiri.Cells.Add(hucre);
            }

            var baslikTablosu = new XRTable
            {
                LocationF = new PointF(0, baslikY), SizeF = new SizeF(SayfaGenisligi, 26),
                BackColor = MarkaRengi,
            };
            baslikTablosu.Rows.Add(baslikSatiri);

            var veriTablosu = new XRTable
            {
                LocationF = new PointF(0, 0), SizeF = new SizeF(SayfaGenisligi, 24),
                Borders = BorderSide.Bottom, BorderColor = CizgiRengi,
                OddStyleName = "TekSatir", EvenStyleName = "CiftSatir",
            };
            veriTablosu.Rows.Add(veriSatiri);

            baslikBandi.Controls.Add(baslikTablosu);
            baslikBandi.HeightF = Math.Max(baslikBandi.HeightF, baslikY + 26);
            satirBandi.Controls.Add(veriTablosu);
            satirBandi.HeightF = 24;
        }

        /// <summary>Ana tabloyu sayfa üstüne (her sayfada tekrarlanır) ve detay bandına yerleştirir.</summary>
        protected void TabloOlustur(params RaporSutunu[] sutunlar) => TabloOlustur(SayfaUstu, Detay, 0, sutunlar);

        /// <summary>Rapor sonuna bir özet satırı ekler (örn. "Toplam 12 randevu").</summary>
        protected void OzetEkle(string metin, bool vurgulu = false)
        {
            float y = RaporAltligi.HeightF + (RaporAltligi.HeightF == 0 ? 12 : 0);
            RaporAltligi.Controls.Add(Etiket(metin, 0, y, SayfaGenisligi, 22, vurgulu ? 11 : 9.5f,
                                             kalin: vurgulu, renk: vurgulu ? MarkaRengi : (Color?)null,
                                             hizalama: TextAlignment.MiddleRight));
            RaporAltligi.HeightF = y + 22;
        }

        /// <summary>Veri yoksa üst bilginin altına bilgi yazısı ekler.</summary>
        protected void BosMesajiEkle(string mesaj)
        {
            RaporBasligi.Controls.Add(Etiket(mesaj, 0, BaslikSonuY, SayfaGenisligi, 40, 10.5f,
                                             renk: SolukYazi, hizalama: TextAlignment.MiddleCenter));
            BaslikSonuY += 48;
            RaporBasligi.HeightF = BaslikSonuY;
        }

        /// <summary>Üst bilginin altına satır ekler; alt sınıflar ek bilgi kutuları için kullanır.</summary>
        protected void BaslikAltinaEkle(XRControl kontrol, float yukseklik)
        {
            kontrol.LocationF = new PointF(kontrol.LocationF.X, BaslikSonuY);
            RaporBasligi.Controls.Add(kontrol);
            BaslikSonuY += yukseklik;
            RaporBasligi.HeightF = BaslikSonuY;
        }

        /// <summary>Kısa yoldan biçimlendirilmiş yazı (XRLabel) oluşturur.</summary>
        protected static XRLabel Etiket(string metin, float x, float y, float genislik, float yukseklik,
                                        float punto = 9, bool kalin = false, Color? renk = null,
                                        TextAlignment hizalama = TextAlignment.MiddleLeft)
        {
            return new XRLabel
            {
                Text = metin,
                LocationF = new PointF(x, y),
                SizeF = new SizeF(genislik, yukseklik),
                Font = new DXFont(YaziTipi, punto, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
                ForeColor = renk ?? Color.FromArgb(30, 41, 59),
                TextAlignment = hizalama,
                // Sağa yaslı yazılarda küçük bir boşluk: önizleme küçültüldüğünde son harf kesilmesin
                Padding = new PaddingInfo(0, hizalama == TextAlignment.MiddleRight ? 6 : 0, 0, 0),
            };
        }
    }
}
