using FarmaGo.Services;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminIlaclarController : Controller
    {
        private readonly IAdminIlacServisi _servis;

        public AdminIlaclarController(IAdminIlacServisi servis)
        {
            _servis = servis;
        }

        public IActionResult Index(string? arama)
        {
            ViewData["Arama"] = arama;
            return View(_servis.Listele(arama));
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View("Form", _servis.YeniForm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(AdminIlacFormViewModel model)
        {
            return Kaydet(model);
        }

        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var model = _servis.DuzenleFormu(id);
            if (model == null) return NotFound();
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(AdminIlacFormViewModel model)
        {
            return Kaydet(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var (basarili, mesaj) = _servis.Sil(id);
            TempData[basarili ? "Mesaj" : "Hata"] = mesaj;
            return RedirectToAction("Index");
        }

        // Ekle ve Düzenle aynı kaydetme işini yapar
        private IActionResult Kaydet(AdminIlacFormViewModel model)
        {
            decimal fiyat = 0;
            if (!string.IsNullOrWhiteSpace(model.FiyatMetni) && !SayiCozucu.FiyatCoz(model.FiyatMetni, out fiyat))
                ModelState.AddModelError(nameof(model.FiyatMetni), "Geçerli bir fiyat girin (örn. 45,90).");

            if (!ModelState.IsValid)
            {
                _servis.KategorileriDoldur(model);
                return View("Form", model);
            }

            var (basarili, mesaj) = _servis.Kaydet(model, fiyat);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                _servis.KategorileriDoldur(model);
                return View("Form", model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }
    }
}