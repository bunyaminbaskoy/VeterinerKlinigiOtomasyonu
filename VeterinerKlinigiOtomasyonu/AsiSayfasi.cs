using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Listede bir aşı satırı.</summary>
    public record AsiSatiri(
        [property: Browsable(false)] int Id,
        [property: DisplayName("Hasta")] string Hayvan,
        [property: DisplayName("Sahibi")] string Sahibi,
        [property: DisplayName("Telefon")] string Telefon,
        [property: DisplayName("Aşı")] string AsiAdi,
        [property: DisplayName("Yapıldı")] DateTime YapilmaTarihi,
        [property: DisplayName("Sonraki Doz")] DateTime? SonrakiTarih,
        [property: DisplayName("Durum")] string Durum) : IListeSatiri;

    /// <summary>Aşılar sayfası: yapılan aşılar ve sonraki doz takibi.</summary>
    [DesignerCategory("Code")]
    public class AsiSayfasi : BaseListeSayfasi<AsiSatiri>
    {
        /// <summary>Sonraki dozuna bu kadar gün (veya daha az) kalan aşı "Yaklaşıyor" sayılır.</summary>
        public const int YaklasmaGunu = 7;

        private readonly AsiServisi _servis = new();

        public AsiSayfasi()
            : base("Aşılar", "Yapılan aşıları kaydedin, sonraki dozları takip edin.", Ikonlar.Asilar,
                   "Yeni Aşı", "aşı", "Henüz aşı kaydı yok. \"Yeni Aşı\" ile ekleyebilirsiniz.")
        {
        }

        /// <summary>Sonraki doz tarihine göre aşının durumu.</summary>
        public static string AsiDurumu(DateTime? sonrakiTarih)
        {
            if (!sonrakiTarih.HasValue) return "Tek doz";
            if (sonrakiTarih.Value.Date < DateTime.Today) return "Gecikmiş";
            if (sonrakiTarih.Value.Date <= DateTime.Today.AddDays(YaklasmaGunu)) return "Yaklaşıyor";
            return "Planlandı";
        }

        protected override List<AsiSatiri> Yukle()
        {
            return _servis.Listele()
                .Select(a => new AsiSatiri(a.Id, $"{a.Hayvan.Ad} ({a.Hayvan.Tur.Ad})", a.Hayvan.Musteri.AdSoyad,
                                           Metinler.Telefon(a.Hayvan.Musteri.Telefon), a.AsiAdi,
                                           a.YapilmaTarihi, a.SonrakiTarih, AsiDurumu(a.SonrakiTarih)))
                .ToList();
        }

        protected override void SutunlariAyarla()
        {
            Gorunum.Columns[nameof(AsiSatiri.Hayvan)].AppearanceCell.Font = new Font("Segoe UI Semibold", 9.75F);
            GridStili.RozetSutunu(Gorunum, nameof(AsiSatiri.Durum), deger => (deger as string) switch
            {
                "Gecikmiş" => Renkler.Hata,
                "Yaklaşıyor" => Renkler.Uyari,
                "Planlandı" => Renkler.Marka,
                _ => Color.Gray,
            });

            foreach (string alan in new[] { nameof(AsiSatiri.YapilmaTarihi), nameof(AsiSatiri.SonrakiTarih) })
            {
                var sutun = Gorunum.Columns[alan];
                sutun.DisplayFormat.FormatType = FormatType.DateTime;
                sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
                sutun.Width = 105;
            }

            Gorunum.Columns[nameof(AsiSatiri.Hayvan)].Width = 160;
            Gorunum.Columns[nameof(AsiSatiri.Sahibi)].Width = 140;
            Gorunum.Columns[nameof(AsiSatiri.Telefon)].Width = 125;
            Gorunum.Columns[nameof(AsiSatiri.AsiAdi)].Width = 150;
            Gorunum.Columns[nameof(AsiSatiri.Durum)].Width = 105;
        }

        protected override int? YeniKayit()
        {
            if (new HayvanServisi().Listele().Count == 0)
            {
                XtraMessageBox.Show("Aşı kaydı için önce bir hayvan kaydetmelisiniz.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            using var form = new AsiDuzenleForm(null);
            return form.ShowDialog(this) == DialogResult.OK ? form.KaydedilenId : null;
        }

        protected override bool Duzenle(int id)
        {
            using var form = new AsiDuzenleForm(id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override void Sil(int id) => _servis.Sil(id);

        protected override string SilmeSorusu(AsiSatiri satir) =>
            $"{satir.Hayvan} için {satir.YapilmaTarihi:dd.MM.yyyy} tarihli \"{satir.AsiAdi}\" kaydı silinsin mi?";
    }
}
