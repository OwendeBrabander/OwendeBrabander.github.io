using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Data;
 
namespace PortfolioApi.Tests;
 
public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"PortfolioApiTests_{Guid.NewGuid():N}";
 
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
 
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                service =>
                    service.ServiceType ==
                    typeof(
                        DbContextOptions<PortfolioDbContext>));
 
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }
 
            services.AddDbContext<PortfolioDbContext>(
                options =>
                {
                    options.UseSqlServer(
                        "Server=(localdb)\\MSSQLLocalDB;" +
                        $"Database={_databaseName};" +
                        "Trusted_Connection=True;" +
                        "TrustServerCertificate=True;");
                });
 
            var serviceProvider = services.BuildServiceProvider();
 
            using var scope =
                serviceProvider.CreateScope();
 
            var context =
                scope.ServiceProvider
                    .GetRequiredService<PortfolioDbContext>();
 
            context.Database.Migrate();
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            using var scope = Services.CreateScope();
     
            var context =
                scope.ServiceProvider
                    .GetRequiredService<PortfolioDbContext>();
     
            context.Database.EnsureDeleted();
        }
     
        base.Dispose(disposing);
    }

}
 
   
 