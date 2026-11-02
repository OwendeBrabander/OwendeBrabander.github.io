namespace PortfolioApi.DTOs.Projects;
 
 // 
public class ProjectDto
{
    public int Id { get; set; }
 
    public string Titel { get; set; } = string.Empty;
 
    public string Beschrijving { get; set; } = string.Empty;
 
    public string Categorie { get; set; } = string.Empty;
 
    public string? GitHubUrl { get; set; }
 
    public DateTime Datum { get; set; }
}
// gebruikt voor het weergeven van een project, met eigenschappen voor de titel, beschrijving, categorie, GitHub-URL en datum.