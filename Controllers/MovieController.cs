
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaMvc.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext context;

    public MovieController(ApplicationDbContext db)
    {
        context = db;
    }

public async Task<IActionResult> Index(string sortOrder, int page = 1)
{
    int pageSize = 5;

    ViewBag.NameSort = sortOrder == "name" ? "name_desc" : "name";
    ViewBag.CurrentSort = sortOrder;

    var movies = context.Movies.Include(m => m.Genre).AsNoTracking();

    movies = sortOrder switch
    {
        "name" => movies.OrderBy(m => m.Name),
        "name_desc" => movies.OrderByDescending(m => m.Name),
        _ => movies.OrderBy(m => m.Id)
    };

    var totalMovies = await movies.CountAsync();

    var movieList = await movies
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    ViewBag.CurrentPage = page;
    ViewBag.TotalPages = (int)Math.Ceiling(totalMovies / (double)pageSize);

    return View(movieList);
}

    // GET: Movie/Create
    public IActionResult Create()
    {
        ViewBag.Genres = new SelectList(context.Genres, "Id", "Name");
        return View();
    }

    // POST: Movie/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (ModelState.IsValid)
        {
            context.Movies.Add(movie);
            await context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.Genres = new SelectList(context.Genres, "Id", "Name", movie.GenreId);
        return View(movie);
    }

        // GET: Movie/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var movie = await context.Movies.FindAsync(id);

        if (movie == null)
            return NotFound();

        ViewBag.Genres = new SelectList(context.Genres, "Id", "Name", movie.GenreId);

        return View(movie);
    }

    // POST: Movie/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        if (id != movie.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            context.Update(movie);
            await context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.Genres = new SelectList(context.Genres, "Id", "Name", movie.GenreId);
        return View(movie);
    }


    // GET: Movie/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var movie = await context.Movies
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
            return NotFound();

        return View(movie);
    }

    // POST: Movie/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await context.Movies.FindAsync(id);

        if (movie != null)
        {
            context.Movies.Remove(movie);
            await context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

}
