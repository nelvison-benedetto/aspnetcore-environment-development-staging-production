using Microsoft.AspNetCore.Mvc;

namespace _7_aspnetcore_environment_development_staging_production.Controllers;

public class HomeController : Controller
{
    [Route("/")]
    public IActionResult Index() {
        return View();
    }

}
