using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;

var builder = WebApplication.CreateBuilder(args);
 
// Controllers beschikbaar maken via dependency injection.
builder.Services.AddControllers();
 
// Nodig om informatie over endpoints te verzamelen.
builder.Services.AddEndpointsApiExplorer();
 
// Genereert de Swagger/OpenAPI-documentatie.
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PortfolioDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
 
var app = builder.Build();
 
// Swagger alleen beschikbaar maken tijdens ontwikkeling.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
 
// Stuurt HTTP-verkeer door naar HTTPS.
app.UseHttpsRedirection();

// Zoekt controllers en koppelt hun routes.
app.MapControllers();
 
app.Run();