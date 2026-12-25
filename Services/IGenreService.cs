using CinemaMvc.Models;

namespace CinemaMvc.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllAsync();
    Task<Genre?> GetByIdAsync(Guid id);
    Task CreateAsync(Genre genre);
    Task<bool> EditAsync(Guid id, string name);
    Task<bool> DeleteAsync(Guid id);
}
