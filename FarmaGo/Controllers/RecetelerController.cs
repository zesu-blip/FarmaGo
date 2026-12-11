using System.Security.Claims;
using FarmaGo.Services;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    // Giriş yapmış herkes (rol kontrolü her işlemde ayrıca yapılır)
    [Authorize]
    public class RecetelerController : Controller
    {
        private readonly IReceteServisi _receteServisi;

        public RecetelerController(IReceteServisi receteServisi)
        {
            _receteServisi = receteServisi;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        // Adres: /Receteler  (Reçetelerim)
        [Authorize(Roles = "Musteri")]
        public IActionResult Index()
        {
            return View(_receteServisi.Listele(KullaniciId));
        }

        [Authorize(Roles = "Musteri")]
        [HttpGet]
        public IActionResult Yukle()
        {
            return View(_receteServisi.FormuHazirla());
        }

        [Authorize(Roles = "Musteri")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Yukle(ReceteYukleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Eczaneler = _receteServisi.FormuHazirla().Eczaneler;
                return View(model);
            }

            var (basarili, mesaj) = _receteServisi.Yukle(KullaniciId, model);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                model.Eczaneler = _receteServisi.FormuHazirla().Eczaneler;
                return View(model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }

        // Adres: /Receteler/Dosya/5 (yetkisi olmayan "bulunamadı" görür)
        public IActionResult Dosya(int id)
        {
            var bilgi = _receteServisi.DosyaBilgisiGetir(KullaniciId, User.IsInRole("Admin"), id);
            if (bilgi == null) return NotFound();

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return PhysicalFile(bilgi.Yol, bilgi.IcerikTuru);
        }
    }
}