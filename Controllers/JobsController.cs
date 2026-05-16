using Microsoft.AspNetCore.Mvc;
namespace MyApp.Controllers;

public class JobsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}