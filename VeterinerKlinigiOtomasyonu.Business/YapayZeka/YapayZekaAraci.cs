using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business.YapayZeka
{
    /// <summary>Bir aracın aldığı parametre (örn. "baslangic" tarihi).</summary>
    /// <param name="Tip">JSON tipi: "string", "integer", "boolean".</param>
    public record AracParametresi(string Ad, string Tip, string Aciklama, bool Zorunlu = true);

    /// <summary>
    /// Yapay zekanın çağırabileceği bir "araç" (function calling).
    ///
    /// Yapay zeka veritabanına DOĞRUDAN erişmez. Bir bilgiye ihtiyacı olunca "randevulari_getir"
    /// gibi bir aracı çağırır; araç da bizim Business katmanındaki servis metotlarımızı çalıştırır.
    /// Bu yüzden servislerdeki rol yetkileri yapay zeka için de aynen geçerlidir.
    ///
    /// - abstract: her araç (RandevuAraci, GelirAraci...) bu sınıftan türer ve sadece
    ///   adını, açıklamasını, parametrelerini ve asıl işini (Yurut) yazar.
    /// - Template Method: Calistir() akışı sabittir (çalıştır → JSON'a çevir → hataları yakala).
    /// </summary>
    public abstract class YapayZekaAraci
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,   // Türkçe karakterler bozulmasın
        };

        protected static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        /// <summary>Modelin gördüğü ad (İngilizce karaktersiz, örn. "randevulari_getir").</summary>
        public abstract string Ad { get; }

        /// <summary>Modelin aracı ne zaman kullanacağına karar vermesi için açıklama.</summary>
        public abstract string Aciklama { get; }

        /// <summary>Ekranda gösterilen kısa ad (örn. "Randevular").</summary>
        public abstract string EkranAdi { get; }

        /// <summary>Aracın parametreleri. Parametresiz araçlar override etmez.</summary>
        protected virtual IEnumerable<AracParametresi> Parametreler => Array.Empty<AracParametresi>();

        /// <summary>Asıl iş: servisleri çağırıp sonucu döner (anonim nesne olabilir).</summary>
        protected abstract object Yurut(AracArgumanlari argumanlar);

        /// <summary>Modele gönderilen araç tanımı (ad, açıklama, parametre şeması).</summary>
        public JsonObject TanimOlustur()
        {
            var ozellikler = new JsonObject();
            var zorunlular = new JsonArray();
            foreach (AracParametresi p in Parametreler)
            {
                ozellikler[p.Ad] = new JsonObject { ["type"] = p.Tip, ["description"] = p.Aciklama };
                if (p.Zorunlu) zorunlular.Add(p.Ad);
            }

            var tanim = new JsonObject { ["name"] = Ad, ["description"] = Aciklama };
            if (ozellikler.Count > 0)
                tanim["parameters"] = new JsonObject
                {
                    ["type"] = "object",
                    ["properties"] = ozellikler,
                    ["required"] = zorunlular,
                };
            return tanim;
        }

        /// <summary>
        /// Aracı çalıştırır ve sonucu JSON metni olarak döner.
        /// Hata olursa program çökmez; hata da JSON olarak modele bildirilir, model kullanıcıya açıklar.
        /// </summary>
        public string Calistir(JsonObject? argumanlar)
        {
            object sonuc;
            try
            {
                sonuc = Yurut(new AracArgumanlari(argumanlar));
            }
            catch (YetkisizIslemException ex)
            {
                // Rol yetkisi yok: servis katmanı reddetti. Model bunu kullanıcıya nazikçe söyler.
                sonuc = new { yetkiYok = true, hata = ex.Message };
            }
            catch (DogrulamaException ex)
            {
                sonuc = new { hata = ex.Message };
            }
            catch (Exception ex)
            {
                sonuc = new { hata = "Veri okunamadı: " + ex.Message };
            }
            return JsonSerializer.Serialize(sonuc, JsonAyarlari);
        }

        // Ortak biçimlendirme yardımcıları
        protected static string Tarih(DateTime t) => t.ToString("dd.MM.yyyy", Tr);
        protected static string Saat(DateTime t) => t.ToString("HH:mm", Tr);
    }

    /// <summary>Modelin gönderdiği argümanları güvenle okumak için küçük yardımcı.</summary>
    public class AracArgumanlari
    {
        private readonly JsonObject? _json;

        public AracArgumanlari(JsonObject? json) => _json = json;

        public string? Metin(string ad) =>
            _json?[ad] is JsonValue v && v.TryGetValue(out string? s) && !string.IsNullOrWhiteSpace(s) ? s.Trim() : null;

        public int Sayi(string ad, int varsayilan)
        {
            if (_json?[ad] is not JsonValue v) return varsayilan;
            if (v.TryGetValue(out int i)) return i;
            if (v.TryGetValue(out double d)) return (int)d;
            return int.TryParse(Metin(ad), out int s) ? s : varsayilan;
        }

        public bool Mantiksal(string ad, bool varsayilan) =>
            _json?[ad] is JsonValue v && v.TryGetValue(out bool b) ? b : varsayilan;

        /// <summary>"2026-12-24" biçimindeki tarihi okur; yoksa veya hatalıysa varsayılanı döner.</summary>
        public DateTime Tarih(string ad, DateTime varsayilan)
        {
            string? s = Metin(ad);
            if (s != null && DateTime.TryParseExact(s, new[] { "yyyy-MM-dd", "dd.MM.yyyy" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime t))
                return t.Date;
            return varsayilan.Date;
        }
    }
}
