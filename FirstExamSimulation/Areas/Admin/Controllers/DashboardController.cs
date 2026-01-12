using Microsoft.AspNetCore.Mvc;

namespace FirstExamSimulation.Areas.Admin.Controllers;

[Area("Area")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

}
