using FarmaGo.Models;
using Microsoft.AspNetCore.Identity;

namespace FarmaGo.Data
{
    // Uygulama açılırken rolleri ve deneme hesaplarını oluşturur.
    public static class RolYukleyici
    {
        public static async Task YukleAsync(IServiceProvider servisler)
        {
            var rolYoneticisi = servisler.GetRequiredService<RoleManager<IdentityRole>>();
            var kullaniciYoneticisi = servisler.GetRequiredService<UserManager<Kullanici>>();
            var db = servisler.GetRequiredService<FarmaGoDbContext>();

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

            // Deneme eczacı hesabı: ilk eczaneye bağlanır
            const string eczaciEposta = "eczaci@farmago.com";
            if (await kullaniciYoneticisi.FindByEmailAsync(eczaciEposta) == null)
            {
                var eczaci = new Eczaci
                {
                    UserName = eczaciEposta,
                    Email = eczaciEposta,
                    Ad = "Deneme",
                    Soyad = "Eczacı",
                    DiplomaNo = "12345",
                    EmailConfirmed = true
                };

                var sonuc = await kullaniciYoneticisi.CreateAsync(eczaci, "Eczaci123");
                if (sonuc.Succeeded)
                {
                    await kullaniciYoneticisi.AddToRoleAsync(eczaci, "Eczaci");

                    // Eczaneyi bu eczacıya bağla
                    var eczane = db.Eczaneler.OrderBy(e => e.Id).FirstOrDefault();
                    if (eczane != null)
                    {
                        eczane.EczaciId = eczaci.Id;
                        await db.SaveChangesAsync();
                    }
                }
            }
        }
    }
}