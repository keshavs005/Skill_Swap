using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Infrastructure.Data;

namespace SkillSwap.API.Controllers;

[ApiController, Route("api/dashboard")]
public sealed class DashboardController(SkillSwapDbContext db) : ControllerBase
{
    [HttpGet("{userId:int}")]
    public async Task<IActionResult> Get(int userId, CancellationToken ct)
    {
        var wallet = await db.Wallets.AsNoTracking()
            .Where(w => w.UserProfileId == userId)
            .Select(w => new { w.Id, w.UserProfileId, w.AvailableCredits, w.ReservedCredits })
            .SingleOrDefaultAsync(ct);

        var bookings = await db.Bookings.AsNoTracking()
            .Where(b => b.LearnerId == userId || b.SkillListing.TeacherId == userId)
            .OrderBy(b => b.StartTime)
            .Select(b => new
            {
                b.Id,
                b.SkillListingId,
                SkillTitle = b.SkillListing.Title,
                TeacherId = b.SkillListing.TeacherId,
                TeacherName = b.SkillListing.Teacher.DisplayName,
                b.LearnerId,
                LearnerName = db.UserProfiles.Where(u => u.Id == b.LearnerId).Select(u => u.DisplayName).FirstOrDefault(),
                b.StartTime,
                b.EndTime,
                b.Status,
                b.CreditCost
            })
            .ToListAsync(ct);

        var listings = await db.SkillListings.AsNoTracking()
            .Where(l => l.TeacherId == userId)
            .Select(l => new { l.Id, l.Title, l.Description, l.CategoryId, l.IsActive })
            .ToListAsync(ct);

        return Ok(new { wallet, bookings, listings });
    }
}