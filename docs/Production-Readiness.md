# Production Readiness

Current status (2026-12-07): deployed for course demonstration; final unrestricted production acceptance remains pending. The original controls and dated local evidence below are retained as historical baseline.

## Configuration inventory
| Configuration or asset | Development source | Production owner or source | Required review |
| --- | --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | User secrets/local protected configuration | Hosting secret store or approved managed identity | Correct target, encrypted transport, least-privilege account |
| `SeedAccounts:*` | Lesson 4 Development-only user secrets | No Development seed credentials deployed | Development seeding remains gated by environment |
| `ASPNETCORE_ENVIRONMENT` | Local launch profile | Host deployment configuration | Expected middleware and error behavior |
| Application time-zone identifier | Approved application time-zone policy | Host config and policy owner | Same interpretation on every server; DST rules |
| Identity application cookie | Identity cookie configuration | Application/deployment owner | Secure transport, `HttpOnly`, lifetime and renewal |
| ASP.NET Core Data Protection key ring | Local developer profile | Protected persistent storage and key custodian | Survives restart and is shared when multiple instances serve the same app |
| Proxy, TLS, ports, SQL network access | Local development host | Infrastructure operator | Only trusted forwarding sources; encrypted external traffic; restricted SQL access |

## Authority separation
| Authority | CEMS responsibility | Privileges that belong elsewhere |
| --- | --- | --- |
| Application runtime SQL principal | Execute the EF Core/Identity queries and writes required by normal requests | Server administration, schema migration, unrestricted `db_owner`, `sa` |
| Migration/deployment SQL principal | Apply reviewed EF Core migrations during authorized releases | Everyday web request processing |
| SQL Server instance administrator / DBA | Manage instance, provision protected accounts, coordinate backups and restore privileges | Automatic use as the application's connection identity |
| Identity/security authority | Approve privileged-user provisioning and role governance when independent separation is required | Automatic equivalence with CEMS Organizer or Administrator |
| Data/privacy owner | Approve access to registration information, retention, disclosure and incident decisions | Authority merely because a person knows the database password |

## Host controls
Runtime SQL identity: narrowly scoped application/Identity reads and writes; migration identity separate and authorized only for reviewed schema changes. Test actual requests with runtime permissions. DBA retains instance administration. Host process receives only required filesystem, key-ring, network and logging access. Require encrypted SQL transport, HTTPS, trusted forwarding sources, protected secrets, persistent encrypted Data Protection keys, approved cookie lifetime/renewal and restart checks. Custody, rotation, revocation, backup and multi-instance sharing decisions: host/security owner pending. Repository secret/history review pending. No Development seed credentials in production.

## Time and account policy
BLOCKED—POLICY UNDECIDED: application uses server-local wall-clock time. Institutional policy owner must approve zone and DST treatment; implement configured zone and test across hosts and exact-start boundaries before promotion. Fixed UTC−04 tests do not establish policy. Account limiter five requests per minute per path/IP, no queue; recovery, proxy trust, lockout and fairness tests pending.

## Data inventory
| Data or association | Used for | Ordinary authorized audience | Exposure and retention question |
| --- | --- | --- | --- |
| `ApplicationUser.DisplayName` and `Email` | Account display, sign-in, contact identity, registration roster | Account holder; permitted Organizer roster; relevant Administrator account workflow | Does any exported roster or test screenshot retain participant details? |
| Identity role membership and login state | Authorization and account governance | Server components and authorized role administrators | Who can inspect grants or diagnose rejected sign-ins? |
| `Event.OrganizerId` | Ownership and foreign-Event access decisions | Server authorization, approved management views | Are owner identifiers exposed in debug output or audit exports? |
| `Registration` user–Event association and timestamp | Current registration, capacity and My Registrations | Participant for own records; authorized Organizer oversight | What is the approved retention/deletion policy after an Event? |
| Administrator role-management actions | Privilege assignment | Authorized Administrators, incident reviewers | Who reviews self-grants and role removals? |
| SQL backups, exported diagnostics and student evidence | Recovery, operations and verification | Designated operators/reviewers | Where are copies stored, encrypted and eventually disposed of? |

Storage/exposure: SQL tables, authorized views, test fixtures, restricted diagnostics, backups and screenshots. Data/privacy owner must approve access, retention, export and disposal. Security logs contain action, actor ID, target ID/type, outcome and trace ID; UTC timestamp/sink configuration and negative-disclosure check pending. Restrict log readers and retention; no raw roster or credentials.

## Observed local evidence (2026-12-05)
- SDK 10.0.404, net10.0, EF Core 10.0.13. NuGet audit of both projects including transitive packages reported no known vulnerabilities using configured sources.
- Lesson 08: 86/86 tests passed, commit 142e3b3. Lesson 09 latest build succeeded in 10.2 seconds; 88 Debug and 88 Release tests subsequently passed; runtime diagnostic redaction and remaining hardening checks pending.

## Readiness decision register
| Control | Responsible owner | Evidence/location | Decision or outstanding action |
| --- | --- | --- | --- |
| HTTP/account abuse control | Application maintainer | HTTP tests and policy | Rate budget and account-policy choice |
| Application and SQL privileges | Deployment operator / DBA | Configuration and privilege matrix | Runtime vs migration authority |
| Authentication sessions and key ring | Host security owner | Key/cookie/proxy settings and restart observation | Storage, encryption and recovery |
| Participant information | Data/privacy owner | Data inventory, redaction check | Access and retention policy |
| Database recovery | DBA/backup operator | Restore evidence or tabletop record | Approved RPO/RTO and rehearsal |
| Incident response | Security/operations owner | Playbook and escalation contacts | Privileged identity/roster scenario |

All owner titles are proposed responsibilities, not named approvals. Host, recovery, privacy, time policy and release decisions pending.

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

## Lesson 10 actual host and readiness record — 2026-12-07
| Resource | Actual configuration |
| --- | --- |
| Subscription / group | Azure for Students / `rg-cems-lyran` |
| Web app | `cems-lyran`, Windows .NET 10, Belgium Central, Free F1 plan `ASP-rgcemslyran-9699`, HTTPS Only |
| SQL | `cems-sql-lyran-fr.database.windows.net`, `cemsdb`, France Central; free General Purpose serverless, Gen5 2 vCores, 32 GB, 100,000 vCore-seconds monthly allowance, no billed overages configured at creation |
| Deployment identity | `cems-github-deploy`, Belgium Central, Website Contributor scoped to Web App only, GitHub main OIDC federation |
| Firewall | Selected networks; current Web App outbound IPv4s 9.160.122.31 and 9.160.50.0; seven temporary client rules removed; broad Azure access disabled at configuration |
| Cleanup | Unused Belgium SQL server `cems-sql-lyran` removed after verifying no user databases; production server and system master retained |
| Cost | Student selected free services; $10 monthly budget with $5/$10 alerts configured. Budget is not a spending cap. Actual current charges, remaining credits and institutional cost approval not independently verified. |

All four migrations applied and verified in `__EFMigrationsHistory`, EF Core 10.0.13:
- `20260928140006_InitialCemsCatalog`
- `20261204051437_AddIdentityAuthentication`
- `20261204235354_AddParticipantRegistrations`
- `20261205133608_EnforceCategoryNameUniqueness`

Reviewed idempotent SQL SHA-256: `040DE6A5AF46DE142748579B278521CF96201921AF58EAD3B4E9B01D788B7984`. Initial target preflight showed zero user tables. Local EF CLI used temporary protected administrator connection; runtime uses contained `cems_runtime` with `db_datareader` and `db_datawriter` membership verified, no `db_owner` membership listed. Explicit effective DDL denial test not executed. Migration approval and backup decision documentation remain incomplete.

- Live URL: https://cems-lyran-hxb2cehhb4adbkdc.belgiumcentral-01.azurewebsites.net
- Source revision: `17c49f2e07167d4ccff2ef01f62789399c3d688b` (PR #2 merge into main); [successful CI/CD run](https://github.com/lyrancaballero/campus-events/actions/runs/47915151918).
- Windows 2025 CI runner, .NET 10, SQL Server LocalDB disposable databases; TRX counters: 88 total, 88 executed, 88 passed, 0 failed. Deployment ran after CI and SHA-256 verification.
- CI Release ZIP SHA-256: `503FCA627D2784CC63549DB8E9FDFDCCDD611D50149F25A967A84FD06B23B2A7`; independently matched by the student's local Get-FileHash check. Both downloaded artifacts archived outside Git under `CEMS-Release/Lesson10-Evidence`.
- Manual ZIP deployment succeeded 2026-12-07 03:53 UTC (December 6 in Puerto Rico); manual package digest is recorded in Lesson 09 evidence. Automated deployment succeeded December 7 after correcting OIDC subject mismatch. Manual artifact-to-exact-commit provenance was not established; CI artifact provenance is recorded above.

Administrator bootstrap: separate local ASP.NET Identity console utility, student reported course approval; new account and roles initialized transactionally, successful login observed. No Development mode or public bootstrap endpoint. Independent approval record not supplied. The utility uses the existing runtime principal for Identity DML; it does not perform migrations.

### Open controls / responsible roles
- Time policy: `WEBSITE_TIME_ZONE` was absent at final inspection; application uses host-local wall clock. Puerto Rico time is proposed, not approved or verified. Do not reinterpret existing event timestamps or change host zone without an approved plan and exact-start tests.
- Data Protection key persistence, encryption/custody, cookie survival across restart, trusted proxy configuration, log sink/access/retention and negative disclosure tests remain unverified. Data persistence is not proof of session/key persistence.
- Rotate any temporary credentials disclosed in conversation or used for demonstration; verify actual rotation and account recovery separately. No credential values belong in Git, evidence or video.
- Recovery rehearsal, RPO/RTO, named escalation contacts, privacy/retention policy and migration/change approval records remain incomplete. No isolated restore performed.
- Live foreign-owner roster denial, dual-role exception, third-participant full rejection, extended concurrency, intentional failed CI assertion, isolated failed migration gate, browser/accessibility/performance and comprehensive secret-history checks remain unexecuted or unverified. Node 20 action deprecation warning is nonblocking maintenance work.
- Post-firewall-cleanup catalog check not separately evidenced; recheck live URL and current outbound addresses. Free F1/serverless cold starts and quota exhaustion can affect availability; do not enable billed tiers without approval.

Responsibility: host operator for TLS/time/key/logs and costs; DBA for SQL access/recovery; application maintainer for tests; institutional security/privacy owner for policy and privileged identity governance. These are proposed roles, not named approvals.
