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
}
 
public class TestBlogpost
{
    public int Id { get; set; }
 
    public string Titel { get; set; } = string.Empty;
}