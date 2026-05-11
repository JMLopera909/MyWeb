namespace MyWeb.Models;

public class Proyecto
{
    public int Id {get; set;}
    public string Nombre {get; set;} = string.Empty;
    public string Descripcion {get; set;} = string.Empty;
    public DateTime FechaCreación {get; set;}
    public string GitHubUrl {get; set;} = string.Empty;
}
