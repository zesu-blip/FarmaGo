using System.Security.Claims;
using FarmaGo.Services;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminKullanicilarController : Controller
    {
        private readonly IAdminKullaniciServisi _servis;

        public AdminKullanicilarController(IAdminKullaniciServisi servis)
        {
            _servis = servis;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        public IActionResult Index()
        {
            return View(_servis.Listele(KullaniciId));
        }

        [HttpGet]
        public IActionResult EczaciEkle()
        {
            return View(_servis.EczaciFormuHazirla());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EczaciEkle(EczaciEkleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Eczaneler = _servis.EczaciFormuHazirla().Eczaneler;
                return View(model);
            }

            var (basarili, mesaj) = await _servis.EczaciOlusturAsync(model);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                model.Eczaneler = _servis.EczaciFormuHazirla().Eczaneler;
                return View(model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumDegistir(string id)
        {
            var (basarili, mesaj) = await _servis.DurumDegistirAsync(KullaniciId, id);
            TempData[basarili ? "Mesaj" : "Hata"] = mesaj;
            return RedirectToAction("Index");
        }
    }
}