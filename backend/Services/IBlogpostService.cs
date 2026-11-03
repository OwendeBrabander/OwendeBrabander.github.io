using PortfolioApi.DTOs.Blogposts;
 
namespace PortfolioApi.Services;
 
public interface IBlogpostService
{
    Task<IReadOnlyList<BlogpostDto>> GetAllAsync();
 
    Task<BlogpostDto?> GetByIdAsync(int id);
 
    Task<BlogpostDto> CreateAsync(CreateBlogpostDto dto);
 
    Task<BlogpostDto?> UpdateAsync(
        int id,
        UpdateBlogpostDto dto);
 
    Task<bool> DeleteAsync(int id);
}