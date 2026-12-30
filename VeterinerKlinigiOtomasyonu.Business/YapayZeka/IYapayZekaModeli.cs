using System.Text.Json.Nodes;

namespace VeterinerKlinigiOtomasyonu.Business.YapayZeka
{
    /// <summary>
    /// Bir yapay zeka modeliyle (Gemini, Ollama...) konuşmanın ortak sözleşmesi.
    ///
    /// Program yalnızca bu arayüzü bilir; hangi firmanın modelinin kullanıldığını bilmez.
    /// Yarın Gemini yerine başka bir model kullanmak istersek bu arayüzü uygulayan yeni bir
    /// sınıf yazmamız yeterli olur, ekranlara ve servislere dokunmayız (soyutlama + çok biçimlilik).
    /// </summary>
    public interface IYapayZekaModeli
    {
        /// <summary>Ekranda gösterilecek ad (örn. "Google Gemini").</summary>
        string Ad { get; }

        /// <summary>
        /// Modelden, verilen şemaya (JSON Schema) birebir uyan bir JSON cevap ister ve
        /// cevabı T tipindeki C# nesnesine çevirir. Böylece cevap güvenle ekrana dağıtılabilir.
        /// gorseller: mesajla birlikte gönderilecek fotoğraflar (model görüntüyü de yorumlar).
        /// </summary>
        Task<T> JsonUretAsync<T>(string talimat, string mesaj, JsonObject sema, CancellationToken iptal = default,
                                 IReadOnlyList<Gorsel>? gorseller = null);

        /// <summary>
        /// Sohbet eder. Model gerekirse verilen araçları (programın kendi metotlarını) çağırır,
        /// sonuçlarını okur ve en sonunda kullanıcıya metin cevabı verir.
        /// aracKullanildi: her araç çağrısında haber verilir (ekranda "Randevular sorgulandı" göstermek için).
        /// </summary>
        Task<string> AraclarlaYanitlaAsync(string talimat, IReadOnlyList<SohbetMesaji> gecmis,
                                           IReadOnlyList<YapayZekaAraci> araclar,
                                           Action<YapayZekaAraci>? aracKullanildi = null,
                                           CancellationToken iptal = default);
    }
}
