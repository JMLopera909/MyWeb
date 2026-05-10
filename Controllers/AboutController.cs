using Microsoft.AspNetCore.Mvc;
namespace MyApp.Controllers;

public class SobreMiController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}