using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    // Sepeti sadece müşteriler kullanabilir
    [Authorize(Roles = "Musteri")]
    public class SepetController : Controller
    {
        private readonly ISepetServisi _sepetServisi;

        public SepetController(ISepetServisi sepetServisi)
        {
            _sepetServisi = sepetServisi;
        }

        public IActionResult Index()
        {
            return View(_sepetServisi.Getir());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(int eczaneId, int ilacId)
        {
            var (basarili, mesaj) = _sepetServisi.Ekle(eczaneId, ilacId);

            if (basarili)
                return RedirectToAction("Index");

            // Eklenemediyse ilaç sayfasına mesajla dön
            TempData["Hata"] = mesaj;
            return RedirectToAction("Detay", "Ilaclar", new { id = ilacId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdetGuncelle(int ilacId, int adet)
        {
            var (basarili, mesaj) = _sepetServisi.AdetGuncelle(ilacId, adet);
            if (!basarili) TempData["Hata"] = mesaj;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cikar(int ilacId)
        {
            _sepetServisi.Cikar(ilacId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Bosalt()
        {
            _sepetServisi.Bosalt();
            return RedirectToAction("Index");
        }
    }
}