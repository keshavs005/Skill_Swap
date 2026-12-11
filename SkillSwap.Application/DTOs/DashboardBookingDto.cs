using SkillSwap.Domain.Enums;

namespace SkillSwap.Application.DTOs;

public sealed record DashboardBookingDto(int Id, int SkillListingId, string SkillTitle, int TeacherId, string TeacherName, int LearnerId, string? LearnerName, DateTime StartTime, DateTime EndTime, BookingStatus Status, decimal CreditCost);
