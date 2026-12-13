using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    // Sadece Admin rolündekiler girebilir
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminRaporServisi _raporServisi;

        public AdminController(IAdminRaporServisi raporServisi)
        {
            _raporServisi = raporServisi;
        }

        public IActionResult Index()
        {
            return View(_raporServisi.Ozet());
        }
    }
}