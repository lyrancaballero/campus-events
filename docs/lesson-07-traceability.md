# Lesson 07 — Participant Registration, Capacity, and Reliability

## Implementation Summary

- Registration entity and relational migration.
- Live Event availability and Registration counts.
- Transactional Registration service.
- Protected Register and Cancel POST actions.
- My Registrations and shared navigation.
- Registration-dependent Organizer restrictions.
- Automated relational and HTTP regression tests.

## SRS Traceability

| Requirement                            | Implementation and Evidence                                                                          | Status   |
| -------------------------------------- | ---------------------------------------------------------------------------------------------------- | -------- |
| UC-003; FR-REG-001–005; BR-REG-001–004 | Registration service, successful enrollment, duplicate and full Event rejection, persisted SQL rows  | VERIFIED |
| UC-004; FR-REG-006–008; BR-REG-005–006 | My Registrations, owner-scoped cancellation, foreign cancellation rejection                          | PARTIAL  |
| FR-SRH-004; FR-SRH-008                 | Details availability model, live counts, public Details regression                                   | VERIFIED |
| FR-EVT-011; BR-EVT-008                 | Transactional Draft deletion guard, HTTP and SQL evidence                                            | VERIFIED |
| FR-EVT-004; FR-EVT-006; BR-EVT-009     | Capacity floor validation and coordinated Register/Edit tests                                        | VERIFIED |
| NFR-REL-001–003; AC-005; AC-009        | SQL Server constraints, transactions, automated concurrency tests and two-session lock demonstration | PARTIAL  |
| AC-004                                 | Successful Participant Registration, Mine and cancellation                                           | VERIFIED |
| AC-010                                 | Cumulative automated regression suite                                                                | PARTIAL  |
| FR-ACC-006                             | Authentication, antiforgery, ownership and Organizer authorization                                   | PARTIAL  |

## Observed Automated Evidence

- Full regression suite: 70 passed, 0 failed, 0 skipped.
- Full suite duration: 255.8 seconds.
- Subsequent RegistrationServiceTests: 5 passed, 0 failed.
- Focused suite duration: 22.8 seconds.
- Latest implementation contains 71 test cases.
- Full 71-case regression run pending.
- SQL Server LocalDB with isolated test databases.
- Fixed TimeProvider and UTC-04 test time zone.

## Observed Manual Evidence

Verification performed December 4–5, 2026.

- Successful Registration and cancellation in CampusEventsDb.
- Registration persisted with correct Participant and Event.
- Cancellation restored available capacity.
- Two-session lock demonstration in CampusEventsLockDemo.
- Browser waited until Event lock was released.
- Full Event and duplicate POST requests rejected.
- Foreign cancellation returned HTTP 404.
- Tokenless POST returned HTTP 400.
- Anonymous POST with valid token redirected to Login.
- Capacity reduction below Registration count rejected.
- Draft deletion with Registration rejected.
- Cancelled Event Registration removed.
- Already-started Event Registration preserved.
- No duplicate pairs or over-capacity Events observed.

## Migration

20261204235354_AddParticipantRegistrations

Includes Registration foreign keys, EventId index,
and unique UserId/EventId index.

Migration applied and relational schema inspected.

## Deferred Verification

Deferred to prioritize remaining implementation and deployment:

- Exact-start cancellation automated test.
- Independent negative relational constraint assertion.
- Relational constraint comparison exercise.
- Shared capacity invariant timeline exercise.
- Separate manual competing-final-seat demonstration.
- Separate manual Register/Edit concurrency demonstration.
- Complete manual accessibility and inherited regression matrix.
- Additional response captures for ineligible Events
  and cancellation boundary scenarios.

Automated concurrency tests have already passed.
Deferred scenarios are not represented as completed.

## Repository

Branch: lesson-07

Application implementation complete.

- Final regression suite: 71 passed, 0 failed, 0 skipped.
- Duration: 285.8 seconds.
- Build successful.
