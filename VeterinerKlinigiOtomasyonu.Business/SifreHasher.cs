using System.Security.Cryptography;

namespace VeterinerKlinigiOtomasyonu.Business
{
    /// <summary>
    /// Şifreleri veritabanında açık metin olarak değil, hash (özet) olarak saklamamızı sağlar.
    /// PBKDF2 + SHA256 algoritması ve her şifre için rastgele "tuz" (salt) kullanılır.
    /// Böylece aynı şifreye sahip iki kullanıcının hash'leri bile birbirinden farklı olur.
    /// Kayıt biçimi: "iterasyon.tuz.hash"  (tuz ve hash Base64)
    /// </summary>
    public static class SifreHasher
    {
        private const int TuzBoyutu = 16;      // byte
        private const int HashBoyutu = 32;     // byte (256 bit)
        private const int Iterasyon = 100_000; // tekrar sayısı: kaba kuvvet saldırısını yavaşlatır

        public static string Hashle(string sifre)
        {
            byte[] tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Iterasyon, HashAlgorithmName.SHA256, HashBoyutu);

            return $"{Iterasyon}.{Convert.ToBase64String(tuz)}.{Convert.ToBase64String(hash)}";
        }

        /// <summary>Girilen şifre, kayıtlı hash ile eşleşiyor mu?</summary>
        public static bool Dogrula(string sifre, string kayitliHash)
        {
            string[] parcalar = kayitliHash.Split('.');
            if (parcalar.Length != 3 || !int.TryParse(parcalar[0], out int iterasyon))
                return false;

            byte[] tuz = Convert.FromBase64String(parcalar[1]);
            byte[] beklenenHash = Convert.FromBase64String(parcalar[2]);
            byte[] hesaplananHash = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, iterasyon, HashAlgorithmName.SHA256, beklenenHash.Length);

            // Sabit süreli karşılaştırma: zamanlama saldırılarına karşı güvenli.
            return CryptographicOperations.FixedTimeEquals(hesaplananHash, beklenenHash);
        }
    }
}
