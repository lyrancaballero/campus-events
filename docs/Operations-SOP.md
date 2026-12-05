# Operations SOP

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
