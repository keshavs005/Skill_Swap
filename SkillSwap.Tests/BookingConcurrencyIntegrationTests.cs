using Microsoft.EntityFrameworkCore;
using SkillSwap.Application.Interfaces;
using SkillSwap.Application.Services;
using SkillSwap.Domain.Entities;
using SkillSwap.Infrastructure.Data;
using Xunit;

namespace SkillSwap.Tests;

public sealed class BookingConcurrencyIntegrationTests
{
    [Fact]
    public async Task ConcurrentAcceptanceOfOneAvailableCreditAllowsOnlyOneReservation()
    {
        var databaseName = $"SkillSwapConcurrency_{Guid.NewGuid():N}";
        var connectionString = $"Server=(localdb)\\mssqllocaldb;Database={databaseName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        var options = new DbContextOptionsBuilder<SkillSwapDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        try
        {
            await using (var setupContext = new SkillSwapDbContext(options))
            {
                await setupContext.Database.MigrateAsync();
                var wallet = await setupContext.Wallets.SingleAsync(x => x.UserProfileId == 1);
                wallet.AvailableCredits = 1m;
                wallet.ReservedCredits = 0m;

                var firstBooking = CreateBooking(1, DateTime.UtcNow.AddDays(20));
                var secondBooking = CreateBooking(1, DateTime.UtcNow.AddDays(21));
                setupContext.Bookings.AddRange(firstBooking, secondBooking);
                await setupContext.SaveChangesAsync();
            }

            using var walletReadBarrier = new Barrier(2);
            var results = await Task.WhenAll(
                AcceptAsync(options, walletReadBarrier, 1, 2),
                AcceptAsync(options, walletReadBarrier, 2, 2));

            Assert.Equal(1, results.Count(x => x == AcceptanceResult.Succeeded));
            Assert.Equal(1, results.Count(x => x == AcceptanceResult.ConcurrencyConflict));

            await using var verificationContext = new SkillSwapDbContext(options);
            var walletAfter = await verificationContext.Wallets.SingleAsync(x => x.UserProfileId == 1);
            var bookings = await verificationContext.Bookings
                .Where(x => x.LearnerId == 1 && x.StartTime >= DateTime.UtcNow.AddDays(19))
                .ToListAsync();
            var transactions = await verificationContext.CreditTransactions
                .Where(x => x.BookingId != null && bookings.Select(b => b.Id).Contains(x.BookingId.Value))
                .ToListAsync();

            Assert.Equal(0m, walletAfter.AvailableCredits);
            Assert.Equal(1m, walletAfter.ReservedCredits);
            Assert.Single(bookings, x => x.Status == Domain.Enums.BookingStatus.Confirmed);
            Assert.Single(transactions, x => x.TransactionType == Domain.Enums.CreditTransactionType.Reservation);
        }
        finally
        {
            await using var cleanupContext = new SkillSwapDbContext(options);
            await cleanupContext.Database.EnsureDeletedAsync();
        }
    }

    private static Booking CreateBooking(int learnerId, DateTime startTime) => new()
    {
        SkillListingId = 1,
        LearnerId = learnerId,
        StartTime = startTime,
        EndTime = startTime.AddHours(1),
        CreditCost = 1m
    };

    private static async Task<AcceptanceResult> AcceptAsync(
        DbContextOptions<SkillSwapDbContext> options,
        Barrier walletReadBarrier,
        int bookingId,
        int teacherId)
    {
        await using var context = new SkillSwapDbContext(options);
        var repository = new CoordinatedRepository(new EfSkillSwapRepository(context), walletReadBarrier);
        var service = new BookingService(repository);

        try
        {
            await service.AcceptAsync(bookingId, teacherId);
            return AcceptanceResult.Succeeded;
        }
        catch (DbUpdateConcurrencyException)
        {
            return AcceptanceResult.ConcurrencyConflict;
        }
    }

    private enum AcceptanceResult
    {
        Succeeded,
        ConcurrencyConflict
    }

    private sealed class CoordinatedRepository(ISkillSwapRepository inner, Barrier walletReadBarrier) : ISkillSwapRepository
    {
        public Task<SkillListing?> FindSkillAsync(int id, CancellationToken cancellationToken = default) => inner.FindSkillAsync(id, cancellationToken);
        public Task<IReadOnlyList<SkillListing>> SearchSkillsAsync(string? search, int? categoryId, CancellationToken cancellationToken = default) => inner.SearchSkillsAsync(search, categoryId, cancellationToken);
        public Task<Booking?> FindBookingAsync(int id, CancellationToken cancellationToken = default) => inner.FindBookingAsync(id, cancellationToken);
        public Task<IReadOnlyList<Booking>> GetBookingsForUserAsync(int userId, CancellationToken cancellationToken = default) => inner.GetBookingsForUserAsync(userId, cancellationToken);

        public async Task<Wallet?> FindWalletAsync(int userId, CancellationToken cancellationToken = default)
        {
            var wallet = await inner.FindWalletAsync(userId, cancellationToken);
            walletReadBarrier.SignalAndWait(cancellationToken);
            return wallet;
        }

        public Task<bool> HasScheduleConflictAsync(int userId, DateTime start, DateTime end, int? exceptBookingId = null, CancellationToken cancellationToken = default) => inner.HasScheduleConflictAsync(userId, start, end, exceptBookingId, cancellationToken);
        public Task<bool> HasReviewAsync(int bookingId, int reviewerId, CancellationToken cancellationToken = default) => inner.HasReviewAsync(bookingId, reviewerId, cancellationToken);
        public Task AddBookingAsync(Booking booking, CancellationToken cancellationToken = default) => inner.AddBookingAsync(booking, cancellationToken);
        public Task AddCreditTransactionAsync(CreditTransaction transaction, CancellationToken cancellationToken = default) => inner.AddCreditTransactionAsync(transaction, cancellationToken);
        public Task AddReviewAsync(Review review, CancellationToken cancellationToken = default) => inner.AddReviewAsync(review, cancellationToken);
        public Task SaveChangesAsync(CancellationToken cancellationToken = default) => inner.SaveChangesAsync(cancellationToken);
        public Task<IAsyncDisposable> BeginTransactionAsync(CancellationToken cancellationToken = default) => inner.BeginTransactionAsync(cancellationToken);
    }
}
