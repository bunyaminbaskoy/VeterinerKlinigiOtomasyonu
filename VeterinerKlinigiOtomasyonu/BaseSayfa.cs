using DevExpress.XtraEditors;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Ana formun içinde gösterilen bütün sayfaların (Ana Sayfa, Müşteriler, Hayvanlar...) ortak atası.
    /// AnaForm sayfaları bu tip üzerinden tanır; hangi sayfa olduğunu bilmesine gerek kalmaz (polimorfizm).
    ///
    /// Not: abstract yapmadık, çünkü Visual Studio tasarımcısı abstract bir sınıftan türeyen
    /// sayfaları açamaz. Onun yerine alt sınıfların ezebileceği (override) virtual üyeler kullandık.
    /// </summary>
    public class BaseSayfa : XtraUserControl
    {
        /// <summary>Başlık çubuğunda görünecek sayfa adı.</summary>
        public virtual string Baslik => "Sayfa";

        /// <summary>
        /// Sayfa her gösterildiğinde AnaForm tarafından çağrılır.
        /// Verileri veritabanından yeniden yüklemek isteyen sayfa bu metodu override eder.
        /// </summary>
        public virtual void Yenile()
        {
        }

        /// <summary>
        /// Sayfa ekranda tamamen göründüğünde (geçiş animasyonu bittikten sonra) çağrılır.
        /// Kendi animasyonlarını başlatmak isteyen sayfa (örn. Ana Sayfa'daki grafikler) bunu override eder.
        /// </summary>
        public virtual void GorunurOldu()
        {
        }

        public BaseSayfa()
        {
            Dock = DockStyle.Fill;
        }
    }
}
