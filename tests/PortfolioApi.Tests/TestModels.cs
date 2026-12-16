namespace PortfolioApi.Tests;

public class TestAuthUser
{
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = [];
}

public class TestProject
{
    public int Id { get; set; }

    public string Titel { get; set; } = string.Empty;

    public string Beschrijving { get; set; } = string.Empty;

    public string Categorie { get; set; } = string.Empty;

    public string? GitHubUrl { get; set; }

    public DateTime Datum { get; set; }
}

public class TestBlogpost
{
    public int Id { get; set; }

    public string Titel { get; set; } = string.Empty;

    public string Inhoud { get; set; } = string.Empty;

    public DateTime Publicatiedatum { get; set; }
}

public class CsrfTokenResponse
{
    public string Token { get; set; } = string.Empty;
}