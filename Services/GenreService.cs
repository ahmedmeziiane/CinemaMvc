using CinemaMvc.Models;
using CinemaMvc.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Services;

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    public GenreService(IGenericRepository<Genre> genres) => _genres = genres;
    public Task<List<Genre>> GetAllAsync() => _genres.Query().OrderBy(g => g.Name).ToListAsync();
    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);
        await _genres.SaveChangesAsync();
    }
}
