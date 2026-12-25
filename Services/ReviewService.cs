using CinemaMvc.Models;
using MongoDB.Driver;

namespace CinemaMvc.Services;

public class ReviewService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewService(IConfiguration configuration)
    {
        var connectionString = configuration["MongoDB:ConnectionString"];
        var databaseName = configuration["MongoDB:DatabaseName"];
        var collectionName = configuration["MongoDB:ReviewsCollectionName"];
        var client = new MongoClient(connectionString);
        _reviews = client.GetDatabase(databaseName).GetCollection<Review>(collectionName);
    }

    public Task<List<Review>> GetByMovieAsync(int movieId) =>
        _reviews.Find(r => r.MovieId == movieId).SortByDescending(r => r.Id).ToListAsync();

    public async Task<double?> GetAverageRatingAsync(int movieId)
    {
        var ratings = await _reviews.Find(r => r.MovieId == movieId)
            .Project(r => r.Rating).ToListAsync();
        return ratings.Count == 0 ? null : ratings.Average();
    }

    public Task CreateAsync(Review review) => _reviews.InsertOneAsync(review);
}
