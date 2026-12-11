using SkillSwap.Application.DTOs;

namespace SkillSwap.Application.Interfaces;

public interface ISkillService
{
    Task<IReadOnlyList<SkillListItem>> SearchAsync(string? search, int? categoryId, CancellationToken cancellationToken = default);
    Task<SkillDetails?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(CreateSkillRequest request, CancellationToken cancellationToken = default);
}
