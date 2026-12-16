using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
 
namespace PortfolioApi.Tests;
 
public class AuthenticationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
 
    public AuthenticationTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }
 
    [Fact]
    public async Task Register_WithValidData_CreatesGuestUser()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("register");
 
        await CsrfTestHelper.AddCsrfTokenAsync(client);
        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                new
                {
                    email = user.Email,
                    password = user.Password
                });
 
        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
 
        var registeredUser =
            await response.Content
                .ReadFromJsonAsync<TestAuthUser>();
 
        Assert.NotNull(registeredUser);
        Assert.False(
            string.IsNullOrWhiteSpace(
                registeredUser.Id));
        Assert.Equal(
            user.Email,
            registeredUser.Email);
        Assert.Contains(
            "Gast",
            registeredUser.Roles);
    }
 
    [Fact]
    public async Task Register_WithExistingEmail_ReturnsConflict()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("duplicate");
 
        var firstResponse =
            await RegisterAsync(
                client,
                user.Email,
                user.Password);
 
        Assert.Equal(
            HttpStatusCode.Created,
            firstResponse.StatusCode);
 
        // Act
        var secondResponse =
            await RegisterAsync(
                client,
                user.Email,
                user.Password);
 
        // Assert
        Assert.Equal(
            HttpStatusCode.Conflict,
            secondResponse.StatusCode);
    }
 
    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkAndCookie()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("login-success");
 
        var registerResponse =
            await RegisterAsync(
                client,
                user.Email,
                user.Password);
 
        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);
 
        // Act
        var loginResponse =
            await LoginAsync(
                client,
                user.Email,
                user.Password);
 
        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            loginResponse.StatusCode);
 
        Assert.True(
            loginResponse.Headers.TryGetValues(
                "Set-Cookie",
                out var cookieHeaders),
            "De loginresponse bevat geen Set-Cookie-header.");
 
        Assert.Contains(
            cookieHeaders,
            cookie => cookie.Contains(
                "PortfolioApi.Auth",
                StringComparison.OrdinalIgnoreCase));
 
        var loggedInUser =
            await loginResponse.Content
                .ReadFromJsonAsync<TestAuthUser>();
 
        Assert.NotNull(loggedInUser);
        Assert.Equal(
            user.Email,
            loggedInUser.Email);
        Assert.Contains(
            "Gast",
            loggedInUser.Roles);
    }
 
    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("wrong-password");
 
        var registerResponse =
            await RegisterAsync(
                client,
                user.Email,
                user.Password);
 
        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);
 
        // Act
        var loginResponse =
            await LoginAsync(
                client,
                user.Email,
                "VerkeerdWachtwoord1!");
 
        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            loginResponse.StatusCode);
 
        Assert.False(
            loginResponse.Headers.TryGetValues(
                "Set-Cookie",
                out _));
    }
 
    [Fact]
    public async Task Me_AfterLogin_ReturnsCurrentUser()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("current-user");
 
        var registerResponse =
            await RegisterAsync(
                client,
                user.Email,
                user.Password);
 
        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);
 
        var loginResponse =
            await LoginAsync(
                client,
                user.Email,
                user.Password);
 
        Assert.Equal(
            HttpStatusCode.OK,
            loginResponse.StatusCode);
 
        // Act
        var meResponse =
            await client.GetAsync("/api/auth/me");
 
        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            meResponse.StatusCode);
 
        var currentUser =
            await meResponse.Content
                .ReadFromJsonAsync<TestAuthUser>();
 
        Assert.NotNull(currentUser);
        Assert.Equal(
            user.Email,
            currentUser.Email);
        Assert.Contains(
            "Gast",
            currentUser.Roles);
    }
 
    [Fact]
    public async Task Me_WithoutLogin_ReturnsUnauthorized()
    {
        // Arrange
        var client = CreateClient();
 
        // Act
        var response =
            await client.GetAsync("/api/auth/me");
 
        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }
 
    [Fact]
    public async Task Logout_AfterLogin_RemovesAuthentication()
    {
        // Arrange
        var client = CreateClient();
        var user = CreateUniqueUser("logout");
 
        var registerResponse =
            await RegisterAsync(
                client,
                user.Email,
                user.Password);
 
        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);
 
        var loginResponse =
            await LoginAsync(
                client,
                user.Email,
                user.Password);
 
        Assert.Equal(
            HttpStatusCode.OK,
            loginResponse.StatusCode);
 
        var meBeforeLogout =
            await client.GetAsync("/api/auth/me");
 
        Assert.Equal(
            HttpStatusCode.OK,
            meBeforeLogout.StatusCode);
 
        await CsrfTestHelper.AddCsrfTokenAsync(client);
        // Act
        var logoutResponse =
            await client.PostAsync(
                "/api/auth/logout",
                content: null);
 
        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            logoutResponse.StatusCode);
 
        var meAfterLogout =
            await client.GetAsync("/api/auth/me");
 
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            meAfterLogout.StatusCode);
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
 
    private static async Task<HttpResponseMessage> RegisterAsync(
        HttpClient client,
        string email,
        string password)
    {
        await CsrfTestHelper.AddCsrfTokenAsync(client);

        return await client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                email,
                password
            });
    }
 
    private static async Task<HttpResponseMessage> LoginAsync(
        HttpClient client,
        string email,
        string password)
    {
        await CsrfTestHelper.AddCsrfTokenAsync(client);

        return await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email,
                password
            });
    }
}