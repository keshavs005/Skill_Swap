namespace SkillSwap.Application.DTOs;

public sealed record DashboardListingDto(int Id, string Title, string Description, int CategoryId, bool IsActive);
