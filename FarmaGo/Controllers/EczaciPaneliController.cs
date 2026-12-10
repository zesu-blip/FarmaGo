using System.Security.Claims;
using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    // Sadece Eczaci rolündekiler girebilir
    [Authorize(Roles = "Eczaci")]
    public class EczaciPaneliController : Controller
    {
        private readonly IStokServisi _stokServisi;

        public EczaciPaneliController(IStokServisi stokServisi)
        {
            _stokServisi = stokServisi;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        public IActionResult Index()
        {
            var model = _stokServisi.Listele(KullaniciId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(int stokId, int yeniMiktar)
        {
            if (_stokServisi.StokGuncelle(KullaniciId, stokId, yeniMiktar))
                TempData["Mesaj"] = "Stok güncellendi.";
            else
                TempData["Hata"] = "Stok güncellenemedi. Miktarın 0 veya daha büyük olduğundan emin ol.";

            return RedirectToAction("Index");
        }
    }
}