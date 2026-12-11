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
            return View(new AdreslerViewModel { Liste = _adresServisi.Listele(KullaniciId) });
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
                    Liste = _adresServisi.Listele(KullaniciId),
                    Yeni = yeni
                });
            }

            _adresServisi.Ekle(KullaniciId, yeni);
            TempData["Mesaj"] = "Adres eklendi.";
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