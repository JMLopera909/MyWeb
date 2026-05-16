using Microsoft.AspNetCore.Mvc;
namespace MyApp.Controllers;

public class ContactController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}