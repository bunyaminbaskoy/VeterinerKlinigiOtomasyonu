using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// DevExpress WXI temasına kliniğe özel iki renk paleti ekler ve aralarında geçiş yapar.
    /// Paletler hazır "Clearness" (açık) ve "Darkness" (koyu) paletlerinin kopyasıdır;
    /// sadece ana renk (mavi yerine turkuaz) ve arka plan tonları değiştirilmiştir.
    /// Böylece buton, seçili satır, odaklanan kutu gibi her şey otomatik olarak turkuaz olur.
    /// </summary>
    public static class Tema
    {
        private const string AcikPaletAdi = "Klinik Açık";
        private const string KoyuPaletAdi = "Klinik Koyu";

        public static bool KoyuMu { get; private set; }

        /// <summary>Tema değişince tetiklenir. Kendi çizdiğimiz kontroller bununla yeniden çizilir.</summary>
        public static event EventHandler? Degisti;

        /// <summary>Uygulama açılırken bir kez çağrılır.</summary>
        public static void Hazirla()
        {
            Skin skin = SkinManager.Default.GetSkin(SkinProductId.Common, "WXI");

            PaletEkle(skin, "Clearness", AcikPaletAdi, new Dictionary<string, string>
            {
                ["Background 200"] = "#FFFFFF",
                ["Background 100"] = "#F7FAF9",
                ["Background 0"] = "#F1F5F4",
                ["Background -100"] = "#E2E9E8",
                ["Background -200"] = "#D6DFDE",
                ["Edit Background -100"] = "#D5F3EE",
                ["Edit Background -200"] = "#BDEBE3",
                ["Primary Background 100"] = "#CCFBF1",
                ["Primary Background 0"] = "#0D9488",
                ["Primary Background -100"] = "#0F857A",
                ["Primary Background -200"] = "#0F766E",
                ["Primary Foreground 25"] = "#5FB8AE",
                ["Secondary Background 0"] = "#0D9488",
                ["Secondary Background -100"] = "#0F857A",
                ["Secondary Background -200"] = "#0F766E",
                ["Secondary Foreground 25"] = "#5FB8AE",
            });

            PaletEkle(skin, "Darkness", KoyuPaletAdi, new Dictionary<string, string>
            {
                ["Primary Background 100"] = "#99F6E4",
                ["Primary Background 0"] = "#2DD4BF",
                ["Primary Background -100"] = "#22C3AE",
                ["Primary Background -200"] = "#14B8A6",
                ["Primary Foreground 100"] = "#0B1F1E",
                ["Primary Foreground 25"] = "#1F8F83",
            });

            Uygula(koyu: false);
        }

        public static void Uygula(bool koyu)
        {
            KoyuMu = koyu;
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI, koyu ? KoyuPaletAdi : AcikPaletAdi);
            Degisti?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>Kaynak paletin bütün renklerini kopyalar, sadece verilen renkleri değiştirir.</summary>
        private static void PaletEkle(Skin skin, string kaynakPalet, string yeniPalet, Dictionary<string, string> degisiklikler)
        {
            if (skin.CustomSvgPalettes.Keys.Any(k => k.Name == yeniPalet))
                return; // zaten eklenmiş

            var kaynak = skin.CustomSvgPalettes.First(p => p.Key.Name == kaynakPalet).Value;
            var palet = new SvgPalette();

            foreach (SvgColor renk in kaynak.Colors)
            {
                Color deger = degisiklikler.TryGetValue(renk.Name, out string? hex)
                    ? ColorTranslator.FromHtml(hex)
                    : renk.Value;
                palet.Colors.Add(new SvgColor(renk.Name, deger));
            }

            skin.CustomSvgPalettes.Add(new SvgPaletteKey(skin.CustomSvgPalettes.Count, yeniPalet), palet);
        }
    }
}
