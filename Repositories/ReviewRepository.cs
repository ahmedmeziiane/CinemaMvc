using CinemaMvc.Models;
using MongoDB.Driver;

namespace CinemaMvc.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IConfiguration configuration)
    {
        var client = new MongoClient(configuration["MongoDB:ConnectionString"]);
        _reviews = client.GetDatabase(configuration["MongoDB:DatabaseName"])
            .GetCollection<Review>(configuration["MongoDB:ReviewsCollectionName"]);
    }

    public Task<List<Review>> GetByMovieAsync(int movieId) =>
        _reviews.Find(r => r.MovieId == movieId).SortByDescending(r => r.Id).ToListAsync();

    public async Task<double?> GetAverageRatingAsync(int movieId)
    {
        var ratings = await _reviews.Find(r => r.MovieId == movieId).Project(r => r.Rating).ToListAsync();
        return ratings.Count == 0 ? null : ratings.Average();
    }

    public Task CreateAsync(Review review) => _reviews.InsertOneAsync(review);
}
