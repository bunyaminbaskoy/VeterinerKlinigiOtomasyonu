using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using VeterinerKlinigiOtomasyonu.DataAccess;

namespace VeterinerKlinigiOtomasyonu.Business.YapayZeka
{
    /// <summary>
    /// Google Gemini'ye REST (HTTP + JSON) ile bağlanan model sınıfı. IYapayZekaModeli'ni uygular.
    ///
    /// - API anahtarı appsettings.json'daki "Gemini:ApiKey" ayarından okunur (GitHub'a gönderilmez).
    /// - Model yoğunsa (HTTP 503) veya kota dolduysa (429) sıradaki yedek modele geçer.
    /// - Ağ, anahtar ve kota hataları kullanıcıya anlaşılır Türkçe mesajla (YapayZekaException) bildirilir.
    /// </summary>
    public class GeminiModeli : IYapayZekaModeli
    {
        private const string Adres = "https://generativelanguage.googleapis.com/v1beta/models/";
        private const int EnFazlaAracTuru = 6;   // sonsuz araç döngüsüne karşı sınır

        /// <summary>Denenecek modeller, sırayla. appsettings'te "Gemini:Model" verilirse en başa o eklenir.</summary>
        private static readonly string[] VarsayilanModeller =
        {
            "gemini-3-flash-preview",
            "gemini-2.5-flash",
            "gemini-3.5-flash-lite",
            "gemini-flash-lite-latest",
        };

        // HttpClient tek bir kez oluşturulup tekrar kullanılır (her istekte yeni oluşturmak önerilmez).
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(60) };

        // Enum alanlar ("Tehlikeli", "Kritik"...) JSON'da metin olarak gelir.
        private static readonly JsonSerializerOptions OkumaAyarlari = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
        };

        private readonly string _anahtar;
        private readonly string[] _modeller;
        private int _calisanModel;   // en son başarılı olan model; sonraki istekler ondan başlar

        public string Ad => "Google Gemini";

        public GeminiModeli()
        {
            _anahtar = BaglantiAyarlari.AyarGetir("Gemini:ApiKey")
                ?? throw new YapayZekaException(
                    "Yapay zeka anahtarı bulunamadı. appsettings.json dosyasındaki \"Gemini\" → \"ApiKey\" alanına " +
                    "Google AI Studio'dan aldığınız anahtarı yapıştırın.");

            string? ayarliModel = BaglantiAyarlari.AyarGetir("Gemini:Model");
            _modeller = ayarliModel == null
                ? VarsayilanModeller
                : VarsayilanModeller.Where(m => m != ayarliModel).Prepend(ayarliModel).ToArray();
        }

        /// <summary>appsettings.json'da anahtar var mı? (Ekranlar düğmeleri buna göre açıklar.)</summary>
        public static bool AnahtarVarMi => BaglantiAyarlari.AyarGetir("Gemini:ApiKey") != null;

        // ================= IYapayZekaModeli =================

        public async Task<T> JsonUretAsync<T>(string talimat, string mesaj, JsonObject sema, CancellationToken iptal = default,
                                              IReadOnlyList<Gorsel>? gorseller = null)
        {
            // Mesaj parçaları: önce görseller (base64), sonra metin. Gemini ikisini birlikte yorumlar.
            var parcalar = new JsonArray();
            foreach (Gorsel g in gorseller ?? Array.Empty<Gorsel>())
                parcalar.Add(new JsonObject
                {
                    ["inlineData"] = new JsonObject { ["mimeType"] = g.MimeTipi, ["data"] = Convert.ToBase64String(g.Veri) },
                });
            parcalar.Add(new JsonObject { ["text"] = mesaj });

            var govde = new JsonObject
            {
                ["systemInstruction"] = Metin(talimat),
                ["contents"] = new JsonArray(new JsonObject { ["role"] = "user", ["parts"] = parcalar }),
                ["generationConfig"] = new JsonObject
                {
                    ["temperature"] = 0.4,
                    ["responseMimeType"] = "application/json",
                    ["responseSchema"] = sema.DeepClone(),
                },
            };

            JsonObject icerik = await IstekGonderAsync(govde, iptal);
            string json = MetniTopla(icerik);
            try
            {
                return JsonSerializer.Deserialize<T>(json, OkumaAyarlari)
                    ?? throw new JsonException("Boş cevap");
            }
            catch (JsonException ex)
            {
                throw new YapayZekaException("Yapay zekanın cevabı okunamadı. Lütfen tekrar deneyin.", ex);
            }
        }

        public async Task<string> AraclarlaYanitlaAsync(string talimat, IReadOnlyList<SohbetMesaji> gecmis,
                                                        IReadOnlyList<YapayZekaAraci> araclar,
                                                        Action<YapayZekaAraci>? aracKullanildi = null,
                                                        CancellationToken iptal = default)
        {
            var mesajlar = new JsonArray();
            foreach (SohbetMesaji m in gecmis)
                mesajlar.Add(Mesaj(m.Rol == SohbetRolu.Kullanici ? "user" : "model", m.Metin));

            var tanimlar = new JsonArray();
            foreach (YapayZekaAraci arac in araclar)
                tanimlar.Add(arac.TanimOlustur());

            for (int tur = 0; tur < EnFazlaAracTuru; tur++)
            {
                var govde = new JsonObject
                {
                    ["systemInstruction"] = Metin(talimat),
                    ["contents"] = mesajlar.DeepClone(),
                    ["tools"] = new JsonArray(new JsonObject { ["functionDeclarations"] = tanimlar.DeepClone() }),
                    ["generationConfig"] = new JsonObject { ["temperature"] = 0.3 },
                };

                JsonObject icerik = await IstekGonderAsync(govde, iptal);
                var cagrilar = (icerik["parts"] as JsonArray ?? new JsonArray())
                    .OfType<JsonObject>()
                    .Select(p => p["functionCall"] as JsonObject)
                    .Where(c => c != null)
                    .ToList();

                // Araç çağrısı yoksa model son cevabını vermiştir.
                if (cagrilar.Count == 0)
                    return MetniTopla(icerik);

                // Modelin araç isteğini geçmişe olduğu gibi ekle (Gemini 3 "thoughtSignature" bekler),
                // ardından her aracı çalıştırıp sonuçlarını geri gönder.
                mesajlar.Add(icerik.DeepClone());
                var cevaplar = new JsonArray();
                foreach (JsonObject cagri in cagrilar!)
                {
                    string ad = cagri["name"]?.GetValue<string>() ?? "";
                    YapayZekaAraci? arac = araclar.FirstOrDefault(a => a.Ad == ad);

                    string sonuc;
                    if (arac == null)
                        sonuc = "{\"hata\":\"Böyle bir araç yok.\"}";
                    else
                    {
                        aracKullanildi?.Invoke(arac);
                        sonuc = arac.Calistir(cagri["args"] as JsonObject);
                    }

                    var yanit = new JsonObject
                    {
                        ["name"] = ad,
                        ["response"] = new JsonObject { ["sonuc"] = JsonNode.Parse(sonuc) },
                    };
                    if (cagri["id"] is JsonNode id) yanit["id"] = id.DeepClone();
                    cevaplar.Add(new JsonObject { ["functionResponse"] = yanit });
                }
                mesajlar.Add(new JsonObject { ["role"] = "user", ["parts"] = cevaplar });
            }

            throw new YapayZekaException("Soru çok karmaşık hale geldi, lütfen daha basit sorun.");
        }

        // ================= HTTP =================

        /// <summary>
        /// İsteği gönderir; model meşgulse aynı modeli bir kez daha dener, olmazsa sıradaki modele geçer.
        /// Başarılı cevabın "content" kısmını döner.
        /// </summary>
        private async Task<JsonObject> IstekGonderAsync(JsonObject govde, CancellationToken iptal)
        {
            string govdeMetni = govde.ToJsonString();
            string? sonHata = null;

            for (int i = 0; i < _modeller.Length; i++)
            {
                int sira = (_calisanModel + i) % _modeller.Length;
                string model = _modeller[sira];

                for (int deneme = 0; deneme < 2; deneme++)
                {
                    using var istek = new HttpRequestMessage(HttpMethod.Post, $"{Adres}{model}:generateContent")
                    {
                        Content = new StringContent(govdeMetni, Encoding.UTF8, "application/json"),
                    };
                    istek.Headers.Add("x-goog-api-key", _anahtar);

                    HttpResponseMessage cevap;
                    try
                    {
                        cevap = await Http.SendAsync(istek, iptal);
                    }
                    catch (HttpRequestException ex)
                    {
                        throw new YapayZekaException(
                            "Yapay zeka servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
                    }
                    catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
                    {
                        throw new YapayZekaException("Yapay zeka zamanında cevap vermedi. Lütfen tekrar deneyin.", ex);
                    }

                    using (cevap)
                    {
                        string metin = await cevap.Content.ReadAsStringAsync(iptal);

                        if (cevap.IsSuccessStatusCode)
                        {
                            _calisanModel = sira;
                            return IcerigiAl(metin);
                        }

                        sonHata = HataMesaji(metin);
                        switch (cevap.StatusCode)
                        {
                            case HttpStatusCode.BadRequest when sonHata.Contains("API key", StringComparison.OrdinalIgnoreCase):
                            case HttpStatusCode.Unauthorized:
                            case HttpStatusCode.Forbidden:
                                throw new YapayZekaException(
                                    "Yapay zeka anahtarı geçersiz. appsettings.json'daki Gemini anahtarını kontrol edin.");

                            case HttpStatusCode.TooManyRequests:
                            case HttpStatusCode.NotFound:
                                deneme = 2;   // bu modelde kota dolmuş / model yok: hemen sıradakine geç
                                break;

                            case HttpStatusCode.InternalServerError:
                            case HttpStatusCode.ServiceUnavailable:
                            case HttpStatusCode.GatewayTimeout:
                                await Task.Delay(500 * (deneme + 1), iptal);   // kısa bekle, tekrar dene
                                break;

                            default:
                                throw new YapayZekaException("Yapay zeka isteği reddetti: " + sonHata);
                        }
                    }
                }
            }

            throw new YapayZekaException(
                "Yapay zeka servisi şu an çok yoğun veya günlük ücretsiz kullanım sınırı doldu. " +
                "Birkaç dakika sonra tekrar deneyin.");
        }

        /// <summary>Başarılı cevaptan ilk adayın içeriğini çıkarır; güvenlik filtresine takıldıysa bildirir.</summary>
        private static JsonObject IcerigiAl(string metin)
        {
            JsonNode? kok = JsonNode.Parse(metin);
            JsonObject? aday = kok?["candidates"]?[0] as JsonObject;
            if (aday?["content"] is JsonObject icerik && icerik["parts"] is JsonArray)
                return icerik;

            string? neden = aday?["finishReason"]?.GetValue<string>()
                            ?? kok?["promptFeedback"]?["blockReason"]?.GetValue<string>();
            throw new YapayZekaException(neden is "SAFETY" or "PROHIBITED_CONTENT"
                ? "Yapay zeka bu soruyu güvenlik kuralları nedeniyle yanıtlamadı."
                : "Yapay zeka boş cevap döndü. Lütfen tekrar deneyin.");
        }

        /// <summary>Cevaptaki metin parçalarını birleştirir (modelin iç düşünce parçalarını atlar).</summary>
        private static string MetniTopla(JsonObject icerik)
        {
            var sb = new StringBuilder();
            foreach (JsonObject parca in (icerik["parts"] as JsonArray ?? new JsonArray()).OfType<JsonObject>())
            {
                if (parca["thought"]?.GetValue<bool>() == true) continue;
                if (parca["text"] is JsonValue v && v.TryGetValue(out string? s)) sb.Append(s);
            }
            return sb.ToString().Trim();
        }

        private static string HataMesaji(string metin)
        {
            try
            {
                return JsonNode.Parse(metin)?["error"]?["message"]?.GetValue<string>() ?? metin;
            }
            catch (JsonException)
            {
                return metin;
            }
        }

        // Gemini'nin istek biçimindeki küçük parçalar
        private static JsonObject Metin(string s) => new() { ["parts"] = new JsonArray(new JsonObject { ["text"] = s }) };

        private static JsonObject Mesaj(string rol, string s) =>
            new() { ["role"] = rol, ["parts"] = new JsonArray(new JsonObject { ["text"] = s }) };
    }
}
