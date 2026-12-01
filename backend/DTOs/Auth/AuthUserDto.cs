namespace PortfolioApi.DTOs.Auth;
 
public class AuthUserDto
{
    public string Id { get; set; } = string.Empty;
 
    public string Email { get; set; } = string.Empty;
 
    public IReadOnlyList<string> Roles { get; set; } =
        Array.Empty<string>();
}