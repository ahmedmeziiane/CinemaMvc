using CinemaMvc.Models;
using CinemaMvc.ViewModels;

namespace CinemaMvc.Services;

public interface IMovieService
{
    Task<(List<Movie> Movies, int Total)> GetPageAsync(string? sortOrder, int page, int pageSize);
    Task<Movie?> GetDetailsAsync(int id);
    Task<Movie?> GetForEditAsync(int id);
    Task<List<Genre>> GetGenresAsync();
    Task<bool> GenreExistsAsync(Guid id);
    Task CreateAsync(Movie movie);
    Task<bool> EditAsync(int id, string name, Guid genreId);
    Task<bool> DeleteAsync(int id);
    Task<List<Movie>> GetByGenreAsync(Guid genreId);
    Task<List<Movie>> GetAvailableAsync();
    Task<List<Movie>> GetSortedAsync();
    Task<(List<Movie> Movies, string Sql)> GetAvailablePageAsync(Guid genreId, int page, int pageSize);
    Task<List<MovieListItemVm>> GetMovieListAsync();
    Task<List<GenreCountVm>> GetMovieCountByGenreAsync();
    Task<List<MovieListItemVm>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(Guid genreId);
    string DescribeMaterialization(bool early);
}

