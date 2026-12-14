using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminNobetlerController : Controller
    {
        private readonly IAdminNobetServisi _servis;

        public AdminNobetlerController(IAdminNobetServisi servis)
        {
            _servis = servis;
        }

        public IActionResult Index()
        {
            return View(_servis.Getir());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(int eczaneId, string? baslangic, string? bitis)
        {
            var (basarili, mesaj) = _servis.Ekle(eczaneId, baslangic, bitis);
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