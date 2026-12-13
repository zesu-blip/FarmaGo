using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminRaporlarController : Controller
    {
        private readonly IAdminRaporServisi _servis;

        public AdminRaporlarController(IAdminRaporServisi servis)
        {
            _servis = servis;
        }

        public IActionResult Index()
        {
            return View(_servis.Rapor());
        }
    }
}