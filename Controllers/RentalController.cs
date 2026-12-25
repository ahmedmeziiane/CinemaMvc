using CinemaMvc.Models;
using CinemaMvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaMvc.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentals;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalController(IRentalService rentals, UserManager<ApplicationUser> userManager)
    {
        _rentals = rentals;
        _userManager = userManager;
    }

    [HttpPost("/Rental/Louer/{movieId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        var result = await _rentals.RentAsync(movieId, userId);
        if (result.Success)
        {
            TempData["RentalSuccess"] = result.Message;
            return RedirectToAction(nameof(MyRentals));
        }

        TempData["RentalError"] = result.Message;
        return RedirectToAction("Details", "Movie", new { id = movieId });
    }

    [HttpGet("/Rental/MyRentals")]
    [HttpGet("/Rental/MesLocations")]
    public async Task<IActionResult> MyRentals()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();
        return View(await _rentals.GetMyRentalsAsync(userId));
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();
        var rental = await _rentals.GetDetailsForOwnerAsync(id, userId);
        return rental == null ? NotFound() : View(rental);
    }
}
