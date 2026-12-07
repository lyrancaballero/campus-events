# Project 1 Traceability

> Current status: see the December 7 reconciliation at the end. The original matrix and December 5 evidence below are a historical baseline, not current status.

## Evidence baseline
Preserve all existing per-lesson evidence files. Lesson 07: 71 passed; supplemental checks deferred. Lesson 08: 86 passed, 0 failed/skipped (359 seconds), commit 142e3b3, category migration applied and admin pages observed. Lesson 09: build succeeded 10.2 seconds; dependency audit both projects including transitive dependencies clean as of 2026-12-05. Cumulative Debug and Release tests passed (88 each); local Release published. Matrix below retains the professor's working template; see the appended evidence for the new execution. Source paths adapted to CampusEvents.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-001`, `FR-SRH-001`–`FR-SRH-009`, `AC-001` | Public `EventsController`, `EventSearchViewModel`, Index/Details Razor, SQL query | Catalog automated tests passed in both configurations; manual/deployed checks pending | PARTIAL | Reconcile existing observed tests and live browse evidence; do not replace paging with fixed ten rows. |
| `UC-002`, `FR-ACC-001`–`FR-ACC-007`, `AC-002` | Identity controllers, login/registration/Logout, cookie configuration | Identity HTTP tests passed; deployed login pending | PARTIAL | Use generic invalid-login messages and local return behavior. |
| `UC-005`, `FR-EVT-001`–`FR-EVT-011`, `BR-EVT-001`–`BR-EVT-010`, `AC-003` | Event forms, owner-scoped actions, lifecycle transitions | Lifecycle HTTP tests passed; final local browser scenarios pending; deployment deferred to Lesson 10 | PARTIAL | Preserve eligible Edit, Publish, Cancel, Draft delete, and time rules. |
| `UC-003`, `UC-004`, `FR-REG-001`–`FR-REG-008`, `AC-004` | Registration service/controller, My Registrations | Service/HTTP tests passed; final refresh and live test pending | PARTIAL | Includes duplicate, status, start-time, and cancellation refusal. |
| `BR-REG-002`–`BR-REG-004`, `BR-EVT-009`, `BR-CAT-001`–`BR-CAT-002`, `AC-005` | SQL Server constraints, Registration transaction, Category migration and guard | Relational tests passed in both configurations | PARTIAL | Record separate forced-contention evidence if performed. |
| `UC-006`, `FR-REG-009`, `FR-REG-010`, `AC-006` | Organizer Registration view and authorized Event-first query | Owner/foreign/dual-role HTTP test passed; final browser checks pending | PARTIAL | Explicit SRS dual-role exception. |
| `UC-007`, `UC-008`, `FR-ADM-001`–`FR-ADM-007`, `AC-007` | Administrator Events, user-role, and Category modules | Administrator automated tests passed; final manual checks pending; deployed checks deferred to Lesson 10 | PARTIAL | Confirm case-insensitive uniqueness, role refresh, owner retained. |
| `NFR-REL-001`, `AC-008` | EF Core persisted state and migration history | Refresh/restart or approved redeploy persistence: NOT EXECUTED | PARTIAL | Record the database-backed result across refresh or approved restart. |
| SRS §11, `NFR-SEC-005`, `AC-009` | Controlled form/business/authorization responses; shared Error view/handler | Inherited negative tests passed; non-Development fault check pending | PARTIAL | Separate expected refusals from unexpected exceptions. |
| `AC-010` | `tests/CampusEvents.Tests/` cumulative critical tests | 88 discovered and passed in Debug and Release; zero failures/skips | VERIFIED LOCALLY | Includes capacity and authorization-sensitive cases. |
| `NFR-SEC-001` | Role and owner guards on protected endpoints | Role/owner HTTP tests passed; final browser verification pending | PARTIAL | Enforce server role and ownership checks on every protected route. |
| `NFR-SEC-002` | ASP.NET Core Identity password handling | Authentication tests passed; final configuration review pending | PARTIAL | No plaintext password persistence. |
| `NFR-SEC-003` | Anti-forgery form/tag-helper validation | Existing missing-token tests passed; complete form audit pending | PARTIAL | Check *all* applicable state-changing forms. |
| `NFR-SEC-004` | User secrets, ignored local configuration, host-provided production settings | Repository and deployment secret review: NOT EXECUTED | PARTIAL | No credential values in source control/evidence. |
| `NFR-PER-001` | Normal public browse/Details routes | Approved dataset up to 500 Events/2,000 Registrations; elapsed measurements: NOT EXECUTED | PARTIAL | Approximately two seconds under specified single-user conditions. |
| `NFR-PER-002` | Database-composed filtered/paged public query | Query review and SQL/HTTP observation: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Page size 10/25/50, filtering before materialization. |
| `NFR-USA-001`–`NFR-USA-004` | Role navigation, validation and operation feedback, confirmation forms | Actor/browser task matrix: NOT EXECUTED | PARTIAL | Observe actual usability and clear feedback. |
| `NFR-ACC-001`–`NFR-ACC-003` | Semantic Razor labels/headings and paging controls | Markup + keyboard focus/operation checks: NOT EXECUTED | PARTIAL | Include public page state and keyboard pagination. |
| `NFR-REL-002`, `NFR-REL-003` | Validation/authorization guards and transactional capacity | Existing negative and final-seat tests passed; extended concurrency pending | PARTIAL | Rejected changes must be atomic; count must not exceed capacity. |
| `NFR-COM-001`, `NFR-COM-002` | Razor responsive pages and project-owned CSS | Two browsers and mobile/laptop viewport check: NOT EXECUTED | PARTIAL | Record versions and widths. |
| `AC-011` | Security, usability, accessibility, reliability, compatibility checks above | Final combined NFR results: NOT EXECUTED | PARTIAL | Mark this criterion met after the corresponding quality checks have been observed. |
| `AC-012` | Release artifact and approved deployment | Local Release published and hashed; CI and live URL, migration, startup and smoke checks pending | PARTIAL | Complete deployed verification in Lesson 10. |
| `AC-013` | Root `README.md`, repository layout and test/database instructions | README readability, commands/path review: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Validate actual prerequisites, TargetFramework, and setup steps. |

## Operational controls
| Control | Owner | Artifact or host evidence | Status | Next action |
| --- | --- | --- | --- | --- |
| `OPS-ACCOUNT` — abuse prevention and Identity policy | Application maintainer | HTTP 429 and allowed requests verified locally; recovery and lockout policy pending | PARTIAL | Confirm policy budget and tests |
| `OPS-HTTP-LOG` — metadata-only request diagnostics | Application/host operator | GET/429/500 log and redaction evidence; approved log category/sink/retention | NOT VERIFIED | Verify logged fields and decide host access/retention |
| `OPS-PRIV` — SQL and privileged identity separation | Deployment/DB/security owner | Runtime/migrator/DBA matrix and scoped permission check | NOT VERIFIED | Obtain principal approval |
| `OPS-SECRETS` — secret, session and proxy protection | Host operator | Secret/key custodian, cookie/TLS/proxy review | NOT VERIFIED | Inspect host configuration |
| `OPS-DATA` — data inventory and security events | Data/privacy owner | Roster exposure map and negative redaction test | NOT VERIFIED | Set retention/access decision |
| `OPS-SUPPLY` — advisory and artifact audit | Release maintainer | NuGet audit and local SHA-256 verified; commit/CI pending | PARTIAL | Review findings |
| `OPS-RECOVERY` — backup, SOP, runbook and playbook | DBA/operations/security owner | Restore rehearsal or tabletop; document references | NOT VERIFIED | Approve RPO/RTO and response owners |

OPS-SUPPLY: local advisory audit passed; local artifact digest recorded; CI pending. Time policy BLOCKED—POLICY UNDECIDED. See [readiness](Production-Readiness.md), [SOP](Operations-SOP.md), [recovery](Recovery-and-Incident-Response.md). AC-012 remains partial; no deployed URL or host evidence.

## Lesson 09 local Release evidence — 2026-12-05
- Branch: `lesson-09`; local package built before commit. Exact committed source and CI run URL pending.
- SDK 10.0.404; target net10.0; real isolated SQL Server databases in Testing environment.
- Debug: 88 passed, 0 failed, 0 skipped (328.3 seconds).
- Release: 88 passed, 0 failed, 0 skipped (330.5 seconds). Command: `dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj -c Release --no-build --no-restore` with TRX logger.
- Local evidence: `CEMS-Release/test-results/CemsRelease.trx` under the developer home directory; do not commit raw test logs.
- Release publish succeeded; `cems-release.zip` (27,522,061 bytes), stored outside repository.
- SHA-256: `8D93703F35ED398D748B5F4C297BE033FC60BE2D07711FD670A9012BA4B1C97B`.
- New tests verify Login and Register rate limit, HTTP 429, Retry-After, independent address partitions and no blocked account insertion. Same-partition timed replenishment remains pending.
- CI workflow installed; run, CI package digest and intentional failure gate remain pending. CI package may have a different digest from the local package.
- Extended concurrency, diagnostic negative-disclosure, manual/browser/performance checks, application time policy, host/recovery approvals and live deployment remain pending. No production promotion approved.

## Lesson 10 reconciliation — 2026-12-07
- Live URL: https://cems-lyran-hxb2cehhb4adbkdc.belgiumcentral-01.azurewebsites.net
- Source revision: `17c49f2e07167d4ccff2ef01f62789399c3d688b` (PR #2 merge into main); [successful CI/CD run](https://github.com/lyrancaballero/campus-events/actions/runs/47915151918).
- Windows 2025 CI runner, .NET 10, SQL Server LocalDB disposable databases; TRX counters: 88 total, 88 executed, 88 passed, 0 failed. Deployment ran after CI and SHA-256 verification.
- CI Release ZIP SHA-256: `503FCA627D2784CC63549DB8E9FDFDCCDD611D50149F25A967A84FD06B23B2A7`; independently matched by the student's local Get-FileHash check. Both downloaded artifacts archived outside Git under `CEMS-Release/Lesson10-Evidence`.
- Manual ZIP deployment succeeded 2026-12-07 03:53 UTC (December 6 in Puerto Rico); manual package digest is recorded in Lesson 09 evidence. Automated deployment succeeded December 7 after correcting OIDC subject mismatch. Manual artifact-to-exact-commit provenance was not established; CI artifact provenance is recorded above.

All four migrations applied and verified in `__EFMigrationsHistory`, EF Core 10.0.13:
- `20260928140006_InitialCemsCatalog`
- `20261204051437_AddIdentityAuthentication`
- `20261204235354_AddParticipantRegistrations`
- `20261205133608_EnforceCategoryNameUniqueness`

Reviewed idempotent SQL SHA-256: `040DE6A5AF46DE142748579B278521CF96201921AF58EAD3B4E9B01D788B7984`. Initial target preflight showed zero user tables. Local EF CLI used temporary protected administrator connection; runtime uses contained `cems_runtime` with `db_datareader` and `db_datawriter` membership verified, no `db_owner` membership listed. Explicit effective DDL denial test not executed. Migration approval and backup decision documentation remain incomplete.

| Scenario | Observed evidence / status |
| --- | --- |
| UC-001 public catalog | HTTPS catalog screenshot and published events observed; Academic filtering and draft/cancelled exclusion student-confirmed. Live 10/25/50 paging and full search/Details matrix pending. PARTIAL |
| UC-002 accounts | Production participant creation, authenticated Participant Area and Administrator denial screenshots; subsequent login confirmed by student. PARTIAL (full negative matrix pending) |
| UC-003/004 registration/cancellation | Student confirmed successful Robotics registration, My Registrations, refresh, second registration, own cancellation and preserved first registration. PARTIAL (third-user refusal and exact-start live checks pending) |
| UC-005 organizer lifecycle | Organizer management screenshot shows three published and one draft event; full lifecycle/foreign mutation matrix pending. PARTIAL |
| UC-006 roster | Owner roster student-confirmed; live foreign-owner denial and Organizer+Administrator exception not executed. PARTIAL |
| UC-007/008 administration | Administrator dashboard observed; role grant, category CRUD, referenced category delete refusal and cross-owner cancellation student-confirmed. Owner retention and dual-role access not independently checked. PARTIAL |
| AC-008 / NFR-REL-001 | Student confirmed existing events and Robotics registration survived ordinary automated redeployment, with capacity 2, registered 1, remaining 1. VERIFIED (student-reported browser check) |
| AC-010 | 88/88 executed and passed on deployed CI revision, zero failures; critical relational/HTTP tests include capacity and authorization. VERIFIED |
| AC-012 | Manual and hybrid deployment succeeded; live HTTPS smoke test passed and principal workflows demonstrated. PARTIAL: extended required live access-boundary checks and instructor environment acceptance evidence outstanding. |
| AC-009 / AC-011 / AC-013 | Generic hosted error and authorization feedback observed; combined NFR checks and independent fresh-clone setup review remain pending. PARTIAL |

### Operational controls — current
OPS-PRIV: PARTIAL (separate runtime, migration, CEMS Administrator and OIDC identities; effective permission denial pending). OPS-SUPPLY: PARTIAL (CI, artifact and checksum verified; intentional failure gate and current advisory rerun pending). OPS-SECRETS, OPS-HTTP-LOG, OPS-DATA, OPS-RECOVERY, OPS-ACCOUNT: PARTIAL or NOT VERIFIED as applicable; see readiness below.

- Time policy: `WEBSITE_TIME_ZONE` was absent at final inspection; application uses host-local wall clock. Puerto Rico time is proposed, not approved or verified. Do not reinterpret existing event timestamps or change host zone without an approved plan and exact-start tests.
- Data Protection key persistence, encryption/custody, cookie survival across restart, trusted proxy configuration, log sink/access/retention and negative disclosure tests remain unverified. Data persistence is not proof of session/key persistence.
- Rotate any temporary credentials disclosed in conversation or used for demonstration; verify actual rotation and account recovery separately. No credential values belong in Git, evidence or video.
- Recovery rehearsal, RPO/RTO, named escalation contacts, privacy/retention policy and migration/change approval records remain incomplete. No isolated restore performed.
- Live foreign-owner roster denial, dual-role exception, third-participant full rejection, extended concurrency, intentional failed CI assertion, isolated failed migration gate, browser/accessibility/performance and comprehensive secret-history checks remain unexecuted or unverified. Node 20 action deprecation warning is nonblocking maintenance work.
- Post-firewall-cleanup catalog check not separately evidenced; recheck live URL and current outbound addresses. Free F1/serverless cold starts and quota exhaustion can affect availability; do not enable billed tiers without approval.
