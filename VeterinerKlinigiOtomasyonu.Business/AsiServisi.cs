using Microsoft.EntityFrameworkCore;
using VeterinerKlinigiOtomasyonu.DataAccess;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>Aşı kayıtları ve aşı hatırlatmaları.</summary>
    public class AsiServisi : BaseServis<Asi>
    {
        /// <summary>override: Aşıları hayvan, tür ve sahip bilgisiyle getirir (en yeni en üstte).</summary>
        public override List<Asi> Listele()
        {
            using var context = ContextOlustur();
            return new Repository<Asi>(context).Sorgu()
                .Include(a => a.Hayvan).ThenInclude(h => h.Musteri)
                .Include(a => a.Hayvan).ThenInclude(h => h.Tur)
                .Where(a => a.AktifMi && a.Hayvan.AktifMi)
                .OrderByDescending(a => a.YapilmaTarihi)
                .ToList();
        }

        /// <summary>Sonraki dozu iki tarih arasına düşen aşılar (aşı takvimi raporu için), tarihe göre sıralı.</summary>
        public List<Asi> SonrakiDozAraligi(DateTime baslangic, DateTime bitis)
        {
            using var context = ContextOlustur();
            return new Repository<Asi>(context).Sorgu()
                .Include(a => a.Hayvan).ThenInclude(h => h.Musteri)
                .Include(a => a.Hayvan).ThenInclude(h => h.Tur)
                .Where(a => a.AktifMi && a.Hayvan.AktifMi &&
                            a.SonrakiTarih >= baslangic && a.SonrakiTarih < bitis)
                .OrderBy(a => a.SonrakiTarih)
                .ToList();
        }

        /// <summary>Bir hayvanın aşı kartı (en yeni en üstte).</summary>
        public List<Asi> HayvaninAsilari(int hayvanId)
        {
            using var context = ContextOlustur();
            return new Repository<Asi>(context)
                .Listele(a => a.HayvanId == hayvanId)
                .OrderByDescending(a => a.YapilmaTarihi)
                .ToList();
        }

        /// <summary>
        /// Önümüzdeki "gunSayisi" gün içinde sonraki dozu gelen aşılar.
        /// Ana ekranda "Yaklaşan aşılar" listesi için kullanılacak.
        /// </summary>
        public List<Asi> YaklasanAsilar(int gunSayisi = 7)
        {
            DateTime bugun = DateTime.Today;
            DateTime sinir = bugun.AddDays(gunSayisi + 1);

            using var context = ContextOlustur();
            return new Repository<Asi>(context).Sorgu()
                .Include(a => a.Hayvan).ThenInclude(h => h.Musteri)
                .Where(a => a.AktifMi && a.Hayvan.AktifMi &&
                            a.SonrakiTarih >= bugun && a.SonrakiTarih < sinir)
                .OrderBy(a => a.SonrakiTarih)
                .ToList();
        }

        protected override void Dogrula(Asi asi, VeterinerKlinigiContext context, bool yeniKayit)
        {
            ZorunluAlan(asi.AsiAdi, nameof(Asi.AsiAdi), "Aşı adı");
            KayitMevcutOlmali<Hayvan>(context, asi.HayvanId, nameof(Asi.HayvanId), "hayvan");

            if (asi.YapilmaTarihi.Date > DateTime.Today)
                throw new DogrulamaException(nameof(Asi.YapilmaTarihi), "Yapılma tarihi ileri bir tarih olamaz.");

            // İki alanı birlikte kontrol eden kural (Entities'te değil, burada yazıyoruz).
            if (asi.SonrakiTarih.HasValue && asi.SonrakiTarih.Value.Date <= asi.YapilmaTarihi.Date)
                throw new DogrulamaException(nameof(Asi.SonrakiTarih), "Sonraki doz tarihi, yapılma tarihinden sonra olmalıdır.");
        }
    }
}
