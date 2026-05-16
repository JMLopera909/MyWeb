namespace MyWeb.Models;

public class Project
{
    public int Id {get; set;}
    public string ProjectName {get; set;} = string.Empty;
    public string ProjectDescription {get; set;} = string.Empty;
    public DateTime ProjectCreationDate {get; set;}
    public string ProjectGitHubUrl {get; set;} = string.Empty;
}
