using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.DTOs.Projects;
using PortfolioApi.Entities;
 
namespace PortfolioApi.Services;
 
public class ProjectService : IProjectService
{
    private readonly PortfolioDbContext _context;
 
    public ProjectService(PortfolioDbContext context)
    {
        _context = context;
    }
 
    public async Task<IReadOnlyList<ProjectDto>> GetAllAsync()
    {
        return await _context.Projects
            .AsNoTracking()
            .OrderByDescending(project => project.Datum)
            .Select(project => ToDto(project))
            .ToListAsync();
    }
 
    public async Task<ProjectDto?> GetByIdAsync(int id)
    {
        var project = await _context.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(project => project.Id == id);
 
        return project is null ? null : ToDto(project);
    }
 
    public async Task<ProjectDto> CreateAsync(
        CreateProjectDto CreateDTO)
    {
        //Maak een nieuwe entity aan met de gegevens uit de DTO.
        var project = new Project
        {
            Titel = CreateDTO.Titel,
            Beschrijving = CreateDTO.Beschrijving,
            Categorie = CreateDTO.Categorie,
            GitHubUrl = CreateDTO.GitHubUrl,
            Datum = CreateDTO.Datum
        };
 
        
        _context.Projects.Add(project);
        //Slaat de wijzigingen op in de database. SQL Server geeft id bij.
        await _context.SaveChangesAsync();
 
        return ToDto(project);
    }
 
    public async Task<ProjectDto?> UpdateAsync(
        int id,
        UpdateProjectDto UpdateDTO)
    {
        var project = await _context.Projects.FindAsync(id);
 
        if (project is null)
        {
            return null;
        }
 
        project.Titel = UpdateDTO.Titel;
        project.Beschrijving = UpdateDTO.Beschrijving;
        project.Categorie = UpdateDTO.Categorie;
        project.GitHubUrl = UpdateDTO.GitHubUrl;
        project.Datum = UpdateDTO.Datum;
 
 
        await _context.SaveChangesAsync();
 
        return ToDto(project);
    }
 
    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
 
        if (project is null)
        {
            return false;
        }
 
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
 
        return true;
    }
 
    private static ProjectDto ToDto(Project project)
    //Deze functie ontvangt een entity en maakt een DTO.
    {
        return new ProjectDto
        {
            Id = project.Id,
            Titel = project.Titel,
            Beschrijving = project.Beschrijving,
            Categorie = project.Categorie,
            GitHubUrl = project.GitHubUrl,
            Datum = project.Datum
        };
    }
}

