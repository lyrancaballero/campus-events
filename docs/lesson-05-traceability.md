# CEMS Lesson 05 — Working Traceability Evidence

## Implementation context

- Lesson: Organizer Event Forms, Validation, and Ownership v3.2.0
- Execution date: December 4, 2026
- Branch: `lesson-05`
- Inherited checkpoint: `4bc726c` — Lesson 04
- Environment: .NET 10, ASP.NET Core MVC, SQL Server LocalDB, HTTPS Development

## SRS Traceability Matrix

| Requirement / Reference                   | Implementation / Artifact                               | Verification / Evidence                                                                            | Status                       | Notes                                                          |
| ----------------------------------------- | ------------------------------------------------------- | -------------------------------------------------------------------------------------------------- | ---------------------------- | -------------------------------------------------------------- |
| UC-005, FR-EVT-001–003                    | EventsController.Create, EventInputModel, Create.cshtml | Event 59 persisted with correct owner, Draft status and creation timestamp.                        | PARTIAL                      | Additional lifecycle behavior remains tracked.                 |
| FR-EVT-005, BR-AUT-002                    | Manage, Manage.cshtml                                   | Organizer management list rendered; Participant restriction passed; cumulative HTTP tests passed.  | VERIFIED for Lesson 05 scope | Owner-scoped query and role restriction.                       |
| FR-EVT-004, BR-EVT-001, BR-EVT-003–004    | EventInputModel, Category validation, Create/Edit POST  | Invalid Create and Edit browser checks passed; automated suite passed.                             | PARTIAL                      | Draft Create/Edit validation implemented.                      |
| FR-EVT-006, BR-AUT-004                    | Edit GET/POST                                           | Event 59 updated while retaining ownership, status and creation timestamp; automated suite passed. | PARTIAL                      | Wider Event lifecycle remains tracked.                         |
| NFR-SEC-003, NFR-REL-001–002              | Antiforgery, guarded assignments and persistence        | Automated regression suite passed; Event count remained unchanged after Edit.                      | PARTIAL                      | Continuing security and reliability obligations.               |
| NFR-USA-002, NFR-ACC-001–003, NFR-COM-002 | Organizer Razor Views and site.css                      | Responsive layout, accessibility and stylesheet checks reported as passed.                         | PARTIAL                      | Full accessibility and compatibility coverage not established. |
| FR-SRH-009, FR-ACC-001–007, AC-010        | Inherited catalog, Identity and cumulative test suite   | All 36 cumulative automated tests passed; public catalog browser verification passed.              | PARTIAL                      | Retained catalog and account contracts.                        |

## Automated regression evidence

| Test group                           | Cases |
| ------------------------------------ | ----: |
| Inherited catalog tests              |    17 |
| Inherited authentication tests       |     8 |
| Organizer HTTP and persistence tests |    11 |
| Total                                |    36 |

- Passed: 36
- Failed: 0
- Skipped: 0
- Test duration: 133.3 seconds
- Build: Successful

## Database persistence evidence

Event ID: 59

| Property     | After Create                | After Edit                  |
| ------------ | --------------------------- | --------------------------- |
| Title        | Campus Robotics Showcase    | Campus Robotics Showcase    |
| Location     | Engineering Atrium          | Engineering Auditorium      |
| Capacity     | 50                          | 75                          |
| Status       | Draft (0)                   | Draft (0)                   |
| OrganizerId  | seed-organizer-001          | seed-organizer-001          |
| CreatedAt    | 2026-12-04 17:48:04.1587857 | 2026-12-04 17:48:04.1587857 |
| Total Events | 7 expected                  | 7 verified                  |

No new database migration was required.

## Manual verification

Executed December 4, 2026. Results reported by the developer:

- Invalid Create: Passed
- Invalid Edit: Passed
- Refresh after Create: Passed
- Participant restriction: Passed
- Public catalog: Passed
- Responsive layout: Passed
- Accessibility: Passed
- Stylesheet: Passed

## Limitations and outstanding verification

The combined manual checklist is a subset of the complete lesson verification matrix. Individual manual required-field, capacity, nonexistent Category, changed-id ownership tampering, protected-field tampering and detailed rejected-write database comparisons were not separately evidenced.

The existing test package version was retained rather than upgraded solely to match the lesson example. Inherited catalog tests were preserved.

Previously documented Lesson 04 verification exceptions remain outstanding.

## Checkpoint

Organizer-only management, Draft creation and owned Draft editing are implemented. The cumulative automated regression suite passed. Additional lifecycle operations remain within Lesson 06 scope.

Git delivery pending final staged inspection, commit and push.
