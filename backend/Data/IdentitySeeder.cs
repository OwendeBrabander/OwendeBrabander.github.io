using Microsoft.AspNetCore.Identity;
 
namespace PortfolioApi.Data;
 
public static class IdentitySeeder
{
    private static readonly string[] Roles =
    [
        "Gast",
        "Editor",
        "Admin"
    ];
 
    public static async Task SeedRolesAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();
 
        var roleManager =
            scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();
 
        foreach (var roleName in Roles)
        {
            var roleExists =
                await roleManager.RoleExistsAsync(roleName);
 
            if (!roleExists)
            {
                var result =
                    await roleManager.CreateAsync(
                        new IdentityRole(roleName));
 
                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        result.Errors.Select(error =>
                            error.Description));
 
                    throw new InvalidOperationException(
                        $"Rol '{roleName}' kon niet worden " +
                        $"aangemaakt: {errors}");
                }
            }
        }
    }
}