using Microsoft.AspNetCore.Mvc;
using CinemaMvc.Models;
using CinemaMvc.Services;
using MongoDB.Bson;

namespace CinemaMvc.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _reviewService.GetAllAsync();
            return View(reviews);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Review review,
        string? TagsInput,
        string? ExtraDataInput)
    {
        if (!string.IsNullOrWhiteSpace(TagsInput))
        {
            review.Tags = TagsInput
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(tag => tag.Trim())
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(ExtraDataInput))
        {
            try
            {
                review.ExtraData = BsonDocument.Parse(ExtraDataInput);
            }
            catch
            {
                ModelState.AddModelError(
                    "ExtraDataInput", "Invalid JSON format.");
                return View(review);
            }
        }

        if (!ModelState.IsValid)
            return View(review);

        await _reviewService.CreateAsync(review);

        return RedirectToAction(nameof(Index));
    }
    }
}