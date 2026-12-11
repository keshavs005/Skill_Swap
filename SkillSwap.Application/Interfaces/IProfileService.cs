using SkillSwap.Application.DTOs;

namespace SkillSwap.Application.Interfaces;

public interface IProfileService
{
    Task<ProfileDto?> GetAsync(int id, CancellationToken cancellationToken = default);
}
