using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace VeterinerKlinigiOtomasyonu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Tarih, para ve sayılar Türkçe biçimde gösterilsin (16 Aralık 2026, 750,50 ₺).
            var turkce = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = turkce;
            CultureInfo.DefaultThreadCurrentUICulture = turkce;
            Thread.CurrentThread.CurrentCulture = turkce;
            Thread.CurrentThread.CurrentUICulture = turkce;

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Modern görünüm: Windows 11 tarzı WXI teması ve Segoe UI yazı tipi.
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9F);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI, "Clearness");

            // Oturum döngüsü: "Oturumu Kapat" denirse giriş ekranı tekrar açılır.
            // Kullanıcı giriş ekranında "Çıkış" derse veya ana formu normal kapatırsa uygulama biter.
            while (true)
            {
                using (var girisForm = new GirisForm())
                {
                    if (girisForm.ShowDialog() != DialogResult.OK)
                        return;
                }

                using var anaForm = new AnaForm();
                Application.Run(anaForm);

                if (!anaForm.OturumKapatildi)
                    return;
            }
        }
    }
}
