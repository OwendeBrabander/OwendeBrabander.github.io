using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
 
namespace PortfolioApi.Filters;
 
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class ValidateCsrfTokenAttribute
    : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(
        AuthorizationFilterContext context)
    {
        var antiforgery =
            context.HttpContext.RequestServices
                .GetRequiredService<IAntiforgery>();
 
        try
        {
            await antiforgery.ValidateRequestAsync(
                context.HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            context.Result = new BadRequestObjectResult(new
            {
                message =
                    "Ongeldig of ontbrekend CSRF-token. Vernieuw de pagina en probeer opnieuw."
            });
        }
    }
}