using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Koyu turkuaz sol menü:
    ///  - Üstte logo ve uygulama adı
    ///  - Ortada menü öğeleri (MenuButonu); gruplar arasında ince ayırıcı çizgi veya küçük bölüm başlığı
    ///  - Altta giriş yapan kişinin profil kartı ve yanında küçük ikon düğmeleri (şifre, çıkış)
    /// Öğeler koddan BolumEkle / OgeEkle / ProfilDugmesiEkle metotlarıyla eklenir.
    /// </summary>
    public class YanMenu : Control
    {
        private const int UstAlanYuksekligi = 88;
        private const int ProfilYuksekligi = 76;

        // Üst bölüm: bölüm başlıkları (string) ve menü öğeleri (MenuButonu) sırayla tutulur.
        private readonly List<object> _ustOgeler = new();
        private readonly List<IkonDugmesi> _profilDugmeleri = new();
        private readonly Dictionary<string, int> _bolumKonumlari = new();
        private readonly Image _logoIkonu;

        private string _adSoyad = "";
        private string _rol = "";

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AdSoyad
        {
            get => _adSoyad;
            set { _adSoyad = value; Invalidate(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Rol
        {
            get => _rol;
            set { _rol = value; Invalidate(); }
        }

        public YanMenu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Renkler.MenuArkaPlan;
            Font = new Font("Segoe UI", 10F);
            Width = this.Olcekle(256);
            _logoIkonu = Cizim.IkonuBoya(Ikonlar.Hayvanlar, this.Olcekle(24), Color.White);
        }

        public void BolumEkle(string baslik)
        {
            _ustOgeler.Add(baslik.ToUpper(new CultureInfo("tr-TR")));
            PerformLayout();
        }

        /// <summary>Menü grupları arasına ince bir ayırıcı çizgi koyar (başlıksız, sade).</summary>
        public void AyiriciEkle()
        {
            _ustOgeler.Add(Ayirici);
            PerformLayout();
        }

        private static readonly object Ayirici = new();
        private readonly List<int> _ayiriciKonumlari = new();

        /// <summary>Menüye öğe ekler. "tiklaninca": öğeye tıklanınca çalışacak metot.</summary>
        public MenuButonu OgeEkle(string metin, SvgImage ikon, Action tiklaninca)
        {
            MenuButonu oge = ButonOlustur(metin, ikon, tiklaninca);
            _ustOgeler.Add(oge);
            PerformLayout();
            return oge;
        }

        /// <summary>Profil kartının sağına küçük ikon düğmesi ekler (örn. Oturumu Kapat).</summary>
        public void ProfilDugmesiEkle(SvgImage ikon, string ipucu, Action tiklaninca)
        {
            var dugme = new IkonDugmesi(ikon, ipucu);
            dugme.Click += (_, _) => tiklaninca();
            _profilDugmeleri.Add(dugme);
            Controls.Add(dugme);
            PerformLayout();
        }

        /// <summary>Verilen öğeyi seçili yapar, diğerlerinin seçimini kaldırır.</summary>
        public void Sec(MenuButonu secilen)
        {
            foreach (MenuButonu oge in _ustOgeler.OfType<MenuButonu>())
                oge.Secili = oge == secilen;
        }

        private MenuButonu ButonOlustur(string metin, SvgImage ikon, Action tiklaninca)
        {
            var oge = new MenuButonu(metin, ikon);
            oge.Click += (_, _) => tiklaninca();
            Controls.Add(oge);
            return oge;
        }

        /// <summary>Öğelerin yerlerini hesaplar (pencere boyutu değişince de çalışır).</summary>
        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            _bolumKonumlari.Clear();
            _ayiriciKonumlari.Clear();

            int y = this.Olcekle(UstAlanYuksekligi);
            foreach (object oge in _ustOgeler)
            {
                if (ReferenceEquals(oge, Ayirici))
                {
                    _ayiriciKonumlari.Add(y + this.Olcekle(10));
                    y += this.Olcekle(21);
                }
                else if (oge is string bolum)
                {
                    y += this.Olcekle(10);
                    _bolumKonumlari[bolum] = y;
                    y += this.Olcekle(24);
                }
                else if (oge is MenuButonu buton)
                {
                    buton.SetBounds(0, y, Width, buton.Height);
                    y += buton.Height;
                }
            }

            // Profil düğmeleri: profil kartının sağında, dikeyde ortalı
            int profilUst = Height - this.Olcekle(ProfilYuksekligi);
            int x = Width - this.Olcekle(14);
            for (int i = _profilDugmeleri.Count - 1; i >= 0; i--)
            {
                IkonDugmesi dugme = _profilDugmeleri[i];
                x -= dugme.Width;
                dugme.Location = new Point(x, profilUst + (this.Olcekle(ProfilYuksekligi) - dugme.Height) / 2);
                x -= this.Olcekle(2);
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(BackColor);

            LogoCiz(g);
            BolumBasliklariniCiz(g);
            ProfilCiz(g);
        }

        private void LogoCiz(Graphics g)
        {
            int x = this.Olcekle(20), y = this.Olcekle(24), boyut = this.Olcekle(42);
            var kutu = new Rectangle(x, y, boyut, boyut);

            using (var firca = new LinearGradientBrush(kutu, Renkler.MarkaAcik, Renkler.Marka, 45f))
                g.YuvarlakDoldur(firca, kutu, this.Olcekle(10));
            g.DrawImage(_logoIkonu, x + (boyut - _logoIkonu.Width) / 2, y + (boyut - _logoIkonu.Height) / 2);

            int yaziX = x + boyut + this.Olcekle(12);
            using var baslikFontu = new Font("Segoe UI Semibold", 14F);
            using var altFont = new Font("Segoe UI", 8.5F);
            TextRenderer.DrawText(g, "VetKlinik", baslikFontu, new Point(yaziX, y - this.Olcekle(2)), Color.White);
            TextRenderer.DrawText(g, "Klinik Yönetim Sistemi", altFont, new Point(yaziX + this.Olcekle(1), y + this.Olcekle(24)), Renkler.MenuSolukYazi);
        }

        private void BolumBasliklariniCiz(Graphics g)
        {
            using (var kalem = new Pen(Renkler.MenuCizgi))
                foreach (int y in _ayiriciKonumlari)
                    g.DrawLine(kalem, this.Olcekle(24), y, Width - this.Olcekle(24), y);

            using var font = new Font("Segoe UI Semibold", 8F);
            foreach (var (baslik, y) in _bolumKonumlari)
                TextRenderer.DrawText(g, baslik, font, new Point(this.Olcekle(28), y), Renkler.MenuSolukYazi);
        }

        private void ProfilCiz(Graphics g)
        {
            int ust = Height - this.Olcekle(ProfilYuksekligi);
            using (var kalem = new Pen(Renkler.MenuCizgi))
                g.DrawLine(kalem, this.Olcekle(16), ust, Width - this.Olcekle(16), ust);

            // Baş harflerden yuvarlak avatar (örn. "Sistem Yöneticisi" -> "SY")
            int boyut = this.Olcekle(40);
            var avatar = new Rectangle(this.Olcekle(20), ust + (this.Olcekle(ProfilYuksekligi) - boyut) / 2, boyut, boyut);
            using (var firca = new LinearGradientBrush(avatar, Renkler.MarkaAcik, Renkler.MarkaKoyu, 45f))
                g.FillEllipse(firca, avatar);

            using var basHarfFontu = new Font("Segoe UI Semibold", 11F);
            TextRenderer.DrawText(g, BasHarfler(_adSoyad), basHarfFontu, avatar, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            int yaziX = avatar.Right + this.Olcekle(12);
            int dugmelerGenisligi = _profilDugmeleri.Sum(d => d.Width + this.Olcekle(2)) + this.Olcekle(14);
            var adAlani = new Rectangle(yaziX, avatar.Y - this.Olcekle(1), Width - yaziX - dugmelerGenisligi, this.Olcekle(22));
            var rolAlani = new Rectangle(yaziX, avatar.Y + this.Olcekle(20), adAlani.Width, this.Olcekle(20));
            using var adFontu = new Font("Segoe UI Semibold", 10F);
            using var rolFontu = new Font("Segoe UI", 9F);
            TextRenderer.DrawText(g, _adSoyad, adFontu, adAlani, Color.White, TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, _rol, rolFontu, rolAlani, Renkler.MenuSolukYazi, TextFormatFlags.EndEllipsis);
        }

        private static string BasHarfler(string adSoyad)
        {
            var parcalar = adSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return string.Concat(parcalar.Take(2).Select(p => char.ToUpper(p[0], new CultureInfo("tr-TR"))));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _logoIkonu.Dispose();
            base.Dispose(disposing);
        }
    }
}
