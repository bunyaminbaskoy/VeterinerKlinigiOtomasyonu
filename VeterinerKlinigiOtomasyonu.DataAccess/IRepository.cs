using System.Linq.Expressions;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.DataAccess
{
    /// <summary>
    /// Generic repository arayüzü. T yerine herhangi bir varlık (Musteri, Hayvan...) gelebilir.
    /// "where T : BaseEntity" kısıtı: T mutlaka BaseEntity'den türemiş olmalı.
    /// Böylece her T'nin Id ve AktifMi alanına sahip olduğundan emin oluruz.
    /// </summary>
    public interface IRepository<T> where T : BaseEntity
    {
        /// <summary>Kayıtları listeler. İstenirse filtre (örn. x => x.MusteriId == 5) verilebilir.</summary>
        List<T> Listele(Expression<Func<T, bool>>? filtre = null, bool sadeceAktifler = true);

        /// <summary>Id'ye göre tek kayıt getirir, bulunamazsa null döner.</summary>
        T? Getir(int id);

        /// <summary>
        /// İlişkili verilerle (Include) sorgu yazmak için IQueryable döner.
        /// Örn: Sorgu().Include(h => h.Musteri)
        /// </summary>
        IQueryable<T> Sorgu();

        void Ekle(T varlik);

        void Guncelle(T varlik);

        /// <summary>Kaydı silmez, AktifMi = false yapar (soft delete).</summary>
        void Sil(int id);
    }
}
