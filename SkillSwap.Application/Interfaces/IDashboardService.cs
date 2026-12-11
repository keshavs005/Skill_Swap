using SkillSwap.Application.DTOs;

namespace SkillSwap.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(int userId, CancellationToken cancellationToken = default);
}
