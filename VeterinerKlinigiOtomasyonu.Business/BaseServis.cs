using VeterinerKlinigiOtomasyonu.DataAccess;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>
    /// Bütün servislerin ortak atası (abstract + generic).
    /// Ekle / Güncelle / Sil / Listele işlemleri burada BİR KEZ yazılır;
    /// MusteriServisi, HayvanServisi gibi alt sınıflar bunları kalıtımla devralır.
    ///
    /// - abstract Dogrula(...)      : Her servis kendi kurallarını yazmak ZORUNDA.
    /// - virtual  SilmeKontrolu(...) : İsteyen servis override eder, istemeyen etmez.
    /// - virtual  Listele()          : İlişkili verileri (Include) getirmek isteyen servis override eder.
    /// - virtual  DegistirmeYetkisi  : Ekle/Güncelle/Sil için rol yetkisi isteyen servis override eder.
    ///
    /// Her işlem kendi DbContext'ini açar ve işi bitince kapatır (using).
    /// WinForms uygulamalarında önerilen, sorunsuz yöntem budur.
    /// </summary>
    public abstract class BaseServis<T> where T : BaseEntity
    {
        protected VeterinerKlinigiContext ContextOlustur() => new VeterinerKlinigiContext();

        /// <summary>
        /// Bu servisteki kayıtları değiştirmek (ekle / güncelle / sil) için gereken yetki.
        /// null: herkes yapabilir. Örn. MuayeneServisi bunu override edip MuayeneKaydi döner.
        /// </summary>
        protected virtual Yetki? DegistirmeYetkisi => null;

        /// <summary>Yetki gerekiyorsa giriş yapan kişide olup olmadığını kontrol eder.</summary>
        protected void YetkiKontrolu()
        {
            if (DegistirmeYetkisi is Yetki yetki)
                Oturum.YetkiGerekli(yetki);
        }

        public virtual List<T> Listele()
        {
            using var context = ContextOlustur();
            return new Repository<T>(context).Listele();
        }

        public virtual T? Getir(int id)
        {
            using var context = ContextOlustur();
            return new Repository<T>(context).Getir(id);
        }

        public virtual void Ekle(T varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);
            YetkiKontrolu();

            using var context = ContextOlustur();
            Dogrula(varlik, context, yeniKayit: true);
            new Repository<T>(context).Ekle(varlik);
        }

        public virtual void Guncelle(T varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);
            if (varlik.Id <= 0)
                throw new DogrulamaException("Güncellenecek kayıt seçilmedi.");
            YetkiKontrolu();

            using var context = ContextOlustur();
            Dogrula(varlik, context, yeniKayit: false);
            new Repository<T>(context).Guncelle(varlik);
        }

        /// <summary>Kaydı pasif yapar (soft delete). Önce SilmeKontrolu çalışır.</summary>
        public virtual void Sil(int id)
        {
            YetkiKontrolu();
            using var context = ContextOlustur();
            SilmeKontrolu(id, context);
            new Repository<T>(context).Sil(id);
        }

        /// <summary>
        /// İş kuralları. Kural bozulursa DogrulamaException fırlatılır.
        /// yeniKayit: true ise ekleme, false ise güncelleme yapılıyordur.
        /// </summary>
        protected abstract void Dogrula(T varlik, VeterinerKlinigiContext context, bool yeniKayit);

        /// <summary>Silmeden önce yapılacak kontroller. Varsayılan: kontrol yok.</summary>
        protected virtual void SilmeKontrolu(int id, VeterinerKlinigiContext context)
        {
        }

        // ---------- Alt sınıfların ortak kullandığı yardımcı metotlar ----------

        /// <summary>Metin alanı boşsa hata fırlatır.</summary>
        protected static void ZorunluAlan(string? deger, string alanAdi, string etiket)
        {
            if (string.IsNullOrWhiteSpace(deger))
                throw new DogrulamaException(alanAdi, $"{etiket} boş bırakılamaz.");
        }

        /// <summary>Seçilen Id'ye ait aktif bir kayıt var mı? (örn. seçilen tür gerçekten var mı)</summary>
        protected static void KayitMevcutOlmali<TDiger>(VeterinerKlinigiContext context, int id, string alanAdi, string etiket)
            where TDiger : BaseEntity
        {
            if (id <= 0 || !context.Set<TDiger>().Any(x => x.Id == id && x.AktifMi))
                throw new DogrulamaException(alanAdi, $"Lütfen geçerli bir {etiket} seçiniz.");
        }
    }
}
