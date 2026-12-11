-- Most-requested skills by category. Bind @StartDate and @EndDate in Report Builder.
-- Bookings.CreatedAt is stored in UTC.
SELECT c.Name AS Category,
       s.Title AS Skill,
       COUNT(DISTINCT s.Id) AS Listings,
       COUNT(b.Id) AS Requests,
       SUM(CASE WHEN b.Status = 5 THEN 1 ELSE 0 END) AS Completed
FROM SkillCategories c
JOIN SkillListings s ON s.CategoryId = c.Id
LEFT JOIN Bookings b ON b.SkillListingId = s.Id
     AND b.CreatedAt >= @StartDate AND b.CreatedAt < DATEADD(day, 1, @EndDate)
GROUP BY c.Name, s.Title
ORDER BY Requests DESC, c.Name, s.Title;
