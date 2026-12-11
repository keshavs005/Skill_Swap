namespace SkillSwap.Application.DTOs;

public sealed record WalletDto(int Id, int UserProfileId, decimal AvailableCredits, decimal ReservedCredits);
