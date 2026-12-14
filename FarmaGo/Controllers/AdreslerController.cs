using System.Security.Claims;
using FarmaGo.Services;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    // Sadece Musteri rolündekiler girebilir
    [Authorize(Roles = "Musteri")]
    public class AdreslerController : Controller
    {
        private readonly IAdresServisi _adresServisi;

        public AdreslerController(IAdresServisi adresServisi)
        {
            _adresServisi = adresServisi;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        public IActionResult Index()
        {
            return View(new AdreslerViewModel { Liste = _adresServisi.ListeleDetayli(KullaniciId) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle([Bind(Prefix = "Yeni")] AdresViewModel yeni)
        {
            if (!ModelState.IsValid)
            {
                // Hata varsa listeyi yeniden doldurup formu geri göster
                return View("Index", new AdreslerViewModel
                {
                    Liste = _adresServisi.ListeleDetayli(KullaniciId),
                    Yeni = yeni
                });
            }

            _adresServisi.Ekle(KullaniciId, yeni);
            TempData["Mesaj"] = "Adres eklendi.";
            return RedirectToAction("Index");
        }

        // Adres: /Adresler/Duzenle/3
        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var model = _adresServisi.DuzenleFormu(KullaniciId, id);
            if (model == null) return NotFound();   // yok ya da başkasına ait
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(AdresDuzenleViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (basarili, mesaj) = _adresServisi.Guncelle(KullaniciId, model);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                return View(model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var (basarili, mesaj) = _adresServisi.Sil(KullaniciId, id);
            TempData[basarili ? "Mesaj" : "Hata"] = mesaj;
            return RedirectToAction("Index");
        }
    }
}