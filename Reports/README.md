# SkillSwap reports

Three SSRS reports built for Microsoft Report Builder. Each `.rdl` file has a matching `.sql` file with its dataset query.

| Report | Business question | Parameters and features |
|---|---|---|
| `BookingsByStatus.rdl` | Where are our bookings in the workflow? | Start Date, End Date, multi-value Status (`IN (@Status)`); grouped by status with a count per group |
| `SkillPopularity.rdl` | Which skills and categories are most requested? | Start Date, End Date, multi-value Category filled from the `Categories` dataset (`IN (@CategoryId)`); category subtotals, grand total, drilldown |
| `SkillCreditEconomy.rdl` | Who earns and who spends SkillCredits? | Start Date, End Date; summary boxes, net credits highlighted with `IIF`, check that credits earned equal credits spent |

## How to run

1. Start the API once (`dotnet run --project SkillSwap.API`) so the `SkillSwapDb` database exists, then create demo data with `SkillSwap.API/SkillSwap.API.http` (or in Swagger).
2. Open a `.rdl` file in Microsoft Report Builder and click **Run**.
3. Each report connects to `(localdb)\MSSQLLocalDB`, database `SkillSwapDb`, with Windows authentication. If your SQL Server is different, change the data source under **Report Data → Data Sources**.
4. Dates are stored in UTC, so the End Date defaults to tomorrow to include today's activity.
