# CEMS Lesson 4 — Working Traceability Evidence

Date: 2026-12-04

Branch / commit: `lesson-04` / pending checkpoint commit (record final SHA with `git rev-parse HEAD` after commit).

Application / test target: `net10.0`

Database environment: Development SQL Server LocalDB (`CampusEventsDb`); isolated SQL Server databases for automated tests in Testing environment.

Automated results: 25 reported total / 25 executed / 25 passed / 0 failed / 0 skipped. Final duration: 102.5 seconds. Includes 17 inherited catalog cases and 8 authentication HTTP cases.

Manual observations: local browser, December 4, 2026; HTTPS on localhost:7153. Browser product/version not recorded. Browser outcomes below reflect observed screenshots and student-reported checks.

| SRS reference | Implementation | Check | Result |
| --- | --- | --- | --- |
| UC-002, FR-ACC-001–002 | Register action and Identity store | Registration and duplicate email | Passed: ordinary account registered; duplicate registration HTTP test passed. Full manual registration boundary matrix pending. |
| FR-ACC-003–004 | Login and SignInManager | Valid and invalid credentials | Passed: all three classroom accounts authenticated; generic invalid-credential automated test passed; manual invalid and valid login checks passed. |
| FR-ACC-005, NFR-SEC-003 | Logout POST | Logout and CSRF protection | Passed: browser logout and subsequent protected-access rejection; automated missing-token and valid logout checks passed. Other tokenless POST scenarios not separately verified. |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | Protected endpoints | Anonymous and role access | Passed: anonymous challenge; all three authenticated accounts accessed Participant Area and displayed their identity. Ordinary Participant denied Organizer-only test endpoint; Organizer allowed. Role probe is test-only. |
| FR-ACC-007 | Local return URL processing | Local and external return URL | Passed: local challenge/return flow observed; external return URL automated test passed. Separate manual external URL scenario not recorded. |
| NFR-SEC-001–002 | Identity configuration and roles | Migration and protected access | Passed for Development migration and tested role boundaries. Independent populated disposable-copy upgrade pending. |
| NFR-SEC-004–005 | Secrets and safe error responses | Source review and UI errors | Partial: Development credentials configured using User Secrets; generic login feedback verified; final staged secret review and full safe-error inspection pending. |
| AC-002, AC-010 | Account and regression suites | HTTP, database and browser checks | Passed executed scenarios: 25/25 automated cases and 8/8 combined browser checks; remaining scenarios listed below. |

## Migration upgrade

Applied migration `20261204051437_AddIdentityAuthentication` to the existing Development database. Before and after migration: one existing user, six Events and three Categories; original Event IDs 1–6 retained their `OrganizerId` value `seed-organizer-001`. The original primary/foreign-key relationships and Event check constraints were retained. Identity schema and indexes were added. Existing Organizer was provisioned with a password hash, security stamp, normalized identity and Organizer membership without changing its ID or Event ownership.

After account provisioning and repeated application startups, read-only counts were:

| Record | Expected | Observed |
| --- | ---: | ---: |
| Users | 3 | 3 |
| Roles | 2 | 2 |
| User-role assignments | 2 | 2 |
| Events | 6 | 6 |
| Categories | 3 | 3 |

Administrator and Organizer memberships were verified in SQL; ordinary Participant had no elevated role. Stable counts provide evidence against duplicate seed records, but do not independently prove password-hash preservation or all initializer conflict behavior.

## Executed commands and evidence

- `dotnet build`: successful.
- `dotnet test --no-build --logger "console;verbosity=normal"`: 25 passed, 0 failed, 0 skipped (99.5 seconds).
- Final `dotnet test --no-build`: 25 passed, 0 failed, 0 skipped (102.5 seconds).
- `dotnet dev-certs https --trust` and `dotnet dev-certs https --check --trust`: trusted Development certificate confirmed.
- `dotnet run --project src/CampusEvents --launch-profile https`: successful Development startup with HTTPS and HTTP listeners.
- `git diff --check`: no errors reported at initial inspection; final staged inspection pending.

## Manual verification

Student-reported passed checks: anonymous access rejection, invalid credentials, valid credentials, protected page, logout, public catalog (search, filtering and Details), keyboard focus, and HTTPS without certificate warning. The independent identity-display refinement was verified for Participant, Organizer and Administrator. Earlier HTTP checks were preliminary; the combined browser checks used HTTPS.

## Outstanding verification / limitations

- Separate populated disposable-database migration upgrade and legacy-email conflict scenario were not executed.
- Full initializer resilience checks beyond repeated-startup counts (including explicit password preservation comparison) not recorded.
- Detailed manual registration validation, duplicate registration, both distinct invalid-credential cases, external return, AccessDenied content/status, and full Network inspector evidence not individually recorded. Some corresponding behaviors are covered by automated tests.
- Full catalog scenario matrix (including every page-size and multi-page boundary), responsive mobile/laptop checks and complete accessibility/error inspection not separately recorded in this lesson. Basic catalog and keyboard-focus checks passed; inherited catalog regression suite passed.
- Final staged source/secret inspection and Git commit/push remain to be performed. No credentials or authentication cookies are included in this record.

Implementation checkpoint is supported by the executed checks; outstanding scenarios are not represented as passed.
