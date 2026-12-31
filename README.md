# VetKlinik: Veteriner Kliniği Otomasyonu

Bir veteriner kliniğinin günlük işlerini yöneten masaüstü uygulaması. Uygulamada:

- müşteriler (hayvan sahipleri) ve hastalar kaydedilir,
- randevu verilir,
- veteriner muayene kaydı girer,
- aşılar ve sonraki dozları takip edilir,
- raporlar PDF / Excel olarak alınır.

Klinikte üç tür kullanıcı vardır: **yönetici**, **veteriner** ve **sekreter**. Herkes aynı programa girer, ama her rol yalnızca kendi işine yarayan ekranları görür ve yalnızca yetkisi olan işlemleri yapabilir.

Uygulama, veterinere yardım eden bir **yapay zeka asistanı** (Google Gemini) da içerir.

> Nesne Yönelimli Programlama dersi dönem projesidir. C#, WinForms, DevExpress ve SQL Server ile katmanlı mimaride geliştirilmiştir.

📄 **Proje raporu:** [PDF](docs/rapor/VeterinerKlinigiOtomasyonu_Proje_Raporu.pdf) · [Word](docs/rapor/VeterinerKlinigiOtomasyonu_Proje_Raporu.docx)

![Ana Sayfa](docs/ekranlar/ana-sayfa.png)

---

## İçindekiler
- [Özellikler](#özellikler)
- [Roller ve yetkiler](#roller-ve-yetkiler)
- [Yapay zeka özellikleri](#yapay-zeka-özellikleri)
- [Kullanılan teknolojiler](#kullanılan-teknolojiler)
- [Mimari](#mimari)
- [OOP ilkelerinin kullanımı](#oop-ilkelerinin-kullanımı)
- [Kurulum](#kurulum)
- [Ekran görüntüleri](#ekran-görüntüleri)

---

## Özellikler

| Sayfa | Ne yapar |
|---|---|
| **Ana Sayfa** | Günün özeti: sayı kartları, bugünün programı, yaklaşan aşılar. Role göre değişir: yöneticide aylık gelir grafiği, veterinerde **Sıradaki Hasta** kartı, sekreterde **Hızlı İşlemler** görünür. |
| **Müşteriler** | Hayvan sahiplerinin kaydı (ad, telefon, e-posta, adres). Arama, ekleme, düzenleme, silme. |
| **Hayvanlar** | Hastalar: tür, cins, cinsiyet, yaş, kilo, çip numarası, sahibi. |
| **Randevular** | DevExpress takvimi. Günlük görünümde her veterinerin ayrı bir sütunu vardır. Gün, hafta ve ay görünümü; çakışma kontrolü; "Tamamlandı" ve "İptal" işlemleri. |
| **Muayeneler** | Şikâyet, tanı, tedavi ve ücret kayıtları. Randevudan muayeneye tek tıkla geçilir. |
| **Aşılar** | Yapılan aşılar ve sonraki doz tarihleri. Gecikmiş ve yaklaşan aşılar renkle işaretlenir. |
| **Raporlar** | Randevu Listesi, Muayene ve Gelir, Aşı Takvimi, Hasta Geçmişi. Önizleme, yazdırma, **PDF** ve **Excel** çıktısı. |
| **Personeller / Hayvan Türleri** | Yalnızca yöneticiye açıktır: çalışan ve giriş hesabı yönetimi, tür tanımları. |

Diğer özellikler:
- Açık ve koyu tema
- Sayfa geçiş animasyonları
- İşlem sonrası bildirimler
- Şifre değiştirme
- Hatalı alanların yanında anlaşılır Türkçe uyarılar

## Roller ve yetkiler

| | Yönetici | Veteriner | Sekreter |
|---|:---:|:---:|:---:|
| Müşteri, hayvan, randevu, aşı işlemleri | ✔ | ✔ | ✔ |
| Muayene kaydı girme ve düzenleme | ✔ | ✔ | Yalnızca görüntüler |
| Randevuyu "Tamamlandı" yapma | ✔ | ✔ | ✖ |
| Gelir grafiği ve gelir raporu | ✔ | ✖ | ✖ |
| Personel ve tür yönetimi | ✔ | ✖ | ✖ |
| Yapay zeka muayene asistanı ve ilaç kontrolü | ✔ | ✔ | ✖ |

Yetkiler yalnızca ekranda düğme gizlenerek değil, **iş katmanında (Business)** da denetlenir. Ekran atlatılsa bile yetkisiz işlem `YetkisizIslemException` ile reddedilir. Hangi rolün neyi yapabileceği tek bir yerde tanımlıdır: `YetkiPolitikasi`.

## Yapay zeka özellikleri

Yapay zeka **Google Gemini** ile çalışır. Hayvan sahibinin adı, telefonu ve hayvanın çip numarası yapay zekaya **gönderilmez**; yalnızca hayvanın klinik bilgileri gider.

1. **Muayene Asistanı:**
   - Veteriner şikâyeti yazar ve isterse yara, deri ya da göz **fotoğrafı** ekler.
   - Yapay zeka hastanın türünü, yaşını, kilosunu, geçmiş muayenelerini ve aşı kartını birlikte değerlendirir.
   - Olasılıklarıyla birlikte olası tanıları, önerilen tetkikleri ve bir tedavi önerisi verir.
   - **Forma Aktar** ile seçilen tanı forma yazılır. Son karar her zaman veterinerindir.
2. **İlaç Güvenlik Kontrolü:**
   - Tedavi yazılıp kaydedilmeden önce ilaçlar hastaya göre kontrol edilir.
   - Türe özgü zehirlenmeler (örneğin kediye parasetamol), kronik hastalıkla çelişen ilaçlar, ilaç etkileşimleri ve doz hataları için uyarı verir.
   - Kritik uyarıda kayıt durdurulur ve onay istenir.
3. **Hasta Özeti:** Hastanın tüm geçmişi birkaç saniyede okunabilecek kısa bir özete dönüştürülür.
4. **Klinik Asistanı (sohbet, Ctrl+K):**
   - Normal Türkçe ile soru sorulur, örneğin "Yarın kimlerin randevusu var?" ya da "Gecikmiş aşısı olan hastalar hangileri?"
   - Asistan veritabanına doğrudan erişmez. Gemini'nin *function calling* özelliğiyle **iş katmanındaki metotları** çağırır.
   - Bu yüzden rol yetkileri asistanda da geçerlidir: sekreter gelir sorarsa asistan "yetkiniz yok" der.

İnternet yoksa, anahtar hatalıysa ya da servis yoğunsa program çökmez; Türkçe bir uyarı gösterir ve yedek modelleri dener.

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C#, .NET 10, Windows Forms |
| Arayüz | DevExpress WinForms v26.1: GridControl, SchedulerControl, ChartControl, XtraReports, FluentDesignForm ve diğerleri |
| Veritabanı | SQL Server Express |
| Veri erişimi | Entity Framework Core 10 (code-first, migration) |
| Yapay zeka | Google Gemini REST API (`HttpClient` + `System.Text.Json`) |
| Ayarlar | `appsettings.json` (Microsoft.Extensions.Configuration) |

## Mimari

Çözüm dört katmandan oluşur. Her katman yalnızca bir alttakini tanır:

```
VeterinerKlinigiOtomasyonu        (UI)          Formlar, sayfalar, raporlar, DevExpress kontrolleri
        │
VeterinerKlinigiOtomasyonu.Business             İş kuralları, doğrulama, yetki, yapay zeka servisleri
        │
VeterinerKlinigiOtomasyonu.DataAccess           EF Core DbContext, generic Repository, migration'lar
        │
VeterinerKlinigiOtomasyonu.Entities             Varlık sınıfları, enum'lar, özel exception'lar
```

- **Ekranlar veritabanına hiç doğrudan erişmez.** Her şey Business katmanındaki servislerden (`MusteriServisi`, `RandevuServisi`...) geçer.
- **Doğrulama kuralları Business katmanındadır.** Örnekler: zorunlu alanlar, telefon biçimi, aynı veterinere aynı saatte ikinci randevu verilmemesi, hayvanı olan müşterinin silinememesi. Hata, ilgili alanın adıyla birlikte `DogrulamaException` olarak arayüze iletilir ve arayüz o alanı işaretler.
- **Şifreler düz metin olarak saklanmaz;** tuzlu ve çok turlu hash (`SifreHasher`) olarak tutulur.

## OOP ilkelerinin kullanımı

| İlke | Projedeki örnekler |
|---|---|
| **Kapsülleme** | Varlık sınıflarında doğrulamalı property'ler; yetki tablosu `YetkiPolitikasi` içinde gizli, dışarıya yalnızca `Oturum.Yetkisi(...)` açık. |
| **Kalıtım** | `BaseEntity` → `Kisi` → `Musteri`, `Personel`; `BaseServis<T>` → tüm servisler; `BaseSayfa` / `BaseListeSayfasi<T>` → sayfalar; `BaseDuzenleForm` → düzenleme formları; `BaseRapor` → dört rapor; `DogrulamaException` → `YetkisizIslemException`. |
| **Soyut sınıflar** | `BaseEntity`, `Kisi` (`abstract KisiTipi`), `BaseServis<T>` (`abstract Dogrula`), `BaseRapor`, `YapayZekaAraci`, `YzBlok`. |
| **Interface** | `IRepository<T>`, `IListeSatiri`, `IYapayZekaModeli`. Gemini yerine başka bir model kullanmak için yalnızca yeni bir sınıf yazmak yeterlidir. |
| **Çok biçimlilik** | `RaporHazirla()` her raporu `BaseRapor` olarak döndürür; önizleme, yazdırma ve dışa aktarma aynı kodla çalışır. `DuzenlenebilirMi` override edilerek sekreterde düzenleme düğmeleri kendiliğinden kaybolur. Yapay zeka araçları ve ekrandaki bloklar ortak atalarından çağrılır. |
| **Template Method** | `BaseServis.Ekle/Guncelle/Sil` (yetki → doğrulama → kayıt); `BaseDuzenleForm.KaydetTikla` (`KaydetmedenOnceAsync` hook'u + `abstract Kaydet`); `YapayZekaAraci.Calistir`. |
| **Generic yapılar** | `Repository<T>`, `BaseServis<T>`, `BaseListeSayfasi<TSatir>`, `JsonUretAsync<T>`. |
| **record ve enum** | `MusteriSatiri`, `TaniOnerisi`, `IlacKontrolu`, `Gorsel`...; `PersonelRolu`, `RandevuDurumu`, `Yetki`, `IlacRiskDurumu`, `RaporTuru`. |
| **Hata yönetimi** | Özel exception sınıfları (`DogrulamaException`, `YetkisizIslemException`, `YapayZekaException`); arayüzde try/catch ile anlaşılır mesajlar. |

## Kurulum

### Gereksinimler
- Windows 10 / 11
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü)
- .NET 10 SDK
- SQL Server Express (veya başka bir SQL Server sürümü)
- DevExpress WinForms v26.1 (deneme veya lisanslı sürüm)
- (İsteğe bağlı) Yapay zeka özellikleri için ücretsiz bir Google Gemini API anahtarı

### Adımlar

1. **Depoyu klonlayın** ve `VeterinerKlinigiOtomasyonu.slnx` dosyasını Visual Studio ile açın.

2. **Ayar dosyasını oluşturun.** `VeterinerKlinigiOtomasyonu/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın ve bağlantı dizesini kendi SQL Server'ınıza göre doldurun:
   ```json
   {
     "ConnectionStrings": {
       "VeterinerKlinigiDb": "Server=.\\SQLEXPRESS;Database=VeterinerKlinigiDb;Trusted_Connection=True;TrustServerCertificate=True"
     },
     "Gemini": {
       "ApiKey": ""
     }
   }
   ```
   `appsettings.json` dosyası `.gitignore` içindedir; bağlantı bilgileri ve API anahtarı depoya gönderilmez.

3. **Veritabanını oluşturun.** Visual Studio'da **Araçlar → NuGet Paket Yöneticisi → Paket Yöneticisi Konsolu**'nu açın.
   - *Varsayılan proje* olarak `VeterinerKlinigiOtomasyonu.DataAccess` seçin.
   - Şu komutu çalıştırın:
     ```
     Update-Database
     ```
   - Migration'lar tabloları oluşturur, yönetici hesabını ve hayvan türlerini (Kedi, Köpek, Kuş, Tavşan, Hamster, Balık) ekler.

4. **(İsteğe bağlı) Yapay zekayı açın.**
   - https://aistudio.google.com/apikey adresinden ücretsiz bir API anahtarı alın.
   - Anahtarı `appsettings.json` içindeki `"ApiKey"` alanına yapıştırın.
   - Anahtar girilmezse uygulamanın geri kalanı normal çalışır; yalnızca yapay zeka düğmeleri bir uyarı gösterir.

5. **Çalıştırın** (F5) ve şu hesapla giriş yapın:

   | Kullanıcı adı | Şifre | Rol |
   |---|---|---|
   | `admin` | `Admin123` | Yönetici |

   İlk girişten sonra şifreyi sol alttaki **Şifre Değiştir** düğmesinden değiştirmeniz önerilir. Veteriner ve sekreter hesapları **Personeller** sayfasından eklenir.

> **Not:** DevExpress deneme sürümünde kaydedilen PDF'lerin altında deneme filigranı görünür. Bu bir hata değildir, lisanstan kaynaklanır.

## Ekran görüntüleri

**Randevu takvimi:** Günlük görünümde her veteriner ayrı bir sütundur.
![Randevular](docs/ekranlar/randevular.png)

**Hasta listesi:** Arama, düzenleme ve seçili hasta için yapay zeka özeti.
![Hayvanlar](docs/ekranlar/hayvanlar.png)

**Yapay zeka muayene asistanı:** Fotoğraf, şikâyet ve hasta geçmişi birlikte değerlendirilir.
![Yapay zeka fotoğraf değerlendirmesi](docs/ekranlar/yapay-zeka-fotograf.png)

**İlaç güvenlik kontrolü:** 3,1 kg bir kediye parasetamol yazılınca kayıt durdurulur.
![İlaç kontrolü](docs/ekranlar/ilac-kontrolu.png)

**Raporlar:** Önizleme, yazdırma, PDF ve Excel.
![Raporlar](docs/ekranlar/raporlar.png)

> Ekran görüntülerindeki müşteri, telefon ve hasta bilgileri deneme amaçlı uydurulmuş verilerdir.
