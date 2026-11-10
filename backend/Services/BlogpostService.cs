using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.DTOs.Blogposts;
using PortfolioApi.Entities;
 
namespace PortfolioApi.Services;
 
public class BlogpostService : IBlogpostService
{
    private readonly PortfolioDbContext _context;
 
    public BlogpostService(PortfolioDbContext context)
    {
        _context = context;
    }
 
    public async Task<IReadOnlyList<BlogpostDto>> GetAllAsync()
    {
        return await _context.Blogposts
            .AsNoTracking()
            .OrderByDescending(blogpost =>
                blogpost.Publicatiedatum)
            .Select(blogpost => new BlogpostDto
            {
                Id = blogpost.Id,
                Titel = blogpost.Titel,
                Inhoud = blogpost.Inhoud,
                Publicatiedatum = blogpost.Publicatiedatum
            })
            .ToListAsync();
    }
 
    public async Task<BlogpostDto?> GetByIdAsync(int id)
    {
        var blogpost = await _context.Blogposts
            .AsNoTracking()
            .FirstOrDefaultAsync(blogpost =>
                blogpost.Id == id);
 
        return blogpost is null
            ? null
            : ToDto(blogpost);
    }
 
    public async Task<BlogpostDto> CreateAsync(
        CreateBlogpostDto CreateDTO)
    {
        var blogpost = new Blogpost
        {
            Titel = CreateDTO.Titel,
            Inhoud = CreateDTO.Inhoud,
            Publicatiedatum = CreateDTO.Publicatiedatum
        };
 
        _context.Blogposts.Add(blogpost);
        await _context.SaveChangesAsync();
 
        return ToDto(blogpost);
    }
 
    public async Task<BlogpostDto?> UpdateAsync(
        int id,
        UpdateBlogpostDto UpdateDTO)
    {
        var blogpost = await _context.Blogposts.FindAsync(id);
 
        if (blogpost is null)
        {
            return null;
        }
 
        blogpost.Titel = UpdateDTO.Titel;
        blogpost.Inhoud = UpdateDTO.Inhoud;
        blogpost.Publicatiedatum = UpdateDTO.Publicatiedatum;
 
        await _context.SaveChangesAsync();
 
        return ToDto(blogpost);
    }
 
    public async Task<bool> DeleteAsync(int id)
    {
        var blogpost = await _context.Blogposts.FindAsync(id);
 
        if (blogpost is null)
        {
            return false;
        }
 
        _context.Blogposts.Remove(blogpost);
        await _context.SaveChangesAsync();
 
        return true;
    }
 
    private static BlogpostDto ToDto(Blogpost blogpost)
    {
        return new BlogpostDto
        {
            Id = blogpost.Id,
            Titel = blogpost.Titel,
            Inhoud = blogpost.Inhoud,
            Publicatiedatum = blogpost.Publicatiedatum
        };
    }
}