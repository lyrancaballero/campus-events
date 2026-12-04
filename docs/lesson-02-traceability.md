# CEMS Lesson 02 — Working Traceability Evidence

## Evidence context

- Verification date: December 4, 2026
- Framework: .NET 10
- Database provider: SQL Server LocalDB
- Entity Framework Core: 10.0.13
- Environment: Development and isolated test databases
- Build result: Successful, zero warnings and errors
- Regression result: 17 passed, 0 failed, 0 skipped (Lesson 03 cumulative suite)
- Commit reference: Pending checkpoint commit

## Requirements Traceability Matrix

| Requirement / Reference                         | Implementation / Artifact                             | Verification / Evidence                                        | Status                    | Notes                                                      |
| ----------------------------------------------- | ----------------------------------------------------- | -------------------------------------------------------------- | ------------------------- | ---------------------------------------------------------- |
| UC-001                                          | EventsController and Events Razor Views               | Catalog and Details observed in browser                        | PARTIAL                   | Registration availability remains pending                  |
| FR-SRH-001 / BR-EVT-005                         | EventsController.Index                                | SQL Server regression tests and public catalog observation     | VERIFIED FOR LESSON SLICE | Published upcoming Events only                             |
| FR-SRH-002                                      | EventsController.Index                                | Automated ordering assertions                                  | VERIFIED FOR LESSON SLICE | StartDateTime and Id ordering                              |
| FR-SRH-003                                      | Details action and View                               | Published Details observed; visibility regression passed       | VERIFIED FOR LESSON SLICE | Controlled missing-resource response                       |
| FR-SRH-004                                      | Details.cshtml                                        | Event information and configured capacity observed             | PARTIAL                   | Live registration availability pending                     |
| FR-SRH-008                                      | Details action                                        | Published-only visibility                                      | DEFERRED                  | Cancelled Event direct-link visibility pending             |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004            | ApplicationDbContext and InitialCemsCatalog migration | Migration applied; constraint-specific verification incomplete | IMPLEMENTED—UNVERIFIED    | Timing, capacity and Category constraints                  |
| BR-CAT-001                                      | Category model                                        | Uniqueness verification not executed                           | DEFERRED                  | Case-insensitive uniqueness pending                        |
| BR-CAT-002                                      | Restricted-delete mapping                             | Restricted deletion test not executed                          | IMPLEMENTED—UNVERIFIED    | Event–Category relationship configured                     |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration, Razor Views and site.css               | User Secrets configuration and browser observations            | PARTIAL                   | Additional security and accessibility verification pending |
| NFR-PER-001–002                                 | EventsController.Index                                | SQL execution logs                                             | PARTIAL                   | Formal performance measurement pending                     |
| AC-001 / AC-005 / AC-008–011 / AC-013           | Models, migrations, queries and tests                 | Successful build, regression tests and browser observations    | PARTIAL                   | Final-system acceptance pending                            |

## Outstanding verification

The revised Development initializer is implemented. The three seed-resilience regression cases referenced in Lesson 02 remain NOT EXECUTED because their original test source was unavailable.

Registration availability, Cancelled Event visibility, Category uniqueness and additional manual verification remain pending.
