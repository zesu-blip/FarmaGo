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

        // ---------- DOSYA YÜKLEME ----------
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

        // ---------- KOD / QR İLE EKLEME ----------
        [Authorize(Roles = "Musteri")]
        [HttpGet]
        public IActionResult KodGir()
        {
            return View();
        }

        [Authorize(Roles = "Musteri")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KodGir(string? kod)
        {
            var (basarili, mesaj, receteId) = _receteServisi.KodlaOlustur(KullaniciId, kod);

            if (!basarili)
            {
                TempData["Hata"] = mesaj;
                return RedirectToAction("KodGir");
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Detay", new { id = receteId });
        }

        [Authorize(Roles = "Musteri")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult QrOku(IFormFile? qrDosya)
        {
            var (basarili, mesaj, receteId) = _receteServisi.QrIleOlustur(KullaniciId, qrDosya);

            if (!basarili)
            {
                TempData["Hata"] = mesaj;
                return RedirectToAction("KodGir");
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Detay", new { id = receteId });
        }

        // ---------- DETAY ve SEPETE AKTARMA ----------
        // Adres: /Receteler/Detay/3  veya  /Receteler/Detay/3?enlem=40.2&boylam=29.0
        [Authorize(Roles = "Musteri")]
        public IActionResult Detay(int id, double? enlem, double? boylam)
        {
            var model = _receteServisi.Detay(KullaniciId, id, enlem, boylam);
            if (model == null) return NotFound();   // yok ya da başkasına ait
            return View(model);
        }

        [Authorize(Roles = "Musteri")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SepeteAktar(int id, int eczaneId)
        {
            var (basarili, mesaj) = _receteServisi.SepeteAktar(KullaniciId, id, eczaneId);

            if (!basarili)
            {
                TempData["Hata"] = mesaj;
                return RedirectToAction("Detay", new { id });
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index", "Sepet");
        }

        // ---------- DOSYA GÖRÜNTÜLEME ----------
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