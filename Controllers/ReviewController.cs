using CinemaMvc.Models;
using CinemaMvc.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace CinemaMvc.Controllers;

public class ReviewController : Controller
{
    private readonly ReviewService _reviewService;
    public ReviewController(ReviewService reviewService) => _reviewService = reviewService;

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Review review, string? TagsInput, string? ExtraDataInput)
    {
        if (!string.IsNullOrWhiteSpace(TagsInput))
            review.Tags = TagsInput.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(tag => tag.Trim()).Where(tag => tag.Length > 0).ToList();

        if (!string.IsNullOrWhiteSpace(ExtraDataInput))
        {
            try { review.ExtraData = BsonDocument.Parse(ExtraDataInput); }
            catch (FormatException)
            {
                TempData["ReviewError"] = "Les données complémentaires doivent être un objet JSON valide.";
                return RedirectToAction("Details", "Movie", new { id = review.MovieId });
            }
        }

        if (!ModelState.IsValid)
        {
            TempData["ReviewError"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction("Details", "Movie", new { id = review.MovieId });
        }
        await _reviewService.CreateAsync(review);
        TempData["ReviewSuccess"] = "Votre avis a été enregistré.";
        return RedirectToAction("Details", "Movie", new { id = review.MovieId });
    }
}
