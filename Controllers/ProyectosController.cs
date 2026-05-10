using Microsoft.AspNetCore.Mvc;
namespace MyApp.Controllers;

public class ProyectosController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}