using MyWeb.Data;
using MyWeb.Models;

namespace MyWeb.Services;

public class ProjectService
{
    private readonly ApplicationDbContext? _context;
    public  ProjectService(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Project> GetAllProjects()
    {
        return _context.Projects.ToList();
    }

    public void CreateProject(Project project)
    {
        _context.Projects.Add(project);
        _context.SaveChanges();
    }
}