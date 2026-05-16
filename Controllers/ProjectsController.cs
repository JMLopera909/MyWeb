using Microsoft.AspNetCore.Mvc;
using MyWeb.Data;
using MyWeb.Models;
namespace MyWeb.Controllers;

public class ProjectsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProjectsController(ApplicationDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var projects = _context.Projects.ToList();
        return View(projects);
    }
}