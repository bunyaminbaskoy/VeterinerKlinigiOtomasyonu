using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using VeterinerKlinigiOtomasyonu.Business;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>Listede bir personel satırı.</summary>
    public record PersonelSatiri(
        [property: Browsable(false)] int Id,
        [property: DisplayName("Ad Soyad")] string AdSoyad,
        [property: DisplayName("Rol")] string Rol,
        [property: DisplayName("Kullanıcı Adı")] string KullaniciAdi,
        [property: DisplayName("Telefon")] string Telefon,
        [property: DisplayName("E-posta")] string? Eposta,
        [property: DisplayName("Kayıt Tarihi")] DateTime KayitTarihi) : IListeSatiri;

    /// <summary>Personeller sayfası (sadece yönetici görür). Veteriner, sekreter ve yönetici hesapları.</summary>
    [DesignerCategory("Code")]
    public class PersonelSayfasi : BaseListeSayfasi<PersonelSatiri>
    {
        private readonly PersonelServisi _servis = new();

        public PersonelSayfasi()
            : base("Personeller", "Klinik çalışanlarını ve sisteme giriş hesaplarını yönetin.", Ikonlar.Personeller,
                   "Yeni Personel", "Personel listesi", "personel", "Kayıtlı personel yok.")
        {
        }

        protected override List<PersonelSatiri> Yukle()
        {
            return _servis.Listele()
                .Select(p => new PersonelSatiri(p.Id, p.AdSoyad, Metinler.Rol(p.Rol), p.KullaniciAdi,
                                                Metinler.Telefon(p.Telefon), p.Eposta, p.KayitTarihi))
                .ToList();
        }

        protected override void SutunlariAyarla()
        {
            GridStili.AvatarSutunu(Gorunum, nameof(PersonelSatiri.AdSoyad), Renkler.Marka);
            GridStili.RozetSutunu(Gorunum, nameof(PersonelSatiri.Rol), deger => (deger as string) switch
            {
                "Yönetici" => Renkler.KartMor,
                "Veteriner" => Renkler.KartTurkuaz,
                _ => Renkler.KartMavi,
            });

            var tarih = Gorunum.Columns[nameof(PersonelSatiri.KayitTarihi)];
            tarih.DisplayFormat.FormatType = FormatType.DateTime;
            tarih.DisplayFormat.FormatString = "dd.MM.yyyy";

            Gorunum.Columns[nameof(PersonelSatiri.AdSoyad)].Width = 220;
            Gorunum.Columns[nameof(PersonelSatiri.Rol)].Width = 110;
            Gorunum.Columns[nameof(PersonelSatiri.KullaniciAdi)].Width = 130;
            Gorunum.Columns[nameof(PersonelSatiri.Telefon)].Width = 140;
            Gorunum.Columns[nameof(PersonelSatiri.Eposta)].Width = 200;
            tarih.Width = 110;
        }

        protected override int? YeniKayit()
        {
            using var form = new PersonelDuzenleForm(null);
            return form.ShowDialog(this) == DialogResult.OK ? form.KaydedilenId : null;
        }

        protected override bool Duzenle(int id)
        {
            using var form = new PersonelDuzenleForm(id);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override void Sil(int id)
        {
            // Oturumu bilen arayüz katmanı olduğu için bu kontrol burada yapılır.
            if (id == Oturum.AktifPersonel?.Id)
                throw new DogrulamaException("Kendi hesabınızı silemezsiniz.");
            _servis.Sil(id);
        }

        protected override string SilmeSorusu(PersonelSatiri satir) =>
            $"\"{satir.AdSoyad}\" ({satir.Rol}) silinsin mi?\n\nBu kişi artık sisteme giriş yapamaz.";
    }
}
