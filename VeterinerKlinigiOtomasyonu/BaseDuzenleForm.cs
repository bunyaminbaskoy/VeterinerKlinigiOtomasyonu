using DevExpress.LookAndFeel;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Kayıt ekleme / düzenleme pencerelerinin (Müşteri, Hayvan...) ortak atası.
    ///
    /// - Ortak görünüm: ikonlu başlık, alanlar, hata yazısı, Kaydet / İptal düğmeleri.
    /// - Template Method deseni: "Kaydet" düğmesine basılınca neler olacağı (hataları temizle,
    ///   kaydetmeyi dene, hata varsa ilgili alanı işaretle, başarılıysa pencereyi kapat) burada
    ///   sabittir. Sadece "asıl kaydetme" adımı (abstract Kaydet) alt sınıflara bırakılmıştır.
    /// - Business katmanından gelen DogrulamaException'daki AlanAdi'na bakarak hatalı kutuyu
    ///   kırmızı ünlemle işaretler (örn. AlanAdi = "Telefon" ise telefon kutusu).
    /// - Kaydetmeden önce alt sınıflar isterse beklenebilir (async) bir kontrol yapabilir
    ///   (KaydetmedenOnceAsync, "hook" metot). Örn. muayenede yapay zeka ile ilaç güvenlik kontrolü.
    /// </summary>
    public abstract class BaseDuzenleForm : XtraForm
    {
        private readonly Dictionary<string, BaseEdit> _alanlar = new();
        private readonly List<Control[]> _satirlar = new();
        private readonly Dictionary<Control, Func<int, int>> _serbestSatirlar = new();   // kontrol → genişliğe göre yükseklik
        private bool _kaydediliyor;
        private readonly DXErrorProvider _hataSaglayici = new();
        private readonly IkonRozeti _rozet;
        private readonly LabelControl _lblBaslik;
        private readonly LabelControl _lblAltBaslik;
        private readonly LabelControl _lblHata;
        private readonly SimpleButton _btnKaydet;
        private readonly SimpleButton _btnIptal;
        private readonly int _icerikGenisligi;          // alanların bulunduğu sol kısmın genişliği
        private SimpleButton? _solAltDugme;             // örn. "Yapay Zeka ile Değerlendir"
        private Control? _sagPanel;                     // sağa açılan yan panel (örn. yapay zeka asistanı)
        private int _sagPanelGenisligi;                 // yan panelin o an görünen genişliği (animasyonda büyür)

        /// <summary>Kaydedilen kaydın Id'si. Liste sayfası yeni kaydı seçili göstermek için kullanır.</summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int KaydedilenId { get; protected set; }

        protected BaseDuzenleForm(string baslik, string altBaslik, SvgImage ikon)
        {
            Text = baslik;
            AutoScaleMode = AutoScaleMode.None;     // ölçüleri kendimiz Olcekle ile hesaplıyoruz
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            _icerikGenisligi = this.Olcekle(580);
            ClientSize = new Size(_icerikGenisligi, this.Olcekle(400));
            IconOptions.ShowIcon = false;
            _hataSaglayici.ContainerControl = this;

            _rozet = new IkonRozeti(ikon, 46, Renkler.Marka);

            _lblBaslik = new LabelControl { Text = baslik };
            _lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 15F);

            _lblAltBaslik = new LabelControl { Text = altBaslik };
            _lblAltBaslik.Appearance.Font = new Font("Segoe UI", 9.5F);
            _lblAltBaslik.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

            _lblHata = new LabelControl { Visible = false, AutoSizeMode = LabelAutoSizeMode.Vertical };
            _lblHata.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
            _lblHata.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
            _lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

            _btnKaydet = new SimpleButton { Text = "Kaydet", Size = new Size(this.Olcekle(130), this.Olcekle(40)) };
            _btnKaydet.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            _btnKaydet.Appearance.Font = new Font("Segoe UI Semibold", 10F);
            _btnKaydet.Appearance.Options.UseBackColor = true;
            _btnKaydet.Appearance.Options.UseFont = true;
            _btnKaydet.ImageOptions.Image = Cizim.IkonuBoya(Ikonlar.Kaydet, this.Olcekle(16), Color.White);
            _btnKaydet.Click += (_, _) => KaydetTikla();

            _btnIptal = new SimpleButton { Text = "İptal", Size = new Size(this.Olcekle(110), this.Olcekle(40)) };
            _btnIptal.DialogResult = DialogResult.Cancel;

            AcceptButton = _btnKaydet;
            CancelButton = _btnIptal;
            Controls.AddRange(new Control[] { _rozet, _lblBaslik, _lblAltBaslik, _lblHata, _btnKaydet, _btnIptal });
        }

        // ================= Alt sınıfların kullanacağı yardımcılar =================

        /// <summary>
        /// Pencereye bir satır ekler. Bir satırda 1 veya 2 alan olabilir; alanlar yan yana eşit genişlikte dizilir.
        /// alanAdi, Business katmanındaki property adıdır (nameof(Musteri.Telefon) gibi); hata gösterirken kullanılır.
        /// </summary>
        protected void SatirEkle(params (string AlanAdi, string Etiket, BaseEdit Editor)[] alanlar)
        {
            var satir = new List<Control>();
            foreach (var (alanAdi, etiket, editor) in alanlar)
            {
                var lbl = new LabelControl { Text = etiket };
                lbl.Appearance.Font = new Font("Segoe UI Semibold", 9F);
                lbl.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

                _alanlar[alanAdi] = editor;
                editor.EditValueChanged += (_, _) => _hataSaglayici.SetError(editor, null);

                Controls.Add(lbl);
                Controls.Add(editor);
                satir.Add(lbl);
                satir.Add(editor);
            }
            _satirlar.Add(satir.ToArray());
        }

        /// <summary>
        /// Tam genişlikte, etiketsiz bir satır ekler (örn. uyarı kartı). Yüksekliği içeriğe göre değişebilir:
        /// yukseklik fonksiyonu verilen genişlikte kaç piksel gerektiğini döner; 0 dönerse satır gizlenir.
        /// İçerik değişince YerlesimiYenile çağrılmalıdır.
        /// </summary>
        protected void SerbestSatirEkle(Control kontrol, Func<int, int> yukseklik)
        {
            _serbestSatirlar[kontrol] = yukseklik;
            Controls.Add(kontrol);
            _satirlar.Add(new[] { kontrol });
        }

        /// <summary>Alanları yeniden dizer (örn. bir kartın yüksekliği değiştiğinde).</summary>
        protected void YerlesimiYenile()
        {
            if (IsHandleCreated && !IsDisposed) YerlesimiYap();
        }

        /// <summary>Kaydet düğmesi (alt sınıflar uzun süren kontrollerde metnini değiştirebilir).</summary>
        protected SimpleButton KaydetDugmesi => _btnKaydet;

        /// <summary>Modern görünümlü tek satırlık metin kutusu.</summary>
        protected TextEdit MetinKutusu(string ipucu = "", int maksimumUzunluk = 0)
        {
            var kutu = new TextEdit();
            kutu.Properties.NullValuePrompt = ipucu;
            kutu.Properties.MaxLength = maksimumUzunluk;
            return EditorHazirla(kutu);
        }

        /// <summary>Editörün yüksekliğini ve yazı tipini ortak hale getirir.</summary>
        protected T EditorHazirla<T>(T editor, int yukseklik = 38) where T : BaseEdit
        {
            editor.Properties.AutoHeight = false;
            editor.Height = this.Olcekle(yukseklik);
            editor.Properties.Appearance.Font = new Font("Segoe UI", 10.5F);
            editor.Properties.Appearance.Options.UseFont = true;
            return editor;
        }

        /// <summary>Boş metni null'a çevirir (isteğe bağlı alanlar için).</summary>
        protected static string? BosIseNull(string? metin) => string.IsNullOrWhiteSpace(metin) ? null : metin;

        /// <summary>
        /// Hayvan seçme kutusu (Randevu, Muayene ve Aşı pencerelerinde ortak).
        /// "Pamuk (Kedi) · Ayşe Yılmaz" şeklinde görünür; hayvan veya sahip adı yazdıkça liste süzülür.
        /// </summary>
        protected LookUpEdit HayvanSecici()
        {
            var secici = EditorHazirla(new LookUpEdit());
            secici.Properties.DataSource = new HayvanServisi().Listele()
                .Select(h => new
                {
                    h.Id,
                    Gorunen = $"{h.Ad} ({h.Tur.Ad}) · {h.Musteri.AdSoyad}",
                    Hayvan = h.Ad,
                    Tur = h.Tur.Ad,
                    Sahibi = h.Musteri.AdSoyad,
                    Telefon = Metinler.Telefon(h.Musteri.Telefon),
                })
                .ToList();
            secici.Properties.DisplayMember = "Gorunen";
            secici.Properties.ValueMember = "Id";
            secici.Properties.Columns.Add(new LookUpColumnInfo("Hayvan", "Hayvan"));
            secici.Properties.Columns.Add(new LookUpColumnInfo("Tur", "Tür"));
            secici.Properties.Columns.Add(new LookUpColumnInfo("Sahibi", "Sahibi"));
            secici.Properties.Columns.Add(new LookUpColumnInfo("Telefon", "Telefon"));
            secici.Properties.SearchMode = SearchMode.AutoFilter;
            secici.Properties.TextEditStyle = TextEditStyles.Standard;
            secici.Properties.PopupWidth = this.Olcekle(520);
            secici.Properties.NullText = "";
            secici.Properties.NullValuePrompt = "Hayvan veya sahip adı yazın";
            return secici;
        }

        /// <summary>Veteriner seçme kutusu. Tek veteriner varsa o seçili gelir.</summary>
        protected LookUpEdit VeterinerSecici()
        {
            var secici = EditorHazirla(new LookUpEdit());
            var veterinerler = new PersonelServisi().VeterinerleriListele()
                .Select(p => new { p.Id, p.AdSoyad })
                .ToList();
            secici.Properties.DataSource = veterinerler;
            secici.Properties.DisplayMember = "AdSoyad";
            secici.Properties.ValueMember = "Id";
            secici.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Veteriner"));
            secici.Properties.ShowHeader = false;
            secici.Properties.ShowFooter = false;
            secici.Properties.NullText = "";
            secici.Properties.NullValuePrompt = "Veteriner seçin";
            if (veterinerler.Count == 1)
                secici.EditValue = veterinerler[0].Id;
            return secici;
        }

        /// <summary>Kaydet / İptal ile aynı hizada, sol alta ek bir düğme koyar.</summary>
        protected SimpleButton SolAltDugmesiEkle(string metin, Image? resim = null)
        {
            _solAltDugme = new SimpleButton { Text = metin, Height = this.Olcekle(40) };
            _solAltDugme.Appearance.Font = new Font("Segoe UI Semibold", 9.75F);
            _solAltDugme.Appearance.Options.UseFont = true;
            _solAltDugme.ImageOptions.Image = resim;
            _solAltDugme.Width = TextRenderer.MeasureText(metin, _solAltDugme.Appearance.Font).Width + this.Olcekle(resim == null ? 32 : 58);
            Controls.Add(_solAltDugme);
            return _solAltDugme;
        }

        /// <summary>
        /// Pencerenin sağına bir yan panel açar. Pencere sağa doğru kayarak genişler (animasyon),
        /// ekranın ortasında kalması için aynı anda sola da biraz kayar.
        /// </summary>
        protected void SagPanelAc(Control panel, int genislik)
        {
            if (_sagPanel != null) return;
            _sagPanel = panel;
            panel.Width = genislik;
            Controls.Add(panel);

            int baslangicSol = Left;
            Rectangle ekran = Screen.FromControl(this).WorkingArea;
            var animasyon = new Animasyon(320, t =>
            {
                _sagPanelGenisligi = (int)(genislik * t);
                int sol = baslangicSol - (int)(genislik / 2.0 * t);
                Left = Math.Max(ekran.Left, Math.Min(sol, ekran.Right - Width));
                YerlesimiYap();
            });
            animasyon.Baslat();
            FormClosed += (_, _) => animasyon.Dispose();
        }

        /// <summary>Seçim kutusundaki Id'yi verir; seçim yapılmamışsa 0 (Business "geçerli seçiniz" der).</summary>
        protected static int SeciliId(LookUpEdit secici) => secici.EditValue is int id ? id : 0;

        // ================= Template Method =================

        /// <summary>
        /// Asıl kaydetme işi: alanlardan nesneyi doldurup servise gönderir.
        /// Hata olursa DogrulamaException fırlatır; gerisini bu sınıf halleder.
        /// </summary>
        protected abstract void Kaydet();

        /// <summary>
        /// Kaydetmeden hemen önce çalışan, isteğe bağlı adım ("hook"). Varsayılanı hiçbir şey yapmaz.
        /// Alt sınıf override ederek beklenebilir bir kontrol yapabilir; false dönerse kayıt yapılmaz.
        /// </summary>
        protected virtual Task<bool> KaydetmedenOnceAsync() => Task.FromResult(true);

        private async void KaydetTikla()
        {
            if (_kaydediliyor) return;   // kontrol sürerken ikinci tıklamayı yok say
            HatalariTemizle();
            _kaydediliyor = true;
            try
            {
                if (!await KaydetmedenOnceAsync() || IsDisposed) return;
                Kaydet();
                DialogResult = DialogResult.OK;   // pencere kapanır
            }
            catch (DogrulamaException ex)
            {
                HataGoster(ex);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Kayıt yapılamadı.\n\nAyrıntı: " + (ex.InnerException?.Message ?? ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _kaydediliyor = false;
            }
        }

        private void HataGoster(DogrulamaException ex)
        {
            _lblHata.Text = ex.Message;
            _lblHata.Visible = true;

            if (ex.AlanAdi != null && _alanlar.TryGetValue(ex.AlanAdi, out BaseEdit? editor))
            {
                _hataSaglayici.SetError(editor, ex.Message, ErrorType.Critical);
                editor.Focus();
            }
            YerlesimiYap();
        }

        private void HatalariTemizle()
        {
            _lblHata.Visible = false;
            _hataSaglayici.ClearErrors();
        }

        // ================= Yerleşim =================

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            YerlesimiYap();
            if (_satirlar.Count > 0) _satirlar[0][1].Focus();   // ilk kutuya odaklan
        }

        /// <summary>Kontrolleri yukarıdan aşağıya dizer ve pencere yüksekliğini içeriğe göre ayarlar.</summary>
        private void YerlesimiYap()
        {
            int kenar = this.Olcekle(28);
            int bosluk = this.Olcekle(16);
            int genislik = _icerikGenisligi - 2 * kenar;

            _rozet.Location = new Point(kenar, this.Olcekle(24));
            _lblBaslik.Location = new Point(_rozet.Right + this.Olcekle(14), _rozet.Top - this.Olcekle(2));
            _lblAltBaslik.Location = new Point(_lblBaslik.Left + this.Olcekle(1), _lblBaslik.Bottom + this.Olcekle(2));

            int y = _rozet.Bottom + this.Olcekle(26);
            foreach (Control[] satir in _satirlar)
            {
                if (satir.Length == 1 && _serbestSatirlar.TryGetValue(satir[0], out Func<int, int>? yukseklikHesapla))
                {
                    int h = yukseklikHesapla(genislik);
                    satir[0].Visible = h > 0;
                    if (h <= 0) continue;
                    satir[0].Bounds = new Rectangle(kenar, y, genislik, h);
                    y += h + bosluk;
                    continue;
                }

                int alanSayisi = satir.Length / 2;
                int alanGenisligi = (genislik - (alanSayisi - 1) * bosluk) / alanSayisi;
                int satirYuksekligi = 0;

                for (int i = 0; i < alanSayisi; i++)
                {
                    Control etiket = satir[i * 2], editor = satir[i * 2 + 1];
                    int x = kenar + i * (alanGenisligi + bosluk);
                    etiket.Location = new Point(x, y);
                    editor.Location = new Point(x, etiket.Bottom + this.Olcekle(6));
                    editor.Width = alanGenisligi;
                    satirYuksekligi = Math.Max(satirYuksekligi, editor.Bottom - y);
                }
                y += satirYuksekligi + bosluk;
            }

            if (_lblHata.Visible)
            {
                _lblHata.Width = genislik;
                _lblHata.Location = new Point(kenar, y);
                y = _lblHata.Bottom + bosluk;
            }

            y += this.Olcekle(8);
            _btnKaydet.Location = new Point(_icerikGenisligi - kenar - _btnKaydet.Width, y);
            _btnIptal.Location = new Point(_btnKaydet.Left - this.Olcekle(10) - _btnIptal.Width, y);
            if (_solAltDugme != null)
                _solAltDugme.Location = new Point(kenar, y);
            ClientSize = new Size(_icerikGenisligi + _sagPanelGenisligi, _btnKaydet.Bottom + this.Olcekle(24));

            // Yan panel: içerik alanının sağında, pencerenin tam boyu.
            if (_sagPanel != null)
                _sagPanel.Bounds = new Rectangle(_icerikGenisligi, 0, _sagPanel.Width, ClientSize.Height);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _hataSaglayici.Dispose();
            base.Dispose(disposing);
        }
    }
}
