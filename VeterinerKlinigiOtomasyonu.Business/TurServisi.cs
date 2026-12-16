using VeterinerKlinigiOtomasyonu.DataAccess;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>Hayvan türleri (Kedi, Köpek...) için iş kuralları.</summary>
    public class TurServisi : BaseServis<Tur>
    {
        protected override void Dogrula(Tur tur, VeterinerKlinigiContext context, bool yeniKayit)
        {
            ZorunluAlan(tur.Ad, nameof(Tur.Ad), "Tür adı");

            // Veritabanında Ad için benzersiz index var; pasif kayıtlar da dahil kontrol ediyoruz.
            if (context.Turler.Any(t => t.Ad == tur.Ad && t.Id != tur.Id))
                throw new DogrulamaException(nameof(Tur.Ad), $"\"{tur.Ad}\" adında bir tür zaten kayıtlı.");
        }

        protected override void SilmeKontrolu(int id, VeterinerKlinigiContext context)
        {
            if (context.Hayvanlar.Any(h => h.TurId == id && h.AktifMi))
                throw new DogrulamaException("Bu türe kayıtlı hayvanlar olduğu için tür silinemez.");
        }
    }
}
