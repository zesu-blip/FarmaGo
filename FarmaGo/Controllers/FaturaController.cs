using System.Security.Claims;
using FarmaGo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    // Giriş yapmış herkes denemeyebilir ama sadece yetkili olduğu faturayı görür
    [Authorize]
    public class FaturaController : Controller
    {
        private readonly IFaturaServisi _servis;

        public FaturaController(IFaturaServisi servis)
        {
            _servis = servis;
        }

        // Adres: /Fatura/Goster/5  (5 = sipariş numarası)
        public IActionResult Goster(int id)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var model = _servis.Getir(kullaniciId, User.IsInRole("Admin"), id);

            if (model == null) return NotFound();   // yok ya da yetkisi yok
            return View(model);
        }
    }
}