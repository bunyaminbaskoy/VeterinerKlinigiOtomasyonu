namespace VeterinerKlinigiOtomasyonu.Entities
{
    /// <summary>
    /// Giriş yapan personelin rolü bir işleme izin vermiyorsa fırlatılır
    /// (örn. sekreterin muayene kaydı girmeye çalışması).
    /// DogrulamaException'dan türediği için (kalıtım) arayüzdeki mevcut hata yakalama
    /// kodları bu hatayı da kullanıcıya anlaşılır bir uyarı olarak gösterir.
    /// </summary>
    public class YetkisizIslemException : DogrulamaException
    {
        public YetkisizIslemException(string mesaj) : base(mesaj)
        {
        }
    }
}
