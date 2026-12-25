using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Services;

public class RentalService
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rentals;
    private readonly ILogger<RentalService> _logger;

    public RentalService(ApplicationDbContext catalog, RentalDbContext rentals, ILogger<RentalService> logger)
    {
        _catalog = catalog;
        _rentals = rentals;
        _logger = logger;
    }

    public async Task<(bool Success, string Message)> RentAsync(int movieId, int customerId)
    {
        var customerExists = await _rentals.Customers.AnyAsync(c => c.Id == customerId);
        if (!customerExists)
            return (false, "Le client sélectionné n'existe pas.");

        // This conditional update is an atomic availability claim in MySQL.
        var claimed = await _catalog.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE Movies SET IsAvailable = 0 WHERE Id = {movieId} AND IsAvailable = 1");
        if (claimed == 0)
            return (false, "Ce film n'existe pas ou n'est plus disponible.");

        try
        {
            _rentals.Rentals.Add(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await _rentals.SaveChangesAsync();
            return (true, "La location a été enregistrée.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rental database write failed for movie {MovieId}; compensating catalog update.", movieId);
            try
            {
                await _catalog.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE Movies SET IsAvailable = 1 WHERE Id = {movieId} AND IsAvailable = 0");
            }
            catch (Exception compensationError)
            {
                _logger.LogCritical(compensationError, "Could not compensate catalog availability for movie {MovieId}.", movieId);
                return (false, "L'enregistrement a échoué et le rétablissement de la disponibilité a aussi échoué. Vérifiez les deux bases de données.");
            }

            return (false, "L'enregistrement de la location a échoué. La disponibilité du film a été rétablie.");
        }
    }
}
