using System.Diagnostics;
using belajarASP_NEW.Models;
using Microsoft.AspNetCore.Mvc;

namespace belajarASP_NEW.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index() /*method untuk menjalankan view >> Index.cshtml*/
        {
            return View();
        }

        public IActionResult Privacy() /*method untuk menjalankan view >> Privacy.cshtml*/
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
