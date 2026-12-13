using FarmaGo.Models.Enums;
using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminSiparislerController : Controller
    {
        private readonly IAdminSiparisServisi _servis;

        public AdminSiparislerController(IAdminSiparisServisi servis)
        {
            _servis = servis;
        }

        // Adres: /AdminSiparisler  veya  /AdminSiparisler?durum=Hazirlaniyor
        public IActionResult Index(SiparisDurumu? durum)
        {
            return View(_servis.Listele(durum));
        }

        public IActionResult Detay(int id)
        {
            var model = _servis.Detay(id);
            if (model == null) return NotFound();
            return View(model);
        }
    }
}