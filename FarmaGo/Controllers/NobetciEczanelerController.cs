using FarmaGo.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    // Herkes görebilir
    public class NobetciEczanelerController : Controller
    {
        private readonly INobetciEczaneServisi _servis;

        public NobetciEczanelerController(INobetciEczaneServisi servis)
        {
            _servis = servis;
        }

        // Adres: /NobetciEczaneler  veya  /NobetciEczaneler?enlem=40.2&boylam=29.0
        public IActionResult Index(double? enlem, double? boylam)
        {
            return View(_servis.Listele(enlem, boylam));
        }
    }
}