namespace SkillSwap.Application.DTOs;

public sealed record ProfileDto(int Id, string DisplayName, string Email, string? Bio, IReadOnlyList<SkillListItem> Listings);
