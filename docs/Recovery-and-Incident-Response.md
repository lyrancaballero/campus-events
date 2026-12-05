# Recovery and Incident Response

## Outage runbook
For HTTP 500, unavailable catalog, SQL connection or migration mismatch: record time, trace ID and scope; check host health, artifact version and startup/application logs. Verify database identity, connectivity, permissions and migration history using minimum necessary privileges. Do not expose credentials or raw exception details in public responses. Escalate infrastructure/SQL issues to host operator/DBA; application defects to maintainer. Stop promotion if schema differs. Redeploy prior compatible artifact only with approval.

## Isolated restore
DBA approves recovery point and isolated target; protect and verify backup, restore to a separate database, restrict access, verify sample Events, current Registrations/capacity, Identity users/roles, Category relations and __EFMigrationsHistory. Compare to selected recovery point. Record integrity findings and operator approval before any production recovery; dispose of sensitive copies per approved policy. Binary rollback does not restore lost rows.

## Security incident playbook
Scenario: Administrator unexpectedly grants itself Organizer membership and accesses a foreign Event roster. Detect via restricted role/roster logs and trace IDs. Security owner coordinates containment: suspend compromised identity or remove unauthorized role, invalidate sessions and restrict access while preserving limited audit metadata. Investigate scope and affected records with authorized security/DB operators; decide credential rotation and key response based on evidence. Escalate to privacy owner for disclosure/retention decisions under institutional policy. Restore authorized roles, verify session invalidation and access boundaries, monitor recurrence, review root cause and update controls. Do not invent notification recipients or deadlines.

## Recovery targets and rehearsal
RPO and RTO: not approved; DBA/operations owner responsible for selection. Losing Registrations affects capacity and participant expectations. Rehearsal: NOT EXECUTED. Conduct an authorized isolated backup/restore or tabletop; record environment, operators, inputs, observations, results and actions. Named escalation contacts pending institutional approval.
