using System.Security.Claims;
using FarmaGo.Services;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    // Giriş yapmış herkes (müşteri, eczacı, admin)
    [Authorize]
    public class ProfilController : Controller
    {
        private readonly IProfilServisi _servis;

        public ProfilController(IProfilServisi servis)
        {
            _servis = servis;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        // Adres: /Profil  (Hesabım)
        public async Task<IActionResult> Index()
        {
            var model = await _servis.GetirAsync(KullaniciId);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guncelle([Bind(Prefix = "Form")] ProfilGuncelleViewModel form)
        {
            if (!ModelState.IsValid)
            {
                // Hata varsa sayfayı girilen değerlerle geri göster
                var tam = await _servis.GetirAsync(KullaniciId);
                if (tam == null) return NotFound();
                tam.Form = form;
                return View("Index", tam);
            }

            var (basarili, mesaj) = await _servis.GuncelleAsync(KullaniciId, form);
            TempData[basarili ? "Mesaj" : "Hata"] = mesaj;
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult SifreDegistir()
        {
            return View(new SifreDegistirViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SifreDegistir(SifreDegistirViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (basarili, mesaj) = await _servis.SifreDegistirAsync(KullaniciId, model);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                return View(model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }
    }
}