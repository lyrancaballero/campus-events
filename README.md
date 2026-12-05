# Campus Events Management System (CEMS)

ASP.NET Core MVC/Razor, Identity, EF Core SQL Server, project-owned CSS and xUnit.

## Layout and prerequisites
- `CampusEvents.slnx`, `src/CampusEvents/`, `tests/CampusEvents.Tests/`, `docs/`.
- Observed SDK 10.0.404, target net10.0, ASP.NET Core runtime 10.0.15, EF Core tools and provider 10.0.13. SQL Server LocalDB (MSSQLLocalDB); exact engine version pending `SELECT @@VERSION`.
- This repository retains .NET 10 rather than the lesson's net11.0 example.

## Development configuration
From the repository root, restore tools and dependencies. Initialize user secrets if necessary. Replace placeholder values locally; never commit actual credentials.

```powershell
dotnet tool restore
dotnet restore .\CampusEvents.slnx
dotnet user-secrets init --project src/CampusEvents
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True;TrustServerCertificate=True" --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Email" "<development organizer email>" --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Password" "<development password>" --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Email" "<development administrator email>" --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Password" "<development password>" --project src/CampusEvents
```

Confirm the isolated Development SQL target and migration history before updating. Never use these commands against production without review.

```powershell
dotnet ef migrations list -p src/CampusEvents -s src/CampusEvents -- --environment Development
dotnet ef database update -p src/CampusEvents -s src/CampusEvents -- --environment Development
dotnet run --project src/CampusEvents --launch-profile https
```

Stop with Ctrl+C. Run `dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj`. Tests use disposable GUID-named databases; optional `CEMS_TEST_SQLSERVER` must point to an approved test server's master database, never the live database.

## Workflows and verification
Participant accounts register and sign in; Organizer and Administrator privileges are assigned through protected workflows. Public catalog supports filters and 10/25/50 paging. Organizer manages owned Events and rosters. Participant registers and cancels before start. Administrator manages roles, Events and Categories. Verify role boundaries, antiforgery, error responses, keyboard navigation, two browsers and mobile/laptop widths. Final-seat checks: run competing requests for one remaining seat and assert exactly one persisted registration; in a disposable SQL database hold an Event lock, submit a competing request, commit the first write, and verify the second rechecks capacity. Do not use live data.

## Release and operations
Publish only after testing; record commit, archive SHA-256, migration review and approved host settings. Set Production and protected connection configuration on the host. See [traceability](docs/Project1-Traceability.md), [readiness](docs/Production-Readiness.md), [deployment SOP](docs/Operations-SOP.md), and [recovery and incident response](docs/Recovery-and-Incident-Response.md). Lesson 10 live deployment remains pending.
