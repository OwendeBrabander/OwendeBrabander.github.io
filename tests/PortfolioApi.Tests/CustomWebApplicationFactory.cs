using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Data;
using Microsoft.Data.SqlClient;
 
namespace PortfolioApi.Tests;
 
public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"PortfolioApiTests_{Guid.NewGuid():N}";
        private string? _testConnectionString;
 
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

            var testServerConnection =
                Environment.GetEnvironmentVariable(
                    "TEST_SQL_CONNECTION");
             
            var connectionString =
                string.IsNullOrWhiteSpace(testServerConnection)
                    ? "Server=(localdb)\\MSSQLLocalDB;" +
                      $"Database={_databaseName};" +
                      "Trusted_Connection=True;" +
                      "TrustServerCertificate=True;"
                    : new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(
                        testServerConnection)
                    {
                        InitialCatalog = _databaseName
                    }.ConnectionString;

                    _testConnectionString = connectionString;
             
            services.AddDbContext<PortfolioDbContext>(
                options =>
                {
                    options.UseSqlServer(connectionString);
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
        if (disposing &&
            !string.IsNullOrWhiteSpace(_testConnectionString))
        {
            var options = new DbContextOptionsBuilder<PortfolioDbContext>()
                .UseSqlServer(_testConnectionString)
                .Options;
     
            using var context =
                new PortfolioDbContext(options);
     
            context.Database.EnsureDeleted();
        }
     
        base.Dispose(disposing);
    }

}
 
   
 