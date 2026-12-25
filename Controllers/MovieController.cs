using CinemaMvc.Models;
using CinemaMvc.Services;
using CinemaMvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaMvc.Controllers;

public class MovieController : Controller
{
    private readonly IMovieService _movies;
    private readonly IReviewService _reviews;

    public MovieController(IMovieService movies, IReviewService reviews)
    {
        _movies = movies;
        _reviews = reviews;
    }

    public async Task<IActionResult> Index(string? sortOrder, int page = 1)
    {
        const int pageSize = 5;
        page = Math.Max(1, page);
        var result = await _movies.GetPageAsync(sortOrder, page, pageSize);
        ViewBag.NameSort = sortOrder == "name" ? "name_desc" : "name";
        ViewBag.CurrentSort = sortOrder;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = Math.Max(1, (int)Math.Ceiling(result.Total / (double)pageSize));
        return View(result.Movies);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _movies.GetDetailsAsync(id.Value);
        if (movie == null) return NotFound();
        return View(new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = await _reviews.GetByMovieAsync(movie.Id),
            AverageRating = await _reviews.GetAverageRatingAsync(movie.Id)
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadGenres();
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (!await _movies.GenreExistsAsync(movie.GenreId))
            ModelState.AddModelError(nameof(movie.GenreId), "Veuillez sélectionner un genre valide.");
        if (ModelState.IsValid)
        {
            await _movies.CreateAsync(movie);
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Errors = GetErrors();
        await LoadGenres(movie.GenreId);
        return View(movie);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _movies.GetForEditAsync(id.Value);
        if (movie == null) return NotFound();
        await LoadGenres(movie.GenreId);
        return View(movie);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie input)
    {
        if (id != input.Id) return NotFound();
        if (!await _movies.GenreExistsAsync(input.GenreId))
            ModelState.AddModelError(nameof(input.GenreId), "Veuillez sélectionner un genre valide.");
        if (ModelState.IsValid)
        {
            if (!await _movies.EditAsync(id, input.Name, input.GenreId)) return NotFound();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Errors = GetErrors();
        await LoadGenres(input.GenreId);
        return View(input);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _movies.GetDetailsAsync(id.Value);
        return movie == null ? NotFound() : View(movie);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _movies.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadGenres(Guid? selectedId = null) =>
        ViewBag.Genres = new SelectList(await _movies.GetGenresAsync(), "Id", "Name", selectedId);

    private List<string> GetErrors() => ModelState.Values.SelectMany(v => v.Errors)
        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "La valeur saisie est invalide." : e.ErrorMessage).ToList();
}
