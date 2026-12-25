using CinemaMvc.Models;
using CinemaMvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaMvc.Controllers;

public class GenreController : Controller
{
    private readonly IGenreService _genres;
    public GenreController(IGenreService genres) => _genres = genres;
    public async Task<IActionResult> Index() => View(await _genres.GetAllAsync());

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create() => View();

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);
        await _genres.CreateAsync(genre);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();
        var genre = await _genres.GetByIdAsync(id.Value);
        return genre == null ? NotFound() : View(genre);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Genre input)
    {
        if (id != input.Id) return NotFound();
        if (!ModelState.IsValid) return View(input);
        return await _genres.EditAsync(id, input.Name)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();
        var genre = await _genres.GetByIdAsync(id.Value);
        return genre == null ? NotFound() : View(genre);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        if (!await _genres.DeleteAsync(id))
        {
            var genre = await _genres.GetByIdAsync(id);
            if (genre == null) return NotFound();
            ModelState.AddModelError(string.Empty, "Un genre utilisé par un film ne peut pas être supprimé.");
            return View("Delete", genre);
        }
        return RedirectToAction(nameof(Index));
    }
}
