using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Repositories;

public class MovieRepository : GenericRepository<Movie, ApplicationDbContext>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext context) : base(context) { }

    public IQueryable<Movie> WithGenre() => Query().Include(m => m.Genre);
}
