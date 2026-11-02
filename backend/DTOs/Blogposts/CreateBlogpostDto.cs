using System.ComponentModel.DataAnnotations;
 
namespace PortfolioApi.DTOs.Blogposts;
 
public class CreateBlogpostDto
{
    [Required(ErrorMessage = "De titel is verplicht.")]
    [StringLength(
        150,
        MinimumLength = 2,
        ErrorMessage = "De titel moet tussen 2 en 150 tekens bevatten.")]
    public string Titel { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "De inhoud is verplicht.")]
    [StringLength(
        10000,
        MinimumLength = 10,
        ErrorMessage = "De inhoud moet tussen 10 en 10000 tekens bevatten.")]
    public string Inhoud { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "De publicatiedatum is verplicht.")]
    public DateTime Publicatiedatum { get; set; }
}
// gebruikt voor het aanmaken van een nieuwe blogpost, met validatieattributen voor de titel, inhoud en publicatiedatum.