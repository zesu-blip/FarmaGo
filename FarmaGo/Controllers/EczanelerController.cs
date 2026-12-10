using FarmaGo.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    public class EczanelerController : Controller
    {
        private readonly IEczaneServisi _eczaneServisi;

        public EczanelerController(IEczaneServisi eczaneServisi)
        {
            _eczaneServisi = eczaneServisi;
        }

        // Adres: /Eczaneler  veya  /Eczaneler?enlem=40.2&boylam=29.0
        public IActionResult Index(double? enlem, double? boylam)
        {
            var model = _eczaneServisi.Listele(enlem, boylam);
            return View(model);
        }
    }
}