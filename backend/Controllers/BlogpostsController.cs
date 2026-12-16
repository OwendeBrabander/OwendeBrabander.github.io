using Microsoft.AspNetCore.Mvc;
using PortfolioApi.DTOs.Blogposts;
using PortfolioApi.Services;
using Microsoft.AspNetCore.Authorization;
using PortfolioApi.Filters;
 
namespace PortfolioApi.Controllers;
 
[ApiController]
[Route("api/blogposts")]
public class BlogpostsController : ControllerBase
{
    private readonly IBlogpostService _blogpostService;
 
    public BlogpostsController(
        IBlogpostService blogpostService)
    {
        _blogpostService = blogpostService;
    }
 
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BlogpostDto>>>
        GetAll()
    {
        var blogposts =
            await _blogpostService.GetAllAsync();
 
        return Ok(blogposts);
    }
 
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BlogpostDto>>
        GetById(int id)
    {
        var blogpost =
            await _blogpostService.GetByIdAsync(id);
 
        if (blogpost is null)
        {
            return NotFound();
        }
 
        return Ok(blogpost);
    }
 
    [Authorize(Policy = "CanWrite")]
    [ValidateCsrfToken]
    [HttpPost]
    public async Task<ActionResult<BlogpostDto>> Create(
        CreateBlogpostDto dto)
    {
        var createdBlogpost =
            await _blogpostService.CreateAsync(dto);
 
        return CreatedAtAction(
            nameof(GetById),
            new { id = createdBlogpost.Id },
            createdBlogpost);
    }
 
    [Authorize(Policy = "CanWrite")]
    [ValidateCsrfToken]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<BlogpostDto>> Update(
        int id,
        UpdateBlogpostDto dto)
    {
        var updatedBlogpost =
            await _blogpostService.UpdateAsync(id, dto);
 
        if (updatedBlogpost is null)
        {
            return NotFound();
        }
 
        return Ok(updatedBlogpost);
    }
 
    [Authorize(Policy = "CanWrite")]
    [ValidateCsrfToken]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted =
            await _blogpostService.DeleteAsync(id);
 
        if (!deleted)
        {
            return NotFound();
        }
 
        return NoContent();
    }
}