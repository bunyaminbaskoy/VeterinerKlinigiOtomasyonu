using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business.YapayZeka;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Kartın o anki durumu.</summary>
    public enum IlacKartDurumu
    {
        Gizli,
        KontrolEdiliyor,
        Sonuc,
        Hata
    }

    /// <summary>
    /// Muayene formunda "Tedavi" alanının altında beliren ilaç güvenlik kartı.
    ///
    /// Yeşil: sorun yok. Turuncu: dikkat edilmesi gerekenler. Kırmızı: KRİTİK uyarı (örn. kediye parasetamol).
    /// Her uyarıda ilacın adı, ciddiyet rozeti, açıklama ve öneri gösterilir.
    /// Yüksekliği içeriğe göre değişir; form, YukseklikHesapla ile yerleşimi buna göre yapar.
    /// </summary>
    [DesignerCategory("Code")]
    public class IlacKontrolKarti : Control
    {
        private static readonly Font BaslikFont = new("Segoe UI Semibold", 10F);
        private static readonly Font MetinFont = new("Segoe UI", 9F);
        private static readonly Font IlacFont = new("Segoe UI Semibold", 9.5F);
        private static readonly Font RozetFont = new("Segoe UI Semibold", 7.5F);
        private static readonly Font NotFont = new("Segoe UI", 8.25F);

        private readonly MarqueeProgressBarControl _ilerleme;
        private IlacKontrolu? _sonuc;
        private string _hataMesaji = "";

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IlacKartDurumu Durum { get; private set; } = IlacKartDurumu.Gizli;

        /// <summary>Gösterilen son kontrol sonucu (yoksa null).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IlacKontrolu? Sonuc => Durum == IlacKartDurumu.Sonuc ? _sonuc : null;

        /// <summary>Kartın yüksekliği değişti; form yerleşimi yenilemeli.</summary>
        public event EventHandler? IcerikDegisti;

        public IlacKontrolKarti()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;

            _ilerleme = new MarqueeProgressBarControl { Visible = false, Height = this.Olcekle(4) };
            _ilerleme.Properties.ShowTitle = false;
            _ilerleme.Properties.MarqueeAnimationSpeed = 25;
            _ilerleme.Properties.StartColor = Renkler.KartMor;
            _ilerleme.Properties.EndColor = Renkler.Marka;
            _ilerleme.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            Controls.Add(_ilerleme);
            Tema.Degisti += TemaDegisti;
        }

        private void TemaDegisti(object? sender, EventArgs e) => Invalidate();

        // ================= Durum değiştirme =================

        public void Gizle() => DurumAyarla(IlacKartDurumu.Gizli);

        public void KontrolEdiliyorGoster() => DurumAyarla(IlacKartDurumu.KontrolEdiliyor);

        public void SonucGoster(IlacKontrolu sonuc)
        {
            _sonuc = sonuc;
            DurumAyarla(IlacKartDurumu.Sonuc);
        }

        public void HataGoster(string mesaj)
        {
            _hataMesaji = mesaj;
            DurumAyarla(IlacKartDurumu.Hata);
        }

        private void DurumAyarla(IlacKartDurumu durum)
        {
            Durum = durum;
            _ilerleme.Visible = durum == IlacKartDurumu.KontrolEdiliyor;
            Invalidate();
            IcerikDegisti?.Invoke(this, EventArgs.Empty);
        }

        // ================= Renk ve metinler =================

        private Color AnaRenk => Durum switch
        {
            IlacKartDurumu.KontrolEdiliyor => Renkler.KartMor,
            IlacKartDurumu.Hata => Color.FromArgb(120, 120, 130),
            _ => _sonuc?.Durum switch
            {
                IlacRiskDurumu.Tehlikeli => Renkler.Hata,
                IlacRiskDurumu.Dikkat => Renkler.Uyari,
                _ => Renkler.Basarili,
            },
        };

        private string Baslik => Durum switch
        {
            IlacKartDurumu.KontrolEdiliyor => "İlaçlar hastaya göre kontrol ediliyor…",
            IlacKartDurumu.Hata => "İlaç kontrolü yapılamadı",
            _ => _sonuc?.Durum switch
            {
                IlacRiskDurumu.Tehlikeli => "KRİTİK İLAÇ UYARISI",
                IlacRiskDurumu.Dikkat => "İlaç kontrolü: dikkat edilmesi gerekenler var",
                _ => "İlaç kontrolü: sorun bulunmadı",
            },
        };

        private string Aciklama => Durum switch
        {
            IlacKartDurumu.KontrolEdiliyor => "Tür, kilo, yaş, geçmiş tanılar ve ilaç etkileşimleri yapay zeka ile değerlendiriliyor.",
            IlacKartDurumu.Hata => _hataMesaji + " Kayıt engellenmedi.",
            _ => _sonuc?.Ozet ?? "",
        };

        private string? AltNot =>
            Durum == IlacKartDurumu.Sonuc && _sonuc != null && _sonuc.Durum != IlacRiskDurumu.Guvenli
                ? "Karar destek amaçlıdır. Uyarıları değerlendirdiyseniz kaydetmek için tekrar Kaydet'e basın."
                : null;

        private static string SeviyeAdi(UyariSeviyesi s) => s switch
        {
            UyariSeviyesi.Kritik => "KRİTİK",
            UyariSeviyesi.Dikkat => "DİKKAT",
            _ => "BİLGİ",
        };

        private static Color SeviyeRengi(UyariSeviyesi s) => s switch
        {
            UyariSeviyesi.Kritik => Renkler.Hata,
            UyariSeviyesi.Dikkat => Renkler.Uyari,
            _ => Renkler.KartMavi,
        };

        // ================= Ölçü =================

        private int Ic => this.Olcekle(14);                    // iç kenar boşluğu
        private int MetinSolu => this.Olcekle(52);             // ikon rozetinin sağı
        private int Olc(string metin, Font font, int genislik) => Cizim.SarMetinOlc(this, metin, font, genislik).Height;

        /// <summary>Verilen genişlikte kartın kaplayacağı yükseklik. Gizliyse 0.</summary>
        public int YukseklikHesapla(int genislik)
        {
            if (Durum == IlacKartDurumu.Gizli) return 0;
            int metinGenisligi = genislik - MetinSolu - Ic;

            int y = Ic + this.Olcekle(22);                                       // başlık
            if (Aciklama.Length > 0) y += this.Olcekle(2) + Olc(Aciklama, MetinFont, metinGenisligi);

            if (Durum == IlacKartDurumu.Sonuc && _sonuc != null)
                foreach (IlacUyarisi u in _sonuc.Uyarilar)
                    y += UyariYuksekligi(u, metinGenisligi) + this.Olcekle(8);

            if (AltNot is string not) y += this.Olcekle(8) + Olc(not, NotFont, metinGenisligi);
            if (Durum == IlacKartDurumu.KontrolEdiliyor) y += this.Olcekle(10);
            return y + Ic;
        }

        private int UyariYuksekligi(IlacUyarisi u, int genislik)
        {
            int icGenislik = genislik - this.Olcekle(24);
            int h = this.Olcekle(10) + this.Olcekle(22);                         // ilaç adı + rozet satırı
            h += Olc(u.Aciklama, MetinFont, icGenislik);
            if (!string.IsNullOrWhiteSpace(u.Oneri)) h += this.Olcekle(4) + Olc("Öneri: " + u.Oneri, MetinFont, icGenislik);
            return h + this.Olcekle(10);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            int yaricap = this.Olcekle(12);
            _ilerleme.Bounds = new Rectangle(yaricap, Height - this.Olcekle(12), Width - 2 * yaricap, this.Olcekle(4));
        }

        // ================= Çizim =================

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Durum == IlacKartDurumu.Gizli) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color renk = AnaRenk;
            Color yazi = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
            Color soluk = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);
            var kart = new Rectangle(0, 0, Width - 1, Height - 1);
            int yaricap = this.Olcekle(12);

            // Renkli, yarı saydam zemin + aynı renkte kenarlık; kritikte kenarlık kalın.
            bool kritik = Durum == IlacKartDurumu.Sonuc && _sonuc?.Durum == IlacRiskDurumu.Tehlikeli;
            using (var firca = new SolidBrush(Color.FromArgb(Tema.KoyuMu ? 40 : (kritik ? 26 : 18), renk)))
                g.YuvarlakDoldur(firca, kart, yaricap);
            using (var kalem = new Pen(Color.FromArgb(kritik ? 230 : 130, renk), kritik ? this.Olcekle(2) : 1))
                g.YuvarlakCiz(kalem, kart, yaricap);

            // Sol üstte ikon rozeti (ilaç kapsülü)
            int rozet = this.Olcekle(28);
            var rozetAlani = new Rectangle(Ic, Ic, rozet, rozet);
            using (var firca = new SolidBrush(renk)) g.FillEllipse(firca, rozetAlani);
            using (Image ikon = Cizim.IkonuBoya(Durum == IlacKartDurumu.KontrolEdiliyor ? Ikonlar.YapayZeka : Ikonlar.Ilac,
                                                this.Olcekle(16), Color.White))
                g.DrawImage(ikon, rozetAlani.X + (rozet - ikon.Width) / 2, rozetAlani.Y + (rozet - ikon.Height) / 2);

            int x = MetinSolu;
            int genislik = Width - MetinSolu - Ic;
            Color baslikRengi = Tema.KoyuMu ? ControlPaint.Light(renk, 0.5f) : ControlPaint.Dark(renk, 0.1f);
            TextRenderer.DrawText(g, Baslik, BaslikFont, new Rectangle(x, Ic, genislik, this.Olcekle(22)), baslikRengi,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            int y = Ic + this.Olcekle(22);
            if (Aciklama.Length > 0)
            {
                y += this.Olcekle(2);
                int h = Olc(Aciklama, MetinFont, genislik);
                g.SarMetinCiz(Aciklama, MetinFont, new Rectangle(x, y, genislik, h), yazi);
                y += h;
            }

            if (Durum == IlacKartDurumu.Sonuc && _sonuc != null)
                foreach (IlacUyarisi u in _sonuc.Uyarilar)
                {
                    y += this.Olcekle(8);
                    int h = UyariYuksekligi(u, genislik);
                    UyariCiz(g, u, new Rectangle(x, y, genislik, h), yazi, soluk);
                    y += h;
                }

            if (AltNot is string not)
            {
                y += this.Olcekle(8);
                g.SarMetinCiz(not, NotFont, new Rectangle(x, y, genislik, Olc(not, NotFont, genislik)), soluk);
            }
        }

        /// <summary>Tek uyarı kutusu: beyaz/koyu zemin, solda seviye renginde çizgi, ilaç adı + rozet, açıklama, öneri.</summary>
        private void UyariCiz(Graphics g, IlacUyarisi u, Rectangle alan, Color yazi, Color soluk)
        {
            Color renk = SeviyeRengi(u.Seviye);
            int yaricap = this.Olcekle(8);
            using (var firca = new SolidBrush(Tema.KoyuMu ? Color.FromArgb(40, 40, 46) : Color.White))
                g.YuvarlakDoldur(firca, alan, yaricap);
            using (var kalem = new Pen(renk, this.Olcekle(3)))
                g.DrawLine(kalem, alan.X + this.Olcekle(2), alan.Y + this.Olcekle(8), alan.X + this.Olcekle(2), alan.Bottom - this.Olcekle(8));

            int x = alan.X + this.Olcekle(14);
            int genislik = alan.Width - this.Olcekle(24);
            int y = alan.Y + this.Olcekle(10);

            // İlaç adı ve sağında seviye rozeti
            Size ad = TextRenderer.MeasureText(g, u.Ilac, IlacFont, Size.Empty, TextFormatFlags.NoPadding);
            int adGenisligi = Math.Min(ad.Width, genislik - this.Olcekle(70));
            TextRenderer.DrawText(g, u.Ilac, IlacFont, new Rectangle(x, y, adGenisligi, this.Olcekle(20)), yazi,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

            string seviye = SeviyeAdi(u.Seviye);
            Size rs = TextRenderer.MeasureText(g, seviye, RozetFont, Size.Empty, TextFormatFlags.NoPadding);
            var rozet = new Rectangle(x + adGenisligi + this.Olcekle(8), y + this.Olcekle(1), rs.Width + this.Olcekle(14), this.Olcekle(18));
            using (var firca = new SolidBrush(renk)) g.YuvarlakDoldur(firca, rozet, this.Olcekle(9));
            TextRenderer.DrawText(g, seviye, RozetFont, rozet, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            y += this.Olcekle(22);

            int h = Olc(u.Aciklama, MetinFont, genislik);
            g.SarMetinCiz(u.Aciklama, MetinFont, new Rectangle(x, y, genislik, h), yazi);
            y += h;

            if (!string.IsNullOrWhiteSpace(u.Oneri))
            {
                y += this.Olcekle(4);
                string oneri = "Öneri: " + u.Oneri;
                g.SarMetinCiz(oneri, MetinFont, new Rectangle(x, y, genislik, Olc(oneri, MetinFont, genislik)),
                    Tema.KoyuMu ? ControlPaint.Light(Renkler.Marka, 0.4f) : Renkler.MarkaKoyu);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Tema.Degisti -= TemaDegisti;
            base.Dispose(disposing);
        }
    }
}
