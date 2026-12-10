using FarmaGo.Models;
using Microsoft.AspNetCore.Identity;

namespace FarmaGo.Data
{
    // Uygulama açılırken rolleri ve deneme amaçlı admin hesabını oluşturur.
    public static class RolYukleyici
    {
        public static async Task YukleAsync(IServiceProvider servisler)
        {
            var rolYoneticisi = servisler.GetRequiredService<RoleManager<IdentityRole>>();
            var kullaniciYoneticisi = servisler.GetRequiredService<UserManager<Kullanici>>();

            // Üç rol: yoksa oluştur
            string[] roller = { "Admin", "Eczaci", "Musteri" };
            foreach (var rol in roller)
            {
                if (!await rolYoneticisi.RoleExistsAsync(rol))
                    await rolYoneticisi.CreateAsync(new IdentityRole(rol));
            }

            // Deneme admin hesabı (sadece geliştirme içindir)
            const string adminEposta = "admin@farmago.com";
            if (await kullaniciYoneticisi.FindByEmailAsync(adminEposta) == null)
            {
                var admin = new Kullanici
                {
                    UserName = adminEposta,
                    Email = adminEposta,
                    Ad = "Admin",
                    Soyad = "Hesabı",
                    EmailConfirmed = true
                };

                var sonuc = await kullaniciYoneticisi.CreateAsync(admin, "Admin123");
                if (sonuc.Succeeded)
                    await kullaniciYoneticisi.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}