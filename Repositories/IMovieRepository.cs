using CinemaMvc.Models;

namespace CinemaMvc.Repositories;

public interface IMovieRepository : IGenericRepository<Movie>
{
    IQueryable<Movie> WithGenre();
    Task<int> SetAvailabilityAsync(int movieId, bool expected, bool available);
}
