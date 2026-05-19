using System.ComponentModel.DataAnnotations;

namespace MyWeb.ViewModels;

public class ProjectFormViewModel
{
    [Required]
    [StringLength(100)]
    public string ProjectName {get; set;} = string.Empty;

    [Required]
    [StringLength(500)]
    public string ProjectDescription {get; set; } = string.Empty;

    [Url]
    public string ProjectGitHubUrl {get; set;} = string.Empty;
}

