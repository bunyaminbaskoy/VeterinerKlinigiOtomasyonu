using System.ComponentModel;
using DevExpress.Utils;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Listede bir müşteri satırı. "record": sadece veri taşıyan, değiştirilemez küçük sınıf.
    /// DisplayName -> sütun başlığı, Browsable(false) -> sütun gizli.
    /// </summary>
    public record MusteriSatiri(
        [property: Browsable(false)] int Id,
        [property: DisplayName("Ad Soyad")] string AdSoyad,
        [property: DisplayName("Telefon")] string Telefon,
        [property: DisplayName("E-posta")] string? Eposta,
        [property: DisplayName("Adres")] string? Adres,
        [property: DisplayName("Hayvan")] int HayvanSayisi,
        [property: DisplayName("Kayıt Tarihi")] DateTime KayitTarihi) : IListeSatiri;

    /// <summary>Müşteriler sayfası. Ortak her şey BaseListeSayfasi'ndan gelir; burada sadece müşteriye özel kısımlar var.</summary>
    [DesignerCategory("Code")]
    public class MusteriSayfasi : BaseListeSayfasi<MusteriSatiri>
    {
        private readonly MusteriServisi _servis = new();

        public MusteriSayfasi()
            : base("Müşteriler", "Hayvan sahiplerini kaydedin, arayın ve bilgilerini güncelleyin.", Ikonlar.Musteriler,
                   "Yeni Müşteri", "Müşteri listesi", "müşteri", "Henüz kayıtlı müşteri yok. \"Yeni Müşteri\" ile ekleyebilirsiniz.")
        {
        }

        protected override List<MusteriSatiri> Yukle()
        {
            return _servis.Listele()
                .Select(m => new MusteriSatiri(m.Id, m.AdSoyad, Metinler.Telefon(m.Telefon), m.Eposta, m.Adres,
                                               m.Hayvanlar.Count, m.KayitTarihi))
                .ToList();
        }

        protected override void SutunlariAyarla()
        {
            GridStili.AvatarSutunu(Gorunum, nameof(MusteriSatiri.AdSoyad), Renkler.Marka);
            GridStili.RozetSutunu(Gorunum, nameof(MusteriSatiri.HayvanSayisi),
                deger => deger is int sayi && sayi > 0 ? Renkler.KartMor : Color.Gray);

            var hayvan = Gorunum.Columns[nameof(MusteriSatiri.HayvanSayisi)];
            hayvan.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
            hayvan.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            hayvan.DisplayFormat.FormatType = FormatType.Numeric;
            hayvan.DisplayFormat.FormatString = "{0} hayvan";

            var tarih = Gorunum.Columns[nameof(MusteriSatiri.KayitTarihi)];
            tarih.DisplayFormat.FormatType = FormatType.DateTime;
            tarih.DisplayFormat.FormatString = "dd.MM.yyyy";

            // Göreli genişlikler (liste genişliği değişince oranlar korunur).
            Gorunum.Columns[nameof(MusteriSatiri.AdSoyad)].Width = 220;
            Gorunum.Columns[nameof(MusteriSatiri.Telefon)].Width = 140;
            Gorunum.Columns[nameof(MusteriSatiri.Eposta)].Width = 200;
            Gorunum.Columns[nameof(MusteriSatiri.Adres)].Width = 260;
            hayvan.Width = 100;
            tarih.Width = 110;
        }

        protected override int? YeniKayit()
        {
            using var form = new MusteriDuzenleForm(null);
            return form.ShowDialog(this) == DialogResult.OK ? form.KaydedilenId : null;
        }

        protected override bool Duzenle(int id)
        {
            using var form = new MusteriDuzenleForm(id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override void Sil(int id) => _servis.Sil(id);

        protected override string SilmeSorusu(MusteriSatiri satir) =>
            $"\"{satir.AdSoyad}\" adlı müşteri silinsin mi?";
    }
}
