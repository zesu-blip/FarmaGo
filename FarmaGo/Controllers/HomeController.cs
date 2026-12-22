using System.Diagnostics;
using FarmaGo.Models;
using FarmaGo.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmaGo.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnaSayfaServisi _anaSayfaServisi;

        public HomeController(IAnaSayfaServisi anaSayfaServisi)
        {
            _anaSayfaServisi = anaSayfaServisi;
        }

        public IActionResult Index()
        {
            return View(_anaSayfaServisi.Getir());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult Hakkimizda()
        {
            return View();
        }
    }
}
