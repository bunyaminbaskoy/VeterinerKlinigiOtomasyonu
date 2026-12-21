using System.ComponentModel;
using DevExpress.Utils;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Listede bir tür satırı.</summary>
    public record TurSatiri(
        [property: Browsable(false)] int Id,
        [property: DisplayName("Tür Adı")] string Ad,
        [property: DisplayName("Kayıtlı Hayvan")] int HayvanSayisi) : IListeSatiri;

    /// <summary>Hayvan türleri sayfası (sadece yönetici görür). Hayvan eklerken seçilen türler buradan gelir.</summary>
    [DesignerCategory("Code")]
    public class TurSayfasi : BaseListeSayfasi<TurSatiri>
    {
        private readonly TurServisi _servis = new();

        public TurSayfasi()
            : base("Hayvan Türleri", "Hayvan kaydında seçilebilecek türleri (kedi, köpek...) yönetin.", Ikonlar.Turler,
                   "Yeni Tür", "Tür listesi", "tür", "Kayıtlı tür yok.")
        {
        }

        protected override List<TurSatiri> Yukle()
        {
            return _servis.Listele()
                .Select(t => new TurSatiri(t.Id, t.Ad, t.Hayvanlar.Count))
                .ToList();
        }

        protected override void SutunlariAyarla()
        {
            GridStili.AvatarSutunu(Gorunum, nameof(TurSatiri.Ad), Renkler.KartMor);
            GridStili.RozetSutunu(Gorunum, nameof(TurSatiri.HayvanSayisi),
                deger => deger is int sayi && sayi > 0 ? Renkler.KartTurkuaz : Color.Gray);

            var sayi = Gorunum.Columns[nameof(TurSatiri.HayvanSayisi)];
            sayi.DisplayFormat.FormatType = FormatType.Numeric;
            sayi.DisplayFormat.FormatString = "{0} hayvan";
            sayi.Width = 120;
            Gorunum.Columns[nameof(TurSatiri.Ad)].Width = 400;
        }

        protected override int? YeniKayit()
        {
            using var form = new TurDuzenleForm(null);
            return form.ShowDialog(this) == DialogResult.OK ? form.KaydedilenId : null;
        }

        protected override bool Duzenle(int id)
        {
            using var form = new TurDuzenleForm(id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override void Sil(int id) => _servis.Sil(id);

        protected override string SilmeSorusu(TurSatiri satir) => $"\"{satir.Ad}\" türü silinsin mi?";
    }

    /// <summary>Tür ekleme / düzenleme penceresi (tek alan: tür adı).</summary>
    [DesignerCategory("Code")]
    public class TurDuzenleForm : BaseDuzenleForm
    {
        private readonly TurServisi _servis = new();
        private readonly Tur? _tur;
        private readonly DevExpress.XtraEditors.TextEdit _txtAd;

        public TurDuzenleForm(int? id)
            : base(id == null ? "Yeni Tür" : "Türü Düzenle", "Örn. Kedi, Köpek, Kuş, Sürüngen", Ikonlar.Turler)
        {
            _txtAd = MetinKutusu("Tür adı", 50);
            SatirEkle((nameof(Tur.Ad), "Tür adı *", _txtAd));

            if (id != null)
            {
                _tur = _servis.Getir(id.Value) ?? throw new InvalidOperationException("Tür bulunamadı.");
                _txtAd.Text = _tur.Ad;
            }
        }

        protected override void Kaydet()
        {
            Tur tur = _tur ?? new Tur();
            tur.Ad = _txtAd.Text;

            if (_tur == null)
                _servis.Ekle(tur);
            else
                _servis.Guncelle(tur);

            KaydedilenId = tur.Id;
        }
    }
}
