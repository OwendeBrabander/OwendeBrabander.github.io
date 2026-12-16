using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
 
namespace PortfolioApi.Tests;
 
public class CrudRouteTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
 
    public CrudRouteTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }
 
    [Fact]
    public async Task ProjectRoutes_CompleteCrudCycle_Succeeds()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("project-editor");
 
        await RegisterAsync(
            client,
            user.Email,
            user.Password);

            await CsrfTestHelper.AddCsrfTokenAsync(client);
 
        await AddRoleAsync(
            user.Email,
            "Editor");
 
        await LoginAsync(
            client,
            user.Email,
            user.Password);


            await CsrfTestHelper.AddCsrfTokenAsync(client);
 
        var uniqueValue = Guid.NewGuid().ToString("N");
 
        var createRequest = new
        {
            titel = $"CRUD-project {uniqueValue}",
            beschrijving =
                "Dit project is aangemaakt door de integratietest.",
            categorie = "Test",
            gitHubUrl =
                "https://github.com/example/crud-project",
            datum = new DateTime(2026, 12, 2)
        };
 
        // Act: POST
        var createResponse =
            await client.PostAsJsonAsync(
                "/api/projects",
                createRequest);
 
        // Assert: POST
        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);
 
        var createdProject =
            await createResponse.Content
                .ReadFromJsonAsync<TestProject>();
 
        Assert.NotNull(createdProject);
        Assert.True(createdProject.Id > 0);
        Assert.Equal(
            createRequest.titel,
            createdProject.Titel);
        Assert.Equal(
            createRequest.beschrijving,
            createdProject.Beschrijving);
        Assert.Equal(
            createRequest.categorie,
            createdProject.Categorie);
 
        var projectId = createdProject.Id;
 
        // Act: GET all
        var getAllResponse =
            await client.GetAsync("/api/projects");
 
        // Assert: GET all
        Assert.Equal(
            HttpStatusCode.OK,
            getAllResponse.StatusCode);
 
        var allProjects =
            await getAllResponse.Content
                .ReadFromJsonAsync<List<TestProject>>();
 
        Assert.NotNull(allProjects);
        Assert.Contains(
            allProjects,
            project => project.Id == projectId);
 
        // Act: GET by id
        var getByIdResponse =
            await client.GetAsync(
                $"/api/projects/{projectId}");
 
        // Assert: GET by id
        Assert.Equal(
            HttpStatusCode.OK,
            getByIdResponse.StatusCode);
 
        var projectById =
            await getByIdResponse.Content
                .ReadFromJsonAsync<TestProject>();
 
        Assert.NotNull(projectById);
        Assert.Equal(projectId, projectById.Id);
        Assert.Equal(
            createRequest.titel,
            projectById.Titel);
 
        var updateRequest = new
        {
            titel = $"Bijgewerkt CRUD-project {uniqueValue}",
            beschrijving =
                "De beschrijving is gewijzigd door het PUT-endpoint.",
            categorie = "Bijgewerkt",
            gitHubUrl =
                "https://github.com/example/updated-project",
            datum = new DateTime(2026, 12, 3)
        };
 
        // Act: PUT
        var updateResponse =
            await client.PutAsJsonAsync(
                $"/api/projects/{projectId}",
                updateRequest);
 
        // Assert: PUT
        Assert.Equal(
            HttpStatusCode.OK,
            updateResponse.StatusCode);
 
        var updatedProject =
            await updateResponse.Content
                .ReadFromJsonAsync<TestProject>();
 
        Assert.NotNull(updatedProject);
        Assert.Equal(projectId, updatedProject.Id);
        Assert.Equal(
            updateRequest.titel,
            updatedProject.Titel);
        Assert.Equal(
            updateRequest.beschrijving,
            updatedProject.Beschrijving);
        Assert.Equal(
            updateRequest.categorie,
            updatedProject.Categorie);
 
        // Act: GET after PUT
        var getAfterUpdateResponse =
            await client.GetAsync(
                $"/api/projects/{projectId}");
 
        // Assert: GET after PUT
        Assert.Equal(
            HttpStatusCode.OK,
            getAfterUpdateResponse.StatusCode);
 
        var storedUpdatedProject =
            await getAfterUpdateResponse.Content
                .ReadFromJsonAsync<TestProject>();
 
        Assert.NotNull(storedUpdatedProject);
        Assert.Equal(
            updateRequest.titel,
            storedUpdatedProject.Titel);
        Assert.Equal(
            updateRequest.beschrijving,
            storedUpdatedProject.Beschrijving);
        Assert.Equal(
            updateRequest.categorie,
            storedUpdatedProject.Categorie);
 
        // Act: DELETE
        var deleteResponse =
            await client.DeleteAsync(
                $"/api/projects/{projectId}");
 
        // Assert: DELETE
        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode);
 
        // Act: GET after DELETE
        var getAfterDeleteResponse =
            await client.GetAsync(
                $"/api/projects/{projectId}");
 
        // Assert: GET after DELETE
        Assert.Equal(
            HttpStatusCode.NotFound,
            getAfterDeleteResponse.StatusCode);
    }
 
    [Fact]
    public async Task BlogpostRoutes_CompleteCrudCycle_Succeeds()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("blog-admin");
 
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
 
        var uniqueValue = Guid.NewGuid().ToString("N");
 
        var createRequest = new
        {
            titel = $"CRUD-blogpost {uniqueValue}",
            inhoud =
                "Deze blogpost is aangemaakt door de integratietest.",
            publicatiedatum =
                new DateTime(2026, 12, 2)
        };
 
        // Act: POST
        var createResponse =
            await client.PostAsJsonAsync(
                "/api/blogposts",
                createRequest);
 
        // Assert: POST
        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);
 
        var createdBlogpost =
            await createResponse.Content
                .ReadFromJsonAsync<TestBlogpost>();
 
        Assert.NotNull(createdBlogpost);
        Assert.True(createdBlogpost.Id > 0);
        Assert.Equal(
            createRequest.titel,
            createdBlogpost.Titel);
        Assert.Equal(
            createRequest.inhoud,
            createdBlogpost.Inhoud);
 
        var blogpostId = createdBlogpost.Id;
 
        // Act: GET all
        var getAllResponse =
            await client.GetAsync("/api/blogposts");
 
        // Assert: GET all
        Assert.Equal(
            HttpStatusCode.OK,
            getAllResponse.StatusCode);
 
        var allBlogposts =
            await getAllResponse.Content
                .ReadFromJsonAsync<List<TestBlogpost>>();
 
        Assert.NotNull(allBlogposts);
        Assert.Contains(
            allBlogposts,
            blogpost => blogpost.Id == blogpostId);
 
        // Act: GET by id
        var getByIdResponse =
            await client.GetAsync(
                $"/api/blogposts/{blogpostId}");
 
        // Assert: GET by id
        Assert.Equal(
            HttpStatusCode.OK,
            getByIdResponse.StatusCode);
 
        var blogpostById =
            await getByIdResponse.Content
                .ReadFromJsonAsync<TestBlogpost>();
 
        Assert.NotNull(blogpostById);
        Assert.Equal(blogpostId, blogpostById.Id);
        Assert.Equal(
            createRequest.titel,
            blogpostById.Titel);
 
        var updateRequest = new
        {
            titel =
                $"Bijgewerkte CRUD-blogpost {uniqueValue}",
            inhoud =
                "De inhoud is gewijzigd door het PUT-endpoint.",
            publicatiedatum =
                new DateTime(2026, 12, 3)
        };
 
        // Act: PUT
        var updateResponse =
            await client.PutAsJsonAsync(
                $"/api/blogposts/{blogpostId}",
                updateRequest);
 
        // Assert: PUT
        Assert.Equal(
            HttpStatusCode.OK,
            updateResponse.StatusCode);
 
        var updatedBlogpost =
            await updateResponse.Content
                .ReadFromJsonAsync<TestBlogpost>();
 
        Assert.NotNull(updatedBlogpost);
        Assert.Equal(blogpostId, updatedBlogpost.Id);
        Assert.Equal(
            updateRequest.titel,
            updatedBlogpost.Titel);
        Assert.Equal(
            updateRequest.inhoud,
            updatedBlogpost.Inhoud);
 
        // Act: GET after PUT
        var getAfterUpdateResponse =
            await client.GetAsync(
                $"/api/blogposts/{blogpostId}");
 
        // Assert: GET after PUT
        Assert.Equal(
            HttpStatusCode.OK,
            getAfterUpdateResponse.StatusCode);
 
        var storedUpdatedBlogpost =
            await getAfterUpdateResponse.Content
                .ReadFromJsonAsync<TestBlogpost>();
 
        Assert.NotNull(storedUpdatedBlogpost);
        Assert.Equal(
            updateRequest.titel,
            storedUpdatedBlogpost.Titel);
        Assert.Equal(
            updateRequest.inhoud,
            storedUpdatedBlogpost.Inhoud);
 
        // Act: DELETE
        var deleteResponse =
            await client.DeleteAsync(
                $"/api/blogposts/{blogpostId}");
 
        // Assert: DELETE
        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode);
 
        // Act: GET after DELETE
        var getAfterDeleteResponse =
            await client.GetAsync(
                $"/api/blogposts/{blogpostId}");
 
        // Assert: GET after DELETE
        Assert.Equal(
            HttpStatusCode.NotFound,
            getAfterDeleteResponse.StatusCode);
    }
 
    private HttpClient CreateClient()
    {
        return _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress =
                    new Uri("https://localhost"),
                AllowAutoRedirect = false,
                HandleCookies = true
            });
    }
 
    private static (
        string Email,
        string Password) CreateUniqueUser(
            string prefix)
    {
        var uniqueValue =
            Guid.NewGuid().ToString("N");
 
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
 
        var body =
            await response.Content.ReadAsStringAsync();
 
        Assert.True(
            response.StatusCode ==
                HttpStatusCode.Created,
            $"Registratie mislukt. " +
            $"Status: {response.StatusCode}. " +
            $"Response: {body}");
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
 
        var body =
            await response.Content.ReadAsStringAsync();
 
        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Login mislukt. " +
            $"Status: {response.StatusCode}. " +
            $"Response: {body}");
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