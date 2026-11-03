using PortfolioApi.DTOs.Projects;
 
namespace PortfolioApi.Services;
 
public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetAllAsync();
 
    Task<ProjectDto?> GetByIdAsync(int id);
 
    Task<ProjectDto> CreateAsync(CreateProjectDto dto);
 
    Task<ProjectDto?> UpdateAsync(
        int id,
        UpdateProjectDto dto);
 
    Task<bool> DeleteAsync(int id);
}
//IProjectService is een interface. De interface beschrijft wat een projectservice moet kunnen, maar nog niet precies hoe.