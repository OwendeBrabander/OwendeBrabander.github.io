using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Services;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);
 
// Controllers beschikbaar maken via dependency injection.
builder.Services.AddControllers();

// Nodig om antiforgery-tokens te genereren en te valideren.
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
 
    options.Cookie.Name = "PortfolioApi.Csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
 
// Nodig om informatie over endpoints te verzamelen.
builder.Services.AddEndpointsApiExplorer();
 
// Genereert de Swagger/OpenAPI-documentatie.
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PortfolioDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddIdentityCore<IdentityUser>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PortfolioDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "PortfolioApi.Auth";

    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode =
            StatusCodes.Status401Unauthorized;

        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode =
            StatusCodes.Status403Forbidden;

        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanWrite", policy =>
        policy.RequireRole("Editor", "Admin"));
});
 
 //Wanneer een class om IProjectService vraagt, geef dan een ProjectService.
builder.Services.AddScoped<IProjectService, ProjectService>();

builder.Services.AddScoped<IBlogpostService, BlogpostService>();

var app = builder.Build();

// Swagger alleen beschikbaar maken tijdens ontwikkeling.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
 
// Stuurt HTTP-verkeer door naar HTTPS.
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Zoekt controllers en koppelt hun routes.
app.MapControllers();

await IdentitySeeder.SeedRolesAsync(app.Services);
 
app.Run();

public partial class Program
{
}
 