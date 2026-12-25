using CinemaMvc.Data;
using CinemaMvc.Models;
using CinemaMvc.Services;
using CinemaMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rentals;
    private readonly ReviewService _reviews;
    private readonly RentalService _rentalService;

    public MovieController(ApplicationDbContext catalog, RentalDbContext rentals,
        ReviewService reviews, RentalService rentalService)
    {
        _catalog = catalog;
        _rentals = rentals;
        _reviews = reviews;
        _rentalService = rentalService;
    }

    public async Task<IActionResult> Index(string? sortOrder, int page = 1)
    {
        const int pageSize = 5;
        page = Math.Max(1, page);
        ViewBag.NameSort = sortOrder == "name" ? "name_desc" : "name";
        ViewBag.CurrentSort = sortOrder;
        var query = _catalog.Movies.Include(m => m.Genre).AsNoTracking();
        query = sortOrder switch
        {
            "name" => query.OrderBy(m => m.Name),
            "name_desc" => query.OrderByDescending(m => m.Name),
            _ => query.OrderBy(m => m.Id)
        };
        var pagedQuery = query.Skip((page - 1) * pageSize).Take(pageSize);
        Console.WriteLine(pagedQuery.ToQueryString());
        var total = await query.CountAsync();
        var movies = await pagedQuery.ToListAsync();
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        return View(movies);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _catalog.Movies.Include(m => m.Genre).AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        var model = new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = await _reviews.GetByMovieAsync(movie.Id),
            AverageRating = await _reviews.GetAverageRatingAsync(movie.Id),
            Customers = await _rentals.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync()
        };
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        LoadGenres();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (!await _catalog.Genres.AnyAsync(g => g.Id == movie.GenreId))
            ModelState.AddModelError(nameof(movie.GenreId), "Veuillez sélectionner un genre valide.");
        if (ModelState.IsValid)
        {
            movie.IsAvailable = true;
            _catalog.Movies.Add(movie);
            await _catalog.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Errors = GetErrors();
        LoadGenres(movie.GenreId);
        return View(movie);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _catalog.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        LoadGenres(movie.GenreId);
        return View(movie);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie input)
    {
        if (id != input.Id) return NotFound();
        if (!await _catalog.Genres.AnyAsync(g => g.Id == input.GenreId))
            ModelState.AddModelError(nameof(input.GenreId), "Veuillez sélectionner un genre valide.");
        if (ModelState.IsValid)
        {
            var movie = await _catalog.Movies.FindAsync(id);
            if (movie == null) return NotFound();
            movie.Name = input.Name;
            movie.GenreId = input.GenreId;
            await _catalog.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Errors = GetErrors();
        LoadGenres(input.GenreId);
        return View(input);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _catalog.Movies.Include(m => m.Genre).AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        return movie == null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _catalog.Movies.FindAsync(id);
        if (movie != null)
        {
            _catalog.Movies.Remove(movie);
            await _catalog.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int movieId, int customerId)
    {
        var result = await _rentalService.RentAsync(movieId, customerId);
        TempData[result.Success ? "RentalSuccess" : "RentalError"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = movieId });
    }

    private void LoadGenres(Guid? selectedId = null) =>
        ViewBag.Genres = new SelectList(_catalog.Genres.AsNoTracking().OrderBy(g => g.Name), "Id", "Name", selectedId);

    private List<string> GetErrors() => ModelState.Values.SelectMany(v => v.Errors)
        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "La valeur saisie est invalide." : e.ErrorMessage)
        .ToList();
}
