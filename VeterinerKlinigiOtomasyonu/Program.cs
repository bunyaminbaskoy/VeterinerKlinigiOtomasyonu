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
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Önce giriş ekranı açılır. Kullanıcı "Çıkış" derse veya pencereyi kapatırsa
            // uygulama ana form açılmadan sonlanır.
            using (var girisForm = new GirisForm())
            {
                if (girisForm.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new Form1());
        }
    }
}
