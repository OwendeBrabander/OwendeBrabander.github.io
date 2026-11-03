using Microsoft.AspNetCore.Mvc;
using PortfolioApi.DTOs.Projects;
using PortfolioApi.Services;
 
namespace PortfolioApi.Controllers;
 
[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
 
    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }
 
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProjectDto>>> GetAll()
    {
        var projects = await _projectService.GetAllAsync();
 
        return Ok(projects);
    }
 
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var project = await _projectService.GetByIdAsync(id);
 
        if (project is null)
        {
            return NotFound();
        }
 
        return Ok(project);
    }
 
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(
        CreateProjectDto dto)
    {
        var createdProject =
            await _projectService.CreateAsync(dto);
 
        return CreatedAtAction(
            nameof(GetById),
            new { id = createdProject.Id },
            createdProject);
    }
 
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProjectDto>> Update(
        int id,
        UpdateProjectDto dto)
    {
        var updatedProject =
            await _projectService.UpdateAsync(id, dto);
 
        if (updatedProject is null)
        {
            return NotFound();
        }
 
        return Ok(updatedProject);
    }
 
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted =
            await _projectService.DeleteAsync(id);
 
        if (!deleted)
        {
            return NotFound();
        }
 
        return NoContent();
    }
}