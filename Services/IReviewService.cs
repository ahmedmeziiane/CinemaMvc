using CinemaMvc.Models;

namespace CinemaMvc.Services;

public interface IReviewService
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task<double?> GetAverageRatingAsync(int movieId);
    Task CreateAsync(Review review);
}
