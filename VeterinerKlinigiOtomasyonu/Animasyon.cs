using System.Diagnostics;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Basit animasyon yardımcısı: belirtilen süre boyunca ~60 kare/sn "adim" metodunu çağırır.
    /// adim'a 0'dan 1'e giden bir ilerleme değeri verilir. Değer "ease-out" eğrisiyle yumuşatılır:
    /// hareket hızlı başlar, sona doğru yavaşlar (modern arayüzlerdeki doğal his).
    /// Sayıların saymasında, kartların yükselmesinde ve bildirimin kaymasında kullanılır.
    /// </summary>
    public sealed class Animasyon : IDisposable
    {
        private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 15 };
        private readonly Stopwatch _kronometre = new();
        private readonly int _sureMs;
        private readonly Action<double> _adim;
        private readonly Action? _bitti;

        public bool CalisiyorMu => _zamanlayici.Enabled;

        /// <param name="sureMs">Animasyonun süresi (milisaniye).</param>
        /// <param name="adim">Her karede çağrılır; parametre 0..1 arası ilerlemedir.</param>
        /// <param name="bitti">Animasyon tamamlanınca bir kez çağrılır (isteğe bağlı).</param>
        public Animasyon(int sureMs, Action<double> adim, Action? bitti = null)
        {
            _sureMs = Math.Max(1, sureMs);
            _adim = adim;
            _bitti = bitti;
            _zamanlayici.Tick += (_, _) => Ilerle();
        }

        public void Baslat()
        {
            _kronometre.Restart();
            _zamanlayici.Start();
            _adim(0);
        }

        public void Durdur() => _zamanlayici.Stop();

        private void Ilerle()
        {
            double t = Math.Min(1.0, _kronometre.ElapsedMilliseconds / (double)_sureMs);
            _adim(Yumusat(t));
            if (t >= 1.0)
            {
                _zamanlayici.Stop();
                _bitti?.Invoke();
            }
        }

        /// <summary>Ease-out (kübik) eğri: 0→0, 1→1, ama başta hızlı sonda yavaş.</summary>
        public static double Yumusat(double t) => 1 - Math.Pow(1 - t, 3);

        public void Dispose() => _zamanlayici.Dispose();
    }
}
