using Microsoft.EntityFrameworkCore;
using VeterinerKlinigiOtomasyonu.DataAccess;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>Randevu işlemleri ve çakışma kuralları.</summary>
    public class RandevuServisi : BaseServis<Randevu>
    {
        /// <summary>Bir randevunun süresi (dakika). Çakışma kontrolünde kullanılır.</summary>
        public const int RandevuSuresiDakika = 30;

        public override List<Randevu> Listele()
        {
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .OrderBy(r => r.TarihSaat)
                .ToList();
        }

        /// <summary>İki tarih arasındaki randevular (takvim ekranı için).</summary>
        public List<Randevu> TarihAraligindaListele(DateTime baslangic, DateTime bitis)
        {
            using var context = ContextOlustur();
            return IliskileriyleSorgu(context)
                .Where(r => r.TarihSaat >= baslangic && r.TarihSaat < bitis)
                .OrderBy(r => r.TarihSaat)
                .ToList();
        }

        /// <summary>Seçilen günün randevuları.</summary>
        public List<Randevu> GunlukListele(DateTime gun)
        {
            return TarihAraligindaListele(gun.Date, gun.Date.AddDays(1));
        }

        /// <summary>
        /// Randevunun durumunu değiştirir (Tamamlandı / İptal Edildi).
        /// Sadece "Bekliyor" durumundaki randevular değiştirilebilir.
        /// </summary>
        public void DurumGuncelle(int randevuId, RandevuDurumu yeniDurum)
        {
            // Randevuyu "tamamlandı" yapmak muayene yapıldı demektir: muayene yetkisi gerekir.
            if (yeniDurum == RandevuDurumu.Tamamlandi)
                Oturum.YetkiGerekli(Yetki.MuayeneKaydi);

            using var context = ContextOlustur();
            var repo = new Repository<Randevu>(context);
            Randevu randevu = repo.Getir(randevuId)
                ?? throw new DogrulamaException("Randevu bulunamadı.");

            if (randevu.Durum != RandevuDurumu.Bekliyor)
                throw new DogrulamaException("Sadece bekleyen randevuların durumu değiştirilebilir.");

            randevu.Durum = yeniDurum;
            repo.Guncelle(randevu);
        }

        private static IQueryable<Randevu> IliskileriyleSorgu(VeterinerKlinigiContext context)
        {
            return new Repository<Randevu>(context).Sorgu()
                .Include(r => r.Hayvan).ThenInclude(h => h.Musteri)
                .Include(r => r.Hayvan).ThenInclude(h => h.Tur)
                .Include(r => r.Personel)
                .Where(r => r.AktifMi);
        }

        protected override void Dogrula(Randevu randevu, VeterinerKlinigiContext context, bool yeniKayit)
        {
            // Tamamlanmış ya da iptal edilmiş randevu sonradan değiştirilemez (geçmiş kayıt korunur).
            if (!yeniKayit)
            {
                RandevuDurumu? mevcutDurum = context.Randevular
                    .Where(r => r.Id == randevu.Id)
                    .Select(r => (RandevuDurumu?)r.Durum)
                    .FirstOrDefault();
                if (mevcutDurum != RandevuDurumu.Bekliyor)
                    throw new DogrulamaException("Sadece bekleyen randevular düzenlenebilir.");
            }

            KayitMevcutOlmali<Hayvan>(context, randevu.HayvanId, nameof(Randevu.HayvanId), "hayvan");

            bool veterinerMi = context.Personeller.Any(p =>
                p.Id == randevu.PersonelId && p.AktifMi && p.Rol == PersonelRolu.Veteriner);
            if (!veterinerMi)
                throw new DogrulamaException(nameof(Randevu.PersonelId), "Lütfen geçerli bir veteriner seçiniz.");

            if (yeniKayit && randevu.TarihSaat < DateTime.Now)
                throw new DogrulamaException(nameof(Randevu.TarihSaat), "Geçmiş bir tarihe randevu verilemez.");

            // Sadece bekleyen randevular için çakışma kontrolü yapılır.
            if (randevu.Durum != RandevuDurumu.Bekliyor)
                return;

            DateTime once = randevu.TarihSaat.AddMinutes(-RandevuSuresiDakika);
            DateTime sonra = randevu.TarihSaat.AddMinutes(RandevuSuresiDakika);

            // Aynı veterinerin bu saat aralığında başka bir bekleyen randevusu var mı?
            bool veterinerDolu = context.Randevular.Any(r =>
                r.Id != randevu.Id && r.AktifMi &&
                r.Durum == RandevuDurumu.Bekliyor &&
                r.PersonelId == randevu.PersonelId &&
                r.TarihSaat > once && r.TarihSaat < sonra);
            if (veterinerDolu)
                throw new DogrulamaException(nameof(Randevu.TarihSaat),
                    $"Veterinerin bu saatte başka bir randevusu var. (Randevu süresi {RandevuSuresiDakika} dk)");

            // Aynı hayvanın bu saat aralığında başka bir bekleyen randevusu var mı?
            bool hayvanDolu = context.Randevular.Any(r =>
                r.Id != randevu.Id && r.AktifMi &&
                r.Durum == RandevuDurumu.Bekliyor &&
                r.HayvanId == randevu.HayvanId &&
                r.TarihSaat > once && r.TarihSaat < sonra);
            if (hayvanDolu)
                throw new DogrulamaException(nameof(Randevu.TarihSaat), "Bu hayvanın aynı saatte başka bir randevusu var.");
        }
    }
}
