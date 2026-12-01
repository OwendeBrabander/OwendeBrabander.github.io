using System.ComponentModel.DataAnnotations;
 
namespace PortfolioApi.DTOs.Auth;
 
public class LoginDto
{
    [Required(ErrorMessage = "Het e-mailadres is verplicht.")]
    [EmailAddress(
        ErrorMessage = "Vul een geldig e-mailadres in.")]
    public string Email { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "Het wachtwoord is verplicht.")]
    public string Password { get; set; } = string.Empty;
}