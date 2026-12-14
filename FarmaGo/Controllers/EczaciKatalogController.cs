using System.Security.Claims;
using FarmaGo.Services;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Eczaci")]
    public class EczaciKatalogController : Controller
    {
        private readonly IEczaciKatalogServisi _servis;

        public EczaciKatalogController(IEczaciKatalogServisi servis)
        {
            _servis = servis;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        public IActionResult Index()
        {
            return View(_servis.FormuHazirla(KullaniciId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(KatalogdanEkleViewModel model)
        {
            if (!ModelState.IsValid)
                return FormuTekrarGoster(model);

            var (basarili, mesaj) = _servis.Ekle(KullaniciId, model);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                return FormuTekrarGoster(model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index", "EczaciPaneli");
        }

        // Hatalı formu girilen değerlerle ve güncel ürün listesiyle geri göster
        private IActionResult FormuTekrarGoster(KatalogdanEkleViewModel model)
        {
            var taze = _servis.FormuHazirla(KullaniciId);
            model.EczaneAdi = taze.EczaneAdi;
            model.Ilaclar = taze.Ilaclar;
            return View("Index", model);
        }
    }
}