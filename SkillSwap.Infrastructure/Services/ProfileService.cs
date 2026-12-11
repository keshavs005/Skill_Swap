using Microsoft.EntityFrameworkCore;
using SkillSwap.Application.DTOs;
using SkillSwap.Application.Interfaces;
using SkillSwap.Infrastructure.Data;

namespace SkillSwap.Infrastructure.Services;

public sealed class ProfileService : IProfileService
{
    private readonly SkillSwapDbContext _context;

    public ProfileService(SkillSwapDbContext context)
    {
        _context = context;
    }

    public async Task<ProfileDto?> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _context.UserProfiles
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
            return null;

        var listings = await _context.SkillListings
            .AsNoTracking()
            .Where(s => s.TeacherId == id)
            .OrderBy(s => s.Id)
            .Select(s => new SkillListItem(s.Id, s.Title, s.Description, s.Teacher.DisplayName, s.Category.Name))
            .ToListAsync(cancellationToken);

        // Returning a DTO (not the UserProfile entity) means there is no
        // UserProfile -> SkillListings -> Teacher -> UserProfile loop for the JSON serializer.
        return new ProfileDto(user.Id, user.DisplayName, user.Email, user.Bio, listings);
    }
}
