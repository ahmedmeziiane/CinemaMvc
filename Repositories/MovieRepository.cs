using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Repositories;

public class MovieRepository : GenericRepository<Movie, ApplicationDbContext>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext context) : base(context) { }

    public IQueryable<Movie> WithGenre() => Query().Include(m => m.Genre);

    public Task<int> SetAvailabilityAsync(int movieId, bool expected, bool available) =>
        Set.Where(m => m.Id == movieId && m.IsAvailable == expected)
            .ExecuteUpdateAsync(set => set.SetProperty(m => m.IsAvailable, available));
}
