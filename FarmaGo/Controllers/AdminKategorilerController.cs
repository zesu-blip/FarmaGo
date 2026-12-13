using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminKategorilerController : Controller
    {
        private readonly IAdminKategoriServisi _servis;

        public AdminKategorilerController(IAdminKategoriServisi servis)
        {
            _servis = servis;
        }

        public IActionResult Index()
        {
            return View(_servis.Listele());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(string? ad)
        {
            var (basarili, mesaj) = _servis.Ekle(ad);
            TempData[basarili ? "Mesaj" : "Hata"] = mesaj;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdDegistir(int id, string? ad)
        {
            var (basarili, mesaj) = _servis.AdDegistir(id, ad);
            TempData[basarili ? "Mesaj" : "Hata"] = mesaj;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var (basarili, mesaj) = _servis.Sil(id);
            TempData[basarili ? "Mesaj" : "Hata"] = mesaj;
            return RedirectToAction("Index");
        }
    }
}