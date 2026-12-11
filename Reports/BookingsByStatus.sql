SELECT b.Id AS BookingId, s.Title AS Skill, t.DisplayName AS Teacher, l.DisplayName AS Learner,
       b.StartTime, b.CreatedAt,
       CASE b.Status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Confirmed' WHEN 2 THEN 'Rejected'
                     WHEN 3 THEN 'Cancelled' WHEN 4 THEN 'AwaitingConfirmation' WHEN 5 THEN 'Completed' END AS StatusName
FROM Bookings b
JOIN SkillListings s ON s.Id = b.SkillListingId
JOIN UserProfiles t ON t.Id = s.TeacherId
JOIN UserProfiles l ON l.Id = b.LearnerId
WHERE b.CreatedAt >= @StartDate AND b.CreatedAt < DATEADD(day, 1, @EndDate)
  AND (@Status = -1 OR b.Status = @Status)
ORDER BY StatusName, b.StartTime;