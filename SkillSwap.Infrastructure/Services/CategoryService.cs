using Microsoft.EntityFrameworkCore;
using SkillSwap.Application.DTOs;
using SkillSwap.Application.Interfaces;
using SkillSwap.Infrastructure.Data;

namespace SkillSwap.Infrastructure.Services;

public sealed class CategoryService : ICategoryService
{
    private readonly SkillSwapDbContext _context;

    public CategoryService(SkillSwapDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SkillCategories
            .AsNoTracking()
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .ToListAsync(cancellationToken);
    }
}
