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
        private readonly SimpleButton _btnYeni;
        private readonly SimpleButton _btnDuzenle;
        private readonly SimpleButton _btnSil;
        private bool _sutunlarAyarlandi;

        /// <summary>Alt sınıfların sütunları ayarlayabilmesi için liste görünümü (protected).</summary>
        protected GridView Gorunum { get; }

        public override string Baslik => _baslik;

        /// <summary>Listede seçili satır (yoksa null).</summary>
        protected TSatir? SeciliSatir => Gorunum.GetFocusedRow() as TSatir;

        protected BaseListeSayfasi(string baslik, string aciklama, SvgImage ikon,
                                   string yeniDugmesiMetni, string listeBasligi, string kayitBirimi, string bosMesaj)
        {
            _baslik = baslik;
            _kayitBirimi = kayitBirimi;
            Padding = new Padding(this.Olcekle(28), this.Olcekle(20), this.Olcekle(28), this.Olcekle(24));

            // ---------- Üst kısım: ikon, başlık, açıklama ve "Yeni" düğmesi ----------
            var ust = new Panel { Dock = DockStyle.Top, Height = this.Olcekle(84), BackColor = Color.Transparent };

            var rozet = new IkonRozeti(ikon, 52, Renkler.Marka) { Location = new Point(this.Olcekle(8), this.Olcekle(10)) };

            var lblBaslik = new LabelControl { Text = baslik };
            lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 20F);
            lblBaslik.Location = new Point(rozet.Right + this.Olcekle(14), this.Olcekle(4));

            var lblAciklama = new LabelControl { Text = aciklama };
            lblAciklama.Appearance.Font = new Font("Segoe UI", 10F);
            lblAciklama.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            lblAciklama.Location = new Point(lblBaslik.Left + this.Olcekle(2), this.Olcekle(44));

            _btnYeni = new SimpleButton { Text = yeniDugmesiMetni, Size = new Size(this.Olcekle(170), this.Olcekle(42)) };
            _btnYeni.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            _btnYeni.Appearance.Font = new Font("Segoe UI Semibold", 10F);
            _btnYeni.Appearance.Options.UseBackColor = true;
            _btnYeni.Appearance.Options.UseFont = true;
            _btnYeni.ImageOptions.Image = Cizim.IkonuBoya(Ikonlar.Ekle, this.Olcekle(16), Color.White);
            _btnYeni.Click += (_, _) => YeniTikla();

            ust.Controls.AddRange(new Control[] { rozet, lblBaslik, lblAciklama, _btnYeni });
            ust.Resize += (_, _) => _btnYeni.Location =
                new Point(ust.Width - _btnYeni.Width - this.Olcekle(8), this.Olcekle(14));

            // ---------- Araç çubuğu: arama kutusu + Düzenle / Sil ----------
            var aracCubugu = new Panel { Dock = DockStyle.Top, Height = this.Olcekle(52), BackColor = Color.Transparent };

            _arama = new SearchControl { Width = this.Olcekle(340) };
            _arama.Properties.NullValuePrompt = "Listede ara...";
            _arama.Properties.AutoHeight = false;
            _arama.Height = this.Olcekle(36);
            _arama.Properties.Appearance.Font = new Font("Segoe UI", 10F);

            _btnDuzenle = AracDugmesi("Düzenle", Ikonlar.Duzenle);
            _btnDuzenle.Click += (_, _) => DuzenleTikla();
            _btnSil = AracDugmesi("Sil", Ikonlar.Sil);
            _btnSil.Click += (_, _) => SilTikla();

            aracCubugu.Controls.AddRange(new Control[] { _arama, _btnDuzenle, _btnSil });
            aracCubugu.Resize += (_, _) =>
            {
                _btnSil.Location = new Point(aracCubugu.Width - _btnSil.Width, 0);
                _btnDuzenle.Location = new Point(_btnSil.Left - _btnDuzenle.Width - this.Olcekle(8), 0);
            };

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

            _kart = new KartPanel(listeBasligi, icerik) { Margin = Padding.Empty };

            Controls.Add(_kart);
            Controls.Add(ust);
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
            int? yeniId = YeniKayit();
            if (yeniId.HasValue)
                ListeyiYukle(yeniId);
        }

        private void DuzenleTikla()
        {
            if (SeciliSatir is not { } satir) return;
            if (Duzenle(satir.Id))
                ListeyiYukle(satir.Id);
        }

        private void SilTikla()
        {
            if (SeciliSatir is not { } satir) return;

            var cevap = XtraMessageBox.Show(SilmeSorusu(satir), "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes) return;

            try
            {
                Sil(satir.Id);
                ListeyiYukle(null);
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
        }

        private void KayitSayisiniGuncelle()
        {
            _kart.Aciklama = $"{Gorunum.DataRowCount} {_kayitBirimi}";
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
