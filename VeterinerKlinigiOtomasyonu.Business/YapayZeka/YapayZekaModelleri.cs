namespace VeterinerKlinigiOtomasyonu.Business.YapayZeka
{
    // Yapay zekadan gelen cevapların C# karşılıkları.
    // Gemini'den, özellik adları bu sınıflarla BİREBİR aynı olan JSON istenir;
    // gelen JSON doğrudan bu record'lara çevrilir (System.Text.Json).

    /// <summary>Tek bir olası tanı: adı, olasılığı ve neden düşünüldüğü.</summary>
    public record TaniOnerisi(string Tani, string Olasilik, string Gerekce);

    /// <summary>Muayene Asistanı'nın cevabı.</summary>
    public record MuayeneDegerlendirmesi(
        string Ozet,
        List<TaniOnerisi> OlasiTanilar,
        List<string> OnerilenTetkikler,
        List<string> AcilUyarilar,
        string TedaviOnerisi,
        string? GorselBulgu = null);   // fotoğraf eklendiyse, fotoğrafta görülenler

    /// <summary>
    /// Yapay zekaya gönderilecek bir görsel (örn. yara veya deri fotoğrafı).
    /// Veri: resmin baytları (JPEG/PNG), MimeTipi: "image/jpeg" gibi.
    /// </summary>
    public record Gorsel(byte[] Veri, string MimeTipi);

    // ---------------- İlaç güvenlik kontrolü ----------------

    /// <summary>Tedavinin genel risk durumu.</summary>
    public enum IlacRiskDurumu
    {
        Guvenli,
        Dikkat,
        Tehlikeli
    }

    /// <summary>Tek bir uyarının ciddiyeti.</summary>
    public enum UyariSeviyesi
    {
        Kritik,
        Dikkat,
        Bilgi
    }

    /// <summary>Bir ilaçla ilgili uyarı: hangi ilaç, ne kadar ciddi, neden ve ne yapılmalı.</summary>
    public record IlacUyarisi(string Ilac, UyariSeviyesi Seviye, string Aciklama, string Oneri);

    /// <summary>İlaç güvenlik kontrolünün sonucu.</summary>
    public record IlacKontrolu(IlacRiskDurumu Durum, string Ozet, List<IlacUyarisi> Uyarilar);

    /// <summary>Hasta Özeti: tek paragraf özet, öne çıkanlar ve dikkat edilecekler.</summary>
    public record HastaOzeti(string Ozet, List<string> OneCikanlar, List<string> Dikkat);

    /// <summary>Sohbette kimin konuştuğu.</summary>
    public enum SohbetRolu
    {
        Kullanici,
        Asistan
    }

    /// <summary>Sohbet geçmişindeki bir mesaj.</summary>
    public record SohbetMesaji(SohbetRolu Rol, string Metin);

    /// <summary>Klinik Asistanı'nın cevabı ve cevabı hazırlarken kullandığı araçlar.</summary>
    public record AsistanYaniti(string Metin, IReadOnlyList<string> KullanilanAraclar);

    /// <summary>
    /// Yapay zeka servisine ulaşılamadığında (internet yok, anahtar hatalı, kota doldu...)
    /// fırlatılır. Mesajı kullanıcıya doğrudan gösterilecek şekilde Türkçedir.
    /// </summary>
    public class YapayZekaException : Exception
    {
        public YapayZekaException(string mesaj, Exception? ic = null) : base(mesaj, ic)
        {
        }
    }
}
