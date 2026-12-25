using CinemaMvc.Models;
using CinemaMvc.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Services;

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    private readonly IGenericRepository<Movie> _movies;

    public GenreService(IGenericRepository<Genre> genres, IGenericRepository<Movie> movies)
    {
        _genres = genres;
        _movies = movies;
    }

    public Task<List<Genre>> GetAllAsync() => _genres.Query().OrderBy(g => g.Name).ToListAsync();
    public Task<Genre?> GetByIdAsync(Guid id) => _genres.GetByIdAsync(id);

    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);
        await _genres.SaveChangesAsync();
    }

    public async Task<bool> EditAsync(Guid id, string name)
    {
        var genre = await _genres.GetByIdAsync(id);
        if (genre == null) return false;
        genre.Name = name;
        await _genres.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (await _movies.Query().AnyAsync(movie => movie.GenreId == id)) return false;
        var genre = await _genres.GetByIdAsync(id);
        if (genre == null) return false;
        _genres.Remove(genre);
        await _genres.SaveChangesAsync();
        return true;
    }
}
