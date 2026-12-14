using System.Security.Claims;
using FarmaGo.Services;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Eczaci")]
    public class EczaciEczaneController : Controller
    {
        private readonly IEczaciEczaneServisi _servis;

        public EczaciEczaneController(IEczaciEczaneServisi servis)
        {
            _servis = servis;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        public IActionResult Index()
        {
            var model = _servis.Getir(KullaniciId);
            return View(model);   // eczane yoksa model null, görünüm uyarı gösterir
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(EczaciEczaneViewModel model)
        {
            var mevcut = _servis.Getir(KullaniciId);
            if (mevcut == null) return RedirectToAction("Index");

            // Eczane adı formdan gelmez, her zaman veritabanındaki gösterilir
            model.Ad = mevcut.Ad;

            double enlem = 0, boylam = 0;

            if (!string.IsNullOrWhiteSpace(model.EnlemMetni) && !SayiCozucu.KoordinatCoz(model.EnlemMetni, -90, 90, out enlem))
                ModelState.AddModelError(nameof(model.EnlemMetni), "Geçerli bir enlem girin (örn. 40.1885).");

            if (!string.IsNullOrWhiteSpace(model.BoylamMetni) && !SayiCozucu.KoordinatCoz(model.BoylamMetni, -180, 180, out boylam))
                ModelState.AddModelError(nameof(model.BoylamMetni), "Geçerli bir boylam girin (örn. 29.0610).");

            if (!ModelState.IsValid)
                return View("Index", model);

            var (basarili, mesaj) = _servis.Guncelle(KullaniciId, model, enlem, boylam);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                return View("Index", model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }
    }
}