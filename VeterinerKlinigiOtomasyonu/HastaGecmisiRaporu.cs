using System.ComponentModel;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu
{
    public record GecmisMuayeneSatiri(DateTime Tarih, string Veteriner, string Sikayet, string? Tani, string? Tedavi, decimal Ucret);
    public record GecmisAsiSatiri(string Asi, DateTime Yapildi, DateTime? SonrakiDoz, string Durum);

    /// <summary>
    /// Hasta geçmişi: bir hayvanın kimlik bilgileri, bütün muayeneleri ve aşı kartı.
    /// İki ayrı liste olduğu için iki "DetailReportBand" kullanılır; her birinin kendi veri kaynağı vardır.
    /// </summary>
    [DesignerCategory("Code")]
    public class HastaGecmisiRaporu : BaseRapor
    {
        public HastaGecmisiRaporu(Hayvan hayvan, List<Muayene> muayeneler, List<Asi> asilar)
            : base("Hasta Geçmişi", $"{hayvan.Ad} ({hayvan.Tur.Ad})  ·  Sahibi: {hayvan.Musteri.AdSoyad}")
        {
            HastaKartiEkle(hayvan);

            // 1) Muayeneler bölümü
            var muayeneBolumu = Bolum("Muayeneler", $"{muayeneler.Count} kayıt  ·  Toplam {muayeneler.Sum(m => m.Ucret):c2}",
                muayeneler.Select(m => new GecmisMuayeneSatiri(m.Tarih, m.Personel.AdSoyad, m.Sikayet, m.Tani, m.Tedavi, m.Ucret)).ToList(),
                "Muayene kaydı yok.",
                new RaporSutunu("Tarih", nameof(GecmisMuayeneSatiri.Tarih), 1f, "{0:dd.MM.yyyy}"),
                new RaporSutunu("Veteriner", nameof(GecmisMuayeneSatiri.Veteriner), 1.1f),
                new RaporSutunu("Şikâyet", nameof(GecmisMuayeneSatiri.Sikayet), 1.4f),
                new RaporSutunu("Tanı", nameof(GecmisMuayeneSatiri.Tani), 1.4f),
                new RaporSutunu("Tedavi", nameof(GecmisMuayeneSatiri.Tedavi), 1.6f),
                new RaporSutunu("Ücret", nameof(GecmisMuayeneSatiri.Ucret), 0.9f, "{0:c2}", Sag: true));

            // 2) Aşı kartı bölümü
            var asiBolumu = Bolum("Aşı Kartı", $"{asilar.Count} aşı",
                asilar.Select(a => new GecmisAsiSatiri(a.AsiAdi, a.YapilmaTarihi, a.SonrakiTarih, AsiSayfasi.AsiDurumu(a.SonrakiTarih))).ToList(),
                "Aşı kaydı yok.",
                new RaporSutunu("Aşı", nameof(GecmisAsiSatiri.Asi), 2f),
                new RaporSutunu("Yapıldığı Tarih", nameof(GecmisAsiSatiri.Yapildi), 1.2f, "{0:dd.MM.yyyy}"),
                new RaporSutunu("Sonraki Doz", nameof(GecmisAsiSatiri.SonrakiDoz), 1.2f, "{0:dd.MM.yyyy}"),
                new RaporSutunu("Durum", nameof(GecmisAsiSatiri.Durum), 1f));

            Bands.Add(muayeneBolumu);
            Bands.Add(asiBolumu);
        }

        /// <summary>Hayvanın kimlik bilgilerini iki sütunlu bir kutu halinde yazar.</summary>
        private void HastaKartiEkle(Hayvan hayvan)
        {
            var bilgiler = new (string Etiket, string Deger)[]
            {
                ("Tür / Cins", $"{hayvan.Tur.Ad}{(hayvan.Cins != null ? " / " + hayvan.Cins : "")}"),
                ("Cinsiyet", Metinler.Cinsiyet(hayvan.Cinsiyet)),
                ("Yaş", Metinler.Yas(hayvan.DogumTarihi)),
                ("Kilo", $"{hayvan.Kilo:0.##} kg"),
                ("Çip No", hayvan.CipNo ?? "-"),
                ("Sahibi", hayvan.Musteri.AdSoyad),
                ("Telefon", Metinler.Telefon(hayvan.Musteri.Telefon)),
                ("Kayıt Tarihi", hayvan.KayitTarihi.ToString("dd.MM.yyyy")),
            };

            var kutu = new XRPanel
            {
                SizeF = new SizeF(SayfaGenisligi, 96),
                BackColor = Color.FromArgb(240, 250, 248),
                Borders = BorderSide.All, BorderColor = CizgiRengi,
            };
            for (int i = 0; i < bilgiler.Length; i++)
            {
                float x = 12 + (i % 2) * (SayfaGenisligi / 2);
                float y = 8 + (i / 2) * 20;
                kutu.Controls.Add(Etiket(bilgiler[i].Etiket, x, y, 90, 20, 8.5f, renk: SolukYazi));
                kutu.Controls.Add(Etiket(bilgiler[i].Deger, x + 90, y, SayfaGenisligi / 2 - 110, 20, 9, kalin: true));
            }
            BaslikAltinaEkle(kutu, 108);
        }

        /// <summary>Kendi veri kaynağı olan bir bölüm (başlık + tablo) oluşturur.</summary>
        private static DetailReportBand Bolum<T>(string baslik, string bilgi, List<T> veri, string bosMesaj,
                                                 params RaporSutunu[] sutunlar)
        {
            var bolum = new DetailReportBand { DataSource = veri };
            var bolumBasligi = new ReportHeaderBand { HeightF = 0 };
            var satirlar = new DetailBand { HeightF = 0 };

            bolumBasligi.Controls.Add(Etiket(baslik, 0, 14, 400, 24, 13, kalin: true, renk: MarkaRengi));
            bolumBasligi.Controls.Add(Etiket(bilgi, 400, 14, 347, 24, 9, renk: SolukYazi, hizalama: TextAlignment.MiddleRight));

            if (veri.Count == 0)
            {
                bolumBasligi.Controls.Add(Etiket(bosMesaj, 0, 42, SayfaGenisligi, 22, 9.5f, renk: SolukYazi));
                bolumBasligi.HeightF = 70;
            }
            else
            {
                TabloOlustur(bolumBasligi, satirlar, 44, sutunlar);
            }

            bolum.Bands.Add(bolumBasligi);
            bolum.Bands.Add(satirlar);
            return bolum;
        }
    }
}
