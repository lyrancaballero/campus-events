# Operations SOP

> December 5 baseline retained below; see December 7 actual deployment record and updated procedure at the end.

## Approved deployment stages
| Stage | Operator action | Required handoff information |
| --- | --- | --- |
| Approve | Confirm change owner, reviewer, target, and deployment window | Approval, release commit, artifact SHA-256 |
| Preflight | Confirm SQL target identity, migration state, protected configuration, service principal and recovery point | Configuration/privilege references, backup decision and recovery owner |
| Change | Apply reviewed migration with the deployment principal; promote the approved Release artifact | Ordered steps, command/environment, change record |
| Verify | Check startup, public catalog, Organizer/Participant workflows, role permissions and persisted records | Smoke-test outcomes, schema version, correlation IDs |
| Respond | If promotion fails, decide rollback, redeploy, recovery or escalation | Trigger, responsible operator, preserved evidence and communications |

## Execution checklist
1. Record change owner, reviewer, approved environment, window, source commit, archive SHA-256 and prior release. Verify checksum before promotion.
2. Confirm SQL server/database identity and migration history; review migration script, recovery point, rollback compatibility, separate migration and runtime principals and secret/key custody. Abort if approval or identity is missing.
3. Apply reviewed migration under authorized deployment identity, then promote verified artifact and start Production with protected configuration. Do not run development seeds. Exact provider commands pending Lesson 10.
4. Verify HTTPS/cookies, startup, catalog, participant registration/cancellation, organizer ownership, administrator access, persisted rows and schema version. Record actual outcomes and trace IDs without sensitive data.
5. On failure stop promotion, preserve logs, notify operator; redeploy prior binary only if schema compatible. DBA authorizes data restore when needed; binary rollback cannot recover deleted rows.

## Release record
Local checksum recorded below. Committed source, CI checksum, host, SQL identity, migration, backup, approvals, smoke results and rollback decision: PENDING. No production promotion approved.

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

## Lesson 10 actual deployment record — 2026-12-07
- Live URL: https://cems-lyran-hxb2cehhb4adbkdc.belgiumcentral-01.azurewebsites.net
- Source revision: `17c49f2e07167d4ccff2ef01f62789399c3d688b` (PR #2 merge into main); [successful CI/CD run](https://github.com/lyrancaballero/campus-events/actions/runs/47915151918).
- Windows 2025 CI runner, .NET 10, SQL Server LocalDB disposable databases; TRX counters: 88 total, 88 executed, 88 passed, 0 failed. Deployment ran after CI and SHA-256 verification.
- CI Release ZIP SHA-256: `503FCA627D2784CC63549DB8E9FDFDCCDD611D50149F25A967A84FD06B23B2A7`; independently matched by the student's local Get-FileHash check. Both downloaded artifacts archived outside Git under `CEMS-Release/Lesson10-Evidence`.
- Manual ZIP deployment succeeded 2026-12-07 03:53 UTC (December 6 in Puerto Rico); manual package digest is recorded in Lesson 09 evidence. Automated deployment succeeded December 7 after correcting OIDC subject mismatch. Manual artifact-to-exact-commit provenance was not established; CI artifact provenance is recorded above.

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

### Repeatable operator procedure
1. Record approved target, change owner/reviewer, recovery decision, commit and ZIP digest. Do not proceed if approval, schema compatibility or recovery requirements are missing.
2. Confirm target and schema; for a new migration generate and review an idempotent script and apply separately with authorized migration credentials. Remove temporary connection environment variable and client firewall access after work. Never migrate in HTTP startup or CD.
3. Manual route (approved artifact only): `az webapp deploy --resource-group rg-cems-lyran --name cems-lyran --src-path <verified-zip-path> --type zip`.
4. Hybrid route: reviewed PR to main; `.github/workflows/cems-ci.yml` runs relational and HTTP tests, publishes ZIP and checksum; `.github/workflows/cems-deploy-azure.yml` depends on CI, verifies checksum, uses OIDC and deploys the exact ZIP. GitHub identifiers configured in Actions secrets and app name variable; no SQL passwords in CI. Do not enable competing generated deployment workflows.
5. OIDC trust uses exact issued immutable-ID subject for the main branch; prior name-only subject caused AADSTS700213. Corrected credential and reran failed job successfully. Preserve app-scoped permission.
6. Verify live HTTPS catalog, protected workflows and data persistence; preserve redacted evidence. Stop promotion on failure. Keep application available during grading; only delete group after grading and approved evidence/backup retention.

### Deployment approaches (Lesson 10 comparison)
| Approach | Provision / migrate | Deploy / verify | Advantage / limitation | Executed |
| --- | --- | --- | --- | --- |
| Manual | Operator portal / reviewed local EF CLI | Operator CLI ZIP / browser | Direct visibility / manual repetition | Yes |
| Hybrid | Operator portal / reviewed local EF CLI | CI-gated GitHub OIDC / smoke + browser | Repeatable tested promotion / infrastructure remains manual | Yes |
| Automated infrastructure and database | Pipeline Bicep / separately authorized migration stage | Dependent deployment job / smoke + drift checks | Repeatable infrastructure / greater policy and recovery complexity | No |
| AI agent-assisted | Agent proposes or implements authorized changes; operator reviews provisioning and migration | Agent-assisted pipeline or authorized manual execution / human validates evidence | Accelerates troubleshooting / not proof or approval by itself | Assistance used; full Codex Web path not executed |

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

### Outstanding controls
- Time policy: `WEBSITE_TIME_ZONE` was absent at final inspection; application uses host-local wall clock. Puerto Rico time is proposed, not approved or verified. Do not reinterpret existing event timestamps or change host zone without an approved plan and exact-start tests.
- Data Protection key persistence, encryption/custody, cookie survival across restart, trusted proxy configuration, log sink/access/retention and negative disclosure tests remain unverified. Data persistence is not proof of session/key persistence.
- Rotate any temporary credentials disclosed in conversation or used for demonstration; verify actual rotation and account recovery separately. No credential values belong in Git, evidence or video.
- Recovery rehearsal, RPO/RTO, named escalation contacts, privacy/retention policy and migration/change approval records remain incomplete. No isolated restore performed.
- Live foreign-owner roster denial, dual-role exception, third-participant full rejection, extended concurrency, intentional failed CI assertion, isolated failed migration gate, browser/accessibility/performance and comprehensive secret-history checks remain unexecuted or unverified. Node 20 action deprecation warning is nonblocking maintenance work.
- Post-firewall-cleanup catalog check not separately evidenced; recheck live URL and current outbound addresses. Free F1/serverless cold starts and quota exhaustion can affect availability; do not enable billed tiers without approval.
