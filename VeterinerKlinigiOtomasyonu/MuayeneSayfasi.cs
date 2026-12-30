using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Listede bir muayene satırı.</summary>
    public record MuayeneSatiri(
        [property: Browsable(false)] int Id,
        [property: DisplayName("Tarih")] DateTime Tarih,
        [property: DisplayName("Hasta")] string Hayvan,
        [property: DisplayName("Sahibi")] string Sahibi,
        [property: DisplayName("Veteriner")] string Veteriner,
        [property: DisplayName("Şikâyet")] string Sikayet,
        [property: DisplayName("Tanı")] string? Tani,
        [property: DisplayName("Ücret")] decimal Ucret) : IListeSatiri;

    /// <summary>Muayeneler sayfası: yapılan muayeneler, tanı ve ücretler.</summary>
    [DesignerCategory("Code")]
    public class MuayeneSayfasi : BaseListeSayfasi<MuayeneSatiri>
    {
        private readonly MuayeneServisi _servis = new();

        public MuayeneSayfasi()
            : base("Muayeneler", "Yapılan muayeneleri, tanı ve tedavileri kaydedin.", Ikonlar.Muayeneler,
                   "Yeni Muayene", "muayene",
                   "Henüz muayene kaydı yok. Randevular sayfasında \"Tamamla\" ile ya da \"Yeni Muayene\" ile ekleyebilirsiniz.")
        {
        }

        /// <summary>override: Sekreter muayeneleri görür ama ekleyemez/düzenleyemez (tıbbi kayıt).</summary>
        protected override bool DuzenlenebilirMi => Oturum.Yetkisi(Yetki.MuayeneKaydi);

        protected override List<MuayeneSatiri> Yukle()
        {
            return _servis.Listele()
                .Select(m => new MuayeneSatiri(m.Id, m.Tarih, $"{m.Hayvan.Ad} ({m.Hayvan.Tur.Ad})",
                                               m.Hayvan.Musteri.AdSoyad, m.Personel.AdSoyad, m.Sikayet, m.Tani, m.Ucret))
                .ToList();
        }

        protected override void SutunlariAyarla()
        {
            Gorunum.Columns[nameof(MuayeneSatiri.Hayvan)].AppearanceCell.Font = new Font("Segoe UI Semibold", 9.75F);

            var tarih = Gorunum.Columns[nameof(MuayeneSatiri.Tarih)];
            tarih.DisplayFormat.FormatType = FormatType.DateTime;
            tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

            var ucret = Gorunum.Columns[nameof(MuayeneSatiri.Ucret)];
            ucret.DisplayFormat.FormatType = FormatType.Numeric;
            ucret.DisplayFormat.FormatString = "c2";            // tr-TR: ₺750,00
            ucret.AppearanceCell.Font = new Font("Segoe UI Semibold", 9.75F);

            // Liste altında toplam ücret (footer). Toplam gelir sayıldığı için sadece gelir yetkisi olana görünür.
            if (Oturum.Yetkisi(Yetki.GelirGoruntuleme))
            {
                Gorunum.OptionsView.ShowFooter = true;
                ucret.Summary.Add(DevExpress.Data.SummaryItemType.Sum, nameof(MuayeneSatiri.Ucret), "{0:c2}");
            }

            tarih.Width = 135;
            Gorunum.Columns[nameof(MuayeneSatiri.Hayvan)].Width = 160;
            Gorunum.Columns[nameof(MuayeneSatiri.Sahibi)].Width = 130;
            Gorunum.Columns[nameof(MuayeneSatiri.Veteriner)].Width = 130;
            Gorunum.Columns[nameof(MuayeneSatiri.Sikayet)].Width = 200;
            Gorunum.Columns[nameof(MuayeneSatiri.Tani)].Width = 160;
            ucret.Width = 125;
        }

        protected override int? YeniKayit()
        {
            if (new PersonelServisi().VeterinerleriListele().Count == 0)
            {
                XtraMessageBox.Show("Muayene kaydı için sistemde en az bir veteriner olmalıdır.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            using var form = new MuayeneDuzenleForm(null);
            return form.ShowDialog(this) == DialogResult.OK ? form.KaydedilenId : null;
        }

        protected override bool Duzenle(int id)
        {
            using var form = new MuayeneDuzenleForm(id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override void Sil(int id) => _servis.Sil(id);

        protected override string SilmeSorusu(MuayeneSatiri satir) =>
            $"{satir.Hayvan} için {satir.Tarih:dd.MM.yyyy} tarihli muayene kaydı silinsin mi?";
    }
}
