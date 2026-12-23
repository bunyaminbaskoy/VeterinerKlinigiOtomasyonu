using Microsoft.EntityFrameworkCore;
using VeterinerKlinigiOtomasyonu.DataAccess;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>Muayene kayıtları ve ücret hesapları.</summary>
    public class MuayeneServisi : BaseServis<Muayene>
    {
        /// <summary>override: Muayene ekleme/düzenleme/silme sadece yetkisi olan rollere açıktır.</summary>
        protected override Yetki? DegistirmeYetkisi => Yetki.MuayeneKaydi;

        public override List<Muayene> Listele()
        {
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .OrderByDescending(m => m.Tarih)
                .ToList();
        }

        /// <summary>
        /// Randevu sonunda muayene kaydı ekler ve randevuyu "Tamamlandı" yapar.
        /// İkisi tek SaveChanges ile kaydedilir: biri başarısız olursa diğeri de kaydedilmez (transaction).
        /// </summary>
        public void RandevudanEkle(Muayene muayene, int randevuId)
        {
            ArgumentNullException.ThrowIfNull(muayene);
            YetkiKontrolu();

            using var context = ContextOlustur();
            Randevu randevu = context.Randevular.FirstOrDefault(r => r.Id == randevuId && r.AktifMi)
                ?? throw new DogrulamaException("Randevu bulunamadı.");
            if (randevu.Durum != RandevuDurumu.Bekliyor)
                throw new DogrulamaException("Sadece bekleyen randevular tamamlanabilir.");
            if (muayene.HayvanId != randevu.HayvanId)
                throw new DogrulamaException(nameof(Muayene.HayvanId), "Muayene edilen hasta, randevudaki hasta ile aynı olmalıdır.");

            Dogrula(muayene, context, yeniKayit: true);

            context.Muayeneler.Add(muayene);
            randevu.Durum = RandevuDurumu.Tamamlandi;
            context.SaveChanges();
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

        /// <summary>İki tarih arasındaki muayeneler (gelir raporu için), tarihe göre sıralı. Sadece yönetici.</summary>
        public List<Muayene> TarihAraligindaListele(DateTime baslangic, DateTime bitis)
        {
            Oturum.YetkiGerekli(Yetki.GelirGoruntuleme);
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .Where(m => m.Tarih >= baslangic && m.Tarih < bitis)
                .OrderBy(m => m.Tarih)
                .ToList();
        }

        /// <summary>Bir veterinerin iki tarih arasında yaptığı muayene sayısı (veteriner ana sayfası için).</summary>
        public int PersonelinMuayeneSayisi(int personelId, DateTime baslangic, DateTime bitis)
        {
            using var context = ContextOlustur();
            return new Repository<Muayene>(context).Sorgu()
                .Count(m => m.AktifMi && m.PersonelId == personelId && m.Tarih >= baslangic && m.Tarih < bitis);
        }

        /// <summary>İki tarih arasındaki muayenelerin toplam ücreti (rapor için).</summary>
        public decimal ToplamUcret(DateTime baslangic, DateTime bitis)
        {
            Oturum.YetkiGerekli(Yetki.GelirGoruntuleme);
            using var context = ContextOlustur();
            return new Repository<Muayene>(context).Sorgu()
                .Where(m => m.AktifMi && m.Tarih >= baslangic && m.Tarih < bitis)
                .Sum(m => (decimal?)m.Ucret) ?? 0m;
        }

        /// <summary>
        /// Son "aySayisi" ayın (bu ay dahil) aylık gelirleri. Hiç muayene olmayan ay da 0 ile listede yer alır,
        /// böylece grafikte boşluk oluşmaz.
        /// </summary>
        public List<AylikTutar> AylikGelir(int aySayisi)
        {
            Oturum.YetkiGerekli(Yetki.GelirGoruntuleme);
            var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime baslangic = buAy.AddMonths(-(aySayisi - 1));

            using var context = ContextOlustur();
            var muayeneler = new Repository<Muayene>(context).Sorgu()
                .Where(m => m.AktifMi && m.Tarih >= baslangic)
                .Select(m => new { m.Tarih, m.Ucret })
                .ToList();

            return Enumerable.Range(0, aySayisi)
                .Select(i => baslangic.AddMonths(i))
                .Select(ay => new AylikTutar(ay, muayeneler
                    .Where(m => m.Tarih.Year == ay.Year && m.Tarih.Month == ay.Month)
                    .Sum(m => m.Ucret)))
                .ToList();
        }

        private static IQueryable<Muayene> IliskileriyleSorgu(VeterinerKlinigiContext context)
        {
            return new Repository<Muayene>(context).Sorgu()
                .Include(m => m.Hayvan).ThenInclude(h => h.Musteri)
                .Include(m => m.Hayvan).ThenInclude(h => h.Tur)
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
