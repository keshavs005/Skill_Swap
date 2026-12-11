namespace SkillSwap.Application.DTOs;

public sealed record DashboardDto(WalletDto? Wallet, IReadOnlyList<DashboardBookingDto> Bookings, IReadOnlyList<DashboardListingDto> Listings);
