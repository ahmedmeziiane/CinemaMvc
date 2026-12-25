using CinemaMvc.Models;

namespace CinemaMvc.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllAsync();
    Task CreateAsync(Genre genre);
}
