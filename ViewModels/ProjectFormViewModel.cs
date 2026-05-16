using System.ComponentModel.DataAnnotations;

namespace MyWeb.ViewModels;

public class ProjectFormViewModel
{
    [Required]
    [StringLength(100)]
    public string Nombre {get; set;} = string.Empty;

    [Required]
    [StringLength(500)]
    public string Descripcion {get; set; } = string.Empty;

    [Url]
    public string GitHubUrl {get; set;} = string.Empty;
}

