using System.ComponentModel.DataAnnotations;
 
namespace PortfolioApi.DTOs.Auth;
 
public class RegisterDto
{
    [Required(ErrorMessage = "Het e-mailadres is verplicht.")]
    [EmailAddress(
        ErrorMessage = "Vul een geldig e-mailadres in.")]
    public string Email { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "Het wachtwoord is verplicht.")]
    [MinLength(
        8,
        ErrorMessage =
            "Het wachtwoord moet minimaal 8 tekens bevatten.")]
    public string Password { get; set; } = string.Empty;
}
