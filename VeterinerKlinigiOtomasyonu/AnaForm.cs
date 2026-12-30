using DevExpress.Utils.Animation;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Girişten sonra açılan ana pencere.
    /// - Solda koyu turkuaz menü (YanMenu, kendi çizdiğimiz kontrol)
    /// - Sağda sayfaların gösterildiği alan (FluentDesignFormContainer)
    /// - Üstte başlık çubuğu ve açık/koyu tema düğmesi
    /// Sayfa değiştirirken DevExpress TransitionManager ile kayarak geçiş animasyonu yapılır.
    /// </summary>
    public partial class AnaForm : FluentDesignForm
    {
        /// <summary>
        /// Açılmış sayfaları saklar. Aynı sayfa ikinci kez açılınca yeniden oluşturulmaz,
        /// mevcut olan gösterilir. Anahtar: sayfa adı, değer: sayfa nesnesi.
        /// </summary>
        private readonly Dictionary<string, BaseSayfa> _sayfalar = new();

        /// <summary>Sayfa anahtarından o sayfayı açan metoda (örn. "Randevular" → randevu sayfasını aç).</summary>
        private readonly Dictionary<string, Action> _sayfaAcicilar = new();

        /// <summary>Sayfalar arası geçiş animasyonunu yöneten DevExpress bileşeni.</summary>
        private readonly TransitionManager _gecisYoneticisi = new();

        private BaseSayfa? _gorunenSayfa;
        private bool _formGorundu;

        /// <summary>Sağdan açılan yapay zeka sohbet paneli (ilk açılışta oluşturulur).</summary>
        private AsistanPaneli? _asistanPaneli;
        private readonly BarButtonItem _bbiAsistan = new();

        /// <summary>
        /// Kullanıcı "Oturumu Kapat" dediyse true olur.
        /// Program.cs buna bakıp giriş ekranını tekrar açar.
        /// </summary>
        public bool OturumKapatildi { get; private set; }

        public AnaForm()
        {
            InitializeComponent();
            components?.Add(_gecisYoneticisi);   // form kapanınca birlikte temizlensin
            IconOptions.SvgImage = Ikonlar.Hayvanlar;
            MenuyuOlustur();
            GecisAnimasyonunuHazirla();
            AsistanDugmesiniEkle();
            Shown += AnaForm_Shown;
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            var personel = Oturum.AktifPersonel;
            if (personel != null)
            {
                yanMenu.AdSoyad = personel.AdSoyad;
                yanMenu.Rol = Metinler.Rol(personel.Rol);
            }

            TemaDugmesiniGuncelle();
            SayfayaGit("AnaSayfa");
        }

        /// <summary>Pencere ekranda ilk kez göründüğünde: ana sayfa animasyonları ve hoş geldin bildirimi.</summary>
        private void AnaForm_Shown(object? sender, EventArgs e)
        {
            _formGorundu = true;
            _gorunenSayfa?.GorunurOldu();

            if (_sayfalar.TryGetValue("AnaSayfa", out BaseSayfa? sayfa) && sayfa is AnaSayfa anaSayfa)
            {
                // Bildirim, sayfa animasyonları biraz ilerledikten sonra gelsin.
                var gecikme = new System.Windows.Forms.Timer { Interval = 700 };
                gecikme.Tick += (_, _) =>
                {
                    gecikme.Dispose();
                    Bildirim.Goster(this, $"Hoş geldiniz, {Oturum.AktifPersonel?.Ad}!", anaSayfa.GunlukOzet);
                };
                gecikme.Start();
            }
        }

        // ---------------- Menü ----------------

        /// <summary>Menü öğelerini ekler. Her öğe, tıklanınca hangi sayfanın açılacağını bilir.</summary>
        private void MenuyuOlustur()
        {
            // Sade menü: gruplar başlık yerine ince çizgiyle ayrılır; sadece "Yönetim" başlıklıdır.
            MenuOgesi("Ana Sayfa", Ikonlar.AnaSayfa, "AnaSayfa", () => new AnaSayfa());

            yanMenu.AyiriciEkle();
            MenuOgesi("Müşteriler", Ikonlar.Musteriler, "Musteriler", () => new MusteriSayfasi());
            MenuOgesi("Hayvanlar", Ikonlar.Hayvanlar, "Hayvanlar", () => new HayvanSayfasi());
            MenuOgesi("Randevular", Ikonlar.Randevular, "Randevular", () => new RandevuSayfasi());
            MenuOgesi("Muayeneler", Ikonlar.Muayeneler, "Muayeneler", () => new MuayeneSayfasi());
            MenuOgesi("Aşılar", Ikonlar.Asilar, "Asilar", () => new AsiSayfasi());

            yanMenu.AyiriciEkle();
            MenuOgesi("Raporlar", Ikonlar.Raporlar, "Raporlar", () => new RaporSayfasi());

            // Role göre menü: Yönetim sayfaları sadece yetkisi olana görünür (YetkiPolitikasi tablosu).
            bool personelYetkisi = Oturum.Yetkisi(Yetki.PersonelYonetimi);
            bool turYetkisi = Oturum.Yetkisi(Yetki.TurYonetimi);
            if (personelYetkisi || turYetkisi)
            {
                yanMenu.BolumEkle("Yönetim");
                if (personelYetkisi)
                    MenuOgesi("Personeller", Ikonlar.Personeller, "Personeller", () => new PersonelSayfasi());
                if (turYetkisi)
                    MenuOgesi("Hayvan Türleri", Ikonlar.Turler, "Turler", () => new TurSayfasi());
            }

            yanMenu.ProfilDugmesiEkle(Ikonlar.SifreDegistir, "Şifre Değiştir", SifreDegistir);
            yanMenu.ProfilDugmesiEkle(Ikonlar.OturumuKapat, "Oturumu Kapat", OturumuKapat);
        }

        /// <summary>
        /// Menüye bir öğe ekler ve sayfayı anahtarıyla kaydeder.
        /// Func&lt;BaseSayfa&gt;: sayfayı oluşturan küçük fonksiyon; sayfa ilk açıldığında bir kez çalışır.
        /// </summary>
        private void MenuOgesi(string metin, SvgImage ikon, string anahtar, Func<BaseSayfa> olustur)
        {
            // Değişkeni önce tanımlayıp sonra atıyoruz, çünkü lambda içinde öğenin kendisi gerekiyor.
            MenuButonu oge = null!;
            Action ac = () => SayfaAc(oge, anahtar, olustur);
            oge = yanMenu.OgeEkle(metin, ikon, ac);
            _sayfaAcicilar[anahtar] = ac;
        }

        /// <summary>Anahtarı verilen sayfayı açar (örn. ana sayfadaki kartlara tıklanınca).</summary>
        public void SayfayaGit(string anahtar)
        {
            if (_sayfaAcicilar.TryGetValue(anahtar, out Action? ac))
                ac();
        }

        // ---------------- Sayfa gösterme ve geçiş animasyonu ----------------

        private void GecisAnimasyonunuHazirla()
        {
            // Yeni sayfa sağdan kayarken eski sayfa solarak kaybolur.
            var kaymaSolma = new SlideFadeTransition();
            kaymaSolma.Parameters.EffectOptions = PushEffectOptions.FromRight;
            kaymaSolma.Parameters.FrameCount = 400;

            _gecisYoneticisi.Transitions.Add(new Transition
            {
                Control = fluentDesignFormContainer,
                TransitionType = kaymaSolma,
            });
            _gecisYoneticisi.AfterTransitionEnds += (_, _) => BeginInvoke(() => _gorunenSayfa?.GorunurOldu());
        }

        /// <summary>
        /// Sayfa gösterme altyapısı. Sayfa daha önce açılmadıysa "olustur" ile oluşturulur, açıldıysa sözlükten alınır.
        /// Sayfa hangi tipte olursa olsun BaseSayfa olarak ele alınır (polimorfizm).
        /// </summary>
        private void SayfaAc(MenuButonu menuOgesi, string anahtar, Func<BaseSayfa> olustur)
        {
            if (!_sayfalar.TryGetValue(anahtar, out BaseSayfa? sayfa))
            {
                sayfa = olustur();
                _sayfalar.Add(anahtar, sayfa);
                fluentDesignFormContainer.Controls.Add(sayfa);
            }

            // Pencere henüz görünmüyorsa veya aynı sayfaya tıklandıysa animasyon yapma.
            bool animasyonlu = _formGorundu && sayfa != _gorunenSayfa && !_gecisYoneticisi.IsTransition;
            if (animasyonlu)
                _gecisYoneticisi.StartTransition(fluentDesignFormContainer);

            try
            {
                sayfa.BringToFront();
                sayfa.Yenile();               // Her sayfa kendi Yenile'sini çalıştırır (override).
                yanMenu.Sec(menuOgesi);
                Text = $"{sayfa.Baslik} · VetKlinik";
                _gorunenSayfa = sayfa;
            }
            finally
            {
                if (animasyonlu)
                    _gecisYoneticisi.EndTransition();   // bitince AfterTransitionEnds → GorunurOldu
                else if (_formGorundu)
                    sayfa.GorunurOldu();
            }
        }

        // ---------------- Yapay Zeka: Klinik Asistanı ----------------

        /// <summary>Başlık çubuğuna, tema düğmesinin soluna "Asistan" düğmesi ekler.</summary>
        private void AsistanDugmesiniEkle()
        {
            _bbiAsistan.Caption = "Asistan";
            _bbiAsistan.Hint = "Klinik Asistanı (Ctrl+K) — yapay zekaya klinikle ilgili soru sorun";
            _bbiAsistan.ImageOptions.SvgImage = Ikonlar.YapayZeka;
            _bbiAsistan.ImageOptions.SvgImageSize = new Size(18, 18);
            _bbiAsistan.PaintStyle = BarItemPaintStyle.CaptionGlyph;
            _bbiAsistan.Alignment = BarItemLinkAlignment.Right;
            _bbiAsistan.ItemAppearance.Normal.Font = new Font("Segoe UI Semibold", 9F);
            _bbiAsistan.ItemAppearance.Normal.Options.UseFont = true;
            _bbiAsistan.ItemClick += (_, _) => AsistaniAcKapat();

            fluentFormDefaultManager.Items.Add(_bbiAsistan);
            baslikCubugu.Items.Add(_bbiAsistan);
            baslikCubugu.TitleItemLinks.Insert(0, _bbiAsistan);
        }

        private void AsistaniAcKapat()
        {
            if (_asistanPaneli == null)
            {
                _asistanPaneli = new AsistanPaneli();
                _asistanPaneli.Kapandi += () => _bbiAsistan.Down = false;
                Controls.Add(_asistanPaneli);
                Resize += (_, _) => AsistanPaneliniYerlestir();
            }

            if (_asistanPaneli.AcikMi)
                _asistanPaneli.Kapat();
            else
            {
                AsistanPaneliniYerlestir();
                _asistanPaneli.Ac(ClientSize.Width - _asistanPaneli.Width);
            }
        }

        /// <summary>Panel, başlık çubuğunun altından pencerenin altına kadar, sağ kenara yaslı durur.</summary>
        private void AsistanPaneliniYerlestir()
        {
            if (_asistanPaneli == null) return;
            int ust = baslikCubugu.Bottom;
            _asistanPaneli.Top = ust;
            _asistanPaneli.Height = ClientSize.Height - ust;
            if (_asistanPaneli.AcikMi)
                _asistanPaneli.Left = ClientSize.Width - _asistanPaneli.Width;
        }

        /// <summary>Ctrl+K: asistanı aç / kapat (modern uygulamalardaki "komut paleti" kısayolu).</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.K))
            {
                AsistaniAcKapat();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ---------------- Profil ----------------

        private void SifreDegistir()
        {
            using var form = new SifreDegistirForm();
            form.ShowDialog(this);
        }

        private void OturumuKapat()
        {
            var cevap = XtraMessageBox.Show("Oturumu kapatmak istediğinize emin misiniz?", "Oturumu Kapat",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            Oturum.Kapat();
            OturumKapatildi = true;
            Close();
        }

        // ---------------- Tema ----------------

        private void bbiTema_ItemClick(object sender, ItemClickEventArgs e)
        {
            Tema.Uygula(!Tema.KoyuMu);
            TemaDugmesiniGuncelle();
        }

        private void TemaDugmesiniGuncelle()
        {
            // Koyu temadaysak "güneş" (açığa geç), açık temadaysak "ay" (koyuya geç) göster.
            bbiTema.ImageOptions.SvgImage = Tema.KoyuMu ? Ikonlar.AcikTema : Ikonlar.KoyuTema;
            bbiTema.Hint = Tema.KoyuMu ? "Açık temaya geç" : "Koyu temaya geç";
        }
    }
}
