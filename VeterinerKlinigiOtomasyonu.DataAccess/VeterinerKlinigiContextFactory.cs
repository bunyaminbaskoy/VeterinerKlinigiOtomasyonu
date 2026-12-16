using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VeterinerKlinigiOtomasyonu.DataAccess
{
    /// <summary>
    /// Sadece tasarım zamanında (Add-Migration / Update-Database komutları çalışırken) kullanılır.
    /// EF araçları DbContext'i nasıl oluşturacağını bu sınıftan öğrenir.
    /// IDesignTimeDbContextFactory bir interface'tir; CreateDbContext metodunu yazmak zorundayız.
    /// </summary>
    public class VeterinerKlinigiContextFactory : IDesignTimeDbContextFactory<VeterinerKlinigiContext>
    {
        public VeterinerKlinigiContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<VeterinerKlinigiContext>()
                .UseSqlServer(BaglantiAyarlari.BaglantiDizesiGetir())
                .Options;

            return new VeterinerKlinigiContext(options);
        }
    }
}
