using Microsoft.AspNetCore.Mvc;
using MyWeb.Data;
using MyWeb.Models;
namespace MyApp.Controllers;

public class ProyectosController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProyectosController(ApplicationDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var proyectos = _context.Proyectos.ToList();
        return View(proyectos);
    }
}