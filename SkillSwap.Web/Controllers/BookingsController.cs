using Microsoft.AspNetCore.Mvc;
using SkillSwap.Web.Models;
using SkillSwap.Web.Services;

namespace SkillSwap.Web.Controllers;

public class BookingsController(SkillSwapApiClient api) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var userId = HttpContext.Session.GetDemoUserId();
        if (userId is null)
            return View("ChooseUser");

        var dashboard = await api.GetDashboardAsync(userId.Value, ct);

        return View(new MyBookingsViewModel
        {
            UserId = userId.Value,
            Bookings = dashboard?.Bookings ?? [],
            LoadError = dashboard is null ? "Could not load your bookings. Is the API running?" : null
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Accept(int id, CancellationToken ct) =>
        Run(userId => api.AcceptBookingAsync(id, userId, ct), $"Booking #{id} accepted. One credit is now reserved from the learner.");

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Reject(int id, CancellationToken ct) =>
        Run(userId => api.RejectBookingAsync(id, userId, ct), $"Booking #{id} rejected.");

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Cancel(int id, CancellationToken ct) =>
        Run(userId => api.CancelBookingAsync(id, userId, ct), $"Booking #{id} cancelled.");

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Delivered(int id, CancellationToken ct) =>
        Run(userId => api.MarkDeliveredAsync(id, userId, ct), $"Booking #{id} marked as delivered. Waiting for the learner to confirm.");

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Confirm(int id, CancellationToken ct) =>
        Run(userId => api.ConfirmCompletionAsync(id, userId, ct), $"Booking #{id} completed. The credit has been transferred to the teacher.");

    private async Task<IActionResult> Run(Func<int, Task<ApiResult>> action, string successMessage)
    {
        var userId = HttpContext.Session.GetDemoUserId();
        if (userId is null)
            return RedirectToAction(nameof(Index));

        var result = await action(userId.Value);
        if (result.Success)
            TempData["Success"] = successMessage;
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }
}
