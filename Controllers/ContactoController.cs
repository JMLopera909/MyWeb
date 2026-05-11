using Microsoft.AspNetCore.Mvc;
namespace MyApp.Controllers;

public class ContactoController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}