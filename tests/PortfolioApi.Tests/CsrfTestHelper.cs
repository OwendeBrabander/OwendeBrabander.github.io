using System.Net.Http.Json;
 
namespace PortfolioApi.Tests;
 
public static class CsrfTestHelper
{
    public static async Task AddCsrfTokenAsync(
        HttpClient client)
    {
        // Arrange: CSRF-token ophalen
        var response = await client.GetAsync(
            "/api/auth/csrf");
 
        // Assert: tokenendpoint moet werken
        response.EnsureSuccessStatusCode();
 
        var gegevens =
            await response.Content
                .ReadFromJsonAsync<CsrfTokenResponse>();
 
        Assert.NotNull(gegevens);
        Assert.False(
            string.IsNullOrWhiteSpace(gegevens.Token));
 
        // Token toevoegen aan volgende schrijfrequests
        client.DefaultRequestHeaders.Remove(
            "X-CSRF-TOKEN");
 
        client.DefaultRequestHeaders.Add(
            "X-CSRF-TOKEN",
            gegevens.Token);
    }
}