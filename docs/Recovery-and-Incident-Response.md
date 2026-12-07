# Recovery and Incident Response

## Outage runbook
For HTTP 500, unavailable catalog, SQL connection or migration mismatch: record time, trace ID and scope; check host health, artifact version and startup/application logs. Verify database identity, connectivity, permissions and migration history using minimum necessary privileges. Do not expose credentials or raw exception details in public responses. Escalate infrastructure/SQL issues to host operator/DBA; application defects to maintainer. Stop promotion if schema differs. Redeploy prior compatible artifact only with approval.

## Isolated restore
DBA approves recovery point and isolated target; protect and verify backup, restore to a separate database, restrict access, verify sample Events, current Registrations/capacity, Identity users/roles, Category relations and __EFMigrationsHistory. Compare to selected recovery point. Record integrity findings and operator approval before any production recovery; dispose of sensitive copies per approved policy. Binary rollback does not restore lost rows.

## Security incident playbook
Scenario: Administrator unexpectedly grants itself Organizer membership and accesses a foreign Event roster. Detect via restricted role/roster logs and trace IDs. Security owner coordinates containment: suspend compromised identity or remove unauthorized role, invalidate sessions and restrict access while preserving limited audit metadata. Investigate scope and affected records with authorized security/DB operators; decide credential rotation and key response based on evidence. Escalate to privacy owner for disclosure/retention decisions under institutional policy. Restore authorized roles, verify session invalidation and access boundaries, monitor recurrence, review root cause and update controls. Do not invent notification recipients or deadlines.

## Recovery targets and rehearsal
RPO and RTO: not approved; DBA/operations owner responsible for selection. Losing Registrations affects capacity and participant expectations. Rehearsal: NOT EXECUTED. Conduct an authorized isolated backup/restore or tabletop; record environment, operators, inputs, observations, results and actions. Named escalation contacts pending institutional approval.

## Lesson 10 incident evidence and recovery status — 2026-12-07
- Live URL: https://cems-lyran-hxb2cehhb4adbkdc.belgiumcentral-01.azurewebsites.net
- Source revision: `17c49f2e07167d4ccff2ef01f62789399c3d688b` (PR #2 merge into main); [successful CI/CD run](https://github.com/lyrancaballero/campus-events/actions/runs/47915151918).
- Windows 2025 CI runner, .NET 10, SQL Server LocalDB disposable databases; TRX counters: 88 total, 88 executed, 88 passed, 0 failed. Deployment ran after CI and SHA-256 verification.
- CI Release ZIP SHA-256: `503FCA627D2784CC63549DB8E9FDFDCCDD611D50149F25A967A84FD06B23B2A7`; independently matched by the student's local Get-FileHash check. Both downloaded artifacts archived outside Git under `CEMS-Release/Lesson10-Evidence`.
- Manual ZIP deployment succeeded 2026-12-07 03:53 UTC (December 6 in Puerto Rico); manual package digest is recorded in Lesson 09 evidence. Automated deployment succeeded December 7 after correcting OIDC subject mismatch. Manual artifact-to-exact-commit provenance was not established; CI artifact provenance is recorded above.

- SQL 40615: local outbound address differed from HTTPS IP lookup; diagnostic utility extracted exact blocked SQL client IP. A temporary single-IP rule enabled the authorized bootstrap; seven temporary rules later removed. Do not use broad firewall access.
- SQL 40613: temporary unavailability; retry succeeded. Serverless resume is plausible, not independently confirmed. Initial catalog error also cleared after refresh; exact cause not established from logs.
- OIDC AADSTS700213: GitHub immutable-ID subject did not match the name-only Azure trust. Corrected exact main-branch subject, reran failed deployment job, and HTTPS smoke passed.
- Prior manual Release ZIP remains archived; its Lesson 09 digest is `8D93703F35ED398D748B5F4C297BE033FC60BE2D07711FD670A9012BA4B1C97B`. Before rollback verify checksum, target, approval and schema compatibility; do not assume the old artifact is a safe rollback. Four applied migrations recorded in Operations-SOP.md. Redeployment preserved data but is not a database restore rehearsal.
- Recovery decision: isolated restore NOT EXECUTED; approved RPO/RTO, recovery point, named owners and escalation remain pending. Do not reset live data or purchase recovery resources without approval. Document blocker and rehearse only in authorized isolated environment.

- Time policy: `WEBSITE_TIME_ZONE` was absent at final inspection; application uses host-local wall clock. Puerto Rico time is proposed, not approved or verified. Do not reinterpret existing event timestamps or change host zone without an approved plan and exact-start tests.
- Data Protection key persistence, encryption/custody, cookie survival across restart, trusted proxy configuration, log sink/access/retention and negative disclosure tests remain unverified. Data persistence is not proof of session/key persistence.
- Rotate any temporary credentials disclosed in conversation or used for demonstration; verify actual rotation and account recovery separately. No credential values belong in Git, evidence or video.
- Recovery rehearsal, RPO/RTO, named escalation contacts, privacy/retention policy and migration/change approval records remain incomplete. No isolated restore performed.
- Live foreign-owner roster denial, dual-role exception, third-participant full rejection, extended concurrency, intentional failed CI assertion, isolated failed migration gate, browser/accessibility/performance and comprehensive secret-history checks remain unexecuted or unverified. Node 20 action deprecation warning is nonblocking maintenance work.
- Post-firewall-cleanup catalog check not separately evidenced; recheck live URL and current outbound addresses. Free F1/serverless cold starts and quota exhaustion can affect availability; do not enable billed tiers without approval.
