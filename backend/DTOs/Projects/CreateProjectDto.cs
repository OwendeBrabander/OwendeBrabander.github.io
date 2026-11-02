using System.ComponentModel.DataAnnotations;
 
namespace PortfolioApi.DTOs.Projects;
 
public class CreateProjectDto
{
    [Required(ErrorMessage = "De titel is verplicht.")]
    [StringLength(
        100,
        MinimumLength = 2,
        ErrorMessage = "De titel moet tussen 2 en 100 tekens bevatten.")]
    public string Titel { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "De beschrijving is verplicht.")]
    [StringLength(
        1000,
        MinimumLength = 10,
        ErrorMessage = "De beschrijving moet tussen 10 en 1000 tekens bevatten.")]
    public string Beschrijving { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "De categorie is verplicht.")]
    [StringLength(
        50,
        MinimumLength = 2,
        ErrorMessage = "De categorie moet tussen 2 en 50 tekens bevatten.")]
    public string Categorie { get; set; } = string.Empty;
 
    [Url(ErrorMessage = "De GitHub-URL is niet geldig.")]
    public string? GitHubUrl { get; set; }
 
    [Required(ErrorMessage = "De datum is verplicht.")]
    public DateTime Datum { get; set; }
}
// gebruikt voor het aanmaken van een nieuw project, met validatieattributen voor de titel, beschrijving, categorie, GitHub-URL en datum.