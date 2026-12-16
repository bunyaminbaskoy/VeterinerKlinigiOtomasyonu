using Microsoft.EntityFrameworkCore;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.DataAccess
{
    /// <summary>
    /// Veritabanı ile uygulama arasındaki köprü (EF Core DbContext).
    /// Her DbSet veritabanında bir tabloya karşılık gelir.
    /// Not: BaseEntity ve Kisi abstract olduğu ve DbSet'leri olmadığı için tabloları yoktur;
    /// Musteri ve Personel, Kisi'den gelen alanlarla birlikte ayrı tablolar olur.
    /// </summary>
    public class VeterinerKlinigiContext : DbContext
    {
        public DbSet<Musteri> Musteriler => Set<Musteri>();
        public DbSet<Personel> Personeller => Set<Personel>();
        public DbSet<Tur> Turler => Set<Tur>();
        public DbSet<Hayvan> Hayvanlar => Set<Hayvan>();
        public DbSet<Randevu> Randevular => Set<Randevu>();
        public DbSet<Muayene> Muayeneler => Set<Muayene>();
        public DbSet<Asi> Asilar => Set<Asi>();

        /// <summary>Uygulama içinde kullanılır: bağlantı dizesi appsettings.json'dan okunur.</summary>
        public VeterinerKlinigiContext()
        {
        }

        /// <summary>Ayarlar dışarıdan verildiğinde kullanılır (design-time factory bunu kullanır).</summary>
        public VeterinerKlinigiContext(DbContextOptions<VeterinerKlinigiContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Dışarıdan ayar verilmediyse bağlantı dizesini appsettings.json'dan al.
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(BaglantiAyarlari.BaglantiDizesiGetir());
            }
        }

        /// <summary>Fluent API ile tablo, kolon ve ilişki ayarları.</summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Musteri ----------
            modelBuilder.Entity<Musteri>(e =>
            {
                e.ToTable("Musteriler");
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Soyad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Telefon).HasMaxLength(11).IsRequired();
                e.Property(x => x.Eposta).HasMaxLength(100);
                e.Property(x => x.Adres).HasMaxLength(250);
            });

            // ---------- Personel ----------
            modelBuilder.Entity<Personel>(e =>
            {
                e.ToTable("Personeller");
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Soyad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Telefon).HasMaxLength(11).IsRequired();
                e.Property(x => x.Eposta).HasMaxLength(100);
                e.Property(x => x.KullaniciAdi).HasMaxLength(30).IsRequired();
                e.Property(x => x.SifreHash).HasMaxLength(256).IsRequired();
                e.HasIndex(x => x.KullaniciAdi).IsUnique(); // Aynı kullanıcı adı iki kez olamaz

                // İlk yönetici hesabı (seed). Kullanıcı adı: admin  Şifre: Admin123
                // SifreHash, Business katmanındaki SifreHasher.Hashle("Admin123") ile bir kez
                // üretilip buraya sabit yazıldı (seed verisi her migration'da aynı kalmalı).
                // İlk girişten sonra şifreyi değiştirmeniz önerilir.
                e.HasData(new Personel
                {
                    Id = 1,
                    Ad = "Sistem",
                    Soyad = "Yöneticisi",
                    Telefon = "05000000000",
                    KullaniciAdi = "admin",
                    SifreHash = "100000.BF/9KGq1iLNq/U4+qfb/NQ==.uOv5jRGgTWLAG648615/8yFvstJaKuoGebSB1sn8DvU=",
                    Rol = PersonelRolu.Yonetici,
                    KayitTarihi = new DateTime(2026, 1, 1),
                    AktifMi = true
                });
            });

            // ---------- Tur ----------
            modelBuilder.Entity<Tur>(e =>
            {
                e.ToTable("Turler");
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.Ad).IsUnique();

                // Başlangıç verileri (seed). Id ve tarih sabit verilmek zorundadır,
                // yoksa her migration'da veri "değişti" sanılır.
                var seedTarihi = new DateTime(2026, 1, 1);
                e.HasData(
                    new Tur { Id = 1, Ad = "Kedi", KayitTarihi = seedTarihi, AktifMi = true },
                    new Tur { Id = 2, Ad = "Köpek", KayitTarihi = seedTarihi, AktifMi = true },
                    new Tur { Id = 3, Ad = "Kuş", KayitTarihi = seedTarihi, AktifMi = true },
                    new Tur { Id = 4, Ad = "Tavşan", KayitTarihi = seedTarihi, AktifMi = true },
                    new Tur { Id = 5, Ad = "Hamster", KayitTarihi = seedTarihi, AktifMi = true },
                    new Tur { Id = 6, Ad = "Balık", KayitTarihi = seedTarihi, AktifMi = true }
                );
            });

            // ---------- Hayvan ----------
            modelBuilder.Entity<Hayvan>(e =>
            {
                e.ToTable("Hayvanlar");
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Cins).HasMaxLength(50);
                e.Property(x => x.CipNo).HasMaxLength(15);
                e.Property(x => x.Kilo).HasPrecision(6, 2); // örn. 1234.56

                // Çip no boş olabilir ama girilmişse benzersiz olmalı (filtreli index).
                e.HasIndex(x => x.CipNo).IsUnique().HasFilter("[CipNo] IS NOT NULL");

                // 1 Müşteri - N Hayvan
                e.HasOne(x => x.Musteri)
                 .WithMany(m => m.Hayvanlar)
                 .HasForeignKey(x => x.MusteriId)
                 .OnDelete(DeleteBehavior.Restrict);

                // 1 Tür - N Hayvan
                e.HasOne(x => x.Tur)
                 .WithMany(t => t.Hayvanlar)
                 .HasForeignKey(x => x.TurId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- Randevu ----------
            modelBuilder.Entity<Randevu>(e =>
            {
                e.ToTable("Randevular");
                e.Property(x => x.Not).HasMaxLength(500);

                e.HasOne(x => x.Hayvan)
                 .WithMany(h => h.Randevular)
                 .HasForeignKey(x => x.HayvanId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Personel)
                 .WithMany(p => p.Randevular)
                 .HasForeignKey(x => x.PersonelId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- Muayene ----------
            modelBuilder.Entity<Muayene>(e =>
            {
                e.ToTable("Muayeneler");
                e.Property(x => x.Sikayet).HasMaxLength(500).IsRequired();
                e.Property(x => x.Tani).HasMaxLength(500);
                e.Property(x => x.Tedavi).HasMaxLength(1000);
                e.Property(x => x.Ucret).HasPrecision(10, 2); // örn. 12345678.90

                e.HasOne(x => x.Hayvan)
                 .WithMany(h => h.Muayeneler)
                 .HasForeignKey(x => x.HayvanId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Personel)
                 .WithMany(p => p.Muayeneler)
                 .HasForeignKey(x => x.PersonelId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- Asi ----------
            modelBuilder.Entity<Asi>(e =>
            {
                e.ToTable("Asilar");
                e.Property(x => x.AsiAdi).HasMaxLength(100).IsRequired();

                e.HasOne(x => x.Hayvan)
                 .WithMany(h => h.Asilar)
                 .HasForeignKey(x => x.HayvanId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
