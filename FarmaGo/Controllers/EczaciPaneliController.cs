using System.Globalization;
using System.Security.Claims;
using FarmaGo.Services;
using FarmaGo.ViewModels;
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

        // ---------- İLAÇ EKLEME ----------
        [HttpGet]
        public IActionResult IlacEkle()
        {
            return View(_stokServisi.EkleFormuHazirla());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IlacEkle(IlacEkleViewModel model)
        {
            // Fiyatı hem 45,90 hem 45.90 şeklinde kabul et
            if (!FiyatCoz(model.FiyatMetni, out decimal fiyat))
                ModelState.AddModelError(nameof(model.FiyatMetni), "Geçerli bir fiyat girin (örn. 45,90).");

            if (!ModelState.IsValid)
            {
                // Hata varsa kategori listesini yeniden doldurup formu geri göster
                model.Kategoriler = _stokServisi.EkleFormuHazirla().Kategoriler;
                return View(model);
            }

            var (basarili, mesaj) = _stokServisi.IlacEkle(KullaniciId, model, fiyat);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                model.Kategoriler = _stokServisi.EkleFormuHazirla().Kategoriler;
                return View(model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }

        // ---------- İLAÇ DÜZENLEME ----------
        // Adres: /EczaciPaneli/IlacDuzenle?stokId=3
        [HttpGet]
        public IActionResult IlacDuzenle(int stokId)
        {
            var model = _stokServisi.DuzenleFormuGetir(KullaniciId, stokId);
            if (model == null) return NotFound();   // yok ya da bu eczacıya ait değil
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IlacDuzenle(IlacDuzenleViewModel model)
        {
            if (!FiyatCoz(model.FiyatMetni, out decimal fiyat))
                ModelState.AddModelError(nameof(model.FiyatMetni), "Geçerli bir fiyat girin (örn. 45,90).");

            if (!ModelState.IsValid)
            {
                model.Kategoriler = _stokServisi.EkleFormuHazirla().Kategoriler;
                return View(model);
            }

            var (basarili, mesaj) = _stokServisi.IlacDuzenle(KullaniciId, model, fiyat);

            if (!basarili)
            {
                ModelState.AddModelError(string.Empty, mesaj);
                model.Kategoriler = _stokServisi.EkleFormuHazirla().Kategoriler;
                return View(model);
            }

            TempData["Mesaj"] = mesaj;
            return RedirectToAction("Index");
        }

        // "45,90" ya da "45.90" yazısını sayıya çevirir
        private static bool FiyatCoz(string? metin, out decimal fiyat)
        {
            fiyat = 0;
            if (string.IsNullOrWhiteSpace(metin)) return false;

            var duz = metin.Trim().Replace(',', '.');
            return decimal.TryParse(duz, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out fiyat)
                   && fiyat > 0;
        }
    }
}