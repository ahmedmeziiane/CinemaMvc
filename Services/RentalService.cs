using CinemaMvc.Models;
using CinemaMvc.Repositories;
using CinemaMvc.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Services;

public class RentalService : IRentalService
{
    private readonly IMovieRepository _movies;
    private readonly IRentalRepository<Rental> _rentals;
    private readonly IRentalRepository<Customer> _customers;
    private readonly ILogger<RentalService> _logger;

    public RentalService(IMovieRepository movies, IRentalRepository<Rental> rentals,
        IRentalRepository<Customer> customers, ILogger<RentalService> logger)
    {
        _movies = movies;
        _rentals = rentals;
        _customers = customers;
        _logger = logger;
    }

    public async Task<(bool Success, string Message)> RentAsync(int movieId, int customerId)
    {
        if (!await _customers.Query().AnyAsync(c => c.Id == customerId))
            return (false, "Le client sélectionné n'existe pas.");

        var claimed = await _movies.SetAvailabilityAsync(movieId, true, false);
        if (claimed == 0) return (false, "Ce film n'existe pas ou n'est plus disponible.");

        try
        {
            await _rentals.AddAsync(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow });
            await _rentals.SaveChangesAsync();
            return (true, "La location a été enregistrée.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rental write failed for movie {MovieId}.", movieId);
            try { await _movies.SetAvailabilityAsync(movieId, false, true); }
            catch (Exception compensationError)
            {
                _logger.LogCritical(compensationError, "Availability restoration failed for {MovieId}.", movieId);
                return (false, "La disponibilité n'a pas pu être rétablie. Vérifiez les deux bases.");
            }
            return (false, "La location a échoué. La disponibilité a été rétablie.");
        }
    }

    public async Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId)
    {
        var rentals = await _rentals.Query().Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt).Select(r => new { r.Id, r.MovieId, r.RentedAt }).ToListAsync();
        var ids = rentals.Select(r => r.MovieId).Distinct().ToList();
        var names = await _movies.Query().Where(m => ids.Contains(m.Id))
            .Select(m => new { m.Id, m.Name }).ToDictionaryAsync(m => m.Id, m => m.Name);
        return rentals.Select(r => new RentalHistoryVm(r.Id, names.GetValueOrDefault(r.MovieId, "Film supprimé"), r.RentedAt)).ToList();
    }

    public async Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top)
    {
        var counts = await _rentals.Query().GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).ThenBy(x => x.MovieId).Take(Math.Max(0, top)).ToListAsync();
        var ids = counts.Select(x => x.MovieId).ToList();
        var names = await _movies.Query().Where(m => ids.Contains(m.Id))
            .Select(m => new { m.Id, m.Name }).ToDictionaryAsync(m => m.Id, m => m.Name);
        return counts.Select(x => new MostRentedMovieVm(x.MovieId, names.GetValueOrDefault(x.MovieId, "Film supprimé"), x.Count)).ToList();
    }

    public async Task<List<MovieListItemVm>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await _rentals.Query().Select(r => r.MovieId).Distinct().ToListAsync();
        return await _movies.Query().Where(m => !rentedIds.Contains(m.Id)).OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm(m.Id, m.Name, m.Genre!.Name, m.IsAvailable)).ToListAsync();
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        var counts = await _customers.Query().Select(c => new { c.Id, Count = c.Rentals.Count() }).ToListAsync();
        return counts.Count == 0 ? 0 : counts.Average(c => c.Count);
    }
}
