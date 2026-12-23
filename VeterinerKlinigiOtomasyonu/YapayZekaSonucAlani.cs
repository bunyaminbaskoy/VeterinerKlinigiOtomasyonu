using System.ComponentModel;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraWaitForm;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Yapay zeka cevabının gösterildiği alan. Dört durumu vardır:
    /// Boş (açıklama yazısı), Yükleniyor (DevExpress ProgressPanel animasyonu),
    /// Hata (kırmızı mesaj + "Tekrar Dene") ve Sonuç (kaydırılabilir YapayZekaIcerigi).
    /// Muayene asistanı panelinde ve hasta özeti penceresinde ortak kullanılır.
    /// </summary>
    [DesignerCategory("Code")]
    public class YapayZekaSonucAlani : Panel
    {
        private readonly ProgressPanel _yukleniyor;
        private readonly LabelControl _mesaj;
        private readonly SimpleButton _btnTekrar;
        private readonly XtraScrollableControl _kaydirma;

        /// <summary>Sonuç içeriği (bloklar). Tanı seçimi gibi olaylar için dışarı açık.</summary>
        public YapayZekaIcerigi Icerik { get; }

        /// <summary>Hata durumunda "Tekrar Dene"ye basılınca.</summary>
        public event Action? TekrarDenendi;

        public YapayZekaSonucAlani()
        {
            BackColor = Color.Transparent;

            _yukleniyor = new ProgressPanel
            {
                Caption = "Yapay zeka düşünüyor",
                Description = "Hastanın bilgileri inceleniyor...",
                ShowDescription = true,
                AutoHeight = true,
                BackColor = Color.Transparent,
                WaitAnimationType = DevExpress.Utils.Animation.WaitingAnimatorType.Ring,
                Visible = false,
            };
            _yukleniyor.Appearance.BackColor = Color.Transparent;
            _yukleniyor.Appearance.Options.UseBackColor = true;
            _yukleniyor.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11F);
            _yukleniyor.AppearanceDescription.Font = new Font("Segoe UI", 9F);

            _mesaj = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Vertical };
            _mesaj.Appearance.Font = new Font("Segoe UI", 9.75F);
            _mesaj.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            _mesaj.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            _btnTekrar = new SimpleButton { Text = "Tekrar Dene", Visible = false, Size = new Size(this.Olcekle(130), this.Olcekle(34)) };
            _btnTekrar.Click += (_, _) => TekrarDenendi?.Invoke();

            _kaydirma = new XtraScrollableControl { Dock = DockStyle.Fill, Visible = false, AlwaysScrollActiveControlIntoView = false };
            _kaydirma.Appearance.BackColor = Color.Transparent;
            _kaydirma.Appearance.Options.UseBackColor = true;
            Icerik = new YapayZekaIcerigi { Location = Point.Empty };
            _kaydirma.Controls.Add(Icerik);
            _kaydirma.Resize += (_, _) => IcerikGenisliginiAyarla();

            Controls.AddRange(new Control[] { _kaydirma, _yukleniyor, _mesaj, _btnTekrar });
        }

        private void IcerikGenisliginiAyarla()
        {
            int kaydirmaCubugu = this.Olcekle(14);
            Icerik.Width = Math.Max(100, _kaydirma.ClientSize.Width - kaydirmaCubugu);
        }

        /// <summary>Henüz bir şey sorulmadığında gösterilen açıklama.</summary>
        public void BosGoster(string aciklama)
        {
            DurumDegistir(kaydirma: false, yukleniyor: false, tekrar: false);
            _mesaj.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            _mesaj.Text = aciklama;
            _mesaj.Visible = true;
            Yerlestir();
        }

        public void YukleniyorGoster(string baslik, string aciklama)
        {
            _yukleniyor.Caption = baslik;
            _yukleniyor.Description = aciklama;
            DurumDegistir(kaydirma: false, yukleniyor: true, tekrar: false);
            _mesaj.Visible = false;
            Yerlestir();
        }

        public void HataGoster(string mesaj, bool tekrarDenenebilir = true)
        {
            DurumDegistir(kaydirma: false, yukleniyor: false, tekrar: tekrarDenenebilir);
            _mesaj.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
            _mesaj.Text = mesaj;
            _mesaj.Visible = true;
            Yerlestir();
        }

        public void SonucGoster(IEnumerable<YzBlok> bloklar)
        {
            DurumDegistir(kaydirma: true, yukleniyor: false, tekrar: false);
            _mesaj.Visible = false;
            IcerikGenisliginiAyarla();
            Icerik.Goster(bloklar);
            _kaydirma.VerticalScroll.Value = 0;
        }

        private void DurumDegistir(bool kaydirma, bool yukleniyor, bool tekrar)
        {
            _kaydirma.Visible = kaydirma;
            _yukleniyor.Visible = yukleniyor;
            _btnTekrar.Visible = tekrar;
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            Yerlestir();
        }

        /// <summary>Yükleniyor animasyonunu, mesajı ve düğmeyi dikeyde ortalar.</summary>
        private void Yerlestir()
        {
            int kenar = this.Olcekle(16);
            _mesaj.Width = Math.Max(50, Width - 2 * kenar);
            _yukleniyor.Width = Math.Min(Width - 2 * kenar, this.Olcekle(300));

            int toplam = (_yukleniyor.Visible ? _yukleniyor.Height : 0)
                       + (_mesaj.Visible ? _mesaj.Height : 0)
                       + (_btnTekrar.Visible ? _btnTekrar.Height + this.Olcekle(14) : 0);
            int y = Math.Max(kenar, (Height - toplam) / 2 - this.Olcekle(20));

            _yukleniyor.Location = new Point((Width - _yukleniyor.Width) / 2, y);
            if (_yukleniyor.Visible) y += _yukleniyor.Height;
            _mesaj.Location = new Point(kenar, y);
            if (_mesaj.Visible) y += _mesaj.Height + this.Olcekle(14);
            _btnTekrar.Location = new Point((Width - _btnTekrar.Width) / 2, y);
        }
    }
}
