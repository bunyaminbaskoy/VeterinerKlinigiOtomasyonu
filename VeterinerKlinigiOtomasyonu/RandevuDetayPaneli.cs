using DevExpress.LookAndFeel;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Randevular sayfasının solundaki "Seçili randevu" alanı.
    /// Takvimde seçilen randevunun bilgilerini ve işlem düğmelerini (Tamamla / İptal / Düzenle) gösterir.
    /// Düğmelere basılınca ne olacağına sayfa karar verir (Action ile dışarı bildirilir).
    /// </summary>
    public class RandevuDetayPaneli : Panel
    {
        private readonly LabelControl _lblBos;
        private readonly LabelControl _lblHayvan;
        private readonly LabelControl _lblDurum;
        private readonly List<(LabelControl Etiket, LabelControl Deger)> _satirlar = new();
        private readonly SimpleButton _btnTamamla;
        private readonly SimpleButton _btnIptal;
        private readonly SimpleButton _btnDuzenle;

        /// <summary>
        /// "Tamamla" (muayene kaydı) bu kullanıcıya açık mı? Sekreterde kapalıdır;
        /// düğme pasif görünür ve üzerine gelince nedeni yazar.
        /// </summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool TamamlayabilirMi { get; init; } = true;

        public event Action? TamamlaTiklandi;
        public event Action? IptalTiklandi;
        public event Action? DuzenleTiklandi;

        public RandevuDetayPaneli()
        {
            // Bütün kontroller eklenene kadar yerleşim (OnLayout) çalışmasın.
            SuspendLayout();
            BackColor = Color.Transparent;

            _lblBos = new LabelControl { Text = "Bilgilerini görmek için takvimden bir randevu seçin." };
            _lblBos.AutoSizeMode = LabelAutoSizeMode.Vertical;
            _lblBos.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            _lblBos.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

            _lblHayvan = new LabelControl();
            _lblHayvan.Appearance.Font = new Font("Segoe UI Semibold", 13F);

            _lblDurum = new LabelControl();
            _lblDurum.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);

            foreach (string etiket in new[] { "Saat", "Sahibi", "Telefon", "Veteriner", "Not" })
            {
                var lblEtiket = new LabelControl { Text = etiket };
                lblEtiket.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
                var lblDeger = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Vertical };
                lblDeger.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                lblDeger.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
                _satirlar.Add((lblEtiket, lblDeger));
                Controls.Add(lblEtiket);
                Controls.Add(lblDeger);
            }

            _btnTamamla = Dugme("Tamamla", Ikonlar.Kaydet, () => TamamlaTiklandi?.Invoke());
            _btnIptal = Dugme("İptal Et", Ikonlar.Sil, () => IptalTiklandi?.Invoke());
            _btnDuzenle = Dugme("Düzenle", Ikonlar.Duzenle, () => DuzenleTiklandi?.Invoke());

            Controls.AddRange(new Control[] { _lblBos, _lblHayvan, _lblDurum, _btnTamamla, _btnIptal, _btnDuzenle });
            ResumeLayout(false);
            Goster(null);
        }

        /// <summary>Verilen randevunun bilgilerini gösterir; null ise "randevu seçin" yazısı çıkar.</summary>
        public void Goster(Randevu? randevu)
        {
            bool secili = randevu != null;
            _lblBos.Visible = !secili;
            foreach (Control c in Controls)
                if (c != _lblBos) c.Visible = secili;
            if (randevu == null) return;

            _lblHayvan.Text = $"{randevu.Hayvan.Ad}  ·  {randevu.Hayvan.Tur?.Ad}";
            _lblDurum.Text = "●  " + Metinler.Durum(randevu.Durum);
            _lblDurum.Appearance.ForeColor = Renkler.DurumRengi(randevu.Durum);

            DateTime bitis = randevu.TarihSaat.AddMinutes(Business.RandevuServisi.RandevuSuresiDakika);
            string[] degerler =
            {
                $"{randevu.TarihSaat:d MMMM ddd}, {randevu.TarihSaat:HH:mm}–{bitis:HH:mm}",
                randevu.Hayvan.Musteri.AdSoyad,
                Metinler.Telefon(randevu.Hayvan.Musteri.Telefon),
                randevu.Personel.AdSoyad,
                randevu.Not ?? "—",
            };
            for (int i = 0; i < _satirlar.Count; i++)
                _satirlar[i].Deger.Text = degerler[i];

            // Sadece bekleyen randevu üzerinde işlem yapılabilir (iş kuralı).
            bool bekliyor = randevu.Durum == RandevuDurumu.Bekliyor;
            _btnIptal.Enabled = _btnDuzenle.Enabled = bekliyor;
            _btnTamamla.Enabled = bekliyor && TamamlayabilirMi;
            _btnTamamla.ToolTip = TamamlayabilirMi ? "" : "Muayene kaydını veteriner hekim girer.";
            PerformLayout();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int genislik = Width;
            int etiketGenisligi = this.Olcekle(74);

            _lblBos.Width = genislik;
            _lblBos.Location = new Point(0, this.Olcekle(4));

            _lblHayvan.Location = new Point(0, 0);
            _lblDurum.Location = new Point(0, _lblHayvan.Bottom + this.Olcekle(4));

            int y = _lblDurum.Bottom + this.Olcekle(14);
            foreach (var (etiket, deger) in _satirlar)
            {
                etiket.Location = new Point(0, y);
                deger.Location = new Point(etiketGenisligi, y);
                deger.Width = genislik - etiketGenisligi;
                deger.MaximumSize = new Size(deger.Width, this.Olcekle(40));
                y += Math.Max(etiket.Height, deger.Height) + this.Olcekle(8);
            }

            // Düğmeler en altta: üstte "Tamamla" ve "İptal Et" yan yana, altında "Düzenle" tam genişlikte.
            int bosluk = this.Olcekle(6);
            int yarim = (genislik - bosluk) / 2;
            int h = _btnTamamla.Height;
            int altY = Math.Max(y + this.Olcekle(6) + h + bosluk, Height - h);
            int ustY = altY - h - bosluk;

            _btnTamamla.SetBounds(0, ustY, yarim, h);
            _btnIptal.SetBounds(yarim + bosluk, ustY, genislik - yarim - bosluk, h);
            _btnDuzenle.SetBounds(0, altY, genislik, h);
        }

        private SimpleButton Dugme(string metin, SvgImage ikon, Action tiklaninca)
        {
            var dugme = new SimpleButton { Text = metin, Height = this.Olcekle(36) };
            dugme.ImageOptions.SvgImage = ikon;
            dugme.ImageOptions.SvgImageSize = new Size(16, 16);
            dugme.Click += (_, _) => tiklaninca();
            return dugme;
        }
    }
}
