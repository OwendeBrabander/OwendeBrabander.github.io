using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
 
namespace PortfolioApi.Tests;
 
public class AuthorizationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
 
    public AuthorizationTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }
 
    [Fact]
    public async Task GetProjects_WithoutLogin_ReturnsOk()
    {
        // Arrange
        var client = CreateClient();
 
        // Act
        var response =
            await client.GetAsync("/api/projects");
 
        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }
 
    [Fact]
    public async Task CreateProject_WithoutLogin_ReturnsUnauthorized()
    {
        // Arrange
        var client = CreateClient();
 
        var project = CreateProjectRequest(
            "Anoniem project");
 
        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/projects",
                project);
 
        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }
 
    [Fact]
    public async Task CreateProject_AsGuest_ReturnsForbidden()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("guest");
 
        await RegisterAsync(
            client,
            user.Email,
            user.Password);
 
        await LoginAsync(
            client,
            user.Email,
            user.Password);
 
        var project = CreateProjectRequest(
            "Project van Gast");
 
        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/projects",
                project);
 
        // Assert
        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }
 
    [Fact]
    public async Task CreateProject_AsEditor_ReturnsCreated()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("editor");
 
        await RegisterAsync(
            client,
            user.Email,
            user.Password);
 
        await AddRoleAsync(
            user.Email,
            "Editor");
 
        await LoginAsync(
            client,
            user.Email,
            user.Password); 
            
            await CsrfTestHelper.AddCsrfTokenAsync(client);
 
        var project = CreateProjectRequest(
            "Project van Editor");
 
        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/projects",
                project);
 
        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
 
        var createdProject =
            await response.Content
                .ReadFromJsonAsync<TestProject>();
 
        Assert.NotNull(createdProject);
        Assert.True(createdProject.Id > 0);
        Assert.Equal(
            "Project van Editor",
            createdProject.Titel);
    }

    [Fact]
public async Task CreateProject_AsEditor_WithoutCsrfToken_ReturnsBadRequest()
{
    // Arrange
    var client = CreateClient();
    var user = CreateUniqueUser("editor-no-csrf");

    await RegisterAsync(
        client,
        user.Email,
        user.Password);

    await AddRoleAsync(
        user.Email,
        "Editor");

    await LoginAsync(
        client,
        user.Email,
        user.Password);

    var project = CreateProjectRequest(
        "Project zonder CSRF-token");

    // Act
    var response = await client.PostAsJsonAsync(
        "/api/projects",
        project);

    // Assert
    Assert.Equal(
        HttpStatusCode.BadRequest,
        response.StatusCode);

    var responseBody =
        await response.Content.ReadAsStringAsync();

    Assert.Contains(
        "CSRF",
        responseBody,
        StringComparison.OrdinalIgnoreCase);
}
 
    [Fact]
    public async Task CreateBlogpost_AsAdmin_ReturnsCreated()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("admin");
 
        await RegisterAsync(
            client,
            user.Email,
            user.Password);
 
        await AddRoleAsync(
            user.Email,
            "Admin");
 
        await LoginAsync(
            client,
            user.Email,
            user.Password);

        await CsrfTestHelper.AddCsrfTokenAsync(client);
 
        var blogpost = new
        {
            titel = "Blogpost van Admin",
            inhoud =
                "Deze blogpost bewijst dat Admin schrijfrechten heeft.",
            publicatiedatum =
                new DateTime(2026, 12, 1)
        };
 
        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/blogposts",
                blogpost);
 
        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
 
        var createdBlogpost =
            await response.Content
                .ReadFromJsonAsync<TestBlogpost>();
 
        Assert.NotNull(createdBlogpost);
        Assert.True(createdBlogpost.Id > 0);
        Assert.Equal(
            "Blogpost van Admin",
            createdBlogpost.Titel);
    }
 
    private HttpClient CreateClient()
    {
        return _factory.CreateClient(
            new Microsoft.AspNetCore.Mvc.Testing
                .WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false,
                HandleCookies = true
            });
    }
 
    private static object CreateProjectRequest(
        string title)
    {
        return new
        {
            titel = title,
            beschrijving =
                "Dit is een geldige beschrijving voor een autorisatietest.",
            categorie = "Test",
            gitHubUrl = (string?)null,
            datum = new DateTime(2026, 12, 1)
        };
    }
 
    private static (
        string Email,
        string Password) CreateUniqueUser(
            string prefix)
    {
        var uniqueValue = Guid.NewGuid().ToString("N");
 
        return (
            $"{prefix}.{uniqueValue}@example.test",
            "TestPassword1!");
    }
 
    private static async Task RegisterAsync(
        HttpClient client,
        string email,
        string password)
    {

        await CsrfTestHelper.AddCsrfTokenAsync(client);

        var response =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                new
                {
                    email,
                    password
                });
 
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
    }
 
    private static async Task LoginAsync(
        HttpClient client,
        string email,
        string password)
    {

        await CsrfTestHelper.AddCsrfTokenAsync(client);

        var response =
            await client.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    email,
                    password
                });
 
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }
 
    private async Task AddRoleAsync(
        string email,
        string role)
    {
        using var scope =
            _factory.Services.CreateScope();
 
        var userManager =
            scope.ServiceProvider
                .GetRequiredService<
                    UserManager<IdentityUser>>();
 
        var user =
            await userManager.FindByEmailAsync(email);
 
        Assert.NotNull(user);
 
        var result =
            await userManager.AddToRoleAsync(
                user,
                role);
 
        Assert.True(
            result.Succeeded,
            string.Join(
                ", ",
                result.Errors.Select(error =>
                    error.Description)));
    }
}