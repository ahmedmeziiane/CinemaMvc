
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaMvc.Data;
using CinemaMvc.Models;

namespace CinemaMvc.Controllers;

public class GenreController : Controller
{
    private readonly ApplicationDbContext context;

    public GenreController(ApplicationDbContext db)
    {
        context = db;
    }

    // GET: Genre
    public async Task<IActionResult> Index()
    {
        var genres = await context.Genres
            .AsNoTracking()
            .ToListAsync();

        return View(genres);
    }

    // GET: Genre/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Genre/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Genre genre)
    {
        if (ModelState.IsValid)
        {
            context.Genres.Add(genre);
            await context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(genre);
    }
}
