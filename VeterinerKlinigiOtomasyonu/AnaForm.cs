using DevExpress.XtraBars;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraEditors;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Girişten sonra açılan ana pencere.
    /// - Solda koyu turkuaz menü (YanMenu, kendi çizdiğimiz kontrol)
    /// - Sağda sayfaların gösterildiği alan (FluentDesignFormContainer)
    /// - Üstte başlık çubuğu ve açık/koyu tema düğmesi
    /// </summary>
    public partial class AnaForm : FluentDesignForm
    {
        /// <summary>
        /// Açılmış sayfaları saklar. Aynı sayfa ikinci kez açılınca yeniden oluşturulmaz,
        /// mevcut olan gösterilir. Anahtar: sayfa adı, değer: sayfa nesnesi.
        /// </summary>
        private readonly Dictionary<string, BaseSayfa> _sayfalar = new();

        private MenuButonu _anaSayfaOgesi = null!;

        /// <summary>
        /// Kullanıcı "Oturumu Kapat" dediyse true olur.
        /// Program.cs buna bakıp giriş ekranını tekrar açar.
        /// </summary>
        public bool OturumKapatildi { get; private set; }

        public AnaForm()
        {
            InitializeComponent();
            IconOptions.SvgImage = Ikonlar.Hayvanlar;
            MenuyuOlustur();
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
            SayfaAc(_anaSayfaOgesi, "AnaSayfa", () => new AnaSayfa());
        }

        /// <summary>Menü öğelerini ekler. Her öğe, tıklanınca hangi sayfanın açılacağını bilir.</summary>
        private void MenuyuOlustur()
        {
            // Not: Değişkeni önce tanımlayıp sonra atıyoruz, çünkü tıklanınca çalışacak
            // lambda (=> ...) içinde öğenin kendisine (menü seçimi için) ihtiyaç var.
            yanMenu.BolumEkle("Genel");
            _anaSayfaOgesi = yanMenu.OgeEkle("Ana Sayfa", Ikonlar.AnaSayfa,
                () => SayfaAc(_anaSayfaOgesi, "AnaSayfa", () => new AnaSayfa()));

            yanMenu.BolumEkle("Klinik");
            MenuButonu musteriler = null!, hayvanlar = null!, randevular = null!, muayeneler = null!, asilar = null!;
            musteriler = yanMenu.OgeEkle("Müşteriler", Ikonlar.Musteriler,
                () => SayfaAc(musteriler, "Musteriler", () => new MusteriSayfasi()));
            hayvanlar = yanMenu.OgeEkle("Hayvanlar", Ikonlar.Hayvanlar,
                () => SayfaAc(hayvanlar, "Hayvanlar", () => new HayvanSayfasi()));
            randevular = yanMenu.OgeEkle("Randevular", Ikonlar.Randevular,
                () => SayfaAc(randevular, "Randevular", () => new YapimAsamasindaSayfa("Randevular", Ikonlar.Randevular)));
            muayeneler = yanMenu.OgeEkle("Muayeneler", Ikonlar.Muayeneler,
                () => SayfaAc(muayeneler, "Muayeneler", () => new YapimAsamasindaSayfa("Muayeneler", Ikonlar.Muayeneler)));
            asilar = yanMenu.OgeEkle("Aşılar", Ikonlar.Asilar,
                () => SayfaAc(asilar, "Asilar", () => new YapimAsamasindaSayfa("Aşılar", Ikonlar.Asilar)));

            yanMenu.BolumEkle("Analiz");
            MenuButonu raporlar = null!;
            raporlar = yanMenu.OgeEkle("Raporlar", Ikonlar.Raporlar,
                () => SayfaAc(raporlar, "Raporlar", () => new YapimAsamasindaSayfa("Raporlar", Ikonlar.Raporlar)));

            // Role göre menü: Yönetim bölümünü sadece yönetici görür.
            if (Oturum.YoneticiMi)
            {
                yanMenu.BolumEkle("Yönetim");
                MenuButonu personeller = null!, turler = null!;
                personeller = yanMenu.OgeEkle("Personeller", Ikonlar.Personeller,
                    () => SayfaAc(personeller, "Personeller", () => new YapimAsamasindaSayfa("Personeller", Ikonlar.Personeller)));
                turler = yanMenu.OgeEkle("Hayvan Türleri", Ikonlar.Turler,
                    () => SayfaAc(turler, "Turler", () => new YapimAsamasindaSayfa("Hayvan Türleri", Ikonlar.Turler)));
            }

            yanMenu.ProfilDugmesiEkle(Ikonlar.SifreDegistir, "Şifre Değiştir", SifreDegistir);
            yanMenu.ProfilDugmesiEkle(Ikonlar.OturumuKapat, "Oturumu Kapat", OturumuKapat);
        }

        /// <summary>
        /// Sayfa gösterme altyapısı. Sayfa daha önce açılmadıysa "olustur" ile oluşturulur
        /// (Func&lt;BaseSayfa&gt; = sayfayı oluşturan küçük bir fonksiyon), açıldıysa sözlükten alınır.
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

            sayfa.BringToFront();
            sayfa.Yenile();               // Her sayfa kendi Yenile'sini çalıştırır (override).
            yanMenu.Sec(menuOgesi);
            Text = $"{sayfa.Baslik} · VetKlinik";
        }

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
