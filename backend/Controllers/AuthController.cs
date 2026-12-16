using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.DTOs.Auth;
using PortfolioApi.Filters;

namespace PortfolioApi.Controllers;
 
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
 
    public AuthController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }
 
    [AllowAnonymous]
    [ValidateCsrfToken]
    [HttpPost("register")]
    public async Task<ActionResult<AuthUserDto>> Register(
        RegisterDto dto)
    {
        var normalizedEmail = dto.Email.Trim();
 
        var existingUser =
            await _userManager.FindByEmailAsync(
                normalizedEmail);
 
        if (existingUser is not null)
        {
            return Conflict(new MessageDto
            {
                Message =
                    "Er bestaat al een gebruiker met dit e-mailadres."
            });
        }
 
        var user = new IdentityUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail
        };
 
        var createResult =
            await _userManager.CreateAsync(
                user,
                dto.Password);
 
        if (!createResult.Succeeded)
        {
            return BadRequest(new
            {
                message =
                    "De gebruiker kon niet worden aangemaakt.",
                errors = createResult.Errors.Select(error =>
                    error.Description)
            });
        }
 
        var roleResult =
            await _userManager.AddToRoleAsync(
                user,
                "Gast");
 
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
 
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    message =
                        "De standaardrol kon niet worden toegewezen.",
                    errors = roleResult.Errors.Select(error =>
                        error.Description)
                });
        }
 
        var roles =
            await _userManager.GetRolesAsync(user);
 
        return StatusCode(
            StatusCodes.Status201Created,
            ToDto(user, roles));
    }
 
    [AllowAnonymous]
    [ValidateCsrfToken]
    [HttpPost("login")]
    public async Task<ActionResult<AuthUserDto>> Login(
        LoginDto dto)
    {
        var normalizedEmail = dto.Email.Trim();
 
        var user =
            await _userManager.FindByEmailAsync(
                normalizedEmail);
 
        if (user is null)
        {
            return Unauthorized(new MessageDto
            {
                Message =
                    "E-mailadres of wachtwoord is onjuist."
            });
        }
 
        var signInResult =
            await _signInManager.PasswordSignInAsync(
                user,
                dto.Password,
                isPersistent: false,
                lockoutOnFailure: true);
 
        if (!signInResult.Succeeded)
        {
            return Unauthorized(new MessageDto
            {
                Message =
                    "E-mailadres of wachtwoord is onjuist."
            });
        }
 
        var roles =
            await _userManager.GetRolesAsync(user);
 
        return Ok(ToDto(user, roles));
    }
 
    [Authorize]
    [ValidateCsrfToken]
    [HttpPost("logout")]
    public async Task<ActionResult<MessageDto>> Logout()
    {
        await _signInManager.SignOutAsync();
 
        return Ok(new MessageDto
        {
            Message = "Gebruiker succesvol uitgelogd."
        });
    }
 
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<AuthUserDto>> Me()
    {
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);
 
        if (userId is null)
        {
            return Unauthorized();
        }
 
        var user =
            await _userManager.FindByIdAsync(userId);
 
        if (user is null)
        {
            return Unauthorized();
        }
 
        var roles =
            await _userManager.GetRolesAsync(user);
 
        return Ok(ToDto(user, roles));
    }
 
    private static AuthUserDto ToDto(
        IdentityUser user,
        IEnumerable<string> roles)
    {
        return new AuthUserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            Roles = roles.ToArray()
        };
    }
}