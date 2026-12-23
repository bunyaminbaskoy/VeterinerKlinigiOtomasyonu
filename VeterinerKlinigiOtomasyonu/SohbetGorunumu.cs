using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.LookAndFeel;
using VeterinerKlinigiOtomasyonu.Business.YapayZeka;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Klinik Asistanı'nın mesajlarını balonlar halinde çizen kontrol.
    /// - Kullanıcı mesajları sağda turkuaz, asistan cevapları solda kart görünümünde.
    /// - Asistan cevabının altında "Kullanılan veriler: ..." satırı.
    /// - Asistan düşünürken üç nokta animasyonu.
    /// - Sohbet boşken karşılama ekranı ve tıklanabilir öneri soruları.
    /// Yüksekliğini içeriğe göre kendisi ayarlar; kaydırılabilir bir kabın içine konur.
    /// </summary>
    [DesignerCategory("Code")]
    public class SohbetGorunumu : Control
    {
        /// <summary>Bir sohbet balonu. Hata balonları kırmızı tonda çizilir.</summary>
        private sealed record Balon(SohbetRolu Rol, string Metin, IReadOnlyList<string> Kaynaklar, bool Hata);

        private static readonly Font MetinFont = new("Segoe UI", 9.75F);
        private static readonly Font KucukFont = new("Segoe UI", 8F);
        private static readonly Font KarsilamaFont = new("Segoe UI Semibold", 14F);
        private static readonly Font OneriFont = new("Segoe UI", 9.5F);

        private readonly List<Balon> _balonlar = new();
        private readonly List<(Rectangle Alan, string Soru)> _oneriAlanlari = new();
        private readonly System.Windows.Forms.Timer _noktaZamanlayici = new() { Interval = 120 };
        private readonly Image _parilti;
        private IReadOnlyList<string> _oneriler = Array.Empty<string>();
        private bool _dusunuyor;
        private int _kare;
        private int _fareUstundeOneri = -1;

        /// <summary>Karşılama ekranında "Merhaba, ..." diye hitap edilecek ad.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string KullaniciAdi { get; set; } = "";

        /// <summary>Bir öneri sorusuna tıklanınca.</summary>
        public event Action<string>? OneriSecildi;

        public SohbetGorunumu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            _parilti = Cizim.IkonuBoya(Ikonlar.YapayZeka, Cizim.Olcekle(this, 16), Color.White);
            _noktaZamanlayici.Tick += (_, _) => { _kare++; Invalidate(); };
        }

        public bool BosMu => _balonlar.Count == 0 && !_dusunuyor;

        public void OnerileriAyarla(IReadOnlyList<string> oneriler)
        {
            _oneriler = oneriler;
            Yenile();
        }

        public void KullaniciMesajiEkle(string metin) => Ekle(new Balon(SohbetRolu.Kullanici, metin, Array.Empty<string>(), false));

        public void AsistanMesajiEkle(string metin, IReadOnlyList<string> kaynaklar) =>
            Ekle(new Balon(SohbetRolu.Asistan, metin, kaynaklar, false));

        public void HataEkle(string metin) => Ekle(new Balon(SohbetRolu.Asistan, metin, Array.Empty<string>(), true));

        /// <summary>Asistan düşünüyor animasyonunu açar / kapatır.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Dusunuyor
        {
            get => _dusunuyor;
            set
            {
                _dusunuyor = value;
                if (value) _noktaZamanlayici.Start(); else _noktaZamanlayici.Stop();
                Yenile();
            }
        }

        public void Temizle()
        {
            _balonlar.Clear();
            Dusunuyor = false;
        }

        private void Ekle(Balon b)
        {
            _balonlar.Add(b);
            Yenile();
        }

        private void Yenile()
        {
            int yeni = Math.Max(IcerikYuksekligi(), Parent?.ClientSize.Height ?? 0);
            if (Height != yeni) Height = yeni;
            Invalidate();
        }

        private int Olcekle(int d) => Cizim.Olcekle(this, d);

        // ================= Ölçüler =================

        private int Kenar => Olcekle(16);
        private int AvatarBoyu => Olcekle(28);
        private int BalonIcBosluk => Olcekle(12);
        private int EnFazlaBalon => (int)((Width - 2 * Kenar) * 0.82);

        private Size MetinBoyutu(string metin, int enFazla) => Cizim.SarMetinOlc(this, metin, MetinFont, enFazla);

        /// <summary>Balon içindeki metnin en fazla genişliği (ölçerken ve çizerken AYNI değer kullanılır).</summary>
        private int MetinGenisligi(Balon b) =>
            EnFazlaBalon - 2 * BalonIcBosluk - (b.Rol == SohbetRolu.Asistan ? AvatarBoyu + Olcekle(8) : 0);

        private int BalonYuksekligi(Balon b)
        {
            int h = MetinBoyutu(b.Metin, MetinGenisligi(b)).Height + 2 * Olcekle(10);
            if (b.Kaynaklar.Count > 0) h += Olcekle(20);
            return h;
        }

        private int IcerikYuksekligi()
        {
            if (BosMu) return KarsilamaYuksekligi();
            int y = Kenar;
            foreach (Balon b in _balonlar) y += BalonYuksekligi(b) + Olcekle(14);
            if (_dusunuyor) y += Olcekle(60);
            return y + Kenar;
        }

        private int KarsilamaYuksekligi() => Olcekle(190) + _oneriler.Count * Olcekle(48) + Kenar;

        // ================= Çizim =================

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            if (BosMu)
            {
                KarsilamaCiz(g);
                return;
            }

            int y = Kenar;
            foreach (Balon b in _balonlar)
            {
                int h = BalonYuksekligi(b);
                if (b.Rol == SohbetRolu.Kullanici) KullaniciBalonuCiz(g, b, y);
                else AsistanBalonuCiz(g, b, y, h);
                y += h + Olcekle(14);
            }
            if (_dusunuyor) DusunuyorCiz(g, y);
        }

        private static Color Yazi => LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText);
        private static Color Soluk => LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.GrayText);

        private void KullaniciBalonuCiz(Graphics g, Balon b, int y)
        {
            int enFazla = MetinGenisligi(b);
            Size boyut = MetinBoyutu(b.Metin, enFazla);
            var alan = new Rectangle(Width - Kenar - boyut.Width - 2 * BalonIcBosluk, y,
                                     boyut.Width + 2 * BalonIcBosluk, boyut.Height + 2 * Olcekle(10));
            using (var firca = new LinearGradientBrush(alan, Renkler.Marka, Renkler.MarkaKoyu, 90f))
                g.YuvarlakDoldur(firca, alan, Olcekle(14));
            g.SarMetinCiz(b.Metin, MetinFont,
                new Rectangle(alan.X + BalonIcBosluk, alan.Y + Olcekle(10), enFazla, boyut.Height), Color.White);
        }

        private void AvatarCiz(Graphics g, int y)
        {
            var avatar = new Rectangle(Kenar, y, AvatarBoyu, AvatarBoyu);
            using (var firca = new LinearGradientBrush(avatar, Renkler.KartMor, Renkler.Marka, 45f))
                g.FillEllipse(firca, avatar);
            g.DrawImage(_parilti, avatar.X + (AvatarBoyu - _parilti.Width) / 2, avatar.Y + (AvatarBoyu - _parilti.Height) / 2);
        }

        private void AsistanBalonuCiz(Graphics g, Balon b, int y, int toplamH)
        {
            AvatarCiz(g, y);
            int x = Kenar + AvatarBoyu + Olcekle(8);
            int enFazla = MetinGenisligi(b);
            Size boyut = MetinBoyutu(b.Metin, enFazla);
            var alan = new Rectangle(x, y, boyut.Width + 2 * BalonIcBosluk, boyut.Height + 2 * Olcekle(10));

            Color zemin = b.Hata ? Color.FromArgb(Tema.KoyuMu ? 50 : 20, Renkler.Hata) : (Tema.KoyuMu ? Color.FromArgb(52, 52, 58) : Color.FromArgb(243, 244, 246));
            using (var firca = new SolidBrush(zemin))
                g.YuvarlakDoldur(firca, alan, Olcekle(14));
            Color yazi = b.Hata ? (Tema.KoyuMu ? ControlPaint.Light(Renkler.Hata, 0.5f) : Renkler.Hata) : Yazi;
            g.SarMetinCiz(b.Metin, MetinFont,
                new Rectangle(alan.X + BalonIcBosluk, alan.Y + Olcekle(10), enFazla, boyut.Height), yazi);

            // Cevabın hangi verilerden hazırlandığı (yapay zekanın uydurmadığının göstergesi)
            if (b.Kaynaklar.Count > 0)
            {
                string kaynak = "Kullanılan veriler: " + string.Join(" · ", b.Kaynaklar);
                var satir = new Rectangle(x + Olcekle(2), alan.Bottom + Olcekle(4), Width - x - Kenar, Olcekle(16));
                using (var nokta = new SolidBrush(Renkler.KartMor))
                    g.FillEllipse(nokta, satir.X, satir.Y + Olcekle(5), Olcekle(6), Olcekle(6));
                TextRenderer.DrawText(g, kaynak, KucukFont, new Rectangle(satir.X + Olcekle(10), satir.Y, satir.Width - Olcekle(10), satir.Height),
                    Soluk, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }
        }

        /// <summary>Asistan düşünürken zıplayan üç nokta.</summary>
        private void DusunuyorCiz(Graphics g, int y)
        {
            AvatarCiz(g, y);
            int x = Kenar + AvatarBoyu + Olcekle(8);
            var alan = new Rectangle(x, y, Olcekle(64), Olcekle(36));
            using (var firca = new SolidBrush(Tema.KoyuMu ? Color.FromArgb(52, 52, 58) : Color.FromArgb(243, 244, 246)))
                g.YuvarlakDoldur(firca, alan, Olcekle(14));

            int d = Olcekle(8);
            for (int i = 0; i < 3; i++)
            {
                double faz = Math.Sin((_kare - i * 2) * 0.55);
                int zipla = (int)(Math.Max(0, faz) * Olcekle(5));
                int alfa = 110 + (int)(Math.Max(0, faz) * 145);
                using var nokta = new SolidBrush(Color.FromArgb(alfa, Renkler.Marka));
                g.FillEllipse(nokta, alan.X + Olcekle(12) + i * Olcekle(15), alan.Y + (alan.Height - d) / 2 - zipla, d, d);
            }
            TextRenderer.DrawText(g, "Klinik verileri inceleniyor…", KucukFont, new Point(alan.Right + Olcekle(10), alan.Y + Olcekle(11)), Soluk);
        }

        /// <summary>Sohbet boşken: büyük parıltı rozeti, karşılama yazısı ve öneri soruları.</summary>
        private void KarsilamaCiz(Graphics g)
        {
            int rozet = Olcekle(60);
            var rozetAlani = new Rectangle((Width - rozet) / 2, Olcekle(24), rozet, rozet);
            using (var gecis = new LinearGradientBrush(rozetAlani, Renkler.KartMor, Renkler.Marka, 45f))
                g.YuvarlakDoldur(gecis, rozetAlani, Olcekle(18));
            using (Image buyuk = Cizim.IkonuBoya(Ikonlar.YapayZeka, Olcekle(34), Color.White))
                g.DrawImage(buyuk, rozetAlani.X + (rozet - buyuk.Width) / 2, rozetAlani.Y + (rozet - buyuk.Height) / 2);

            string merhaba = string.IsNullOrEmpty(KullaniciAdi) ? "Merhaba!" : $"Merhaba, {KullaniciAdi}!";
            TextRenderer.DrawText(g, merhaba, KarsilamaFont, new Rectangle(Kenar, rozetAlani.Bottom + Olcekle(14), Width - 2 * Kenar, Olcekle(30)), Yazi,
                TextFormatFlags.HorizontalCenter);
            g.SarMetinCiz("Randevular, hastalar, aşılar ve klinik istatistikleri hakkında doğal dille soru sorabilirsiniz.",
                OneriFont, new Rectangle(Kenar + Olcekle(10), rozetAlani.Bottom + Olcekle(48), Width - 2 * Kenar - Olcekle(20), Olcekle(44)), Soluk, ortala: true);

            // Öneri soruları: tıklanabilir yuvarlak kenarlı kartlar
            _oneriAlanlari.Clear();
            int y = Olcekle(190);
            for (int i = 0; i < _oneriler.Count; i++)
            {
                var alan = new Rectangle(Kenar, y, Width - 2 * Kenar - 1, Olcekle(40));
                bool ustunde = i == _fareUstundeOneri;
                using (var zemin = new SolidBrush(ustunde ? Color.FromArgb(Tema.KoyuMu ? 45 : 22, Renkler.Marka) : Renkler.IcerikKarti))
                    g.YuvarlakDoldur(zemin, alan, Olcekle(12));
                using (var kenar = new Pen(ustunde ? Renkler.Marka : Renkler.IcerikKartiKenar))
                    g.YuvarlakCiz(kenar, alan, Olcekle(12));
                using (Image kucuk = Cizim.IkonuBoya(Ikonlar.YapayZeka, Olcekle(16), Renkler.KartMor))
                    g.DrawImage(kucuk, alan.X + Olcekle(12), alan.Y + (alan.Height - kucuk.Height) / 2);
                TextRenderer.DrawText(g, _oneriler[i], OneriFont,
                    new Rectangle(alan.X + Olcekle(36), alan.Y, alan.Width - Olcekle(44), alan.Height), Yazi,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                _oneriAlanlari.Add((alan, _oneriler[i]));
                y += Olcekle(48);
            }
        }

        // ================= Fare =================

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int yeni = BosMu ? _oneriAlanlari.FindIndex(o => o.Alan.Contains(e.Location)) : -1;
            if (yeni != _fareUstundeOneri)
            {
                _fareUstundeOneri = yeni;
                Cursor = yeni >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_fareUstundeOneri != -1) { _fareUstundeOneri = -1; Invalidate(); }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (!BosMu) return;
            var oneri = _oneriAlanlari.FirstOrDefault(o => o.Alan.Contains(e.Location));
            if (oneri.Soru != null) OneriSecildi?.Invoke(oneri.Soru);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (_sonGenislik != Width) { _sonGenislik = Width; Yenile(); }
        }
        private int _sonGenislik;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _noktaZamanlayici.Dispose();
                _parilti.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
