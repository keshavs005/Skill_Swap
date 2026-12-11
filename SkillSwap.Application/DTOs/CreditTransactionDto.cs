using SkillSwap.Domain.Enums;

namespace SkillSwap.Application.DTOs;

public sealed record CreditTransactionDto(int Id, int? BookingId, int? FromWalletId, int? ToWalletId, decimal Amount, CreditTransactionType TransactionType, DateTime CreatedAt);
