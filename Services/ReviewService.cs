using CinemaMvc.Models;
using CinemaMvc.Repositories;

namespace CinemaMvc.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviews;
    public ReviewService(IReviewRepository reviews) => _reviews = reviews;
    public Task<List<Review>> GetByMovieAsync(int movieId) => _reviews.GetByMovieAsync(movieId);
    public Task<double?> GetAverageRatingAsync(int movieId) => _reviews.GetAverageRatingAsync(movieId);
    public Task CreateAsync(Review review) => _reviews.CreateAsync(review);
}
