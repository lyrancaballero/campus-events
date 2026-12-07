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
Publish only after testing; record commit, archive SHA-256, migration review and approved host settings. Set Production and protected connection configuration on the host. See [traceability](docs/Project1-Traceability.md), [readiness](docs/Production-Readiness.md), [deployment SOP](docs/Operations-SOP.md), and [recovery and incident response](docs/Recovery-and-Incident-Response.md). Lesson 10 manual and hybrid cloud deployments succeeded; see the current evidence and outstanding controls in the linked documents.

## Live course deployment — 2026-12-07
- Live URL: https://cems-lyran-hxb2cehhb4adbkdc.belgiumcentral-01.azurewebsites.net
- Source revision: `17c49f2e07167d4ccff2ef01f62789399c3d688b` (PR #2 merge into main); [successful CI/CD run](https://github.com/lyrancaballero/campus-events/actions/runs/47915151918).
- Windows 2025 CI runner, .NET 10, SQL Server LocalDB disposable databases; TRX counters: 88 total, 88 executed, 88 passed, 0 failed. Deployment ran after CI and SHA-256 verification.
- CI Release ZIP SHA-256: `503FCA627D2784CC63549DB8E9FDFDCCDD611D50149F25A967A84FD06B23B2A7`; independently matched by the student's local Get-FileHash check. Both downloaded artifacts archived outside Git under `CEMS-Release/Lesson10-Evidence`.
- Manual ZIP deployment succeeded 2026-12-07 03:53 UTC (December 6 in Puerto Rico); manual package digest is recorded in Lesson 09 evidence. Automated deployment succeeded December 7 after correcting OIDC subject mismatch. Manual artifact-to-exact-commit provenance was not established; CI artifact provenance is recorded above.

The application remains available for grading. No credentials are included. Production uses a separate restricted SQL user and Development seed data remains disabled. Full acceptance is not claimed; see readiness and traceability.
