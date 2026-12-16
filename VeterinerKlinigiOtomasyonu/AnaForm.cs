using DevExpress.LookAndFeel;
using DevExpress.XtraBars;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Girişten sonra açılan ana pencere (Windows 11 tarzı Fluent Design).
    /// - Solda menü (AccordionControl, hamburger görünüm, arama kutulu)
    /// - Sağda sayfaların gösterildiği alan (FluentDesignFormContainer)
    /// - Üstte başlık çubuğu: giriş yapan kişi ve tema düğmesi
    /// </summary>
    public partial class AnaForm : FluentDesignForm
    {
        private const string AcikTemaPaleti = "Clearness";
        private const string KoyuTemaPaleti = "Darkness";

        /// <summary>
        /// Açılmış sayfaları saklar. Aynı sayfa ikinci kez açılınca yeniden oluşturulmaz,
        /// mevcut olan gösterilir. Anahtar: sayfa adı, değer: sayfa nesnesi.
        /// </summary>
        private readonly Dictionary<string, BaseSayfa> _sayfalar = new();

        /// <summary>
        /// Kullanıcı "Oturumu Kapat" dediyse true olur.
        /// Program.cs buna bakıp giriş ekranını tekrar açar.
        /// </summary>
        public bool OturumKapatildi { get; private set; }

        public AnaForm()
        {
            InitializeComponent();
            IkonlariAyarla();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            var personel = Oturum.AktifPersonel;
            bsiKullanici.Caption = personel == null ? "" : $"{personel.AdSoyad}  ·  {Metinler.Rol(personel.Rol)}";

            // Role göre menü: Yönetim bölümünü sadece yönetici görür.
            aceYonetim.Visible = Oturum.YoneticiMi;

            TemaDugmesiniGuncelle();
            SayfaAc(aceAnaSayfa, "AnaSayfa", () => new AnaSayfa());
        }

        private void IkonlariAyarla()
        {
            aceAnaSayfa.ImageOptions.SvgImage = Ikonlar.AnaSayfa;
            aceMusteriler.ImageOptions.SvgImage = Ikonlar.Musteriler;
            aceHayvanlar.ImageOptions.SvgImage = Ikonlar.Hayvanlar;
            aceRandevular.ImageOptions.SvgImage = Ikonlar.Randevular;
            aceMuayeneler.ImageOptions.SvgImage = Ikonlar.Muayeneler;
            aceAsilar.ImageOptions.SvgImage = Ikonlar.Asilar;
            aceRaporlar.ImageOptions.SvgImage = Ikonlar.Raporlar;
            acePersoneller.ImageOptions.SvgImage = Ikonlar.Personeller;
            aceTurler.ImageOptions.SvgImage = Ikonlar.Turler;
            aceSifreDegistir.ImageOptions.SvgImage = Ikonlar.SifreDegistir;
            aceOturumuKapat.ImageOptions.SvgImage = Ikonlar.OturumuKapat;
            bsiKullanici.ImageOptions.SvgImage = Ikonlar.Kullanici;
        }

        /// <summary>
        /// Sayfa gösterme altyapısı. Sayfa daha önce açılmadıysa "olustur" ile oluşturulur
        /// (Func&lt;BaseSayfa&gt; = sayfayı oluşturan küçük bir fonksiyon), açıldıysa sözlükten alınır.
        /// Sayfa hangi tipte olursa olsun BaseSayfa olarak ele alınır (polimorfizm).
        /// </summary>
        private void SayfaAc(AccordionControlElement menuOgesi, string anahtar, Func<BaseSayfa> olustur)
        {
            if (!_sayfalar.TryGetValue(anahtar, out BaseSayfa? sayfa))
            {
                sayfa = olustur();
                _sayfalar.Add(anahtar, sayfa);
                fluentDesignFormContainer.Controls.Add(sayfa);
            }

            sayfa.BringToFront();
            sayfa.Yenile();               // Her sayfa kendi Yenile'sini çalıştırır (override).
            menu.SelectedElement = menuOgesi;
            Text = $"{sayfa.Baslik} - Veteriner Kliniği Otomasyonu";
        }

        // ---------------- Menü tıklamaları ----------------

        private void aceAnaSayfa_Click(object sender, EventArgs e)
            => SayfaAc(aceAnaSayfa, "AnaSayfa", () => new AnaSayfa());

        private void aceMusteriler_Click(object sender, EventArgs e)
            => SayfaAc(aceMusteriler, "Musteriler", () => new YapimAsamasindaSayfa("Müşteriler", Ikonlar.Musteriler));

        private void aceHayvanlar_Click(object sender, EventArgs e)
            => SayfaAc(aceHayvanlar, "Hayvanlar", () => new YapimAsamasindaSayfa("Hayvanlar", Ikonlar.Hayvanlar));

        private void aceRandevular_Click(object sender, EventArgs e)
            => SayfaAc(aceRandevular, "Randevular", () => new YapimAsamasindaSayfa("Randevular", Ikonlar.Randevular));

        private void aceMuayeneler_Click(object sender, EventArgs e)
            => SayfaAc(aceMuayeneler, "Muayeneler", () => new YapimAsamasindaSayfa("Muayeneler", Ikonlar.Muayeneler));

        private void aceAsilar_Click(object sender, EventArgs e)
            => SayfaAc(aceAsilar, "Asilar", () => new YapimAsamasindaSayfa("Aşılar", Ikonlar.Asilar));

        private void aceRaporlar_Click(object sender, EventArgs e)
            => SayfaAc(aceRaporlar, "Raporlar", () => new YapimAsamasindaSayfa("Raporlar", Ikonlar.Raporlar));

        private void acePersoneller_Click(object sender, EventArgs e)
            => SayfaAc(acePersoneller, "Personeller", () => new YapimAsamasindaSayfa("Personeller", Ikonlar.Personeller));

        private void aceTurler_Click(object sender, EventArgs e)
            => SayfaAc(aceTurler, "Turler", () => new YapimAsamasindaSayfa("Hayvan Türleri", Ikonlar.Turler));

        private void aceSifreDegistir_Click(object sender, EventArgs e)
        {
            using var form = new SifreDegistirForm();
            form.ShowDialog(this);
        }

        private void aceOturumuKapat_Click(object sender, EventArgs e)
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

        private static bool KoyuTemaAcikMi =>
            UserLookAndFeel.Default.ActiveSvgPaletteName == KoyuTemaPaleti;

        private void bbiTema_ItemClick(object sender, ItemClickEventArgs e)
        {
            string yeniPalet = KoyuTemaAcikMi ? AcikTemaPaleti : KoyuTemaPaleti;
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI, yeniPalet);
            TemaDugmesiniGuncelle();
        }

        private void TemaDugmesiniGuncelle()
        {
            // Koyu temadaysak "güneş" (açığa geç), açık temadaysak "ay" (koyuya geç) göster.
            bbiTema.ImageOptions.SvgImage = KoyuTemaAcikMi ? Ikonlar.AcikTema : Ikonlar.KoyuTema;
            bbiTema.Hint = KoyuTemaAcikMi ? "Açık temaya geç" : "Koyu temaya geç";
        }
    }
}
