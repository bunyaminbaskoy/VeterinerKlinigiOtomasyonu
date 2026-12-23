using VeterinerKlinigiOtomasyonu.Entities;

namespace VeterinerKlinigiOtomasyonu.Business.YapayZeka
{
    /// <summary>
    /// Klinik Asistanı'nın kullanabildiği araçların listesi.
    /// Her araç ayrı bir sınıftır ve YapayZekaAraci'ndan türer; liste onları
    /// ortak ata tipiyle (YapayZekaAraci) tutar (çok biçimlilik).
    ///
    /// Gizlilik: Araçlar hayvan sahiplerinin adını, telefonunu, adresini DÖNDÜRMEZ.
    /// Yapay zekaya yalnızca hayvanın ve kliniğin bilgileri gider.
    /// </summary>
    public static class KlinikAraclari
    {
        public static List<YapayZekaAraci> Hepsi() => new()
        {
            new RandevuAraci(),
            new HastaAramaAraci(),
            new HastaGecmisiAraci(),
            new AsiTakvimiAraci(),
            new KlinikIstatistikAraci(),
            new GelirAraci(),
        };

        // ---- Araçların ortak kullandığı küçük yardımcılar ----

        internal static string DurumAdi(RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Bekliyor => "Bekliyor",
            RandevuDurumu.Tamamlandi => "Tamamlandı",
            _ => "İptal edildi",
        };

        internal static string CinsiyetAdi(Cinsiyet c) => c == Cinsiyet.Disi ? "Dişi" : "Erkek";

        /// <summary>"7 aylık", "3 yaşında" veya "bilinmiyor".</summary>
        internal static string YasMetni(DateTime? dogum)
        {
            if (!dogum.HasValue) return "bilinmiyor";
            int ay = (DateTime.Today.Year - dogum.Value.Year) * 12 + DateTime.Today.Month - dogum.Value.Month;
            if (DateTime.Today.Day < dogum.Value.Day) ay--;
            if (ay < 1) return $"{Math.Max(0, (DateTime.Today - dogum.Value).Days / 7)} haftalık";
            return ay < 12 ? $"{ay} aylık" : $"{ay / 12} yaşında";
        }
    }

    /// <summary>Tarih aralığındaki randevular (takvim).</summary>
    public sealed class RandevuAraci : YapayZekaAraci
    {
        public override string Ad => "randevulari_getir";
        public override string EkranAdi => "Randevular";
        public override string Aciklama =>
            "İki tarih arasındaki randevuları getirir: saat, hasta, tür, veteriner, durum ve randevu notu. " +
            "Bugün, yarın, bu hafta gibi sorularda kullan. Tek gün için baslangic ve bitis aynı gün olur.";

        protected override IEnumerable<AracParametresi> Parametreler => new[]
        {
            new AracParametresi("baslangic", "string", "Başlangıç günü, yyyy-MM-dd"),
            new AracParametresi("bitis", "string", "Bitiş günü (dahil), yyyy-MM-dd", Zorunlu: false),
            new AracParametresi("sadece_benim", "boolean",
                "true ise sadece konuşan veterinerin randevuları. Kullanıcı 'benim' derse true.", Zorunlu: false),
        };

        protected override object Yurut(AracArgumanlari a)
        {
            DateTime bas = a.Tarih("baslangic", DateTime.Today);
            DateTime bit = a.Tarih("bitis", bas);
            if (bit < bas) (bas, bit) = (bit, bas);

            List<Randevu> liste = new RandevuServisi().TarihAraligindaListele(bas, bit.AddDays(1));
            if (a.Mantiksal("sadece_benim", false) && Oturum.AktifPersonel is { } ben)
                liste = liste.Where(r => r.PersonelId == ben.Id).ToList();

            return new
            {
                aralik = $"{Tarih(bas)} - {Tarih(bit)}",
                toplam = liste.Count,
                durumlar = liste.GroupBy(r => KlinikAraclari.DurumAdi(r.Durum))
                                .ToDictionary(g => g.Key, g => g.Count()),
                randevular = liste.Take(60).Select(r => new
                {
                    tarih = Tarih(r.TarihSaat),
                    saat = Saat(r.TarihSaat),
                    hasta = r.Hayvan.Ad,
                    hastaId = r.HayvanId,
                    tur = r.Hayvan.Tur?.Ad,
                    veteriner = r.Personel?.AdSoyad,
                    durum = KlinikAraclari.DurumAdi(r.Durum),
                    not = r.Not,
                }),
            };
        }
    }

    /// <summary>Ada göre hasta (hayvan) arama.</summary>
    public sealed class HastaAramaAraci : YapayZekaAraci
    {
        public override string Ad => "hasta_ara";
        public override string EkranAdi => "Hasta kayıtları";
        public override string Aciklama =>
            "Hayvan adına göre kayıtlı hastaları arar; id, tür, cins, cinsiyet, yaş ve kilo döner. " +
            "Bir hastanın geçmişine bakmadan önce id'sini bulmak için kullan.";

        protected override IEnumerable<AracParametresi> Parametreler => new[]
        {
            new AracParametresi("arama", "string", "Hayvan adı veya adın bir kısmı"),
        };

        protected override object Yurut(AracArgumanlari a)
        {
            List<Hayvan> bulunan = new HayvanServisi().Ara(a.Metin("arama"));
            return new
            {
                bulunan = bulunan.Count,
                hastalar = bulunan.Take(15).Select(h => new
                {
                    id = h.Id,
                    ad = h.Ad,
                    tur = h.Tur?.Ad,
                    cins = h.Cins,
                    cinsiyet = KlinikAraclari.CinsiyetAdi(h.Cinsiyet),
                    yas = KlinikAraclari.YasMetni(h.DogumTarihi),
                    kilo = h.Kilo,
                }),
            };
        }
    }

    /// <summary>Bir hastanın muayene geçmişi ve aşı kartı.</summary>
    public sealed class HastaGecmisiAraci : YapayZekaAraci
    {
        public override string Ad => "hasta_gecmisi";
        public override string EkranAdi => "Hasta geçmişi";
        public override string Aciklama =>
            "Bir hastanın tüm muayenelerini (şikâyet, tanı, tedavi, veteriner) ve aşı kartını getirir. " +
            "Hasta id'si bilinmiyorsa önce hasta_ara kullan.";

        protected override IEnumerable<AracParametresi> Parametreler => new[]
        {
            new AracParametresi("hasta_id", "integer", "Hastanın (hayvanın) id'si"),
        };

        protected override object Yurut(AracArgumanlari a)
        {
            int id = a.Sayi("hasta_id", 0);
            Hayvan h = new HayvanServisi().IliskileriyleGetir(id)
                ?? throw new DogrulamaException("Bu id ile kayıtlı hasta bulunamadı.");

            return new
            {
                hasta = new
                {
                    ad = h.Ad,
                    tur = h.Tur?.Ad,
                    cins = h.Cins,
                    cinsiyet = KlinikAraclari.CinsiyetAdi(h.Cinsiyet),
                    yas = KlinikAraclari.YasMetni(h.DogumTarihi),
                    kilo = h.Kilo,
                },
                muayeneler = new MuayeneServisi().HayvanGecmisi(id).Take(20).Select(m => new
                {
                    tarih = Tarih(m.Tarih),
                    sikayet = m.Sikayet,
                    tani = m.Tani,
                    tedavi = m.Tedavi,
                    veteriner = m.Personel?.AdSoyad,
                }),
                asilar = new AsiServisi().HayvaninAsilari(id).Select(x => new
                {
                    asi = x.AsiAdi,
                    yapildi = Tarih(x.YapilmaTarihi),
                    sonrakiDoz = x.SonrakiTarih.HasValue ? Tarih(x.SonrakiTarih.Value) : null,
                }),
            };
        }
    }

    /// <summary>Gecikmiş ve yaklaşan aşılar.</summary>
    public sealed class AsiTakvimiAraci : YapayZekaAraci
    {
        public override string Ad => "asi_takvimi";
        public override string EkranAdi => "Aşı takvimi";
        public override string Aciklama =>
            "Sonraki dozu gecikmiş (son 60 gün) ve önümüzdeki günlerde gelecek aşıları getirir.";

        protected override IEnumerable<AracParametresi> Parametreler => new[]
        {
            new AracParametresi("gun_sayisi", "integer", "Bugünden itibaren kaç gün ileriye bakılacağı (varsayılan 7)", Zorunlu: false),
        };

        protected override object Yurut(AracArgumanlari a)
        {
            int gun = Math.Clamp(a.Sayi("gun_sayisi", 7), 1, 365);
            DateTime bugun = DateTime.Today;
            List<Asi> liste = new AsiServisi().SonrakiDozAraligi(bugun.AddDays(-60), bugun.AddDays(gun + 1));

            object Satir(Asi x) => new
            {
                hasta = x.Hayvan.Ad,
                hastaId = x.HayvanId,
                tur = x.Hayvan.Tur?.Ad,
                asi = x.AsiAdi,
                tarih = Tarih(x.SonrakiTarih!.Value),
            };

            return new
            {
                bugun = Tarih(bugun),
                gecikmis = liste.Where(x => x.SonrakiTarih < bugun).Select(Satir),
                yaklasan = liste.Where(x => x.SonrakiTarih >= bugun).Select(Satir),
            };
        }
    }

    /// <summary>Kliniğin genel sayıları (para bilgisi içermez).</summary>
    public sealed class KlinikIstatistikAraci : YapayZekaAraci
    {
        public override string Ad => "klinik_istatistikleri";
        public override string EkranAdi => "Klinik istatistikleri";
        public override string Aciklama =>
            "Kayıtlı hasta ve müşteri sayısı, türlere göre hasta dağılımı, bugünkü randevu sayısı ve " +
            "bu ayki muayene sayısını getirir. Ücret / gelir bilgisi içermez.";

        protected override object Yurut(AracArgumanlari a)
        {
            DateTime ayBasi = new(DateTime.Today.Year, DateTime.Today.Month, 1);
            List<Randevu> bugun = new RandevuServisi().GunlukListele(DateTime.Today);

            return new
            {
                toplamHasta = new HayvanServisi().Listele().Count,
                toplamMusteri = new MusteriServisi().Listele().Count,
                turDagilimi = new HayvanServisi().TurDagilimi().Select(t => new { tur = t.Tur, adet = t.Adet }),
                bugunkuRandevu = bugun.Count,
                bugunBekleyen = bugun.Count(r => r.Durum == RandevuDurumu.Bekliyor),
                buAyMuayene = new MuayeneServisi().Listele().Count(m => m.Tarih >= ayBasi),
            };
        }
    }

    /// <summary>
    /// Gelir bilgisi. Servis katmanı bu bilgiyi yalnızca yöneticiye verir;
    /// veteriner veya sekreter sorarsa servis YetkisizIslemException fırlatır ve
    /// asistan "bu bilgiyi görme yetkiniz yok" der. Yetkiyi yapay zeka değil, programın kendisi denetler.
    /// </summary>
    public sealed class GelirAraci : YapayZekaAraci
    {
        public override string Ad => "gelir_raporu";
        public override string EkranAdi => "Gelir raporu";
        public override string Aciklama =>
            "İki tarih arasındaki muayene gelirini getirir: toplam tutar (TL), muayene sayısı, ortalama ücret " +
            "ve veterinerlere göre dağılım. Kazanç, ciro, gelir sorularında kullan.";

        protected override IEnumerable<AracParametresi> Parametreler => new[]
        {
            new AracParametresi("baslangic", "string", "Başlangıç günü, yyyy-MM-dd"),
            new AracParametresi("bitis", "string", "Bitiş günü (dahil), yyyy-MM-dd"),
        };

        protected override object Yurut(AracArgumanlari a)
        {
            DateTime bas = a.Tarih("baslangic", DateTime.Today);
            DateTime bit = a.Tarih("bitis", DateTime.Today);
            if (bit < bas) (bas, bit) = (bit, bas);

            List<Muayene> liste = new MuayeneServisi().TarihAraligindaListele(bas, bit.AddDays(1));
            decimal toplam = liste.Sum(m => m.Ucret);

            return new
            {
                aralik = $"{Tarih(bas)} - {Tarih(bit)}",
                muayeneSayisi = liste.Count,
                toplamTL = toplam,
                ortalamaTL = liste.Count > 0 ? Math.Round(toplam / liste.Count, 2) : 0,
                veterinereGore = liste.GroupBy(m => m.Personel?.AdSoyad ?? "?")
                    .Select(g => new { veteriner = g.Key, muayene = g.Count(), tutarTL = g.Sum(m => m.Ucret) }),
            };
        }
    }
}
