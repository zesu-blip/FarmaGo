using System.Globalization;
using FarmaGo.Services;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminEczanelerController : Controller
    {
        private readonly IAdminEczaneServisi _servis;

        public AdminEczanelerController(IAdminEczaneServisi servis)
        {
            _servis = servis;
        }

        public IActionResult Index()
        {
            return View(_servis.Listele());
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View("Form", _servis.YeniForm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(EczaneFormViewModel model)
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
        public IActionResult Duzenle(EczaneFormViewModel model)
        {
            return Kaydet(model);
        }

        // Ekle ve Düzenle aynı kaydetme işini yapar
        private IActionResult Kaydet(EczaneFormViewModel model)
        {
            double enlem = 0, boylam = 0;

            if (!string.IsNullOrWhiteSpace(model.EnlemMetni) && !KoordinatCoz(model.EnlemMetni, -90, 90, out enlem))
                ModelState.AddModelError(nameof(model.EnlemMetni), "Geçerli bir enlem girin (örn. 40.1885).");

            if (!string.IsNullOrWhiteSpace(model.BoylamMetni) && !KoordinatCoz(model.BoylamMetni, -180, 180, out boylam))
                ModelState.AddModelError(nameof(model.BoylamMetni), "Geçerli bir boylam girin (örn. 29.0610).");

            if (!ModelState.IsValid)
            {
                _servis.FormuDoldur(model);
                return View("Form", model);
            }

            var (basarili, mesaj) = _servis.Kaydet(model, enlem, boylam);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                _servis.FormuDoldur(model);
                return View("Form", model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }

        // "40.1885" ya da "40,1885" yazısını sayıya çevirir ve aralığı kontrol eder
        private static bool KoordinatCoz(string metin, double enAz, double enCok, out double deger)
        {
            var duz = metin.Trim().Replace(',', '.');
            return double.TryParse(duz, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                   CultureInfo.InvariantCulture, out deger)
                   && deger >= enAz && deger <= enCok;
        }
    }
}