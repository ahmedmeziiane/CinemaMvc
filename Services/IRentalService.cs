using CinemaMvc.ViewModels;

namespace CinemaMvc.Services;

public interface IRentalService
{
    Task<(bool Success, string Message)> RentAsync(int movieId, string userId);
    Task<List<RentalHistoryVm>> GetMyRentalsAsync(string userId);
    Task<RentalDetailsVm?> GetDetailsForOwnerAsync(int rentalId, string userId);
    Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId);
    Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top);
    Task<List<MovieListItemVm>> GetNeverRentedMoviesAsync();
    Task<double> GetAverageRentalsPerCustomerAsync();
}
