using Microsoft.AspNetCore.Mvc;

namespace _7_aspnetcore_environment_development_staging_production.Controllers;

public class HomeController : Controller
{
    private readonly IWebHostEnvironment _webHostEnvironment;

    public HomeController(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    [Route("/")]
    public IActionResult Index() {
        ViewBag.CurrentEnvironment = _webHostEnvironment.IsDevelopment();
        return View();
    }

    [Route("some-route")]
    public IActionResult Other() {
        return View();
    }


}
