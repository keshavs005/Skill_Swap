using Microsoft.EntityFrameworkCore;
using SkillSwap.Application.DTOs;
using SkillSwap.Application.Exceptions;
using SkillSwap.Application.Interfaces;
using SkillSwap.Domain.Entities;
using SkillSwap.Infrastructure.Data;

namespace SkillSwap.Infrastructure.Services;

public sealed class SkillService : ISkillService
{
    private const int MaxTitleLength = 200;
    private const int MaxDescriptionLength = 2000;

    private readonly SkillSwapDbContext _context;

    public SkillService(SkillSwapDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<SkillListItem>> SearchAsync(string? search, int? categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.SkillListings
            .AsNoTracking()
            .Where(s => s.IsActive
                && (categoryId == null || s.CategoryId == categoryId)
                && (string.IsNullOrWhiteSpace(search) || s.Title.Contains(search) || s.Description.Contains(search)))
            .Select(s => new SkillListItem(s.Id, s.Title, s.Description, s.Teacher.DisplayName, s.Category.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<SkillDetails?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.SkillListings
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SkillDetails(s.Id, s.Title, s.Description, s.TeacherId, s.Teacher.DisplayName, s.Category.Name))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CreateAsync(CreateSkillRequest request, CancellationToken cancellationToken = default)
    {
        var title = request.Title?.Trim() ?? string.Empty;
        var description = request.Description?.Trim() ?? string.Empty;

        if (title.Length == 0)
            throw new BusinessRuleException("Title is required.");
        if (title.Length > MaxTitleLength)
            throw new BusinessRuleException($"Title must be {MaxTitleLength} characters or fewer.");
        if (description.Length == 0)
            throw new BusinessRuleException("Description is required.");
        if (description.Length > MaxDescriptionLength)
            throw new BusinessRuleException($"Description must be {MaxDescriptionLength} characters or fewer.");

        var teacherExists = await _context.UserProfiles.AnyAsync(u => u.Id == request.TeacherId, cancellationToken);
        if (!teacherExists)
            throw new BusinessRuleException("The teacher was not found.");

        var categoryExists = await _context.SkillCategories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken);
        if (!categoryExists)
            throw new BusinessRuleException("The selected category does not exist.");

        var duplicateTitle = await _context.SkillListings.AnyAsync(
            s => s.TeacherId == request.TeacherId && s.IsActive && s.Title == title,
            cancellationToken);
        if (duplicateTitle)
            throw new BusinessRuleException("You already have an active listing with this title.");

        var listing = new SkillListing
        {
            TeacherId = request.TeacherId,
            CategoryId = request.CategoryId,
            Title = title,
            Description = description
        };

        _context.SkillListings.Add(listing);
        await _context.SaveChangesAsync(cancellationToken);
        return listing.Id;
    }
}
