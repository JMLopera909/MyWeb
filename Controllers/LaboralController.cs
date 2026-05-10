using Microsoft.AspNetCore.Mvc;
namespace MyApp.Controllers;

public class LaboralController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}