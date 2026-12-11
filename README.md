# SkillSwap

SkillSwap is a peer-to-peer learning platform for college students. Members teach what they know and learn from each other using **SkillCredits** instead of money: teaching a one-hour session earns one credit, and booking one costs one credit. Every member starts with three credits.

PROG36944 Advanced .NET Server-Side Technologies, final project.

## Architecture: Option A (MVC + Web API)

The MVC website never touches the database. It calls a separate ASP.NET Core Web API through a typed `HttpClient`, and the API uses a service layer and EF Core.

| Project | Responsibility | References |
|---|---|---|
| `SkillSwap.Domain` | Entities and enums. No dependencies. | none |
| `SkillSwap.Application` | DTOs, service and repository interfaces (`IBookingService`, `ISkillService`, `ICategoryService`, `IWalletService`, `IDashboardService`, `IProfileService`), `BookingService` (booking workflow rules), `BusinessRuleException` | Domain |
| `SkillSwap.Infrastructure` | `SkillSwapDbContext`, EF Core configuration, migrations, seed data, `EfSkillSwapRepository`, and the EF Core implementations of the skill, category, wallet, dashboard and profile services | Application, Domain |
| `SkillSwap.API` | REST controllers that only call service interfaces and return DTOs, dependency injection, central exception handling | Application, Infrastructure |
| `SkillSwap.Web` | MVC controllers and Razor views; `SkillSwapApiClient` (typed `HttpClient`) | none (calls the API over HTTP) |
| `SkillSwap.Tests` | xUnit unit tests for `BookingService` and one SQL Server concurrency integration test | Application, Domain, Infrastructure |
| `SkillSwap.ApiTests` | MSTest + Moq unit tests for the API controllers, and EF Core in-memory tests for `SkillService` | API, Application, Infrastructure |

Every API controller depends only on a service interface, and the API never returns EF Core entities. `SkillSwap.Web` has no project reference to Infrastructure, so there is no path from the website to the `DbContext`.

## Entities and relationships

| Entity | Purpose |
|---|---|
| `UserProfile` | A member (demo users Student 1 to Student 6) |
| `Wallet` | A member's available and reserved SkillCredits |
| `SkillCategory` | Programming, Music, Design, Languages, Academic, Wellness |
| `SkillListing` | A skill a member offers to teach |
| `Booking` | A learner's request for a one-hour session on a listing |
| `CreditTransaction` | An audit row for every credit movement (reservation, release, completed transfer) |
| `Review` | A learner's rating (1 to 5) and comment on a completed session |

Relationships (all enforced with foreign keys):
- `SkillCategory` 1 → many `SkillListing`
- `UserProfile` (teacher) 1 → many `SkillListing`
- `SkillListing` 1 → many `Booking`; `UserProfile` (learner) 1 → many `Booking`
- `UserProfile` 1 → 1 `Wallet`
- `Booking` 1 → many `CreditTransaction`; `Wallet` 1 → many `CreditTransaction` (from and to)
- `Booking` 1 → many `Review`

Database constraints: unique email per user, one wallet per user, one review per booking per reviewer, and a unique index on `CreditTransaction (BookingId, TransactionType)` so a booking can never be reserved, released or transferred twice. `Wallet.RowVersion` provides optimistic concurrency.

## Workflows

1. **Request and approve a session.** A learner finds a listing and requests a time. The teacher accepts or rejects it. On acceptance the API checks the learner's credits and both members' schedules, then moves one credit from *available* to *reserved* and records a `Reservation` transaction.
2. **Deliver and complete a session.** The teacher marks the session delivered, and the learner confirms completion. The reserved credit moves to the teacher's wallet and a `CompletedTransfer` transaction is recorded. The learner can then leave a review.
3. **Cancel a session.** Either participant can cancel a future pending or confirmed booking. A reserved credit is returned to the learner with a `Release` transaction.

Booking status flow: `Pending` → `Confirmed` → `AwaitingConfirmation` → `Completed`, or `Pending` → `Rejected`, or `Pending`/`Confirmed` → `Cancelled`.

## Server-side business rules

Booking rules are enforced in `BookingService` (Application layer) and listing rules in `SkillService`. A broken rule returns **HTTP 400** with a clear message, which the MVC site shows to the user.

| Rule | Message |
|---|---|
| A member cannot book their own listing | "You cannot book your own skill." |
| A booking must be in the future | "Booking time must be in the future." |
| No overlapping confirmed sessions for the teacher or the learner | "The selected time conflicts with another confirmed session." |
| The learner must have an available credit when the teacher accepts | "The learner does not have enough available SkillCredits." |
| Only the listing's teacher can accept, reject or mark delivered | "Only the listing teacher can perform this action." |
| Only the learner can confirm completion, and only once | "Booking must be AwaitingConfirmation." |
| Only the learner of a completed booking can review it, once, with a rating from 1 to 5 | "Reviews are only allowed for completed sessions by the learner." |
| A new listing needs a title and description, an existing teacher and category, and no duplicate active title for the same teacher | e.g. "The selected category does not exist.", "You already have an active listing with this title." |

If two requests change the same wallet at the same time, the second fails the `RowVersion` check and the API returns **HTTP 409** ("Refresh and try again").

## Setup and run

Requirements: .NET 10 SDK, SQL Server LocalDB (installed with Visual Studio), and optionally the EF Core tool (`dotnet tool install --global dotnet-ef --version 10.0.15`).

1. Clone the repository and open `SkillSwap.slnx`, or use a terminal in the solution folder.
2. The API connection string is `ConnectionStrings:SkillSwapConnection` in `SkillSwap.API/appsettings.json` and points to `(localdb)\mssqllocaldb`, database `SkillSwapDb`. Change it there if you use another SQL Server. It uses Windows authentication, so it contains no passwords.
3. Start the API. It applies all migrations and seed data automatically on startup:
   ```powershell
   dotnet run --project SkillSwap.API
   ```
   The API listens on `http://localhost:5027`. Swagger UI is at `http://localhost:5027/swagger`, and it opens automatically when you run the API from Visual Studio.
4. In a second terminal, start the website:
   ```powershell
   dotnet run --project SkillSwap.Web
   ```
   Open `http://localhost:5255`. The website reads the API address from `Api:BaseUrl` in `SkillSwap.Web/appsettings.Development.json`.
5. Use the demo user picker at the top of the site to act as Student 1 to Student 6.

Seed data: 6 users, 6 categories, 12 listings and 6 wallets with 3 credits each.

**Demo data:** with the API running, open `SkillSwap.API/SkillSwap.API.http` in Visual Studio and send the requests from top to bottom. They create seven bookings in every status (two completed, one each of awaiting confirmation, confirmed, pending, cancelled and rejected), a review, and two deliberately rejected requests. On a fresh database the booking ids are 1 to 7. Start times must be in the future, so move the dates forward if needed.

## Tests

```powershell
dotnet test
```
Or use **Test → Test Explorer → Run All** in Visual Studio. No test needs the API to be running.

**`SkillSwap.ApiTests`** (MSTest + Moq, 12 test methods, 17 runs including data rows):
- **Controller tests** mock the service interface with Moq (`Mock<ISkillService>`, `Mock<IWalletService>`): search returns Ok with all skills; a valid id returns Ok with the matching skill (data-driven); invalid ids 999, 0 and −1 return NotFound (data-driven); creating a listing returns CreatedAtAction and calls the service exactly once (`Verify`); a known wallet returns Ok, an unknown one NotFound, and transactions return Ok.
- **`SkillService` tests** use a fresh EF Core in-memory database with the seed data for each test: a valid listing is saved; an unknown category, a duplicate active title and a blank title (data-driven) each throw `BusinessRuleException`, and nothing is saved.

**`SkillSwap.Tests`** (xUnit, 13 tests):
- **12 unit tests** for `BookingService`, using a fake repository so no database is needed. They cover: a valid booking, self-booking rejected, overlapping session rejected, insufficient credits rejected, acceptance records one reservation, completion transfers exactly one credit, completing twice rejected, cancellation releases the reserved credit, and the review rules (non-participant, before completion, invalid rating, valid review).
- **1 integration test** (`BookingConcurrencyIntegrationTests`) that creates a temporary LocalDB database, runs two acceptances against a wallet with one credit at the same time, and checks that only one succeeds. It needs LocalDB and deletes its database afterwards.

## Reports

Three SSRS reports built in Microsoft Report Builder, in the `Reports` folder. Each `.rdl` has a matching `.sql` file with its query.

| Report | Business question | Filters and grouping |
|---|---|---|
| `BookingsByStatus.rdl` | Where are our bookings in the workflow? | Date range and a multi-value Status dropdown (`IN (@Status)`); grouped by status with a count per group |
| `SkillPopularity.rdl` | Which skills and categories are most requested? | Date range and a multi-value Category dropdown filled from the database; grouped by category with subtotals, a grand total and drilldown (click a category to show its skills) |
| `SkillCreditEconomy.rdl` | Who earns and who spends SkillCredits? | Date range; summary boxes (credits transferred, on hold, in system); net credits highlighted red or green; a check that credits earned equal credits spent |

To run them: install Microsoft Report Builder, open the `.rdl` file, and click **Run**. Run the demo data script first, so the reports have bookings and transactions to show. Each report connects to `(localdb)\MSSQLLocalDB`, database `SkillSwapDb`, with Windows authentication. Dates are stored in UTC, so the default end date is tomorrow to include today's activity.

## Known limitations

- **No authentication.** The demo user picker and the user id sent to the API are for classroom demonstration only. A production version would use ASP.NET Core Identity with claims-based ownership checks.

## Team contributions

| Member | Contributions |
|---|---|
| Keshav | Solution structure and layered architecture; Swagger UI; domain entities and EF Core model; initial migration and seed data; `BookingService` workflows and business rules; API controllers and exception handling; credit transaction persistence fix and unique index; concurrency hardening (`RowVersion`, HTTP 409) and the concurrency integration test |
| Harkirat | MVC client: demo user picker, skill browsing and booking request, My Bookings (accept, reject, cancel, deliver, confirm), wallet with transaction history, create listing, reviews; review-rule unit tests; API error messages shown in the UI |
| Karanveer | Restored the missing `CreditTransactionUniqueness` migration file; fixed the seed listing categories (`FixListingCategories` migration); demo data script (`SkillSwap.API.http`); the three SSRS reports and their SQL datasets; the `SkillSwap.ApiTests` MSTest + Moq project; this README; removed the placeholder test |
| Arshdeep | Service layer for skills, categories, wallets, dashboard and profiles; DTOs so the API never returns EF entities; server-side validation for creating listings; removed template code |

## AI assistance acknowledgement

AI assistance was used for scaffolding, implementation suggestions, report definitions and documentation. The project team remains responsible for reviewing, testing, securing and presenting the final code.
