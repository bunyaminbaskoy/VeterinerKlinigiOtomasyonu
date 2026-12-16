namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Müşteri ve Personel'in ortak özelliklerini tutan soyut (abstract) sınıf.
    /// Kalıtım zinciri: BaseEntity -> Kisi -> Musteri / Personel
    /// Veritabanında "Kisi" tablosu yoktur; Musteri ve Personel ayrı tablolardır.
    /// </summary>
    public abstract class Kisi : BaseEntity
    {
        // KAPSÜLLEME: Veriler private alanlarda (field) tutulur,
        // dışarıya sadece doğrulama yapan property'ler açılır.
        // EF Core, "_ad" gibi alanları otomatik bulur ve veritabanından okurken
        // doğrudan alana yazar (doğrulamaya takılmaz).
        private string _ad = string.Empty;
        private string _soyad = string.Empty;
        private string _telefon = string.Empty;
        private string? _eposta;

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DogrulamaException(nameof(Ad), "Ad boş bırakılamaz.");
                if (value.Trim().Length > 50)
                    throw new DogrulamaException(nameof(Ad), "Ad en fazla 50 karakter olabilir.");
                _ad = value.Trim();
            }
        }

        public string Soyad
        {
            get => _soyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DogrulamaException(nameof(Soyad), "Soyad boş bırakılamaz.");
                if (value.Trim().Length > 50)
                    throw new DogrulamaException(nameof(Soyad), "Soyad en fazla 50 karakter olabilir.");
                _soyad = value.Trim();
            }
        }

        public string Telefon
        {
            get => _telefon;
            set
            {
                // Boşluk, tire ve parantezleri temizleyip sadece rakamları kontrol ediyoruz.
                string temiz = new string((value ?? string.Empty)
                    .Where(c => !char.IsWhiteSpace(c) && c != '-' && c != '(' && c != ')')
                    .ToArray());

                if (temiz.Length < 10 || temiz.Length > 11 || !temiz.All(char.IsDigit))
                    throw new DogrulamaException(nameof(Telefon), "Telefon 10 veya 11 haneli rakamlardan oluşmalıdır.");
                _telefon = temiz;
            }
        }

        /// <summary>E-posta zorunlu değildir; girilirse geçerli olmalıdır.</summary>
        public string? Eposta
        {
            get => _eposta;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _eposta = null;
                    return;
                }

                string e = value.Trim();
                int at = e.IndexOf('@');
                if (at < 1 || e.LastIndexOf('.') < at + 2 || e.EndsWith('.'))
                    throw new DogrulamaException(nameof(Eposta), "Geçerli bir e-posta adresi giriniz.");
                _eposta = e;
            }
        }

        /// <summary>Sadece okunabilir (hesaplanan) property. Veritabanına kaydedilmez.</summary>
        public string AdSoyad => $"{Ad} {Soyad}";

        /// <summary>
        /// Soyut (abstract) property: Her alt sınıf kendi değerini vermek ZORUNDADIR.
        /// (Polimorfizm örneği)
        /// </summary>
        public abstract string KisiTipi { get; }

        public override string ToString() => $"{AdSoyad} ({KisiTipi})";
    }
}
