using CinemaMvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaMvc.Controllers;

[Authorize]
public class StatisticsController : Controller
{
    private readonly IMovieService _movies;
    private readonly IRentalService _rentals;

    public StatisticsController(IMovieService movies, IRentalService rentals)
    {
        _movies = movies;
        _rentals = rentals;
    }

    public async Task<IActionResult> Movies() => Json(await _movies.GetMovieListAsync());
    public async Task<IActionResult> ByGenre() => Json(await _movies.GetMovieCountByGenreAsync());
    public async Task<IActionResult> Search(string? keyword, Guid? genreId, bool onlyAvailable = false) =>
        Json(await _movies.SearchAsync(keyword, genreId, onlyAvailable));
    public async Task<IActionResult> Available(Guid genreId, int page = 1)
    {
        var result = await _movies.GetAvailablePageAsync(genreId, page, 5);
        return Content(result.Sql + "\n\n" + string.Join("\n", result.Movies.Select(m => m.Name)), "text/plain");
    }
    public async Task<IActionResult> CanDeleteGenre(Guid genreId) => Json(await _movies.CanDeleteGenreAsync(genreId));
    public async Task<IActionResult> History(int customerId) => Json(await _rentals.GetRentalHistoryAsync(customerId));
    public async Task<IActionResult> MostRented(int top = 5) => Json(await _rentals.GetMostRentedMoviesAsync(top));
    public async Task<IActionResult> NeverRented() => Json(await _rentals.GetNeverRentedMoviesAsync());
    public async Task<IActionResult> Average() => Json(await _rentals.GetAverageRentalsPerCustomerAsync());
    public IActionResult Materialization(bool early = false) => Content(_movies.DescribeMaterialization(early), "text/plain");
}
