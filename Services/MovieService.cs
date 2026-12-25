using CinemaMvc.Models;
using CinemaMvc.Repositories;
using CinemaMvc.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;

    public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres)
    {
        _movies = movies;
        _genres = genres;
    }

    public async Task<(List<Movie> Movies, int Total)> GetPageAsync(string? sortOrder, int page, int pageSize)
    {
        var query = _movies.WithGenre();
        query = sortOrder switch
        {
            "name" => query.OrderBy(m => m.Name).ThenBy(m => m.Id),
            "name_desc" => query.OrderByDescending(m => m.Name).ThenBy(m => m.Id),
            _ => query.OrderBy(m => m.Id)
        };
        var total = await query.CountAsync();
        return (await query.Skip((Math.Max(1, page) - 1) * pageSize).Take(pageSize).ToListAsync(), total);
    }

    public Task<Movie?> GetDetailsAsync(int id) => _movies.WithGenre().FirstOrDefaultAsync(m => m.Id == id);
    public Task<Movie?> GetForEditAsync(int id) => _movies.GetByIdAsync(id);
    public Task<List<Genre>> GetGenresAsync() => _genres.Query().OrderBy(g => g.Name).ToListAsync();
    public Task<bool> GenreExistsAsync(Guid id) => _genres.Query().AnyAsync(g => g.Id == id);

    public async Task CreateAsync(Movie movie)
    {
        movie.IsAvailable = true;
        await _movies.AddAsync(movie);
        await _movies.SaveChangesAsync();
    }

    public async Task<bool> EditAsync(int id, string name, Guid genreId)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie == null) return false;
        movie.Name = name;
        movie.GenreId = genreId;
        await _movies.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie == null) return false;
        _movies.Remove(movie);
        await _movies.SaveChangesAsync();
        return true;
    }

    public Task<List<Movie>> GetByGenreAsync(Guid genreId) =>
        _movies.WithGenre().Where(m => m.GenreId == genreId).OrderBy(m => m.Name).ToListAsync();
    public Task<List<Movie>> GetAvailableAsync() =>
        _movies.WithGenre().Where(m => m.IsAvailable).OrderBy(m => m.Name).ToListAsync();
    public Task<List<Movie>> GetSortedAsync() =>
        _movies.WithGenre().OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name).ToListAsync();

    public async Task<(List<Movie> Movies, string Sql)> GetAvailablePageAsync(Guid genreId, int page, int pageSize)
    {
        var query = _movies.WithGenre().Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name).ThenBy(m => m.Id)
            .Skip((Math.Max(1, page) - 1) * pageSize).Take(pageSize);
        return (await query.ToListAsync(), query.ToQueryString());
    }

    public Task<List<MovieListItemVm>> GetMovieListAsync() =>
        _movies.Query().OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm(m.Id, m.Name, m.Genre!.Name, m.IsAvailable)).ToListAsync();

    public Task<List<GenreCountVm>> GetMovieCountByGenreAsync() =>
        _genres.Query().OrderByDescending(g => g.Movies.Count()).ThenBy(g => g.Name)
            .Select(g => new GenreCountVm(g.Id, g.Name, g.Movies.Count())).ToListAsync();

    public Task<List<MovieListItemVm>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
    {
        var query = _movies.WithGenre();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(term));
        }
        if (genreId.HasValue) query = query.Where(m => m.GenreId == genreId.Value);
        if (onlyAvailable) query = query.Where(m => m.IsAvailable);
        return query.OrderBy(m => m.Name).ThenBy(m => m.Id)
            .Select(m => new MovieListItemVm(m.Id, m.Name, m.Genre!.Name, m.IsAvailable))
            .ToListAsync();
    }

    public async Task<bool> CanDeleteGenreAsync(Guid genreId) =>
        !await _movies.Query().AnyAsync(m => m.GenreId == genreId);

    public string DescribeMaterialization(bool early)
    {
        var query = _movies.Query().Where(m => m.IsAvailable);
        if (early)
        {
            var list = query.ToList();
            return $"SQL avant ToList :\n{query.ToQueryString()}\nFiltrage du titre en mémoire : {list.Count(m => m.Name.Length > 5)}";
        }
        var filtered = query.Where(m => m.Name.Length > 5);
        return filtered.ToQueryString();
    }
}


