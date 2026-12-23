using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Listede bir hayvan satırı (tür ve sahip bilgisiyle birlikte).</summary>
    public record HayvanSatiri(
        [property: Browsable(false)] int Id,
        [property: DisplayName("Adı")] string Ad,
        [property: DisplayName("Tür")] string Tur,
        [property: DisplayName("Cins")] string? Cins,
        [property: DisplayName("Cinsiyet")] string Cinsiyet,
        [property: DisplayName("Yaş")] string Yas,
        [property: DisplayName("Kilo")] decimal Kilo,
        [property: DisplayName("Sahibi")] string Sahibi,
        [property: DisplayName("Sahip Telefonu")] string Telefon,
        [property: DisplayName("Çip No")] string? CipNo) : IListeSatiri;

    /// <summary>Hayvanlar (hastalar) sayfası.</summary>
    [DesignerCategory("Code")]
    public class HayvanSayfasi : BaseListeSayfasi<HayvanSatiri>
    {
        private readonly HayvanServisi _servis = new();
        private readonly MusteriServisi _musteriServisi = new();

        // Türlere sırayla verilecek rozet renkleri.
        private static readonly Color[] TurRenkleri =
        {
            Renkler.KartTurkuaz, Renkler.KartMavi, Renkler.KartMor, Renkler.KartTuruncu,
            ColorTranslator.FromHtml("#DB2777"), ColorTranslator.FromHtml("#65A30D"),
        };

        public HayvanSayfasi()
            : base("Hayvanlar", "Kliniğe kayıtlı hastaları, türlerini ve sahiplerini yönetin.", Ikonlar.Hayvanlar,
                   "Yeni Hayvan", "Hasta listesi", "hayvan", "Henüz kayıtlı hayvan yok. \"Yeni Hayvan\" ile ekleyebilirsiniz.")
        {
            // Seçili hasta için yapay zeka özeti
            AracDugmesiEkle("Yapay Zeka Özeti", Cizim.IkonuBoya(Ikonlar.YapayZeka, this.Olcekle(18), Renkler.KartMor), satir =>
            {
                using var form = new HastaOzetiFormu(satir.Id);
                form.ShowDialog(FindForm());
            });
        }

        protected override List<HayvanSatiri> Yukle()
        {
            return _servis.Listele()
                .Select(h => new HayvanSatiri(h.Id, h.Ad, h.Tur.Ad, h.Cins, Metinler.Cinsiyet(h.Cinsiyet),
                                              Metinler.Yas(h.DogumTarihi), h.Kilo, h.Musteri.AdSoyad,
                                              Metinler.Telefon(h.Musteri.Telefon), h.CipNo))
                .ToList();
        }

        protected override void SutunlariAyarla()
        {
            GridStili.AvatarSutunu(Gorunum, nameof(HayvanSatiri.Ad), Renkler.KartMor);
            GridStili.RozetSutunu(Gorunum, nameof(HayvanSatiri.Tur), deger => TurRengi(deger as string));
            GridStili.RozetSutunu(Gorunum, nameof(HayvanSatiri.Cinsiyet), deger =>
                deger as string == "Dişi" ? ColorTranslator.FromHtml("#DB2777") : Renkler.KartMavi);

            var kilo = Gorunum.Columns[nameof(HayvanSatiri.Kilo)];
            kilo.DisplayFormat.FormatType = FormatType.Numeric;
            kilo.DisplayFormat.FormatString = "0.## kg";
            kilo.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near;
            kilo.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near;

            Gorunum.Columns[nameof(HayvanSatiri.Ad)].Width = 160;
            Gorunum.Columns[nameof(HayvanSatiri.Tur)].Width = 100;
            Gorunum.Columns[nameof(HayvanSatiri.Cins)].Width = 130;
            Gorunum.Columns[nameof(HayvanSatiri.Cinsiyet)].Width = 90;
            Gorunum.Columns[nameof(HayvanSatiri.Yas)].Width = 90;
            kilo.Width = 80;
            Gorunum.Columns[nameof(HayvanSatiri.Sahibi)].Width = 160;
            Gorunum.Columns[nameof(HayvanSatiri.Telefon)].Width = 130;
            Gorunum.Columns[nameof(HayvanSatiri.CipNo)].Width = 150;
        }

        /// <summary>Aynı tür her zaman aynı renkte görünsün diye adın harflerinden bir sıra numarası üretir.</summary>
        private static Color TurRengi(string? tur)
        {
            if (string.IsNullOrEmpty(tur)) return Color.Gray;
            int toplam = tur.Sum(c => c);
            return TurRenkleri[toplam % TurRenkleri.Length];
        }

        protected override int? YeniKayit()
        {
            // Hayvan mutlaka bir müşteriye bağlı olmalı (iş kuralı); önce müşteri var mı bakalım.
            if (_musteriServisi.Listele().Count == 0)
            {
                XtraMessageBox.Show("Hayvan eklemeden önce en az bir müşteri (hayvan sahibi) kaydetmelisiniz.\n\n" +
                                    "Sol menüden \"Müşteriler\" sayfasına geçebilirsiniz.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            using var form = new HayvanDuzenleForm(null);
            return form.ShowDialog(this) == DialogResult.OK ? form.KaydedilenId : null;
        }

        protected override bool Duzenle(int id)
        {
            using var form = new HayvanDuzenleForm(id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override void Sil(int id) => _servis.Sil(id);

        protected override string SilmeSorusu(HayvanSatiri satir) =>
            $"\"{satir.Ad}\" ({satir.Tur}, sahibi: {satir.Sahibi}) kaydı silinsin mi?";
    }
}
