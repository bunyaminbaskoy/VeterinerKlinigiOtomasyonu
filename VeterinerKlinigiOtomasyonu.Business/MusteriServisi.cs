using Microsoft.EntityFrameworkCore;
using VeterinerKlinigiOtomasyonu.DataAccess;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>Müşteri (hayvan sahibi) işlemleri ve iş kuralları.</summary>
    public class MusteriServisi : BaseServis<Musteri>
    {
        /// <summary>
        /// override: Müşterileri aktif hayvanlarıyla birlikte getirir.
        /// Böylece listede her müşterinin kaç hayvanı olduğu gösterilebilir.
        /// </summary>
        public override List<Musteri> Listele()
        {
            using var context = ContextOlustur();
            return new Repository<Musteri>(context).Sorgu()
                .Include(x => x.Hayvanlar.Where(h => h.AktifMi))
                .Where(x => x.AktifMi)
                .OrderBy(x => x.Ad).ThenBy(x => x.Soyad)
                .ToList();
        }

        /// <summary>Ad, soyad veya telefonda arama yapar.</summary>
        public List<Musteri> Ara(string? metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return Listele();

            string m = metin.Trim();
            using var context = ContextOlustur();
            return new Repository<Musteri>(context).Listele(x =>
                x.Ad.Contains(m) || x.Soyad.Contains(m) || x.Telefon.Contains(m));
        }

        /// <summary>Müşteriyi aktif hayvanlarıyla (ve türleriyle) birlikte getirir.</summary>
        public Musteri? HayvanlariylaGetir(int id)
        {
            using var context = ContextOlustur();
            return new Repository<Musteri>(context).Sorgu()
                .Include(x => x.Hayvanlar.Where(h => h.AktifMi))
                    .ThenInclude(h => h.Tur)
                .FirstOrDefault(x => x.Id == id);
        }

        protected override void Dogrula(Musteri musteri, VeterinerKlinigiContext context, bool yeniKayit)
        {
            // Property'ler hatalı değeri zaten kabul etmez; burada "hiç girilmemiş mi" kontrol ediyoruz.
            ZorunluAlan(musteri.Ad, nameof(Musteri.Ad), "Ad");
            ZorunluAlan(musteri.Soyad, nameof(Musteri.Soyad), "Soyad");
            ZorunluAlan(musteri.Telefon, nameof(Musteri.Telefon), "Telefon");

            if (context.Musteriler.Any(x => x.AktifMi && x.Telefon == musteri.Telefon && x.Id != musteri.Id))
                throw new DogrulamaException(nameof(Musteri.Telefon), "Bu telefon numarasıyla kayıtlı başka bir müşteri var.");
        }

        protected override void SilmeKontrolu(int id, VeterinerKlinigiContext context)
        {
            if (context.Hayvanlar.Any(h => h.MusteriId == id && h.AktifMi))
                throw new DogrulamaException("Müşterinin kayıtlı hayvanları var. Önce hayvan kayıtlarını silmelisiniz.");
        }
    }
}
