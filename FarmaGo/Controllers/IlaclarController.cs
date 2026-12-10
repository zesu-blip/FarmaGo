using FarmaGo.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    public class IlaclarController : Controller
    {
        private readonly IIlacServisi _ilacServisi;

        public IlaclarController(IIlacServisi ilacServisi)
        {
            _ilacServisi = ilacServisi;
        }

        public IActionResult Index(string? arama, int? kategoriId)
        {
            var model = _ilacServisi.Listele(arama, kategoriId);
            return View(model);
        }
        // Adres: /Ilaclar/Detay/3
        public IActionResult Detay(int id)
        {
            var model = _ilacServisi.DetayGetir(id);
            if (model == null) return NotFound();   // ilaç bulunamazsa 404
            return View(model);
        }
    }
}