# CEMS Lesson 3 — Working Traceability Evidence

## Evidence context

- Verification date: December 4, 2026
- Framework: .NET 10
- Entity Framework Core: 10.0.13
- Database provider: SQL Server LocalDB
- Automated environment: Isolated SQL Server databases and fixed TimeProvider
- Build result: Successful in 3.0 seconds
- Controller regression tests: 14 passed
- HTTP integration tests: 3 passed
- Total: 17 passed, 0 failed, 0 skipped
- Test execution duration: 50.3 seconds
- Commit reference: Pending checkpoint commit

## Requirements Traceability Matrix

| Requirement / Reference       | Implementation / Artifact         | Verification / Evidence                                        | Status                    | Notes                                                                |
| ----------------------------- | --------------------------------- | -------------------------------------------------------------- | ------------------------- | -------------------------------------------------------------------- |
| UC-001                        | Events Index and retained Details | Browser catalog and Details observed                           | PARTIAL                   | Registration availability and Cancelled Details remain open          |
| FR-SRH-001–002                | EventsController.Index            | SQL Server eligibility and ordering regression passed          | VERIFIED FOR LESSON SLICE | Retained baseline                                                    |
| FR-SRH-003                    | Details action and View           | Details visibility regression passed; browser Details observed | VERIFIED FOR LESSON SLICE | Retained behavior                                                    |
| FR-SRH-004 / FR-SRH-008       | Details scope                     | Configured capacity observed                                   | PARTIAL                   | Registration availability and Cancelled direct-link behavior pending |
| FR-SRH-005–006                | Index predicates and GET form     | Combined-filter regression passed; Library search observed     | VERIFIED FOR LESSON SLICE | Search and Category intersection verified                            |
| FR-SRH-007                    | Index empty state                 | Zero-match regression passed                                   | VERIFIED FOR LESSON SLICE | Empty-state model behavior verified                                  |
| FR-SRH-009                    | Count, bounds and navigation      | Pagination regression passed; browser navigation observed      | VERIFIED FOR LESSON SLICE | Additional manual navigation checks remain                           |
| SRS §11                       | Page normalization                | Boundary and malformed HTTP tests passed                       | VERIFIED FOR LESSON SLICE | Invalid page size returns HTTP 400                                   |
| NFR-PER-002                   | Database query                    | SQL COUNT, ORDER BY, OFFSET and FETCH NEXT observed            | VERIFIED FOR LESSON SLICE | Bounded retrieval performed in SQL Server                            |
| NFR-ACC-001–003 / NFR-COM-002 | Razor and site.css                | Responsive layout observed                                     | PARTIAL                   | Full keyboard and accessibility checks pending                       |
| AC-001 / AC-010               | Catalog and automated checks      | All 17 current regression cases passed                         | PARTIAL                   | Final-system acceptance remains open                                 |

## Temporary Development dataset

Before cleanup:

- Temporary pagination Events: 52
- Public upcoming Events: 55
- Default page size: 10
- Total pages: 6

After cleanup:

- Temporary pagination Events removed: 52
- Public upcoming Events remaining: 3
- Displayed result range: Showing 1–3 of 3 events
- Page status: Page 1 of 1

The original Study Skills Workshop was retained alongside Library Research Night and Career Networking Lunch.

Temporary insertion and cleanup code was removed from Program.cs. The final regression suite passed after restoring permanent application startup.

## Baseline alignment

- Application and test projects upgraded to .NET 10.
- EF Core and local EF CLI aligned to 10.0.13.
- Dependency vulnerability scans reported no known vulnerable packages.
- Existing migration compatibility verified.
- Solution reorganized into src/CampusEvents and tests/CampusEvents.Tests.
- Bootstrap and jQuery removed.
- Project-owned HTML and CSS restored.
- Official isolated SQL Server fixture and regression tests implemented.
- Revised Development initializer implemented.

## Outstanding verification

The three Lesson 02 seed-resilience tests remain NOT EXECUTED. Remaining manual verification and final-system acceptance requirements remain open.
