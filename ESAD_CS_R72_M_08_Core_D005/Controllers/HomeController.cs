using ESAD_CS_R72_M_08_Core_D005.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ESAD_CS_R72_M_08_Core_D005.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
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
    }
}
