using Microsoft.AspNetCore.Mvc;
namespace MyApp.Controllers;

public class AcademicoController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}