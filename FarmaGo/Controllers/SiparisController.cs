using System.Security.Claims;
using FarmaGo.Services;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Musteri")]
    public class SiparislerController : Controller
    {
        private readonly ISiparisServisi _siparisServisi;
        private readonly ISepetServisi _sepetServisi;
        private readonly IAdresServisi _adresServisi;

        public SiparislerController(ISiparisServisi siparisServisi,
                                    ISepetServisi sepetServisi,
                                    IAdresServisi adresServisi)
        {
            _siparisServisi = siparisServisi;
            _sepetServisi = sepetServisi;
            _adresServisi = adresServisi;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        // Sipariş onay sayfası
        [HttpGet]
        public IActionResult Olustur()
        {
            var sepet = _sepetServisi.Getir();
            if (sepet.Bos) return RedirectToAction("Index", "Sepet");

            return View(new SiparisOlusturViewModel
            {
                Sepet = sepet,
                Adresler = _adresServisi.Listele(KullaniciId)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Olustur(int adresId)
        {
            var (basarili, mesaj, siparisId) = _siparisServisi.Olustur(KullaniciId, adresId);

            if (!basarili)
            {
                TempData["Hata"] = mesaj;
                return RedirectToAction("Olustur");
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Detay", new { id = siparisId });
        }

        // Adres: /Siparisler/Detay/5
        public IActionResult Detay(int id)
        {
            var model = _siparisServisi.Detay(KullaniciId, id);
            if (model == null) return NotFound();   // yok ya da başkasına ait
            return View(model);
        }
    }
}