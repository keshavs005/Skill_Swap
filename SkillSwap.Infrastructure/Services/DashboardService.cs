using Microsoft.EntityFrameworkCore;
using SkillSwap.Application.DTOs;
using SkillSwap.Application.Interfaces;
using SkillSwap.Infrastructure.Data;

namespace SkillSwap.Infrastructure.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly SkillSwapDbContext _context;

    public DashboardService(SkillSwapDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetAsync(int userId, CancellationToken cancellationToken = default)
    {
        var wallet = await _context.Wallets
            .AsNoTracking()
            .Where(w => w.UserProfileId == userId)
            .Select(w => new WalletDto(w.Id, w.UserProfileId, w.AvailableCredits, w.ReservedCredits))
            .SingleOrDefaultAsync(cancellationToken);

        // Bookings where this user is either the learner or the teacher of the listing.
        var bookings = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.LearnerId == userId || b.SkillListing.TeacherId == userId)
            .OrderBy(b => b.StartTime)
            .Select(b => new DashboardBookingDto(
                b.Id,
                b.SkillListingId,
                b.SkillListing.Title,
                b.SkillListing.TeacherId,
                b.SkillListing.Teacher.DisplayName,
                b.LearnerId,
                b.Learner.DisplayName,
                b.StartTime,
                b.EndTime,
                b.Status,
                b.CreditCost))
            .ToListAsync(cancellationToken);

        var listings = await _context.SkillListings
            .AsNoTracking()
            .Where(l => l.TeacherId == userId)
            .Select(l => new DashboardListingDto(l.Id, l.Title, l.Description, l.CategoryId, l.IsActive))
            .ToListAsync(cancellationToken);

        return new DashboardDto(wallet, bookings, listings);
    }
}
