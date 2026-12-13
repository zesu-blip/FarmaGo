using FarmaGo.Models;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    public class HesapController : Controller
    {
        private readonly UserManager<Kullanici> _kullaniciYoneticisi;
        private readonly SignInManager<Kullanici> _girisYoneticisi;

        public HesapController(UserManager<Kullanici> kullaniciYoneticisi,
                               SignInManager<Kullanici> girisYoneticisi)
        {
            _kullaniciYoneticisi = kullaniciYoneticisi;
            _girisYoneticisi = girisYoneticisi;
        }

        // ---------- KAYIT ----------
        [HttpGet]
        public IActionResult Kayit()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(KayitViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Kayıt olan herkes Musteri olarak oluşturulur
            var musteri = new Musteri
            {
                UserName = model.Eposta,
                Email = model.Eposta,
                Ad = model.Ad,
                Soyad = model.Soyad
            };

            var sonuc = await _kullaniciYoneticisi.CreateAsync(musteri, model.Sifre);

            if (!sonuc.Succeeded)
            {
                foreach (var hata in sonuc.Errors)
                    ModelState.AddModelError(string.Empty, hata.Description);
                return View(model);
            }

            await _kullaniciYoneticisi.AddToRoleAsync(musteri, "Musteri");
            await _girisYoneticisi.SignInAsync(musteri, isPersistent: false);

            return RedirectToAction("Index", "Home");
        }

        // ---------- GİRİŞ ----------
        [HttpGet]
        public IActionResult Giris(string? returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(GirisViewModel model, string? returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(model);

            var sonuc = await _girisYoneticisi.PasswordSignInAsync(
                model.Eposta, model.Sifre, model.BeniHatirla, lockoutOnFailure: false);

            if (sonuc.Succeeded)
            {
                // Giriş yapmadan önce gitmek istediği sayfaya geri gönder
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }
            if (sonuc.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Hesabın devre dışı bırakılmış. Lütfen yönetici ile iletişime geç.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        // ---------- ÇIKIŞ ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await _girisYoneticisi.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // Yetkisi olmayan sayfaya girmeye çalışınca buraya yönlenir
        public IActionResult ErisimEngellendi()
        {
            return View();
        }
    }
}