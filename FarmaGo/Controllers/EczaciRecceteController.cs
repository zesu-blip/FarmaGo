using System.Security.Claims;
using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Eczaci")]
    public class EczaciRecetelerController : Controller
    {
        private readonly IEczaciReceteServisi _servis;

        public EczaciRecetelerController(IEczaciReceteServisi servis)
        {
            _servis = servis;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        public IActionResult Index()
        {
            return View(_servis.Listele(KullaniciId));
        }

        // Adres: /EczaciReceteler/Incele/3
        public IActionResult Incele(int id)
        {
            var model = _servis.Incele(KullaniciId, id);
            if (model == null) return NotFound();   // yok ya da başka eczaneye ait
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Onayla(int id, int[]? secilenIlaclar, Dictionary<int, int>? adetler, string? notu)
        {
            var (basarili, mesaj) = _servis.Onayla(KullaniciId, id, secilenIlaclar, adetler, notu);

            if (!basarili)
            {
                TempData["Hata"] = mesaj;
                return RedirectToAction("Incele", new { id });
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reddet(int id, string? neden)
        {
            var (basarili, mesaj) = _servis.Reddet(KullaniciId, id, neden);

            if (!basarili)
            {
                TempData["Hata"] = mesaj;
                return RedirectToAction("Incele", new { id });
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }
    }
}