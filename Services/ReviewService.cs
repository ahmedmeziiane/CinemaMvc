using CinemaMvc.Models;
using MongoDB.Driver;

namespace CinemaMvc.Services
{
    public class ReviewService
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewService(IConfiguration configuration)
        {
            var connectionString = configuration["MongoDB:ConnectionString"];
            var databaseName = configuration["MongoDB:DatabaseName"];
            var collectionName = configuration["MongoDB:ReviewsCollectionName"];

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);

            _reviews = database.GetCollection<Review>(collectionName);
        }

        public async Task<List<Review>> GetAllAsync()
        {
            return await _reviews.Find(_ => true).ToListAsync();
        }

        public async Task CreateAsync(Review review)
        {
            await _reviews.InsertOneAsync(review);
        }
    }
}