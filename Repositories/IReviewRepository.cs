using CinemaMvc.Models;

namespace CinemaMvc.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task<double?> GetAverageRatingAsync(int movieId);
    Task CreateAsync(Review review);
}
