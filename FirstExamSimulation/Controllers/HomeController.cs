using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FirstExamSimulation.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
