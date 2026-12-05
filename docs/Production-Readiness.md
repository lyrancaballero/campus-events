# Production Readiness

Status: NO-GO pending host and policy approvals; local implementation is not production verification.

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
