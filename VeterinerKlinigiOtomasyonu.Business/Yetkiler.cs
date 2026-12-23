using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>Rolle sınırlandırılan işlemler.</summary>
    public enum Yetki
    {
        /// <summary>Muayene (tanı, tedavi, ücret) eklemek, düzenlemek, silmek.</summary>
        MuayeneKaydi,

        /// <summary>Gelir grafiğini ve gelir raporunu görmek.</summary>
        GelirGoruntuleme,

        /// <summary>Personel eklemek, düzenlemek, silmek.</summary>
        PersonelYonetimi,

        /// <summary>Hayvan türlerini yönetmek.</summary>
        TurYonetimi,
    }

    /// <summary>
    /// Hangi rolün hangi işlemleri yapabileceği BURADA, tek yerde tanımlıdır (rol tabanlı yetkilendirme).
    /// Bir rolün yetkisini değiştirmek için sadece bu tabloyu değiştirmek yeterlidir;
    /// hem menüler/düğmeler (arayüz) hem de servisler (iş katmanı) bu tabloya bakar.
    /// </summary>
    public static class YetkiPolitikasi
    {
        // Dictionary<rol, o rolün yetkileri>. HashSet: aynı yetki iki kez eklenemez, arama çok hızlıdır.
        private static readonly Dictionary<PersonelRolu, HashSet<Yetki>> RolYetkileri = new()
        {
            [PersonelRolu.Yonetici] = new HashSet<Yetki>(Enum.GetValues<Yetki>()),   // her şey
            [PersonelRolu.Veteriner] = new HashSet<Yetki> { Yetki.MuayeneKaydi },
            [PersonelRolu.Sekreter] = new HashSet<Yetki>(),                          // kayıt ve randevu işleri
        };

        public static bool IzinVarMi(PersonelRolu rol, Yetki yetki) =>
            RolYetkileri.TryGetValue(rol, out HashSet<Yetki>? yetkiler) && yetkiler.Contains(yetki);

        /// <summary>Yetki yoksa kullanıcıya gösterilecek açıklama.</summary>
        public static string RetMesaji(Yetki yetki) => yetki switch
        {
            Yetki.MuayeneKaydi => "Muayene kayıtlarını yalnızca veteriner hekimler ve yönetici girebilir.",
            Yetki.GelirGoruntuleme => "Gelir bilgilerini yalnızca yönetici görüntüleyebilir.",
            Yetki.PersonelYonetimi => "Personel işlemlerini yalnızca yönetici yapabilir.",
            Yetki.TurYonetimi => "Hayvan türlerini yalnızca yönetici düzenleyebilir.",
            _ => "Bu işlem için yetkiniz yok.",
        };
    }
}
