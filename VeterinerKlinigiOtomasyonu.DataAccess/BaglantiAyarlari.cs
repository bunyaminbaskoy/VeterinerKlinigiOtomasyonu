using Microsoft.Extensions.Configuration;

namespace VeterinerKlinigiOtomasyonu.DataAccess
{
    /// <summary>
    /// Bağlantı dizesini koda gömmek yerine appsettings.json dosyasından okur.
    /// static sınıf: nesne oluşturmadan BaglantiAyarlari.BaglantiDizesiGetir() şeklinde çağrılır.
    /// </summary>
    public static class BaglantiAyarlari
    {
        private const string DosyaAdi = "appsettings.json";
        private const string BaglantiAdi = "VeterinerKlinigiDb";

        public static string BaglantiDizesiGetir()
        {
            string klasor = AyarDosyasiKlasorunuBul();

            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(klasor)
                .AddJsonFile(DosyaAdi, optional: false)
                .Build();

            string? baglanti = config.GetConnectionString(BaglantiAdi);
            if (string.IsNullOrWhiteSpace(baglanti))
                throw new InvalidOperationException(
                    $"{DosyaAdi} içinde \"ConnectionStrings:{BaglantiAdi}\" değeri bulunamadı.");

            return baglanti;
        }

        /// <summary>
        /// appsettings.json'dan herhangi bir ayarı okur (örn. "Gemini:ApiKey").
        /// Dosya ya da ayar yoksa null döner; ne yapılacağına çağıran karar verir.
        /// </summary>
        public static string? AyarGetir(string anahtar)
        {
            try
            {
                IConfiguration config = new ConfigurationBuilder()
                    .SetBasePath(AyarDosyasiKlasorunuBul())
                    .AddJsonFile(DosyaAdi, optional: false)
                    .Build();
                string? deger = config[anahtar];
                return string.IsNullOrWhiteSpace(deger) ? null : deger.Trim();
            }
            catch (FileNotFoundException)
            {
                return null;
            }
        }

        /// <summary>
        /// appsettings.json'ı şu sırayla arar:
        /// 1) Uygulamanın çalıştığı klasör (bin\Debug\...) -> program çalışırken
        /// 2) Geçerli çalışma klasörü -> Package Manager Console (migration) sırasında
        ///    EF araçları çalışma klasörünü startup project klasörü yapar.
        /// </summary>
        private static string AyarDosyasiKlasorunuBul()
        {
            string[] adaylar =
            {
                AppContext.BaseDirectory,
                Directory.GetCurrentDirectory()
            };

            foreach (string klasor in adaylar)
            {
                if (File.Exists(Path.Combine(klasor, DosyaAdi)))
                    return klasor;
            }

            throw new FileNotFoundException(
                $"{DosyaAdi} bulunamadı. UI projesinde appsettings.example.json dosyasını " +
                $"kopyalayıp adını {DosyaAdi} yapın ve bağlantı dizesini doldurun.");
        }
    }
}
