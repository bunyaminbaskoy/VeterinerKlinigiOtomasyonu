using System.IO;
using System.Text;
using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Uygulamadaki bütün ikonları tek yerden veren static sınıf.
    /// İkonlar SVG (vektörel) olduğu için her boyutta net görünür ve
    /// açık/koyu temaya göre DevExpress tarafından otomatik renklendirilir.
    /// </summary>
    public static class Ikonlar
    {
        // DevExpress'in hazır ikon kütüphanesinden (DevExpress.Images)
        public static SvgImage AnaSayfa => Getir("icon%20builder/actions_home.svg");
        public static SvgImage Musteriler => Getir("outlook%20inspired/customers.svg");
        public static SvgImage Randevular => Getir("scheduling/calendar.svg");
        public static SvgImage Bugun => Getir("scheduling/today.svg");
        public static SvgImage Muayeneler => Getir("outlook%20inspired/doctor.svg");
        public static SvgImage Raporlar => Getir("icon%20builder/business_report.svg");
        public static SvgImage Personeller => Getir("outlook%20inspired/employeedirectory.svg");
        public static SvgImage Turler => Getir("business%20objects/bo_category.svg");
        public static SvgImage Kullanici => Getir("icon%20builder/actions_user.svg");
        public static SvgImage SifreDegistir => Getir("xaf/action_security_changepassword.svg");
        public static SvgImage Kilit => Getir("icon%20builder/security_lock.svg");
        public static SvgImage OturumuKapat => Getir("xaf/action_exit.svg");
        public static SvgImage KoyuTema => Getir("icon%20builder/weather_moon.svg");
        public static SvgImage AcikTema => Getir("icon%20builder/weather_sunny.svg");
        public static SvgImage Bildirim => Getir("icon%20builder/actions_bell.svg");
        public static SvgImage Yapim => Getir("icon%20builder/actions_settings.svg");

        // Liste ekranlarındaki işlem düğmeleri
        public static SvgImage Ekle => Getir("icon%20builder/actions_add.svg");
        public static SvgImage Duzenle => Getir("icon%20builder/actions_edit.svg");
        public static SvgImage Sil => Getir("icon%20builder/actions_trash.svg");
        public static SvgImage Kaydet => Getir("icon%20builder/actions_check.svg");

        // Raporlar
        public static SvgImage Yazdir => Getir("print/print.svg");
        public static SvgImage Pdf => Getir("export/exporttopdf.svg");
        public static SvgImage Excel => Getir("export/exporttoxlsx.svg");
        public static SvgImage Gelir => Getir("icon%20builder/business_money.svg");
        public static SvgImage Gecmis => Getir("business%20objects/bo_audit_changehistory.svg");

        // Kütüphanede hayvan ve aşı ikonu olmadığı için kendi çizdiğimiz SVG'ler.
        // "Black" ve "Blue" sınıf adları sayesinde tema değişince renkleri de değişir.
        public static SvgImage Hayvanlar { get; } = SvgOlustur("""
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><style type="text/css">.Black{fill:#727272;}</style>
            <ellipse class="Black" cx="7" cy="14" rx="3" ry="3.8"/><ellipse class="Black" cx="12.5" cy="7.5" rx="3" ry="3.8"/>
            <ellipse class="Black" cx="19.5" cy="7.5" rx="3" ry="3.8"/><ellipse class="Black" cx="25" cy="14" rx="3" ry="3.8"/>
            <path class="Black" d="M16 15c-4.5 0-9 6-9 10 0 3 2.5 4 4.5 4 1.8 0 3-1 4.5-1s2.7 1 4.5 1c2 0 4.5-1 4.5-4 0-4-4.5-10-9-10z"/></svg>
            """);

        public static SvgImage Asilar { get; } = SvgOlustur("""
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><style type="text/css">.Black{fill:#727272;}.Blue{fill:#1177D7;}</style>
            <g transform="rotate(45 16 16)"><rect class="Black" x="11" y="1" width="10" height="2"/><rect class="Black" x="15" y="3" width="2" height="5"/>
            <rect class="Black" x="11" y="8" width="10" height="2"/><rect class="Blue" x="12" y="10" width="8" height="13"/>
            <rect class="Black" x="15.5" y="23" width="1" height="8"/></g></svg>
            """);

        /// <summary>Yapay zeka (parıltı) ikonu: büyük ve küçük dört köşeli yıldız.</summary>
        public static SvgImage YapayZeka { get; } = SvgOlustur("""
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><style type="text/css">.Blue{fill:#1177D7;}.Yellow{fill:#FFB115;}</style>
            <path class="Blue" d="M13 4c.9 6.2 4.8 10.1 11 11-6.2.9-10.1 4.8-11 11-.9-6.2-4.8-10.1-11-11 6.2-.9 10.1-4.8 11-11z"/>
            <path class="Yellow" d="M25 2c.45 3 1.95 4.55 5 5-3.05.45-4.55 2-5 5-.45-3-1.95-4.55-5-5 3.05-.45 4.55-2 5-5z"/>
            <path class="Yellow" d="M26 21c.35 2.2 1.3 3.15 3.5 3.5-2.2.35-3.15 1.3-3.5 3.5-.35-2.2-1.3-3.15-3.5-3.5 2.2-.35 3.15-1.3 3.5-3.5z"/></svg>
            """);

        /// <summary>Mesaj gönder (kağıt uçak) ikonu.</summary>
        public static SvgImage Gonder { get; } = SvgOlustur("""
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><style type="text/css">.Black{fill:#727272;}</style>
            <path class="Black" d="M3 14.5 28 4l-6.5 24-7-7.5L22 10 11.5 18.5z"/></svg>
            """);

        /// <summary>Kapat (çarpı) ikonu.</summary>
        public static SvgImage Kapat { get; } = SvgOlustur("""
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><style type="text/css">.Black{fill:#727272;}</style>
            <path class="Black" d="M7.5 5.4 16 13.9l8.5-8.5 2.1 2.1-8.5 8.5 8.5 8.5-2.1 2.1-8.5-8.5-8.5 8.5-2.1-2.1 8.5-8.5-8.5-8.5z"/></svg>
            """);

        /// <summary>Fotoğraf makinesi ikonu.</summary>
        public static SvgImage Fotograf { get; } = SvgOlustur("""
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><style type="text/css">.Black{fill:#727272;}</style>
            <path class="Black" d="M11.5 6 9.6 9H5a3 3 0 0 0-3 3v12a3 3 0 0 0 3 3h22a3 3 0 0 0 3-3V12a3 3 0 0 0-3-3h-4.6l-1.9-3zM16 12a6 6 0 1 1 0 12 6 6 0 0 1 0-12zm0 2.5a3.5 3.5 0 1 0 0 7 3.5 3.5 0 0 0 0-7z"/></svg>
            """);

        /// <summary>İlaç (kapsül) ikonu.</summary>
        public static SvgImage Ilac { get; } = SvgOlustur("""
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><style type="text/css">.Black{fill:#727272;}</style>
            <path class="Black" d="M20.2 4.6a7.3 7.3 0 0 1 10.3 10.3L14.9 30.4A7.3 7.3 0 0 1 4.6 20.1zm-2.1 6.2-6.4 6.4 3.1 3.1 6.4-6.4z"/></svg>
            """);

        private static SvgImage Getir(string yol)
        {
            return ImageResourceCache.Default.GetSvgImage("svgimages/" + yol);
        }

        private static SvgImage SvgOlustur(string svg)
        {
            using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
            return SvgImage.FromStream(akis);
        }
    }
}
