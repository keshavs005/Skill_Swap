-- SkillCredits earned and spent by member. Bind @StartDate and @EndDate in Report Builder.
-- Only CompletedTransfer (TransactionType = 3) rows count as earned/spent;
-- Reservation (1) and Release (2) rows only move credits inside the learner's own wallet.
SELECT u.DisplayName AS Member,
       w.AvailableCredits,
       w.ReservedCredits,
       ISNULL(SUM(CASE WHEN t.TransactionType = 3 AND t.ToWalletId = w.Id THEN t.Amount END), 0) AS CreditsEarned,
       ISNULL(SUM(CASE WHEN t.TransactionType = 3 AND t.FromWalletId = w.Id THEN t.Amount END), 0) AS CreditsSpent
FROM UserProfiles u
JOIN Wallets w ON w.UserProfileId = u.Id
LEFT JOIN CreditTransactions t ON (t.FromWalletId = w.Id OR t.ToWalletId = w.Id)
     AND t.CreatedAt >= @StartDate AND t.CreatedAt < DATEADD(day, 1, @EndDate)
GROUP BY u.DisplayName, w.AvailableCredits, w.ReservedCredits
ORDER BY CreditsEarned DESC, u.DisplayName;
