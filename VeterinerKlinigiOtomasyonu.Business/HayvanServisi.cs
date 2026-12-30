using Microsoft.EntityFrameworkCore;
using VeterinerKlinigiOtomasyonu.DataAccess;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>Hayvan (hasta) işlemleri ve iş kuralları.</summary>
    public class HayvanServisi : BaseServis<Hayvan>
    {
        /// <summary>
        /// override: Temel Listele() sadece hayvanları getirir.
        /// Burada tür ve sahip bilgisini de getiriyoruz ki grid'de "Kedi", "Ali Yılmaz" görünsün.
        /// </summary>
        public override List<Hayvan> Listele()
        {
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .OrderBy(h => h.Ad)
                .ToList();
        }

        /// <summary>Hayvanı türü ve sahibiyle birlikte getirir (hasta geçmişi raporu için).</summary>
        public Hayvan? IliskileriyleGetir(int id)
        {
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context).FirstOrDefault(h => h.Id == id);
        }

        public List<Hayvan> MusteriyeGoreListele(int musteriId)
        {
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .Where(h => h.MusteriId == musteriId)
                .OrderBy(h => h.Ad)
                .ToList();
        }

        /// <summary>Hayvan adı, çip no veya sahibinin adı/soyadında arama yapar.</summary>
        public List<Hayvan> Ara(string? metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return Listele();

            string m = metin.Trim();
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .Where(h => h.Ad.Contains(m)
                         || (h.CipNo != null && h.CipNo.Contains(m))
                         || h.Musteri.Ad.Contains(m)
                         || h.Musteri.Soyad.Contains(m))
                .OrderBy(h => h.Ad)
                .ToList();
        }

        /// <summary>Türlere göre hasta sayıları, en kalabalık tür başta (klinik asistanının istatistik aracı için).</summary>
        public List<TurAdedi> TurDagilimi()
        {
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .GroupBy(h => h.Tur.Ad)
                .Select(g => new TurAdedi(g.Key, g.Count()))
                .ToList()
                .OrderByDescending(t => t.Adet)
                .ToList();
        }

        // private: sadece bu sınıfın içinde kullanılan yardımcı sorgu.
        private static IQueryable<Hayvan> IliskileriyleSorgu(VeterinerKlinigiContext context)
        {
            return new Repository<Hayvan>(context).Sorgu()
                .Include(h => h.Tur)
                .Include(h => h.Musteri)
                .Where(h => h.AktifMi);
        }

        protected override void Dogrula(Hayvan hayvan, VeterinerKlinigiContext context, bool yeniKayit)
        {
            ZorunluAlan(hayvan.Ad, nameof(Hayvan.Ad), "Hayvan adı");

            // Kilo property'si hatalı değeri kabul etmez ama hiç girilmemişse 0 kalır.
            if (hayvan.Kilo <= 0)
                throw new DogrulamaException(nameof(Hayvan.Kilo), "Kilo girilmelidir.");

            KayitMevcutOlmali<Tur>(context, hayvan.TurId, nameof(Hayvan.TurId), "tür");
            KayitMevcutOlmali<Musteri>(context, hayvan.MusteriId, nameof(Hayvan.MusteriId), "müşteri");

            // Çip numarası için benzersiz index var; pasif kayıtlar da dahil kontrol ediyoruz.
            if (hayvan.CipNo != null &&
                context.Hayvanlar.Any(h => h.CipNo == hayvan.CipNo && h.Id != hayvan.Id))
                throw new DogrulamaException(nameof(Hayvan.CipNo), "Bu çip numarası başka bir hayvana kayıtlı.");
        }

        protected override void SilmeKontrolu(int id, VeterinerKlinigiContext context)
        {
            if (context.Randevular.Any(r => r.HayvanId == id && r.AktifMi && r.Durum == RandevuDurumu.Bekliyor))
                throw new DogrulamaException("Hayvanın bekleyen randevusu var. Önce randevuyu iptal ediniz.");
        }
    }
}
