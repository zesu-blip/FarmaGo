using System.Security.Claims;
using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Eczaci")]
    public class EczaciSiparisleriController : Controller
    {
        private readonly ISiparisYonetimServisi _yonetimServisi;

        public EczaciSiparisleriController(ISiparisYonetimServisi yonetimServisi)
        {
            _yonetimServisi = yonetimServisi;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        public IActionResult Index()
        {
            return View(_yonetimServisi.EczaciSiparisleri(KullaniciId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DurumIlerlet(int id)
        {
            var (basarili, mesaj) = _yonetimServisi.DurumIlerlet(KullaniciId, id);
            TempData[basarili ? "Mesaj" : "Hata"] = mesaj;
            return RedirectToAction("Index");
        }
    }
}