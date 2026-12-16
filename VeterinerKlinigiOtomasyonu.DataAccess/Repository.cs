using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.DataAccess
{
    /// <summary>
    /// IRepository&lt;T&gt; arayüzünün EF Core ile yazılmış genel (generic) uygulaması.
    /// Tek bir sınıf, bütün varlıklar için ekle/listele/güncelle/sil işlerini yapar:
    ///   new Repository&lt;Musteri&gt;(context), new Repository&lt;Hayvan&gt;(context) ...
    /// </summary>
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        // protected: Bu sınıftan türeyen özel repository'ler (ileride gerekirse) de erişebilsin.
        protected readonly VeterinerKlinigiContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(VeterinerKlinigiContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public List<T> Listele(Expression<Func<T, bool>>? filtre = null, bool sadeceAktifler = true)
        {
            IQueryable<T> sorgu = _dbSet;

            // T : BaseEntity olduğu için AktifMi alanını kullanabiliyoruz.
            if (sadeceAktifler)
                sorgu = sorgu.Where(x => x.AktifMi);

            if (filtre != null)
                sorgu = sorgu.Where(filtre);

            return sorgu.ToList();
        }

        public T? Getir(int id)
        {
            return _dbSet.Find(id);
        }

        public IQueryable<T> Sorgu()
        {
            return _dbSet.AsQueryable();
        }

        public void Ekle(T varlik)
        {
            _dbSet.Add(varlik);
            _context.SaveChanges();
        }

        public void Guncelle(T varlik)
        {
            _dbSet.Update(varlik);
            _context.SaveChanges();
        }

        public void Sil(int id)
        {
            T? varlik = _dbSet.Find(id);
            if (varlik == null)
                throw new DogrulamaException("Silinmek istenen kayıt bulunamadı.");

            varlik.AktifMi = false;
            _context.SaveChanges();
        }
    }
}
