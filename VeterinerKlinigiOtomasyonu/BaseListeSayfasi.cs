using DevExpress.LookAndFeel;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Listede gösterilen her satırın bir Id'si olmalı (düzenle / sil için).</summary>
    public interface IListeSatiri
    {
        int Id { get; }
    }

    /// <summary>
    /// Müşteriler, Hayvanlar gibi "liste + yeni / düzenle / sil" sayfalarının ortak atası.
    ///
    /// - abstract: Tek başına kullanılamaz, mutlaka bir alt sınıf (MusteriSayfasi...) yazılır.
    /// - generic (TSatir): Her sayfa listede kendi satır tipini gösterir (MusteriSatiri, HayvanSatiri).
    ///   "where TSatir : IListeSatiri" kısıtı sayesinde her satırın Id'si olduğu garanti edilir.
    /// - Ortak görünüm (başlık, arama kutusu, düğmeler, liste) ve ortak davranış (yenile, sil onayı,
    ///   çift tıklayınca düzenle) burada BİR KEZ yazılır. Alt sınıflar sadece farklı olan kısmı doldurur.
    /// </summary>
    public abstract class BaseListeSayfasi<TSatir> : BaseSayfa where TSatir : class, IListeSatiri
    {
        private readonly string _baslik;
        private readonly string _kayitBirimi;
        private readonly KartPanel _kart;
        private readonly SearchControl _arama;
        private readonly LabelControl _lblKayitSayisi;
        private readonly SimpleButton _btnDuzenle;
        private readonly SimpleButton _btnSil;
        private readonly Panel _aracCubugu;
        private readonly List<SimpleButton> _ekDugmeler = new();   // alt sınıfların eklediği düğmeler
        private bool _sutunlarAyarlandi;

        /// <summary>Alt sınıfların sütunları ayarlayabilmesi için liste görünümü (protected).</summary>
        protected GridView Gorunum { get; }

        public override string Baslik => _baslik;

        /// <summary>Listede seçili satır (yoksa null).</summary>
        protected TSatir? SeciliSatir => Gorunum.GetFocusedRow() as TSatir;

        protected BaseListeSayfasi(string baslik, string aciklama, SvgImage ikon,
                                   string yeniDugmesiMetni, string kayitBirimi, string bosMesaj)
        {
            _baslik = baslik;
            _kayitBirimi = kayitBirimi;
            Padding = new Padding(this.Olcekle(28), this.Olcekle(20), this.Olcekle(28), this.Olcekle(24));

            // ---------- Üst kısım: ikon, başlık, açıklama ve "Yeni" düğmesi ----------
            var ust = new SayfaBasligi(baslik, aciklama, ikon, yeniDugmesiMetni);
            ust.Dugme.Click += (_, _) => YeniTikla();

            // ---------- Araç çubuğu: arama kutusu + Düzenle / Sil ----------
            var aracCubugu = _aracCubugu = new Panel { Dock = DockStyle.Top, Height = this.Olcekle(52), BackColor = Color.Transparent };

            _arama = new SearchControl { Width = this.Olcekle(340) };
            _arama.Properties.NullValuePrompt = "Ara...";
            _arama.Properties.AutoHeight = false;
            _arama.Height = this.Olcekle(36);
            _arama.Properties.Appearance.Font = new Font("Segoe UI", 10F);

            // Arama kutusunun sağında küçük gri kayıt sayısı (örn. "14 müşteri")
            _lblKayitSayisi = new LabelControl();
            _lblKayitSayisi.Appearance.Font = new Font("Segoe UI", 9.5F);
            _lblKayitSayisi.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

            _btnDuzenle = AracDugmesi("Düzenle", Ikonlar.Duzenle);
            _btnDuzenle.Click += (_, _) => DuzenleTikla();
            _btnSil = AracDugmesi("Sil", Ikonlar.Sil);
            _btnSil.Click += (_, _) => SilTikla();

            aracCubugu.Controls.AddRange(new Control[] { _arama, _lblKayitSayisi, _btnDuzenle, _btnSil });
            aracCubugu.Resize += (_, _) => AracDugmeleriniDiz();

            // ---------- Liste ----------
            GridControl grid = GridStili.ListeOlustur(this, bosMesaj);
            Gorunum = (GridView)grid.MainView;
            _arama.Client = grid;     // arama kutusu listeyi anında filtreler

            Gorunum.FocusedRowChanged += (_, _) => DugmeleriGuncelle();
            Gorunum.RowCountChanged += (_, _) => KayitSayisiniGuncelle();
            Gorunum.RowClick += (_, e) =>
            {
                if (e.Clicks == 2 && e.Button == MouseButtons.Left) DuzenleTikla();
            };
            grid.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) DuzenleTikla();
                else if (e.KeyCode == Keys.Delete) SilTikla();
            };

            // Kartın içinde: üstte araç çubuğu, altında liste.
            // (Dock sırası: önce Fill eklenir, sonra Top; WinForms sondan başa yerleştirir.)
            var icerik = new Panel { BackColor = Color.Transparent };
            icerik.Controls.Add(grid);
            icerik.Controls.Add(aracCubugu);
            grid.Dock = DockStyle.Fill;

            // Sayfanın başlığı zaten üstte yazıyor; kartın ayrıca başlığı yok (tek başlık = sade görünüm).
            _kart = new KartPanel("", icerik) { Margin = Padding.Empty };

            Controls.Add(_kart);
            Controls.Add(ust);

            // Giriş yapan kişinin bu kayıtları değiştirme yetkisi yoksa sayfa "salt okunur" açılır:
            // Yeni / Düzenle / Sil düğmeleri hiç görünmez, liste sadece incelenir.
            if (!DuzenlenebilirMi)
            {
                ust.Dugme.Visible = false;
                _btnDuzenle.Visible = false;
                _btnSil.Visible = false;
            }
        }

        // ================= Alt sınıfların dolduracağı kısımlar =================

        /// <summary>Listede gösterilecek satırları Business katmanından alır.</summary>
        protected abstract List<TSatir> Yukle();

        /// <summary>Yeni kayıt penceresini açar. Kaydedildiyse yeni kaydın Id'sini, vazgeçildiyse null döner.</summary>
        protected abstract int? YeniKayit();

        /// <summary>Düzenleme penceresini açar. Kaydedildiyse true döner.</summary>
        protected abstract bool Duzenle(int id);

        /// <summary>Kaydı siler (Business katmanı kuralları kontrol eder).</summary>
        protected abstract void Sil(int id);

        /// <summary>Silme onayında gösterilecek soru (örn. "Ali Yılmaz silinsin mi?").</summary>
        protected abstract string SilmeSorusu(TSatir satir);

        /// <summary>
        /// Giriş yapan kişi bu sayfadaki kayıtları ekleyip düzenleyebilir mi? Varsayılan: evet.
        /// Rolle sınırlı sayfalar (örn. Muayeneler) override edip Oturum.Yetkisi(...) döner.
        /// </summary>
        protected virtual bool DuzenlenebilirMi => true;

        /// <summary>Sütun genişlikleri, biçimleri vb. Liste ilk dolduğunda bir kez çağrılır.</summary>
        protected virtual void SutunlariAyarla()
        {
        }

        // ================= Ortak davranış =================

        /// <summary>BaseSayfa.Yenile override: listeyi veritabanından yeniden yükler, seçili satırı korur.</summary>
        public override void Yenile() => ListeyiYukle(SeciliSatir?.Id);

        private void ListeyiYukle(int? secilecekId)
        {
            try
            {
                Gorunum.GridControl.DataSource = Yukle();

                if (!_sutunlarAyarlandi)
                {
                    SutunlariAyarla();
                    _sutunlarAyarlandi = true;
                }

                if (secilecekId.HasValue)
                {
                    int satir = Gorunum.LocateByValue(nameof(IListeSatiri.Id), secilecekId.Value);
                    if (satir >= 0) Gorunum.FocusedRowHandle = satir;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"{_baslik} listesi yüklenemedi.\n\nAyrıntı: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            KayitSayisiniGuncelle();
            DugmeleriGuncelle();
        }

        private void YeniTikla()
        {
            if (!DuzenlenebilirMi) return;
            int? yeniId = YeniKayit();
            if (yeniId.HasValue)
            {
                ListeyiYukle(yeniId);
                Bildirim.Goster(this, "Kaydedildi", "Yeni kayıt başarıyla eklendi.", BildirimTuru.Basarili);
            }
        }

        private void DuzenleTikla()
        {
            if (!DuzenlenebilirMi || SeciliSatir is not { } satir) return;
            if (Duzenle(satir.Id))
            {
                ListeyiYukle(satir.Id);
                Bildirim.Goster(this, "Güncellendi", "Değişiklikler kaydedildi.", BildirimTuru.Basarili);
            }
        }

        private void SilTikla()
        {
            if (!DuzenlenebilirMi || SeciliSatir is not { } satir) return;

            var cevap = XtraMessageBox.Show(SilmeSorusu(satir), "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes) return;

            try
            {
                Sil(satir.Id);
                ListeyiYukle(null);
                Bildirim.Goster(this, "Silindi", "Kayıt listeden kaldırıldı.", BildirimTuru.Bilgi);
            }
            catch (DogrulamaException ex)
            {
                // İş kuralı engelledi (örn. müşterinin kayıtlı hayvanı var).
                XtraMessageBox.Show(ex.Message, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Kayıt silinemedi.\n\nAyrıntı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DugmeleriGuncelle()
        {
            bool secili = SeciliSatir != null;
            _btnDuzenle.Enabled = secili;
            _btnSil.Enabled = secili;
            foreach (SimpleButton d in _ekDugmeler) d.Enabled = secili;
        }

        private void KayitSayisiniGuncelle()
        {
            _lblKayitSayisi.Text = $"{Gorunum.DataRowCount} {_kayitBirimi}" + (DuzenlenebilirMi ? "" : "  ·  yalnızca görüntüleme");
            AracDugmeleriniDiz();
        }

        /// <summary>
        /// Araç çubuğuna, Düzenle düğmesinin soluna ek bir düğme koyar (örn. "Yapay Zeka Özeti").
        /// Düğme sadece bir satır seçiliyken etkindir ve tıklanınca seçili satırla çağrılır.
        /// </summary>
        protected SimpleButton AracDugmesiEkle(string metin, Image resim, Action<TSatir> tikla)
        {
            var dugme = new SimpleButton { Text = metin, Height = this.Olcekle(36) };
            dugme.ImageOptions.Image = resim;
            dugme.Width = TextRenderer.MeasureText(metin, dugme.Font).Width + this.Olcekle(52);
            dugme.Click += (_, _) => { if (SeciliSatir is { } satir) tikla(satir); };
            _ekDugmeler.Add(dugme);
            _aracCubugu.Controls.Add(dugme);
            AracDugmeleriniDiz();
            DugmeleriGuncelle();
            return dugme;
        }

        /// <summary>Düğmeleri sağdan sola dizer: Sil, Düzenle, sonra ek düğmeler (gizli olanlar atlanır).</summary>
        private void AracDugmeleriniDiz()
        {
            _lblKayitSayisi.Location = new Point(_arama.Right + this.Olcekle(14), (_arama.Height - _lblKayitSayisi.Height) / 2);
            int sag = _aracCubugu.Width;
            foreach (SimpleButton d in new[] { _btnSil, _btnDuzenle }.Concat(_ekDugmeler))
            {
                if (!DuzenlenebilirMi && (d == _btnSil || d == _btnDuzenle)) continue;   // salt okunurda gizliler
                d.Location = new Point(sag - d.Width, 0);
                sag = d.Left - this.Olcekle(8);
            }
        }

        private SimpleButton AracDugmesi(string metin, SvgImage ikon)
        {
            var dugme = new SimpleButton { Text = metin, Size = new Size(this.Olcekle(118), this.Olcekle(36)) };
            dugme.ImageOptions.SvgImage = ikon;
            dugme.ImageOptions.SvgImageSize = new Size(16, 16);
            return dugme;
        }
    }
}
