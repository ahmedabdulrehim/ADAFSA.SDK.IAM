# Requirements Coverage Matrix

## Disposition

| Disposition | Part A (service) | Part B (SDK) | Total |
|---|---|---|---|
| Implemented by this SDK | 0 | 55 | 55 |
| Partially implemented by this SDK | 19 | 6 | 25 |
| Implemented externally | 42 | 0 | 42 |
| Out of scope | 0 | 0 | 0 |
| Requires clarification | 0 | 2 | 2 |
| **Total** | 61 | 63 | 124 |

Every requirement has exactly one disposition.

## Priority

| Priority | Part A | Part B |
|---|---|---|
| Must | 50 | 58 |
| Should | 11 | 5 |
| Could | 0 | 0 |

## Series

| Series | Part A | Part B |
|---|---|---|
| FR | 46 | 46 |
| NFR | 7 | 9 |
| SEC | 6 | 5 |
| OBS | 2 | 3 |

## SDK requirements by specification

| Specification | Name | Owned requirements | SDK share of Part A |
|---|---|---|---|
| SPEC-AUTH-001 | Solution, packaging and release | FR-036, NFR-005, NFR-006, SEC-005 | - |
| SPEC-AUTH-002 | Configuration, registration and start-up guards | FR-006, FR-007, NFR-009, SEC-003 | SS-IAM-FR-008, SS-IAM-FR-053 |
| SPEC-AUTH-003 | Token validation and signing keys | FR-001, FR-002, FR-003, FR-004, NFR-001, NFR-003, SEC-001, SEC-004 | SS-IAM-FR-010, SS-IAM-FR-012, SS-IAM-FR-013, SS-IAM-FR-014, SS-IAM-FR-041, SS-IAM-FR-051, SS-IAM-FR-082 |
| SPEC-AUTH-004 | UDP principal and claims mapping | FR-010, FR-011, FR-012, FR-013, FR-014, FR-016, FR-017, FR-026, NFR-007 | SS-IAM-FR-005, SS-IAM-FR-016, SS-IAM-NFR-005 |
| SPEC-AUTH-005 | Error responses | FR-050, FR-051, FR-052 | - |
| SPEC-AUTH-006 | Endpoint protection and PublicRead | FR-005, FR-023, FR-024 | SS-IAM-FR-053, SS-IAM-FR-082 |
| SPEC-AUTH-007 | Permission-based authorization and step-up | FR-020, FR-021, FR-022, FR-025, FR-027, FR-028 | SS-IAM-FR-007, SS-IAM-FR-016 |
| SPEC-AUTH-008 | Delegation (acting-for) verification | FR-040, FR-041, FR-044 | SS-IAM-FR-040 |
| SPEC-AUTH-009 | Actor context for audit and messages | FR-042, FR-043, FR-045 | SS-IAM-FR-064 |
| SPEC-AUTH-010 | Asserted end-user from TAMM | FR-015 | SS-IAM-FR-041 |
| SPEC-AUTH-011 | Token rejection after revocation events | FR-008 | SS-IAM-FR-021, SS-IAM-FR-060, SS-IAM-FR-065 |
| SPEC-AUTH-012 | Outbound identity | FR-030, FR-031, FR-032, FR-033, FR-034, NFR-002 | SS-IAM-FR-006, SS-IAM-FR-012 |
| SPEC-AUTH-013 | Resilience, caching rules and concurrency | FR-035, FR-046, NFR-004 | - |
| SPEC-AUTH-014 | Observability | FR-060, FR-061, FR-062, SEC-002, OBS-001, OBS-002, OBS-003 | - |
| SPEC-AUTH-015 | Test kit, conformance and developer guide | FR-070, NFR-008 | - |

Short IDs such as FR-001 in the third column mean SDK-AUTH-FR-001.

## SRS chapters

| Chapter | Content | Where it is handled |
|---|---|---|
| 1 to 2 | Purpose, decisions, definitions, deviations | Register; Architecture-Analysis |
| 3 | Figures 1 to 9 | Architecture-Analysis; Conflicts CF-05, CF-06, CF-16 |
| 4 to 5 | Scope and out of scope | Out-of-Scope-Register |
| 6 to 7 | Consumers and use cases | Traceability matrix |
| 8 | Part A requirements | Register; dispositions above |
| 9 | Part B requirements | Specifications |
| 10 to 12 | Inputs, interfaces, data | Specifications 002, 004, 007 to 009, 012 |
| 13 | Validation and error handling | Specifications 003 to 012 |
| 14 | Configuration | Specification 002 |
| 15 | Deployment and operations | Specifications 001, 014, 015 |
| 16 to 17 | Dependencies and assumptions | Dependencies-Analysis; Assumptions-Register |
