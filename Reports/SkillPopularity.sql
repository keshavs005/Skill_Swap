-- Most-requested skills by category.
-- Parameters: @StartDate, @EndDate (Bookings.CreatedAt is stored in UTC)
--             @CategoryId (multi-value dropdown; SSRS rewrites IN (@CategoryId) to IN (1, 2, ...))
SELECT c.Name AS Category,
       s.Title AS Skill,
       COUNT(DISTINCT s.Id) AS Listings,
       COUNT(b.Id) AS Requests,
       SUM(CASE WHEN b.Status = 5 THEN 1 ELSE 0 END) AS Completed
FROM SkillCategories c
JOIN SkillListings s ON s.CategoryId = c.Id
LEFT JOIN Bookings b ON b.SkillListingId = s.Id
     AND b.CreatedAt >= @StartDate AND b.CreatedAt < DATEADD(day, 1, @EndDate)
WHERE c.Id IN (@CategoryId)
GROUP BY c.Name, s.Title
ORDER BY Requests DESC, c.Name, s.Title;
