namespace SkillSwap.Web.Models;

public enum BookingStatus
{
    Pending,
    Confirmed,
    Rejected,
    Cancelled,
    AwaitingConfirmation,
    Completed
}

public sealed class DashboardBookingDto
{
    public int Id { get; set; }
    public int SkillListingId { get; set; }
    public string SkillTitle { get; set; } = "";
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = "";
    public int LearnerId { get; set; }
    public string? LearnerName { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public BookingStatus Status { get; set; }
    public decimal CreditCost { get; set; }

    public DateTime StartLocal => DateTime.SpecifyKind(StartTime, DateTimeKind.Utc).ToLocalTime();
    public DateTime EndLocal => DateTime.SpecifyKind(EndTime, DateTimeKind.Utc).ToLocalTime();
}

public sealed class DashboardDto
{
    public WalletDto? Wallet { get; set; }
    public List<DashboardBookingDto> Bookings { get; set; } = [];
}

public sealed class MyBookingsViewModel
{
    public required int UserId { get; init; }
    public required IReadOnlyList<DashboardBookingDto> Bookings { get; init; }
    public string? LoadError { get; init; }

    public IReadOnlyList<DashboardBookingDto> Learning => Bookings.Where(b => b.LearnerId == UserId).ToList();
    public IReadOnlyList<DashboardBookingDto> Teaching => Bookings.Where(b => b.TeacherId == UserId).ToList();
}

public sealed record BookingTableModel(string Heading, IReadOnlyList<DashboardBookingDto> Bookings, bool AsTeacher);