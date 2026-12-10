using Microsoft.AspNetCore.Identity;

namespace FarmaGo.Models
{
    // IdentityUser: giriş, şifre, e-posta gibi hazır alanları getirir.
    public class Kullanici : IdentityUser
    {
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;

        // Veritabanına kaydedilmez, her seferinde Ad ve Soyad'dan hesaplanır.
        public string AdSoyad => $"{Ad} {Soyad}";
    }
}