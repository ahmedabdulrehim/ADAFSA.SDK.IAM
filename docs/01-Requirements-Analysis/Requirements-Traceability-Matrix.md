# Requirements Traceability Matrix

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). One row for each of the 124 requirements. Full texts are in [Requirements-Register.md](Requirements-Register.md).

Type codes: FR functional, NFR non-functional, SEC security, ARC architecture, INT integration, BR business rule, VE validation and error, DR design decision.
"Readiness" is separate from disposition. *Blocked* means that a question with level "Blocks" is open; the SDK still owns the work.
Dispositions: *implemented* (the SDK meets it alone), *partially implemented* (the SDK meets its share), *implemented externally*, *out of scope*, *requires clarification* (the SRS lacks a rule without which the behaviour cannot be designed).
"Specification" is the owner for Part B. For Part A it lists where the SDK share is specified.

## Part B: Auth SDK

| Requirement | Title | Type | Priority | Page | Disposition | Readiness | Responsible | Depends on | Acceptance criteria | Open questions | Specification |
|---|---|---|---|---|---|---|---|---|---|---|---|
| SDK-AUTH-FR-001 | Validate every access token | FR, SEC | Must | 33 | Implemented by this SDK | Blocked by OQ-03 | Auth SDK team | SDK-AUTH-FR-003 | AC1 | OQ-03 | SPEC-AUTH-003 |
| SDK-AUTH-FR-002 | Signing key discovery and rollover | FR, NFR | Must | 33 | Implemented by this SDK | Accept after OQ-30 | Auth SDK team | SDK-AUTH-FR-003, SDK-AUTH-FR-035 | AC1 | OQ-30 | SPEC-AUTH-003 |
| SDK-AUTH-FR-003 | Several trusted issuers | FR, ARC | Must | 33 | Implemented by this SDK | Blocked by OQ-19 | Auth SDK team | - | AC1 | OQ-19 | SPEC-AUTH-003 |
| SDK-AUTH-FR-004 | Access tokens only | FR, SEC | Must | 33 | Implemented by this SDK | Blocked by OQ-05 | Auth SDK team | SDK-AUTH-FR-001 | AC1 | OQ-05 | SPEC-AUTH-003 |
| SDK-AUTH-FR-005 | Protected by default | FR, SEC, VE | Must | 34 | Implemented by this SDK | Blocked by OQ-05, OQ-06; accept after OQ-07, OQ-08, OQ-39 | Auth SDK team | SDK-AUTH-FR-001, SDK-AUTH-FR-012, SDK-AUTH-FR-050 | AC1 | OQ-05, OQ-06, OQ-07, OQ-08, OQ-39 | SPEC-AUTH-006 |
| SDK-AUTH-FR-006 | One-line registration | FR, ARC | Must | 34 | Implemented by this SDK | Blocked by OQ-02; accept after OQ-01 | Auth SDK team | - | AC1 | OQ-01, OQ-02 | SPEC-AUTH-002 |
| SDK-AUTH-FR-007 | Environment issuer guard | FR, SEC, VE | Must | 34 | Implemented by this SDK | Blocked by OQ-19 | Auth SDK team | SDK-AUTH-FR-003 | AC1 | OQ-19 | SPEC-AUTH-002 |
| SDK-AUTH-FR-008 | Reject tokens issued before a revocation event | FR, SEC, INT | Must | 34 | Implemented by this SDK | Blocked by OQ-02, OQ-14, OQ-15, OQ-16, OQ-37 | Auth SDK team | SDK-AUTH-FR-001, SDK-AUTH-FR-013, SDK-AUTH-FR-046, SDK-AUTH-FR-050 | AC1 | OQ-02, OQ-14, OQ-15, OQ-16, OQ-37 | SPEC-AUTH-011 |
| SDK-AUTH-FR-010 | Map to the UDP principal | FR, ARC | Must | 35 | Implemented by this SDK | Accept after OQ-17, OQ-18 | Auth SDK team | SDK-AUTH-FR-001, SDK-AUTH-FR-003 | AC1 | OQ-17, OQ-18 | SPEC-AUTH-004 |
| SDK-AUTH-FR-011 | Principal accessor | FR | Must | 35 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-010 | AC1 | - | SPEC-AUTH-004 |
| SDK-AUTH-FR-012 | Principal type | FR, BR | Must | 35 | Requires clarification | Blocked by OQ-05 | Auth SDK team | SDK-AUTH-FR-010 | AC1 | OQ-05 | SPEC-AUTH-004 |
| SDK-AUTH-FR-013 | Stable identity key | FR, SEC, BR | Must | 36 | Implemented by this SDK | Blocked by OQ-14 | Auth SDK team | SDK-AUTH-FR-010 | AC1 | OQ-14 | SPEC-AUTH-004 |
| SDK-AUTH-FR-014 | Identity tenant | FR | Must | 36 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-010 | AC1 | - | SPEC-AUTH-004 |
| SDK-AUTH-FR-015 | Asserted end-user from TAMM | FR, INT, SEC | Must | 36 | Requires clarification | Blocked by OQ-09; accept after OQ-27, OQ-28 | Auth SDK team | SDK-AUTH-FR-010, SDK-AUTH-FR-012, SDK-AUTH-FR-051 | AC1 | OQ-09, OQ-27, OQ-28 | SPEC-AUTH-010 |
| SDK-AUTH-FR-016 | No business tenant from tokens | FR, BR, ARC | Must | 36 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-010 | AC1 | - | SPEC-AUTH-004 |
| SDK-AUTH-FR-017 | Organizational unit | FR | Must | 37 | Implemented by this SDK | Accept after OQ-17 | Auth SDK team | SDK-AUTH-FR-010 | AC1 | OQ-17 | SPEC-AUTH-004 |
| SDK-AUTH-FR-020 | Permission-based policies | FR, ARC | Must | 37 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-010, SDK-AUTH-FR-051 | AC1 | - | SPEC-AUTH-007 |
| SDK-AUTH-FR-021 | Standard requirement types | FR | Must | 37 | Implemented by this SDK | Blocked by OQ-05; accept after OQ-17, OQ-26, OQ-27 | Auth SDK team | SDK-AUTH-FR-010, SDK-AUTH-FR-012, SDK-AUTH-FR-020, SDK-AUTH-FR-028, SDK-AUTH-FR-040 | AC1 | OQ-05, OQ-17, OQ-26, OQ-27 | SPEC-AUTH-007 |
| SDK-AUTH-FR-022 | Resource-level extension point | FR, ARC | Must | 37 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-020 | AC1 | - | SPEC-AUTH-007 |
| SDK-AUTH-FR-023 | Enforce at the boundary | FR, SEC, ARC | Must | 38 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-005, SDK-AUTH-FR-020 | AC1 | - | SPEC-AUTH-006 |
| SDK-AUTH-FR-024 | No trust from network location | FR, SEC, ARC | Must | 38 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-005 | AC1 | - | SPEC-AUTH-006 |
| SDK-AUTH-FR-025 | Privileged access | FR, SEC | Must | 38 | Implemented by this SDK | Blocked by OQ-04; accept after OQ-17 | Auth SDK team | SDK-AUTH-FR-021, SDK-AUTH-FR-028 | AC1 | OQ-04, OQ-17 | SPEC-AUTH-007 |
| SDK-AUTH-FR-026 | Never trust identity headers | FR, SEC | Must | 38 | Implemented by this SDK | Blocked by OQ-09 | Auth SDK team | SDK-AUTH-FR-010, SDK-AUTH-FR-040 | AC1 | OQ-09 | SPEC-AUTH-004 |
| SDK-AUTH-FR-027 | Access decisions in-process | FR, ARC, DR | Must | 38 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-020 | AC1 | - | SPEC-AUTH-007 |
| SDK-AUTH-FR-028 | Step-up for insufficient assurance | FR, SEC, VE | Must | 39 | Implemented by this SDK | Blocked by OQ-04; accept after OQ-17, OQ-26, OQ-27 | Auth SDK team | SDK-AUTH-FR-021, SDK-AUTH-FR-050 | AC1 | OQ-04, OQ-17, OQ-26, OQ-27 | SPEC-AUTH-007 |
| SDK-AUTH-FR-030 | Workload identity for own calls | FR, SEC, INT | Must | 39 | Implemented by this SDK | Blocked by OQ-35 | Auth SDK team | SDK-AUTH-FR-035, SDK-AUTH-FR-046 | AC1 | OQ-35 | SPEC-AUTH-012 |
| SDK-AUTH-FR-031 | One workload credential | FR, INT | Should | 39 | Partially implemented by this SDK | Blocked by OQ-02, OQ-35 | Auth SDK team | SDK-AUTH-FR-030 | AC1 | OQ-02, OQ-35 | SPEC-AUTH-012 |
| SDK-AUTH-FR-032 | Outbound handler per client | FR, INT | Must | 40 | Implemented by this SDK | Blocked by OQ-35; accept after OQ-13, OQ-20, OQ-21, OQ-39 | Auth SDK team | SDK-AUTH-FR-011, SDK-AUTH-FR-030 | AC1 | OQ-13, OQ-20, OQ-21, OQ-35, OQ-39 | SPEC-AUTH-012 |
| SDK-AUTH-FR-033 | Propagate trace context | FR, INT | Must | 40 | Implemented by this SDK | Blocked by OQ-03 | Auth SDK team | SDK-AUTH-FR-032 | AC1 | OQ-03 | SPEC-AUTH-012 |
| SDK-AUTH-FR-034 | No user tokens outside UDP | FR, SEC, BR, VE | Must | 40 | Implemented by this SDK | Accept after OQ-20 | Auth SDK team | SDK-AUTH-FR-032 | AC1 | OQ-20 | SPEC-AUTH-012 |
| SDK-AUTH-FR-035 | Resilient dependency calls | FR, NFR | Must | 40 | Implemented by this SDK | Blocked by OQ-25 | Auth SDK team | - | AC1 | OQ-25 | SPEC-AUTH-013 |
| SDK-AUTH-FR-036 | User information only via IAM APIs | FR, ARC, SEC | Must | 40 | Implemented by this SDK | Ready | Auth SDK team | - | AC1 | - | SPEC-AUTH-001 |
| SDK-AUTH-FR-040 | Verify acting-for context | FR, SEC, INT | Must | 41 | Implemented by this SDK | Blocked by OQ-10, OQ-11; accept after OQ-12 | Auth SDK team | SDK-AUTH-FR-001, SDK-AUTH-FR-010, SDK-AUTH-FR-035 | AC1 | OQ-10, OQ-11, OQ-12 | SPEC-AUTH-008 |
| SDK-AUTH-FR-041 | Cache positive delegation decisions | FR, NFR, INT | Should | 41 | Implemented by this SDK | Blocked by OQ-02, OQ-11 | Auth SDK team | SDK-AUTH-FR-040, SDK-AUTH-FR-046 | AC1 | OQ-02, OQ-11 | SPEC-AUTH-008 |
| SDK-AUTH-FR-042 | Actor and represented party | FR | Must | 41 | Implemented by this SDK | Accept after OQ-28 | Auth SDK team | SDK-AUTH-FR-010, SDK-AUTH-FR-040 | AC1 | OQ-28 | SPEC-AUTH-009 |
| SDK-AUTH-FR-043 | Actor context for the Audit Trail SDK | FR, INT | Must | 41 | Implemented by this SDK | Blocked by OQ-02, OQ-05; accept after OQ-28 | Auth SDK team | SDK-AUTH-FR-042 | AC1 | OQ-02, OQ-05, OQ-28 | SPEC-AUTH-009 |
| SDK-AUTH-FR-044 | Delegation scope covers the permission | FR, SEC | Must | 42 | Implemented by this SDK | Blocked by OQ-11; accept after OQ-12 | Auth SDK team | SDK-AUTH-FR-020, SDK-AUTH-FR-040 | AC1 | OQ-11, OQ-12 | SPEC-AUTH-008 |
| SDK-AUTH-FR-045 | Actor context for message consumers | FR, INT | Must | 42 | Partially implemented by this SDK | Blocked by OQ-02, OQ-29 | Auth SDK team | SDK-AUTH-FR-043 | AC1 | OQ-02, OQ-29 | SPEC-AUTH-009 |
| SDK-AUTH-FR-046 | What is cached where | FR, SEC, ARC | Must | 42 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-002, SDK-AUTH-FR-030, SDK-AUTH-FR-041 | AC1 | - | SPEC-AUTH-013 |
| SDK-AUTH-FR-050 | Generic 401 | FR, VE | Must | 42 | Implemented by this SDK | Blocked by OQ-03 | Auth SDK team | - | AC1 | OQ-03 | SPEC-AUTH-005 |
| SDK-AUTH-FR-051 | Generic 403 | FR, VE | Must | 43 | Implemented by this SDK | Blocked by OQ-03 | Auth SDK team | - | AC1 | OQ-03 | SPEC-AUTH-005 |
| SDK-AUTH-FR-052 | Fail closed with 503 | FR, VE, SEC | Must | 43 | Implemented by this SDK | Blocked by OQ-03; accept after OQ-30 | Auth SDK team | SDK-AUTH-FR-002, SDK-AUTH-FR-035 | AC1 | OQ-03, OQ-30 | SPEC-AUTH-005 |
| SDK-AUTH-FR-060 | Security log events | FR, SEC | Must | 43 | Implemented by this SDK | Blocked by OQ-02 | Auth SDK team | SDK-AUTH-FR-050, SDK-AUTH-FR-051 | AC1 | OQ-02 | SPEC-AUTH-014 |
| SDK-AUTH-FR-061 | Metrics | FR | Must | 43 | Implemented by this SDK | Blocked by OQ-02 | Auth SDK team | - | AC1 | OQ-02 | SPEC-AUTH-014 |
| SDK-AUTH-FR-062 | Health contribution | FR | Should | 43 | Implemented by this SDK | Accept after OQ-23 | Auth SDK team | SDK-AUTH-FR-002, SDK-AUTH-FR-008 | AC1 | OQ-23 | SPEC-AUTH-014 |
| SDK-AUTH-FR-070 | Test kit | FR | Must | 44 | Implemented by this SDK | Accept after OQ-36 | Auth SDK team | SDK-AUTH-FR-010 | AC1 | OQ-36 | SPEC-AUTH-015 |
| SDK-AUTH-NFR-001 | Performance | NFR | Must | 44 | Implemented by this SDK | Blocked by OQ-32 | Auth SDK team | SDK-AUTH-FR-001, SDK-AUTH-FR-010 | None in SRS | OQ-32 | SPEC-AUTH-003 |
| SDK-AUTH-NFR-002 | Performance | NFR | Must | 44 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-030, SDK-AUTH-FR-032 | None in SRS | - | SPEC-AUTH-012 |
| SDK-AUTH-NFR-003 | Availability | NFR, SEC | Must | 44 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-002, SDK-AUTH-FR-052 | None in SRS | - | SPEC-AUTH-003 |
| SDK-AUTH-NFR-004 | Reliability | NFR | Must | 44 | Implemented by this SDK | Ready | Auth SDK team | - | None in SRS | - | SPEC-AUTH-013 |
| SDK-AUTH-NFR-005 | Compatibility | NFR, ARC | Must | 44 | Implemented by this SDK | Ready | Auth SDK team | - | None in SRS | - | SPEC-AUTH-001 |
| SDK-AUTH-NFR-006 | Maintainability | NFR | Must | 44 | Implemented by this SDK | Blocked by OQ-03, OQ-22 | Auth SDK team | - | None in SRS | OQ-03, OQ-22 | SPEC-AUTH-001 |
| SDK-AUTH-NFR-007 | Portability | NFR, ARC | Must | 44 | Implemented by this SDK | Blocked by OQ-32 | Auth SDK team | SDK-AUTH-FR-003, SDK-AUTH-FR-010 | None in SRS | OQ-32 | SPEC-AUTH-004 |
| SDK-AUTH-NFR-008 | Usability | NFR | Should | 44 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-006 | None in SRS | - | SPEC-AUTH-015 |
| SDK-AUTH-NFR-009 | Disaster recovery | NFR | Must | 44 | Partially implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-006 | None in SRS | - | SPEC-AUTH-002 |
| SDK-AUTH-SEC-001 | Security | SEC, ARC | Must | 44 | Implemented by this SDK | Ready | Auth SDK team | - | None in SRS | - | SPEC-AUTH-003 |
| SDK-AUTH-SEC-002 | Security | SEC | Must | 45 | Implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-060, SDK-AUTH-FR-061 | None in SRS | - | SPEC-AUTH-014 |
| SDK-AUTH-SEC-003 | Security | SEC, VE | Must | 45 | Implemented by this SDK | Blocked by OQ-19 | Auth SDK team | SDK-AUTH-FR-070 | None in SRS | OQ-19 | SPEC-AUTH-002 |
| SDK-AUTH-SEC-004 | Security | SEC | Must | 45 | Partially implemented by this SDK | Ready | Auth SDK team | SDK-AUTH-FR-002 | None in SRS | - | SPEC-AUTH-003 |
| SDK-AUTH-SEC-005 | Security | SEC | Must | 45 | Partially implemented by this SDK | Ready | Auth SDK team | - | None in SRS | - | SPEC-AUTH-001 |
| SDK-AUTH-OBS-001 | Observability | NFR | Must | 45 | Implemented by this SDK | Blocked by OQ-02 | Auth SDK team | SDK-AUTH-FR-061 | None in SRS | OQ-02 | SPEC-AUTH-014 |
| SDK-AUTH-OBS-002 | Observability | NFR | Must | 45 | Implemented by this SDK | Blocked by OQ-03 | Auth SDK team | SDK-AUTH-FR-050, SDK-AUTH-FR-051, SDK-AUTH-FR-052 | None in SRS | OQ-03 | SPEC-AUTH-014 |
| SDK-AUTH-OBS-003 | Observability | NFR | Should | 45 | Partially implemented by this SDK | Accept after OQ-34 | Auth SDK team | SDK-AUTH-FR-061 | None in SRS | OQ-34 | SPEC-AUTH-014 |

## Part A: Identity & Access Service

For Part A, "Depends on" lists the related SDK requirements.

| Requirement | Title | Type | Priority | Page | Disposition | Readiness | Responsible | Depends on | Acceptance criteria | Open questions | Specification |
|---|---|---|---|---|---|---|---|---|---|---|---|
| SS-IAM-FR-001 | Workforce identity pool | FR, SEC | Must | 17 | Implemented externally | External | DGE; ADAFSA IAM | SDK-AUTH-FR-003 | AC1 | - | - |
| SS-IAM-FR-002 | Customer identity pool | FR | Must | 18 | Implemented externally | External | ADAFSA IAM | SDK-AUTH-FR-003 | AC1, AC2 | OQ-19 | - |
| SS-IAM-FR-003 | UAE PASS federation | FR, INT | Must | 18 | Implemented externally | External | ADAFSA IAM; UAE PASS | SDK-AUTH-FR-010 | AC1 | - | - |
| SS-IAM-FR-004 | Further identity providers | FR, INT | Should | 18 | Implemented externally | External | ADAFSA IAM | SDK-AUTH-NFR-007 | AC1 | - | - |
| SS-IAM-FR-005 | External system clients | FR, SEC | Must | 18 | Partially implemented by this SDK | Blocked by OQ-05 | ADAFSA IAM | SDK-AUTH-FR-012 | AC1 | OQ-05 | SPEC-AUTH-004 |
| SS-IAM-FR-006 | Workload identity per service | FR, SEC | Must | 19 | Partially implemented by this SDK | Ready | Platform team | SDK-AUTH-FR-030, SDK-AUTH-FR-031 | AC1 | - | SPEC-AUTH-012 |
| SS-IAM-FR-007 | Alternative sign-in route | FR, BR | Must | 19 | Partially implemented by this SDK | Ready | ADAFSA IAM; registration service | SDK-AUTH-FR-028 | AC1, AC2 | - | SPEC-AUTH-007 |
| SS-IAM-FR-008 | Tenants per environment class | FR, SEC | Must | 19 | Partially implemented by this SDK | Blocked by OQ-19 | ADAFSA IAM; DGE | SDK-AUTH-FR-007 | AC1 | OQ-19 | SPEC-AUTH-002 |
| SS-IAM-FR-009 | Legacy account proof and link | FR, BR | Should | 20 | Implemented externally | External | IAM integration components; Customer MDM | - | AC1, AC2 | - | - |
| SS-IAM-FR-010 | Single token source | ARC, SEC | Must | 20 | Partially implemented by this SDK | Accept after OQ-36 | ADAFSA IAM | SDK-AUTH-FR-003 | AC1 | OQ-36 | SPEC-AUTH-003 |
| SS-IAM-FR-011 | Supported flows | FR, SEC | Must | 20 | Implemented externally | External | ADAFSA IAM; channels | SDK-AUTH-FR-030, SDK-AUTH-FR-032 | AC1 | - | - |
| SS-IAM-FR-012 | API resources, scopes and audiences | FR, ARC | Must | 21 | Partially implemented by this SDK | Ready | ADAFSA IAM; service teams | SDK-AUTH-FR-001, SDK-AUTH-FR-032 | AC1 | - | SPEC-AUTH-003, SPEC-AUTH-012 |
| SS-IAM-FR-013 | Token lifetimes | FR, SEC | Must | 21 | Partially implemented by this SDK | Ready | ADAFSA IAM | SDK-AUTH-FR-001 | AC1 | - | SPEC-AUTH-003 |
| SS-IAM-FR-014 | Signing key rollover | FR, SEC | Must | 21 | Partially implemented by this SDK | Ready | Identity platform | SDK-AUTH-FR-002 | AC1 | - | SPEC-AUTH-003 |
| SS-IAM-FR-015 | Claims for the UDP principal | FR, SEC | Must | 21 | Implemented externally | External | ADAFSA IAM | SDK-AUTH-FR-010 | AC1 | - | - |
| SS-IAM-FR-016 | Assurance level claim | FR, SEC | Must | 21 | Partially implemented by this SDK | Accept after OQ-17 | ADAFSA IAM | SDK-AUTH-FR-010, SDK-AUTH-FR-021 | AC1 | OQ-17 | SPEC-AUTH-004, SPEC-AUTH-007 |
| SS-IAM-FR-017 | Claims enrichment | FR, INT | Should | 22 | Implemented externally | External | IAM integration components | - | AC1 | - | - |
| SS-IAM-FR-020 | Roles and scopes as code | FR, SEC | Must | 22 | Implemented externally | External | Service teams; ADAFSA IAM; DGE | SDK-AUTH-FR-020 | AC1 | - | - |
| SS-IAM-FR-021 | Group-based workforce roles | FR, BR | Must | 22 | Partially implemented by this SDK | Blocked by OQ-37 | DGE; ADAFSA IAM | SDK-AUTH-FR-008 | AC1 | OQ-37 | SPEC-AUTH-011 |
| SS-IAM-FR-022 | Roles in tokens, not groups | FR, ARC | Must | 23 | Implemented externally | External | ADAFSA IAM | SDK-AUTH-FR-010 | AC1 | - | - |
| SS-IAM-FR-023 | Default customer role | FR, BR | Should | 23 | Implemented externally | External | ADAFSA IAM | SDK-AUTH-FR-021 | AC1 | - | - |
| SS-IAM-FR-024 | Organizational units | FR, INT | Must | 23 | Implemented externally | External | DGE; IAM integration components | SDK-AUTH-FR-017 | AC1 | OQ-17 | - |
| SS-IAM-FR-030 | Just-in-time privileged roles | FR, SEC | Must | 23 | Implemented externally | External | ADAFSA IAM; DGE | SDK-AUTH-FR-025 | AC1 | - | - |
| SS-IAM-FR-031 | Access reviews | FR, SEC | Should | 24 | Implemented externally | External | ADAFSA IAM; DGE | - | AC1 | - | - |
| SS-IAM-FR-032 | Emergency access accounts | FR, SEC | Must | 24 | Implemented externally | External | ADAFSA IAM; DGE | - | AC1 | - | - |
| SS-IAM-FR-040 | Acting user only | ARC, BR | Must | 24 | Partially implemented by this SDK | Ready | ADAFSA IAM; Delegation Service | SDK-AUTH-FR-040 | AC1 | - | SPEC-AUTH-008 |
| SS-IAM-FR-041 | TAMM as a channel | FR, INT, BR | Should | 25 | Partially implemented by this SDK | Blocked by OQ-09 | ADAFSA IAM; TAMM | SDK-AUTH-FR-003, SDK-AUTH-FR-015 | AC1 | OQ-09 | SPEC-AUTH-003, SPEC-AUTH-010 |
| SS-IAM-FR-050 | Identity profile | FR, INT | Must | 25 | Implemented externally | External | IAM integration components | SDK-AUTH-FR-036 | AC1 | - | - |
| SS-IAM-FR-051 | Local token validation | FR, ARC | Should | 25 | Partially implemented by this SDK | Ready | ADAFSA IAM; all consumers | SDK-AUTH-FR-001 | AC1 | - | SPEC-AUTH-003 |
| SS-IAM-FR-052 | User lookup and role administration | FR, SEC | Must | 25 | Implemented externally | External | IAM integration components | SDK-AUTH-FR-036 | AC1, AC2 | - | - |
| SS-IAM-FR-053 | Protected API | SEC, INT | Must | 26 | Partially implemented by this SDK | Ready | IAM integration components | SDK-AUTH-FR-005, SDK-AUTH-FR-006 | AC1 | - | SPEC-AUTH-002, SPEC-AUTH-006 |
| SS-IAM-FR-054 | Common API rules | FR, INT | Must | 26 | Implemented externally | External | IAM integration components | SDK-AUTH-FR-050 | AC1 | - | - |
| SS-IAM-FR-055 | Organizational-unit queries | FR, INT | Should | 26 | Implemented externally | External | IAM integration components | SDK-AUTH-FR-017 | AC1 | - | - |
| SS-IAM-FR-056 | Identity governance connector | FR, INT | Must | 26 | Implemented externally | External | IAM integration components; DGE | - | AC1, AC2 | OQ-37, OQ-38 | - |
| SS-IAM-FR-060 | Workforce leaver | FR, SEC, BR | Must | 27 | Partially implemented by this SDK | Ready | DGE; ADAFSA IAM | SDK-AUTH-FR-008 | AC1 | - | SPEC-AUTH-011 |
| SS-IAM-FR-061 | Customer self-service | FR | Should | 27 | Implemented externally | External | ADAFSA IAM; channels | - | AC1 | - | - |
| SS-IAM-FR-062 | Identity lifecycle events | FR, INT | Must | 27 | Implemented externally | External | IAM integration components | SDK-AUTH-FR-008 | AC1 | OQ-14, OQ-37 | - |
| SS-IAM-FR-063 | Customer MDM link | FR, INT, BR | Must | 28 | Implemented externally | External | Customer MDM; IAM integration components | SDK-AUTH-FR-013 | AC1, AC2 | - | - |
| SS-IAM-FR-064 | Audit of identity administration | FR, SEC | Must | 28 | Partially implemented by this SDK | Ready | IAM integration components | SDK-AUTH-FR-043 | AC1 | - | SPEC-AUTH-009 |
| SS-IAM-FR-065 | Disable and enable customer accounts | FR, SEC | Must | 28 | Partially implemented by this SDK | Ready | IAM integration components | SDK-AUTH-FR-008 | AC1 | - | SPEC-AUTH-011 |
| SS-IAM-FR-070 | Identity logs | NFR | Must | 29 | Implemented externally | External | ADAFSA IAM; DGE | - | AC1 | - | - |
| SS-IAM-FR-071 | Telemetry of integration components | NFR | Must | 29 | Implemented externally | External | IAM integration components | - | AC1 | - | - |
| SS-IAM-FR-072 | Identity alerts | NFR, SEC | Must | 29 | Implemented externally | External | ADAFSA operations | - | AC1 | - | - |
| SS-IAM-FR-080 | Web portals through the BFF | ARC, SEC | Must | 29 | Implemented externally | External | BFF teams | - | AC1 | - | - |
| SS-IAM-FR-081 | Mobile apps | ARC, SEC | Must | 29 | Implemented externally | External | Mobile teams | - | AC1 | - | - |
| SS-IAM-FR-082 | Validation at entry and boundary | ARC, SEC | Must | 30 | Partially implemented by this SDK | Ready | API Management team | SDK-AUTH-FR-001, SDK-AUTH-FR-023 | AC1 | - | SPEC-AUTH-003, SPEC-AUTH-006 |
| SS-IAM-NFR-001 | Availability | NFR | Must | 30 | Implemented externally | External | IAM integration components | - | None in SRS | - | - |
| SS-IAM-NFR-002 | Availability | NFR | Must | 30 | Implemented externally | External | IAM integration components | - | None in SRS | - | - |
| SS-IAM-NFR-003 | Performance | NFR | Should | 30 | Implemented externally | External | IAM integration components | - | None in SRS | - | - |
| SS-IAM-NFR-004 | Scalability | NFR | Must | 30 | Implemented externally | External | ADAFSA IAM | - | None in SRS | - | - |
| SS-IAM-NFR-005 | Portability | ARC, NFR | Must | 30 | Partially implemented by this SDK | Ready | ADAFSA IAM; consumers | SDK-AUTH-FR-010, SDK-AUTH-NFR-007 | None in SRS | - | SPEC-AUTH-004 |
| SS-IAM-NFR-006 | Data residency | NFR, SEC | Must | 30 | Implemented externally | External | ADAFSA; DGE; Microsoft | - | None in SRS | - | - |
| SS-IAM-NFR-007 | Localization | NFR | Must | 30 | Implemented externally | External | ADAFSA IAM | - | None in SRS | - | - |
| SS-IAM-SEC-001 | Security | SEC | Must | 30 | Implemented externally | External | ADAFSA IAM; DGE | SDK-AUTH-FR-021 | None in SRS | - | - |
| SS-IAM-SEC-002 | Security | SEC | Must | 31 | Implemented externally | External | ADAFSA IAM; DGE | - | None in SRS | - | - |
| SS-IAM-SEC-003 | Security | SEC | Must | 31 | Implemented externally | External | Identity platform | - | None in SRS | - | - |
| SS-IAM-SEC-004 | Security | SEC | Must | 31 | Implemented externally | External | ADAFSA IAM | SDK-AUTH-SEC-002 | None in SRS | - | - |
| SS-IAM-SEC-005 | Security | SEC | Must | 31 | Implemented externally | External | ADAFSA IAM; DGE | - | None in SRS | - | - |
| SS-IAM-SEC-006 | Security | SEC | Must | 31 | Implemented externally | External | ADAFSA IAM; service teams | SDK-AUTH-FR-020 | None in SRS | - | - |
| SS-IAM-OBS-001 | Observability | NFR | Must | 31 | Implemented externally | External | ADAFSA operations | - | None in SRS | - | - |
| SS-IAM-OBS-002 | Observability | NFR | Should | 31 | Implemented externally | External | ADAFSA operations | - | None in SRS | - | - |

## Validation and error rules

| ID | Rule | Related | Disposition | Specification |
|---|---|---|---|---|
| SS-IAM-VE-001 | UAE PASS unavailable or returns an error | SS-IAM-FR-003, SS-IAM-FR-072 | Implemented externally | - |
| SS-IAM-VE-002 | User cancels or fails MFA | SS-IAM-SEC-001 | Implemented externally | - |
| SS-IAM-VE-003 | Disabled or blocked account signs in | SS-IAM-FR-060 | Implemented externally | - |
| SS-IAM-VE-004 | Client presents an expired or revoked certificate | SS-IAM-FR-005 | Implemented externally | - |
| SS-IAM-VE-005 | Claims enrichment endpoint times out | SS-IAM-FR-017 | Implemented externally | - |
| SS-IAM-VE-006 | Identity Integration API called by an unauthorized client | SS-IAM-FR-052, SS-IAM-FR-053 | Implemented externally | - |
| SS-IAM-VE-007 | Configuration drift detected in a tenant | SS-IAM-SEC-005 | Implemented externally | - |
| SS-IAM-VE-008 | Identity event cannot be published | SS-IAM-FR-062 | Implemented externally | - |
| SDK-AUTH-VE-001 | No Authorization header on a protected endpoint | SDK-AUTH-FR-005, SDK-AUTH-FR-050 | Implemented by this SDK | SPEC-AUTH-005, SPEC-AUTH-006 |
| SDK-AUTH-VE-002 | Token expired or not yet valid | SDK-AUTH-FR-001, SDK-AUTH-FR-050 | Implemented by this SDK | SPEC-AUTH-003, SPEC-AUTH-005 |
| SDK-AUTH-VE-003 | Invalid signature or unknown key after one metadata refresh | SDK-AUTH-FR-001, SDK-AUTH-FR-002 | Implemented by this SDK | SPEC-AUTH-003 |
| SDK-AUTH-VE-004 | Untrusted issuer, wrong audience or disallowed algorithm | SDK-AUTH-FR-001, SDK-AUTH-FR-003 | Implemented by this SDK | SPEC-AUTH-003 |
| SDK-AUTH-VE-005 | ID token or other non-access token presented | SDK-AUTH-FR-004 | Implemented by this SDK | SPEC-AUTH-003 |
| SDK-AUTH-VE-006 | Valid token without the required permission | SDK-AUTH-FR-020, SDK-AUTH-FR-051 | Implemented by this SDK | SPEC-AUTH-005, SPEC-AUTH-007 |
| SDK-AUTH-VE-007 | Acting-for context not confirmed or not covering the permission | SDK-AUTH-FR-040, SDK-AUTH-FR-044 | Implemented by this SDK | SPEC-AUTH-008 |
| SDK-AUTH-VE-008 | Delegation resolver unavailable or circuit open | SDK-AUTH-FR-035, SDK-AUTH-FR-052 | Implemented by this SDK | SPEC-AUTH-005, SPEC-AUTH-013 |
| SDK-AUTH-VE-009 | Issuer metadata unreachable, cached keys still valid | SDK-AUTH-FR-062, SDK-AUTH-NFR-003 | Implemented by this SDK | SPEC-AUTH-003, SPEC-AUTH-014 |
| SDK-AUTH-VE-010 | Issuer metadata unreachable, no valid cached keys | SDK-AUTH-FR-052 | Implemented by this SDK | SPEC-AUTH-005 |
| SDK-AUTH-VE-011 | Outbound token acquisition fails | SDK-AUTH-FR-030, SDK-AUTH-FR-035 | Implemented by this SDK | SPEC-AUTH-012, SPEC-AUTH-013 |
| SDK-AUTH-VE-012 | Test issuer configured in UAT, PROD or DR | SDK-AUTH-SEC-003 | Implemented by this SDK | SPEC-AUTH-002 |
| SDK-AUTH-VE-013 | Non-production issuer configured in UAT, PROD or DR | SDK-AUTH-FR-007 | Implemented by this SDK | SPEC-AUTH-002 |
| SDK-AUTH-VE-014 | Asserted end-user from a client not trusted for assertion | SDK-AUTH-FR-015 | Requires clarification | SPEC-AUTH-010 |
| SDK-AUTH-VE-015 | User below the minimum assurance level of the permission | SDK-AUTH-FR-021, SDK-AUTH-FR-028 | Implemented by this SDK | SPEC-AUTH-007 |
| SDK-AUTH-VE-016 | Token issued before a RoleAssignmentChanged or IdentityDisabled event of its subject | SDK-AUTH-FR-008 | Implemented by this SDK | SPEC-AUTH-011 |

## Use cases

| ID | Use case | Related requirements | Specification |
|---|---|---|---|
| SS-IAM-UC-001 | Signs up and signs in to the public portal with UAE PASS and receives a UDP session. | SS-IAM-FR-002, SS-IAM-FR-003, SS-IAM-FR-011 | - |
| SS-IAM-UC-002 | Signs in with UAE PASS and selects an establishment to act for; the delegation is verified per request. | SS-IAM-FR-003, SS-IAM-FR-040, SDK-AUTH-FR-040 | SPEC-AUTH-008 |
| SS-IAM-UC-003 | Signs in to the private mobile app with single sign-on and MFA and receives the roles and organizational unit of their group. | SS-IAM-FR-001, SS-IAM-FR-011, SS-IAM-FR-021, SS-IAM-FR-024 | SPEC-AUTH-011 |
| SS-IAM-UC-004 | Activates a privileged role for a limited time with approval to change production configuration. | SS-IAM-FR-030 | - |
| SS-IAM-UC-005 | Obtains a token with a certificate and calls an API through the External / Gov gateway. | SS-IAM-FR-005, SS-IAM-FR-011 | SPEC-AUTH-004 |
| SS-IAM-UC-006 | Calls another service and Azure resources with its own workload identity. | SS-IAM-FR-006, SDK-AUTH-FR-030 | SPEC-AUTH-012 |
| SS-IAM-UC-007 | Registers a new API resource with its scopes and application roles through the pipeline. | SS-IAM-FR-012, SS-IAM-FR-020 | SPEC-AUTH-003, SPEC-AUTH-012 |
| SS-IAM-UC-008 | An employee leaves; sign-in is blocked, roles are removed and events are published. | SS-IAM-FR-060, SS-IAM-FR-062 | SPEC-AUTH-011 |
| SS-IAM-UC-009 | Receives an IdentityRegistered event and links the identity to a customer record. | SS-IAM-FR-062, SS-IAM-FR-063 | - |
| SS-IAM-UC-010 | Validates a token locally with a maintained OpenID Connect library under the same rules. | SS-IAM-FR-051, SS-IAM-DEV-004 | SPEC-AUTH-003 |
| SS-IAM-UC-011 | Signs up through the alternative sign-in route at Basic assurance; the registration goes to officer review in the consuming service. | SS-IAM-FR-007, SS-IAM-FR-016 | SPEC-AUTH-004, SPEC-AUTH-007 |
| SS-IAM-UC-012 | Signs in with UAE PASS, proves control of a legacy account with a one-time code and has it linked to the same Profile ID. | SS-IAM-FR-009, SS-IAM-FR-063 | - |
| SS-IAM-UC-013 | Disables a customer account; sign-in is refused and IdentityDisabled is published. | SS-IAM-FR-062, SS-IAM-FR-065 | SPEC-AUTH-011 |
| SS-IAM-UC-014 | Aggregates UDP accounts and roles and grants or removes a role; the new roles apply in the next token and older tokens are rejected within 5 minutes. | SS-IAM-FR-021, SS-IAM-FR-056, SDK-AUTH-FR-008 | SPEC-AUTH-011 |
| SDK-AUTH-UC-001 | Protects an API endpoint with a declared permission; unauthenticated and unauthorized calls are rejected without extra code. | SDK-AUTH-FR-001, SDK-AUTH-FR-005, SDK-AUTH-FR-006, SDK-AUTH-FR-020 | SPEC-AUTH-002, SPEC-AUTH-003, SPEC-AUTH-006, SPEC-AUTH-007 |
| SDK-AUTH-UC-002 | A signed-in customer calls a service API; the service validates the token, builds the UDP principal and authorizes the call. | SDK-AUTH-FR-001, SDK-AUTH-FR-002, SDK-AUTH-FR-003, SDK-AUTH-FR-004, SDK-AUTH-FR-005, SDK-AUTH-FR-006, SDK-AUTH-FR-007, SDK-AUTH-FR-008, SDK-AUTH-FR-010, SDK-AUTH-FR-011, SDK-AUTH-FR-012, SDK-AUTH-FR-013, SDK-AUTH-FR-014, SDK-AUTH-FR-020, SDK-AUTH-FR-021 | SPEC-AUTH-002, SPEC-AUTH-003, SPEC-AUTH-004, SPEC-AUTH-006, SPEC-AUTH-007, SPEC-AUTH-011 |
| SDK-AUTH-UC-003 | A user acting on behalf of an establishment calls an API; the SDK verifies the delegation and its scope. | SDK-AUTH-FR-040, SDK-AUTH-FR-041, SDK-AUTH-FR-042, SDK-AUTH-FR-043, SDK-AUTH-FR-044 | SPEC-AUTH-008, SPEC-AUTH-009 |
| SDK-AUTH-UC-004 | A worker calls another service and Azure resources with its own workload identity, without secrets. | SDK-AUTH-FR-030, SDK-AUTH-FR-031, SDK-AUTH-FR-033 | SPEC-AUTH-012 |
| SDK-AUTH-UC-005 | A service calls a downstream service in the user context with an on-behalf-of token for the downstream audience, or by forwarding the user token inside one service boundary when approved. | SDK-AUTH-FR-032, SDK-AUTH-FR-033, SDK-AUTH-FR-034 | SPEC-AUTH-012 |
| SDK-AUTH-UC-006 | An external system calls an API with a client-credential token; the SDK identifies it as ExternalSystem and applies application-role policies. | SDK-AUTH-FR-012, SDK-AUTH-FR-015, SDK-AUTH-FR-021 | SPEC-AUTH-004, SPEC-AUTH-007, SPEC-AUTH-010 |
| SDK-AUTH-UC-007 | IAM rolls over its signing keys; services accept tokens signed with the new key without restart. | SDK-AUTH-FR-002, SS-IAM-FR-014 | SPEC-AUTH-003 |
| SDK-AUTH-UC-008 | ADAFSA replaces the IAM product; services keep working after the issuer and claims mapping configuration is changed. | SDK-AUTH-FR-003, SDK-AUTH-FR-010, SDK-AUTH-NFR-007 | SPEC-AUTH-003, SPEC-AUTH-004 |
| SDK-AUTH-UC-009 | Automated tests issue test tokens for any principal and permission combination in DEV and TEST. | SDK-AUTH-FR-070 | SPEC-AUTH-015 |
| SDK-AUTH-UC-010 | A consumer processes a message raised by a delegated request; audit events show the original actor and represented party. | SDK-AUTH-FR-043, SDK-AUTH-FR-045 | SPEC-AUTH-009 |
| SDK-AUTH-UC-011 | Performs a privileged operation that needs an admin role and a minimum assurance level. | SDK-AUTH-FR-021, SDK-AUTH-FR-025 | SPEC-AUTH-007 |
| SDK-AUTH-UC-012 | Starts an operation that needs a higher assurance level and is sent back to sign in at that level. | SDK-AUTH-FR-021, SDK-AUTH-FR-028 | SPEC-AUTH-007 |
| SDK-AUTH-UC-013 | Reads public data with a channel client token and no end-user; only the public projection is returned. | SDK-AUTH-FR-005 | SPEC-AUTH-006 |
| SDK-AUTH-UC-014 | Removes a role from a user; within 5 minutes every service rejects the user's older tokens and the BFF obtains a new token. | SDK-AUTH-FR-008, SS-IAM-FR-021, SS-IAM-FR-062 | SPEC-AUTH-011 |

## Decisions

| ID | Effect |
|---|---|
| DR-01 | Binding for SPEC-AUTH-003 and SPEC-AUTH-012 |
| DR-02 | Binding for SPEC-AUTH-007 |
| DR-03 | Binding for SPEC-AUTH-003 and SPEC-AUTH-004 |
| DR-04 | External. Sets the typical issuer list |
| DR-05 | External. Sets assurance values read by SPEC-AUTH-004 |
| DR-06 | Binding for SPEC-AUTH-010 |
