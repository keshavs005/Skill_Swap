using SkillSwap.Application.DTOs;

namespace SkillSwap.Application.Interfaces;

public interface IWalletService
{
    Task<WalletDto?> GetWalletAsync(int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CreditTransactionDto>> GetTransactionsAsync(int userId, CancellationToken cancellationToken = default);
}
