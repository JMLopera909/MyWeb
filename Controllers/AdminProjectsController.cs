using Microsoft.AspNetCore.Mvc;
using MyWeb.Models;
using MyWeb.Services;
using MyWeb.ViewModels;

namespace MyWeb.Controllers;

public class AdminProjectsController : Controller
{
    private readonly ProjectService _projectService;

    public AdminProjectsController(ProjectService projectService)
    {
        _projectService = projectService;
    }

    public IActionResult Index()
    {
        var projects = _projectService.GetAllProjects();
        return View(projects);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(ProjectFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var project = new Project
        {
            ProjectName = model.ProjectName,
            ProjectDescription = model.ProjectDescription,
            ProjectGitHubUrl = model.ProjectGitHubUrl
        };

        _projectService.CreateProject(project);
        return RedirectToAction(nameof(Index));
    }
}