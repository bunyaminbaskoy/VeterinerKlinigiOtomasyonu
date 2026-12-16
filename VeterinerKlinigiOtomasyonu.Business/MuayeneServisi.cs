using Microsoft.EntityFrameworkCore;
using VeterinerKlinigiOtomasyonu.DataAccess;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>Muayene kayıtları ve ücret hesapları.</summary>
    public class MuayeneServisi : BaseServis<Muayene>
    {
        public override List<Muayene> Listele()
        {
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .OrderByDescending(m => m.Tarih)
                .ToList();
        }

        /// <summary>Bir hayvanın muayene geçmişi (en yeni en üstte).</summary>
        public List<Muayene> HayvanGecmisi(int hayvanId)
        {
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .Where(m => m.HayvanId == hayvanId)
                .OrderByDescending(m => m.Tarih)
                .ToList();
        }

        /// <summary>İki tarih arasındaki muayenelerin toplam ücreti (rapor için).</summary>
        public decimal ToplamUcret(DateTime baslangic, DateTime bitis)
        {
            using var context = ContextOlustur();
            return new Repository<Muayene>(context).Sorgu()
                .Where(m => m.AktifMi && m.Tarih >= baslangic && m.Tarih < bitis)
                .Sum(m => (decimal?)m.Ucret) ?? 0m;
        }

        private static IQueryable<Muayene> IliskileriyleSorgu(VeterinerKlinigiContext context)
        {
            return new Repository<Muayene>(context).Sorgu()
                .Include(m => m.Hayvan).ThenInclude(h => h.Musteri)
                .Include(m => m.Personel)
                .Where(m => m.AktifMi);
        }

        protected override void Dogrula(Muayene muayene, VeterinerKlinigiContext context, bool yeniKayit)
        {
            ZorunluAlan(muayene.Sikayet, nameof(Muayene.Sikayet), "Şikayet");
            KayitMevcutOlmali<Hayvan>(context, muayene.HayvanId, nameof(Muayene.HayvanId), "hayvan");

            bool veterinerMi = context.Personeller.Any(p =>
                p.Id == muayene.PersonelId && p.AktifMi && p.Rol == PersonelRolu.Veteriner);
            if (!veterinerMi)
                throw new DogrulamaException(nameof(Muayene.PersonelId), "Lütfen geçerli bir veteriner seçiniz.");

            if (muayene.Tarih > DateTime.Now)
                throw new DogrulamaException(nameof(Muayene.Tarih), "Muayene tarihi ileri bir tarih olamaz.");
        }
    }
}
