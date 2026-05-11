using Microsoft.EntityFrameworkCore;
using MyWeb.Models;

namespace MyWeb.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Proyecto> Proyectos { get; set; }
}