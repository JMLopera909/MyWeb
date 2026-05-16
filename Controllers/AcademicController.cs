using Microsoft.AspNetCore.Mvc;
namespace MyApp.Controllers;

public class AcademicController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}