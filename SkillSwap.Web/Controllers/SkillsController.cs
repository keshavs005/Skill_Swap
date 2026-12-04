using Microsoft.AspNetCore.Mvc;
using SkillSwap.Web.Models;
using SkillSwap.Web.Services;

namespace SkillSwap.Web.Controllers;

public sealed class SkillsController(SkillSwapApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(string? search, CancellationToken ct) => View(await apiClient.GetSkillsAsync(search, ct));
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var skill = await apiClient.GetSkillAsync(id, ct);
        return skill is null ? NotFound() : View(skill);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(int id, DateTime startTime, CancellationToken ct)
    {
        var userId = HttpContext.Session.GetDemoUserId();
        if (userId is null)
        {
            TempData["Error"] = "Pick a demo user before requesting a booking.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var startTimeUtc = DateTime.SpecifyKind(startTime, DateTimeKind.Local).ToUniversalTime();
        var result = await apiClient.RequestBookingAsync(id, userId.Value, startTimeUtc, ct);
        if (result.Success)
        {
            TempData["Success"] = "Booking requested successfully.";
            return RedirectToAction("Index", "Bookings");
        }

        TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        if (HttpContext.Session.GetDemoUserId() is null)
            return View("ChooseUser");

        return View(new CreateListingViewModel
        {
            Categories = await apiClient.GetCategoriesAsync(ct)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateListingViewModel model, CancellationToken ct)
    {
        if (HttpContext.Session.GetDemoUserId() is null)
            return View("ChooseUser");

        model.Categories = await apiClient.GetCategoriesAsync(ct);
        if (!ModelState.IsValid)
            return View(model);

        var userId = HttpContext.Session.GetDemoUserId()!.Value;
        var result = await apiClient.CreateListingAsync(userId, model.CategoryId, model.Title, model.Description, ct);
        if (result.Success)
        {
            TempData["Success"] = "Your skill was shared successfully.";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(string.Empty, result.Error ?? "Could not create the skill listing.");
        return View(model);
    }
}
