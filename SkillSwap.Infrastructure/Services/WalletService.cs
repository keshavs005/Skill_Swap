using Microsoft.EntityFrameworkCore;
using SkillSwap.Application.DTOs;
using SkillSwap.Application.Interfaces;
using SkillSwap.Infrastructure.Data;

namespace SkillSwap.Infrastructure.Services;

public sealed class WalletService : IWalletService
{
    private readonly SkillSwapDbContext _context;

    public WalletService(SkillSwapDbContext context)
    {
        _context = context;
    }

    public async Task<WalletDto?> GetWalletAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.Wallets
            .AsNoTracking()
            .Where(w => w.UserProfileId == userId)
            .Select(w => new WalletDto(w.Id, w.UserProfileId, w.AvailableCredits, w.ReservedCredits))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CreditTransactionDto>> GetTransactionsAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.CreditTransactions
            .AsNoTracking()
            .Where(t => t.FromWallet!.UserProfileId == userId || t.ToWallet!.UserProfileId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new CreditTransactionDto(t.Id, t.BookingId, t.FromWalletId, t.ToWalletId, t.Amount, t.TransactionType, t.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
