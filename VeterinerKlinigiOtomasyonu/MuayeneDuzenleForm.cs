using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Business.YapayZeka;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Muayene ekleme / düzenleme penceresi.
    /// Randevudan açılırsa hayvan, veteriner ve randevu notu hazır gelir.
    ///
    /// Yapay zeka:
    /// - "Yapay Zeka ile Değerlendir": şikâyet (+ isteğe bağlı fotoğraf) ile olası tanılar.
    /// - İlaç güvenlik kontrolü: Tedavi alanından çıkınca veya Kaydet'e basınca yazılan ilaçlar hastanın
    ///   türü, kilosu ve geçmişine göre kontrol edilir; kritik uyarıda kayıt durdurulur.
    /// </summary>
    [DesignerCategory("Code")]
    public class MuayeneDuzenleForm : BaseDuzenleForm
    {
        private readonly MuayeneServisi _servis = new();
        private readonly Muayene? _muayene;
        private readonly int? _randevuId;     // randevudan açıldıysa

        private readonly LookUpEdit _lkpHayvan;
        private readonly LookUpEdit _lkpVeteriner;
        private readonly DateEdit _dtTarih;
        private readonly SpinEdit _spnUcret;
        private readonly MemoEdit _txtSikayet;
        private readonly MemoEdit _txtTani;
        private readonly MemoEdit _txtTedavi;
        private MuayeneAsistaniPaneli? _asistan;   // ilk kullanımda oluşturulur

        // İlaç güvenlik kontrolü
        private readonly IlacKontrolKarti _ilacKarti = new();
        private string? _kontrolEdilenTedavi;            // son kontrolün yapıldığı metin (hasta + tedavi)
        private string? _surenMetin;                     // şu an kontrol edilen metin
        private Task<IlacKontrolu?>? _surenKontrol;
        private CancellationTokenSource? _ilacIptal;

        public MuayeneDuzenleForm(int? id, Randevu? randevu = null)
            : base(id == null ? "Yeni Muayene" : "Muayeneyi Düzenle",
                   randevu == null
                       ? "Yıldızlı (*) alanların doldurulması zorunludur."
                       : $"{randevu.TarihSaat:d MMMM HH:mm} randevusu için muayene kaydı. Kaydedince randevu tamamlanır.",
                   Ikonlar.Muayeneler)
        {
            _lkpHayvan = HayvanSecici();
            _lkpVeteriner = VeterinerSecici();

            // Tarih ve saat birlikte seçilir.
            _dtTarih = EditorHazirla(new DateEdit());
            _dtTarih.Properties.CalendarTimeEditing = DefaultBoolean.True;
            _dtTarih.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            _dtTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            _dtTarih.Properties.EditFormat.FormatType = FormatType.DateTime;
            _dtTarih.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
            _dtTarih.Properties.MaxValue = DateTime.Today.AddDays(1).AddTicks(-1);
            _dtTarih.EditValue = DateTime.Now;

            _spnUcret = EditorHazirla(new SpinEdit());
            _spnUcret.Properties.IsFloatValue = true;
            _spnUcret.Properties.Increment = 50;
            _spnUcret.Properties.MinValue = 0;
            _spnUcret.Properties.MaxValue = 1_000_000;
            _spnUcret.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            _spnUcret.Properties.DisplayFormat.FormatString = "c2";

            _txtSikayet = EditorHazirla(new MemoEdit(), 64);
            _txtSikayet.Properties.MaxLength = 500;
            _txtSikayet.Properties.NullValuePrompt = "Hasta sahibinin anlattığı şikâyet (örn. iştahsızlık, kusma)";

            _txtTani = EditorHazirla(new MemoEdit(), 64);
            _txtTani.Properties.MaxLength = 500;
            _txtTani.Properties.NullValuePrompt = "Konulan tanı";

            _txtTedavi = EditorHazirla(new MemoEdit(), 80);
            _txtTedavi.Properties.MaxLength = 1000;
            _txtTedavi.Properties.NullValuePrompt = "Uygulanan tedavi, yazılan ilaçlar ve dozları";

            SatirEkle((nameof(Muayene.HayvanId), "Hasta *", _lkpHayvan));
            SatirEkle((nameof(Muayene.PersonelId), "Veteriner *", _lkpVeteriner), (nameof(Muayene.Tarih), "Tarih ve saat *", _dtTarih));
            SatirEkle((nameof(Muayene.Sikayet), "Şikâyet *", _txtSikayet));
            SatirEkle((nameof(Muayene.Tani), "Tanı", _txtTani));
            SatirEkle((nameof(Muayene.Tedavi), "Tedavi", _txtTedavi));
            SerbestSatirEkle(_ilacKarti, _ilacKarti.YukseklikHesapla);
            SatirEkle((nameof(Muayene.Ucret), "Ücret (₺)", _spnUcret));

            // İlaç kontrolü: tedavi alanından çıkınca arka planda; metin veya hasta değişince eski sonuç geçersiz.
            _ilacKarti.IcerikDegisti += (_, _) => YerlesimiYenile();
            _txtTedavi.Leave += async (_, _) => await IlacKontrolEtAsync();
            _txtTedavi.EditValueChanged += (_, _) => IlacSonucunuGecersizKil();
            _lkpHayvan.EditValueChanged += (_, _) => IlacSonucunuGecersizKil();
            FormClosed += (_, _) => _ilacIptal?.Cancel();

            // Yapay zeka asistanı: sol altta düğme; basınca pencerenin sağında panel açılır.
            var btnYapayZeka = SolAltDugmesiEkle("Yapay Zeka ile Değerlendir",
                Cizim.IkonuBoya(Ikonlar.YapayZeka, this.Olcekle(18), Renkler.KartMor));
            btnYapayZeka.Click += (_, _) => AsistaniAc();

            if (id != null)
            {
                _muayene = _servis.Getir(id.Value)
                    ?? throw new InvalidOperationException("Muayene bulunamadı.");

                _lkpHayvan.EditValue = _muayene.HayvanId;
                _lkpVeteriner.EditValue = _muayene.PersonelId;
                _dtTarih.EditValue = _muayene.Tarih;
                _txtSikayet.Text = _muayene.Sikayet;
                _txtTani.Text = _muayene.Tani;
                _txtTedavi.Text = _muayene.Tedavi;
                _spnUcret.Value = _muayene.Ucret;
            }
            else if (randevu != null)
            {
                _randevuId = randevu.Id;
                _lkpHayvan.EditValue = randevu.HayvanId;
                _lkpVeteriner.EditValue = randevu.PersonelId;
                _txtSikayet.Text = randevu.Not;
            }
        }

        // ================= Yapay Zeka Asistanı =================

        private void AsistaniAc()
        {
            if (_asistan == null)
            {
                _asistan = new MuayeneAsistaniPaneli((fotograf, iptal) =>
                    new YapayZekaServisi().MuayeneDegerlendirAsync(SeciliId(_lkpHayvan), _txtSikayet.Text, _muayene?.Id, iptal, fotograf));
                _asistan.FormaAktarTiklandi += FormaAktar;
                SagPanelAc(_asistan, this.Olcekle(440));
            }
            _asistan.Degerlendir();
        }

        /// <summary>Seçilen tanıyı ve tedavi önerisini forma yazar (hekim sonra düzenleyebilir).</summary>
        private void FormaAktar(TaniOnerisi tani, MuayeneDegerlendirmesi degerlendirme)
        {
            bool doluMu = !string.IsNullOrWhiteSpace(_txtTani.Text) || !string.IsNullOrWhiteSpace(_txtTedavi.Text);
            if (doluMu && XtraMessageBox.Show(this, "Tanı ve tedavi alanlarında yazı var. Yapay zeka önerisiyle değiştirilsin mi?",
                    "Forma Aktar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string tedavi = degerlendirme.TedaviOnerisi;
            if (degerlendirme.OnerilenTetkikler.Count > 0)
                tedavi += Environment.NewLine + "Önerilen tetkikler: " + string.Join(", ", degerlendirme.OnerilenTetkikler);

            _txtTani.Text = Kisalt(tani.Tani, _txtTani.Properties.MaxLength);
            _txtTedavi.Text = Kisalt(tedavi, _txtTedavi.Properties.MaxLength);
            Bildirim.Goster(this, "Forma aktarıldı", $"\"{tani.Tani}\" tanısı ve tedavi önerisi forma yazıldı. Kaydetmeden önce kontrol edin.",
                BildirimTuru.Basarili);
        }

        // ================= İlaç Güvenlik Kontrolü =================

        /// <summary>Kontrolün anahtarı: hasta değişirse aynı tedavi yeniden kontrol edilmeli.</summary>
        private string KontrolMetni => $"{SeciliId(_lkpHayvan)}|{_txtTedavi.Text.Trim()}";

        /// <summary>Kontrol yapılabilir mi? (tedavi yazılmış, hasta seçili, anahtar var, kullanıcı muayene yapabiliyor)</summary>
        private bool IlacKontroluYapilabilir =>
            _txtTedavi.Text.Trim().Length >= 3 && SeciliId(_lkpHayvan) > 0 &&
            GeminiModeli.AnahtarVarMi && Oturum.Yetkisi(Yetki.MuayeneKaydi);

        private void IlacSonucunuGecersizKil()
        {
            if (_kontrolEdilenTedavi == null && _surenKontrol == null) return;
            if (KontrolMetni == _kontrolEdilenTedavi || KontrolMetni == _surenMetin) return;
            _ilacIptal?.Cancel();
            _surenKontrol = null;
            _surenMetin = null;
            _kontrolEdilenTedavi = null;
            _ilacKarti.Gizle();
        }

        /// <summary>
        /// Tedaviyi kontrol eder ve sonucu kartta gösterir. Aynı metin zaten kontrol ediliyorsa
        /// yeni istek açmaz, süren isteği bekler (Leave + Kaydet aynı anda tetiklendiğinde).
        /// Kontrol yapılamadıysa (internet yok vb.) null döner.
        /// </summary>
        private async Task<IlacKontrolu?> IlacKontrolEtAsync()
        {
            if (!IlacKontroluYapilabilir) return null;
            string metin = KontrolMetni;
            if (metin == _kontrolEdilenTedavi) return _ilacKarti.Sonuc;
            if (_surenKontrol != null && metin == _surenMetin) return await _surenKontrol;

            _ilacIptal?.Cancel();
            var iptal = _ilacIptal = new CancellationTokenSource();
            _surenMetin = metin;
            _surenKontrol = IlacKontrolunuCalistirAsync(metin, iptal.Token);
            return await _surenKontrol;
        }

        private async Task<IlacKontrolu?> IlacKontrolunuCalistirAsync(string metin, CancellationToken iptal)
        {
            _ilacKarti.KontrolEdiliyorGoster();
            try
            {
                IlacKontrolu sonuc = await new YapayZekaServisi().IlacKontroluAsync(
                    SeciliId(_lkpHayvan), _txtTedavi.Text, _txtTani.Text, _muayene?.Id, iptal);
                if (iptal.IsCancellationRequested || IsDisposed) return null;
                _kontrolEdilenTedavi = metin;
                _ilacKarti.SonucGoster(sonuc);
                return sonuc;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch (Exception ex) when (ex is YapayZekaException or DogrulamaException)
            {
                if (!iptal.IsCancellationRequested && !IsDisposed) _ilacKarti.HataGoster(ex.Message);
                return null;
            }
            finally
            {
                if (_surenMetin == metin)
                {
                    _surenMetin = null;
                    _surenKontrol = null;
                }
            }
        }

        /// <summary>
        /// Kaydetmeden önce (BaseDuzenleForm'daki hook): tedavi kontrol edilmemişse kontrol eder.
        /// - Sorun yoksa veya kontrol yapılamadıysa kayda devam edilir.
        /// - Uyarı yeni çıktıysa kayıt durur; hekim uyarıyı okuyup tekrar Kaydet'e basar.
        /// - Kritik uyarıya rağmen kaydedilecekse ayrıca onay istenir.
        /// </summary>
        protected override async Task<bool> KaydetmedenOnceAsync()
        {
            if (!IlacKontroluYapilabilir) return true;

            bool yeniKontrol = KontrolMetni != _kontrolEdilenTedavi;
            IlacKontrolu? sonuc;
            if (yeniKontrol)
            {
                string eskiMetin = KaydetDugmesi.Text;
                KaydetDugmesi.Text = "Kontrol…";
                KaydetDugmesi.Enabled = false;
                try
                {
                    sonuc = await IlacKontrolEtAsync();
                }
                finally
                {
                    if (!IsDisposed)
                    {
                        KaydetDugmesi.Text = eskiMetin;
                        KaydetDugmesi.Enabled = true;
                    }
                }
                if (IsDisposed) return false;
            }
            else
            {
                sonuc = _ilacKarti.Sonuc;
            }

            if (sonuc == null || sonuc.Durum == IlacRiskDurumu.Guvenli) return true;

            if (yeniKontrol)
            {
                // Uyarı az önce çıktı: kaydetme, hekimin kartı görmesini sağla.
                System.Media.SystemSounds.Exclamation.Play();
                return false;
            }

            if (sonuc.Durum == IlacRiskDurumu.Tehlikeli)
                return XtraMessageBox.Show(this,
                    "Yazılan tedavide KRİTİK bir ilaç uyarısı var:\n\n" +
                    string.Join("\n", sonuc.Uyarilar.Where(u => u.Seviye == UyariSeviyesi.Kritik).Select(u => "• " + u.Ilac)) +
                    "\n\nYine de kaydetmek istiyor musunuz?",
                    "Kritik İlaç Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                    == DialogResult.Yes;

            return true;   // "Dikkat" uyarısı görüldü, ikinci basışta kaydedilir
        }

        private static string Kisalt(string metin, int uzunluk) =>
            metin.Length <= uzunluk ? metin : metin[..(uzunluk - 1)].TrimEnd() + "…";

        protected override void Kaydet()
        {
            if (_dtTarih.EditValue is not DateTime tarih)
                throw new DogrulamaException(nameof(Muayene.Tarih), "Lütfen muayene tarihini seçiniz.");

            Muayene muayene = _muayene ?? new Muayene();
            muayene.HayvanId = SeciliId(_lkpHayvan);
            muayene.PersonelId = SeciliId(_lkpVeteriner);
            muayene.Tarih = tarih;
            muayene.Sikayet = _txtSikayet.Text;
            muayene.Tani = BosIseNull(_txtTani.Text);
            muayene.Tedavi = BosIseNull(_txtTedavi.Text);
            muayene.Ucret = _spnUcret.Value;

            if (_randevuId.HasValue)
                _servis.RandevudanEkle(muayene, _randevuId.Value);   // muayene + randevu tamamlandı
            else if (_muayene == null)
                _servis.Ekle(muayene);
            else
                _servis.Guncelle(muayene);

            KaydedilenId = muayene.Id;
        }
    }
}
