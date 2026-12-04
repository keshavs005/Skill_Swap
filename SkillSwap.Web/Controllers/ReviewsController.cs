using Microsoft.AspNetCore.Mvc;
using SkillSwap.Web.Models;
using SkillSwap.Web.Services;

namespace SkillSwap.Web.Controllers;

public sealed class ReviewsController(SkillSwapApiClient apiClient) : Controller
{
    [HttpGet]
    public IActionResult Create(int bookingId)
    {
        if (HttpContext.Session.GetDemoUserId() is null)
            return View("ChooseUser");

        return View(new ReviewFormViewModel { BookingId = bookingId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormViewModel model, CancellationToken ct)
    {
        var userId = HttpContext.Session.GetDemoUserId();
        if (userId is null)
            return View("ChooseUser");

        if (!ModelState.IsValid)
            return View(model);

        var result = await apiClient.AddReviewAsync(model.BookingId, userId.Value, model.Rating, model.Comment, ct);
        if (result.Success)
            TempData["Success"] = "Thanks, your review was saved.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction("Index", "Bookings");
    }
}