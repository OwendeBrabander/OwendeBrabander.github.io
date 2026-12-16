using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
namespace PortfolioApi.Controllers;
 
[ApiController]
[Route("api/auth/csrf")]
public class CsrfController : ControllerBase
{
    private readonly IAntiforgery _antiforgery;
 
    public CsrfController(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }
 
    [HttpGet]
    [AllowAnonymous]
    public IActionResult GetToken()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
 
        Response.Headers.CacheControl = "no-store";
 
        return Ok(new
        {
            token = tokens.RequestToken
        });
    }
}