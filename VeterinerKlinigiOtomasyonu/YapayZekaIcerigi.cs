using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.LookAndFeel;
using VeterinerKlinigiOtomasyonu.Business.YapayZeka;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Yapay zeka cevabının bir bölümü (başlık, paragraf, madde listesi, uyarı kutusu, tanı kartı).
    ///
    /// abstract + çok biçimlilik: YapayZekaIcerigi bütün blokları YzBlok olarak tutar;
    /// her blok kendi yüksekliğini nasıl ölçeceğini (Olc) ve kendini nasıl çizeceğini (Ciz) bilir.
    /// Yeni bir bölüm türü eklemek için sadece yeni bir alt sınıf yazmak yeterlidir.
    /// </summary>
    public abstract class YzBlok
    {
        /// <summary>Blok çizildiği yer (tıklama için saklanır).</summary>
        public Rectangle Alan { get; internal set; }

        /// <summary>Verilen genişlikte bloğun kaplayacağı yükseklik.</summary>
        public abstract int Olc(Control c, int genislik);

        public abstract void Ciz(Graphics g, Control c, Rectangle alan);

        protected static Color Yazi => LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
        protected static Color Soluk => LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);

        protected static int MetinYuksekligi(Control c, string metin, Font font, int genislik) =>
            Cizim.SarMetinOlc(c, metin, font, genislik).Height;
    }

    /// <summary>Küçük, büyük harfli bölüm başlığı ("OLASI TANILAR").</summary>
    public sealed class BaslikBlok : YzBlok
    {
        private static readonly Font Font = new("Segoe UI Semibold", 8.5F);
        private readonly string _metin;
        private readonly Color? _renk;

        public BaslikBlok(string metin, Color? renk = null)
        {
            _metin = metin.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
            _renk = renk;
        }

        public override int Olc(Control c, int genislik) => c.Olcekle(22);

        public override void Ciz(Graphics g, Control c, Rectangle alan) =>
            TextRenderer.DrawText(g, _metin, Font, alan, _renk ?? Soluk, TextFormatFlags.Left | TextFormatFlags.Bottom);
    }

    /// <summary>Düz paragraf. Vurgulu ise biraz daha büyük yazılır (özet cümlesi).</summary>
    public sealed class ParagrafBlok : YzBlok
    {
        private readonly string _metin;
        private readonly Font _font;

        public ParagrafBlok(string metin, bool vurgulu = false)
        {
            _metin = metin;
            _font = new Font("Segoe UI", vurgulu ? 10.5F : 9.75F);
        }

        public override int Olc(Control c, int genislik) => MetinYuksekligi(c, _metin, _font, genislik);

        public override void Ciz(Graphics g, Control c, Rectangle alan) => g.SarMetinCiz(_metin, _font, alan, Yazi);
    }

    /// <summary>Renkli noktalı madde listesi.</summary>
    public sealed class MaddeBlok : YzBlok
    {
        private static readonly Font Font = new("Segoe UI", 9.75F);
        private readonly IReadOnlyList<string> _maddeler;
        private readonly Color _nokta;

        public MaddeBlok(IReadOnlyList<string> maddeler, Color nokta)
        {
            _maddeler = maddeler;
            _nokta = nokta;
        }

        public override int Olc(Control c, int genislik)
        {
            int girinti = c.Olcekle(18), bosluk = c.Olcekle(6);
            return _maddeler.Sum(m => MetinYuksekligi(c, m, Font, genislik - girinti) + bosluk);
        }

        public override void Ciz(Graphics g, Control c, Rectangle alan)
        {
            int girinti = c.Olcekle(18), bosluk = c.Olcekle(6), nokta = c.Olcekle(6);
            int y = alan.Y;
            using var firca = new SolidBrush(_nokta);
            foreach (string m in _maddeler)
            {
                int h = MetinYuksekligi(c, m, Font, alan.Width - girinti);
                g.FillEllipse(firca, alan.X + c.Olcekle(3), y + c.Olcekle(7), nokta, nokta);
                g.SarMetinCiz(m, Font, new Rectangle(alan.X + girinti, y, alan.Width - girinti, h), Yazi);
                y += h + bosluk;
            }
        }
    }

    /// <summary>Kırmızı/turuncu tonlu, solunda kalın çizgi olan uyarı kutusu.</summary>
    public sealed class UyariBlok : YzBlok
    {
        private static readonly Font Font = new("Segoe UI Semibold", 9.5F);
        private readonly IReadOnlyList<string> _maddeler;
        private readonly Color _renk;

        public UyariBlok(IReadOnlyList<string> maddeler, Color renk)
        {
            _maddeler = maddeler;
            _renk = renk;
        }

        private int IcGenislik(Control c, int genislik) => genislik - c.Olcekle(30);

        public override int Olc(Control c, int genislik) =>
            c.Olcekle(20) + _maddeler.Sum(m => MetinYuksekligi(c, "⚠  " + m, Font, IcGenislik(c, genislik)) + c.Olcekle(6)) - c.Olcekle(6);

        public override void Ciz(Graphics g, Control c, Rectangle alan)
        {
            using (var firca = new SolidBrush(Color.FromArgb(Tema.KoyuMu ? 45 : 22, _renk)))
                g.YuvarlakDoldur(firca, alan, c.Olcekle(10));
            using (var kalem = new Pen(_renk, c.Olcekle(3)))
                g.DrawLine(kalem, alan.X + c.Olcekle(2), alan.Y + c.Olcekle(8), alan.X + c.Olcekle(2), alan.Bottom - c.Olcekle(8));

            int y = alan.Y + c.Olcekle(10);
            int genislik = IcGenislik(c, alan.Width);
            Color yazi = Tema.KoyuMu ? ControlPaint.Light(_renk, 0.6f) : ControlPaint.Dark(_renk, 0.15f);
            foreach (string m in _maddeler)
            {
                string metin = "⚠  " + m;
                int h = MetinYuksekligi(c, metin, Font, genislik);
                g.SarMetinCiz(metin, Font, new Rectangle(alan.X + c.Olcekle(16), y, genislik, h), yazi);
                y += h + c.Olcekle(6);
            }
        }
    }

    /// <summary>
    /// Olası tanı kartı: tanı adı, olasılık rozeti (Yüksek / Orta / Düşük) ve gerekçe.
    /// Tıklanabilir: seçili kart kalın turkuaz kenarlıkla gösterilir ve "Forma Aktar"da kullanılır.
    /// </summary>
    public sealed class TaniBlok : YzBlok
    {
        private static readonly Font AdFont = new("Segoe UI Semibold", 10.5F);
        private static readonly Font RozetFont = new("Segoe UI Semibold", 8F);
        private static readonly Font GerekceFont = new("Segoe UI", 9F);

        public TaniOnerisi Tani { get; }
        public bool Secili { get; set; }

        public TaniBlok(TaniOnerisi tani) => Tani = tani;

        private Color RozetRengi => Tani.Olasilik switch
        {
            "Yüksek" => Renkler.Hata,
            "Orta" => Renkler.Uyari,
            _ => Renkler.KartMavi,
        };

        private int RozetGenisligi(Control c) => TextRenderer.MeasureText(Tani.Olasilik, RozetFont).Width + c.Olcekle(14);

        public override int Olc(Control c, int genislik)
        {
            int ic = genislik - c.Olcekle(28);
            return c.Olcekle(12) + MetinYuksekligi(c, Tani.Tani, AdFont, ic - RozetGenisligi(c) - c.Olcekle(8))
                   + c.Olcekle(4) + MetinYuksekligi(c, Tani.Gerekce, GerekceFont, ic) + c.Olcekle(12);
        }

        public override void Ciz(Graphics g, Control c, Rectangle alan)
        {
            int r = c.Olcekle(10);
            using (var zemin = new SolidBrush(Secili ? Color.FromArgb(Tema.KoyuMu ? 40 : 20, Renkler.Marka) : Renkler.IcerikKarti))
                g.YuvarlakDoldur(zemin, alan, r);
            using (var kenar = new Pen(Secili ? Renkler.Marka : Renkler.IcerikKartiKenar, Secili ? c.Olcekle(2) : 1))
                g.YuvarlakCiz(kenar, alan, r);

            int x = alan.X + c.Olcekle(14), ic = alan.Width - c.Olcekle(28);
            int rozetGenisligi = RozetGenisligi(c);
            var rozet = new Rectangle(alan.Right - c.Olcekle(14) - rozetGenisligi, alan.Y + c.Olcekle(12), rozetGenisligi, c.Olcekle(20));
            using (var firca = new SolidBrush(Color.FromArgb(Tema.KoyuMu ? 70 : 30, RozetRengi)))
                g.YuvarlakDoldur(firca, rozet, rozet.Height / 2);
            TextRenderer.DrawText(g, Tani.Olasilik, RozetFont, rozet, Tema.KoyuMu ? ControlPaint.Light(RozetRengi, 0.5f) : RozetRengi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            int adGenisligi = ic - rozetGenisligi - c.Olcekle(8);
            int adH = MetinYuksekligi(c, Tani.Tani, AdFont, adGenisligi);
            g.SarMetinCiz(Tani.Tani, AdFont, new Rectangle(x, alan.Y + c.Olcekle(12), adGenisligi, adH), Yazi);
            int gy = alan.Y + c.Olcekle(12) + adH + c.Olcekle(4);
            g.SarMetinCiz(Tani.Gerekce, GerekceFont, new Rectangle(x, gy, ic, alan.Bottom - gy), Soluk);
        }
    }

    /// <summary>
    /// Yapay zeka cevabını bloklar halinde alt alta çizen kontrol.
    /// Yüksekliğini içeriğe göre kendisi ayarlar; kaydırılabilir bir kabın içine konur.
    /// </summary>
    [DesignerCategory("Code")]
    public class YapayZekaIcerigi : Control
    {
        private readonly List<YzBlok> _bloklar = new();

        /// <summary>Bir tanı kartına tıklanınca tetiklenir.</summary>
        public event Action<TaniBlok>? TaniSecildi;

        public YapayZekaIcerigi()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public IReadOnlyList<YzBlok> Bloklar => _bloklar;

        public void Goster(IEnumerable<YzBlok> bloklar)
        {
            _bloklar.Clear();
            _bloklar.AddRange(bloklar);
            YuksekligiAyarla();
            Invalidate();
        }

        /// <summary>Blokları üst üste dizer ve kontrolün yüksekliğini içeriğe eşitler.</summary>
        private void YuksekligiAyarla()
        {
            int y = 0;
            foreach (YzBlok b in _bloklar)
            {
                int bosluk = b is BaslikBlok ? Olcekle(14) : Olcekle(8);
                if (y > 0) y += bosluk;
                int h = b.Olc(this, Width);
                b.Alan = new Rectangle(0, y, Width - 1, h);
                y += h;
            }
            int yeni = y + Olcekle(8);
            if (Height != yeni) Height = yeni;
        }

        private int Olcekle(int d) => Cizim.Olcekle(this, d);

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (_bloklar.Count > 0 && _sonGenislik != Width)
            {
                _sonGenislik = Width;
                YuksekligiAyarla();
            }
        }
        private int _sonGenislik;

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            foreach (YzBlok b in _bloklar)
                if (b.Alan.IntersectsWith(e.ClipRectangle))
                    b.Ciz(e.Graphics, this, b.Alan);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Cursor = _bloklar.OfType<TaniBlok>().Any(b => b.Alan.Contains(e.Location)) ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            TaniBlok? tiklanan = _bloklar.OfType<TaniBlok>().FirstOrDefault(b => b.Alan.Contains(e.Location));
            if (tiklanan == null) return;
            foreach (TaniBlok b in _bloklar.OfType<TaniBlok>()) b.Secili = b == tiklanan;
            Invalidate();
            TaniSecildi?.Invoke(tiklanan);
        }
    }
}
