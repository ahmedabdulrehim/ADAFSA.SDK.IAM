# Backlog Traceability Matrix

## From requirement to story

| Requirement | Title | Specification | Epics | Stories | Tasks |
|---|---|---|---|---|---|
| SDK-AUTH-FR-001 | Validate every access token | SPEC-AUTH-003 | EPIC-002 | US-008 | 3 |
| SDK-AUTH-FR-002 | Signing key discovery and rollover | SPEC-AUTH-003 | EPIC-002 | US-011 | 3 |
| SDK-AUTH-FR-003 | Several trusted issuers | SPEC-AUTH-003 | EPIC-002 | US-009 | 2 |
| SDK-AUTH-FR-004 | Access tokens only | SPEC-AUTH-003 | EPIC-002 | US-010 | 2 |
| SDK-AUTH-FR-005 | Protected by default | SPEC-AUTH-006 | EPIC-003 | US-017, US-018 | 6 |
| SDK-AUTH-FR-006 | One-line registration | SPEC-AUTH-002 | EPIC-001, EPIC-003 | US-001, US-007, US-017 | 10 |
| SDK-AUTH-FR-007 | Environment issuer guard | SPEC-AUTH-002 | EPIC-001 | US-006 | 2 |
| SDK-AUTH-FR-008 | Reject tokens issued before a revocation event | SPEC-AUTH-011 | EPIC-006, EPIC-009 | US-028, US-029, US-046 | 8 |
| SDK-AUTH-FR-010 | Map to the UDP principal | SPEC-AUTH-004 | EPIC-002 | US-012, US-013 | 5 |
| SDK-AUTH-FR-011 | Principal accessor | SPEC-AUTH-004 | EPIC-002 | US-015 | 3 |
| SDK-AUTH-FR-012 | Principal type | SPEC-AUTH-004 | EPIC-002 | US-014 | 2 |
| SDK-AUTH-FR-013 | Stable identity key | SPEC-AUTH-004 | EPIC-002 | US-012 | 3 |
| SDK-AUTH-FR-014 | Identity tenant | SPEC-AUTH-004 | EPIC-002 | US-012 | 3 |
| SDK-AUTH-FR-015 | Asserted end-user from TAMM | SPEC-AUTH-010 | EPIC-001, EPIC-005 | US-001, US-027 | 7 |
| SDK-AUTH-FR-016 | No business tenant from tokens | SPEC-AUTH-004 | EPIC-002 | US-012 | 3 |
| SDK-AUTH-FR-017 | Organizational unit | SPEC-AUTH-004 | EPIC-002 | US-013 | 2 |
| SDK-AUTH-FR-020 | Permission-based policies | SPEC-AUTH-007 | EPIC-004 | US-019 | 3 |
| SDK-AUTH-FR-021 | Standard requirement types | SPEC-AUTH-007 | EPIC-004, EPIC-005 | US-021, US-023 | 6 |
| SDK-AUTH-FR-022 | Resource-level extension point | SPEC-AUTH-007 | EPIC-004 | US-022 | 2 |
| SDK-AUTH-FR-023 | Enforce at the boundary | SPEC-AUTH-006 | EPIC-003 | US-017 | 4 |
| SDK-AUTH-FR-024 | No trust from network location | SPEC-AUTH-006 | EPIC-003 | US-017 | 4 |
| SDK-AUTH-FR-025 | Privileged access | SPEC-AUTH-007 | EPIC-004 | US-021 | 2 |
| SDK-AUTH-FR-026 | Never trust identity headers | SPEC-AUTH-004 | EPIC-002 | US-012 | 3 |
| SDK-AUTH-FR-027 | Access decisions in-process | SPEC-AUTH-007 | EPIC-004 | US-020 | 2 |
| SDK-AUTH-FR-028 | Step-up for insufficient assurance | SPEC-AUTH-007 | EPIC-004 | US-021 | 2 |
| SDK-AUTH-FR-030 | Workload identity for own calls | SPEC-AUTH-012 | EPIC-007 | US-031 | 3 |
| SDK-AUTH-FR-031 | One workload credential | SPEC-AUTH-012 | EPIC-007 | US-031 | 3 |
| SDK-AUTH-FR-032 | Outbound handler per client | SPEC-AUTH-012 | EPIC-007 | US-033 | 3 |
| SDK-AUTH-FR-033 | Propagate trace context | SPEC-AUTH-012 | EPIC-007 | US-032 | 3 |
| SDK-AUTH-FR-034 | No user tokens outside UDP | SPEC-AUTH-012 | EPIC-007 | US-032 | 3 |
| SDK-AUTH-FR-035 | Resilient dependency calls | SPEC-AUTH-013 | EPIC-001, EPIC-005 | US-030, US-023 | 6 |
| SDK-AUTH-FR-036 | User information only via IAM APIs | SPEC-AUTH-001 | EPIC-001 | US-004 | 3 |
| SDK-AUTH-FR-040 | Verify acting-for context | SPEC-AUTH-008 | EPIC-005 | US-023 | 4 |
| SDK-AUTH-FR-041 | Cache positive delegation decisions | SPEC-AUTH-008 | EPIC-005 | US-024 | 3 |
| SDK-AUTH-FR-042 | Actor and represented party | SPEC-AUTH-009 | EPIC-005 | US-025 | 2 |
| SDK-AUTH-FR-043 | Actor context for the Audit Trail SDK | SPEC-AUTH-009 | EPIC-005 | US-025 | 2 |
| SDK-AUTH-FR-044 | Delegation scope covers the permission | SPEC-AUTH-008 | EPIC-005 | US-023 | 4 |
| SDK-AUTH-FR-045 | Actor context for message consumers | SPEC-AUTH-009 | EPIC-005 | US-026 | 2 |
| SDK-AUTH-FR-046 | What is cached where | SPEC-AUTH-013 | EPIC-009 | US-034 | 2 |
| SDK-AUTH-FR-050 | Generic 401 | SPEC-AUTH-005 | EPIC-002, EPIC-003 | US-008, US-047 | 5 |
| SDK-AUTH-FR-051 | Generic 403 | SPEC-AUTH-005 | EPIC-001, EPIC-003 | US-016, US-047 | 4 |
| SDK-AUTH-FR-052 | Fail closed with 503 | SPEC-AUTH-005 | EPIC-002, EPIC-003 | US-011, US-047 | 5 |
| SDK-AUTH-FR-060 | Security log events | SPEC-AUTH-014 | EPIC-001, EPIC-008 | US-035, US-036 | 5 |
| SDK-AUTH-FR-061 | Metrics | SPEC-AUTH-014 | EPIC-008 | US-036 | 3 |
| SDK-AUTH-FR-062 | Health contribution | SPEC-AUTH-014 | EPIC-008 | US-038 | 2 |
| SDK-AUTH-FR-070 | Test kit | SPEC-AUTH-015 | EPIC-001, EPIC-009 | US-039, US-040 | 4 |
| SDK-AUTH-NFR-001 | Performance | SPEC-AUTH-003 | EPIC-009 | US-042 | 2 |
| SDK-AUTH-NFR-002 | Performance | SPEC-AUTH-012 | EPIC-007 | US-032 | 3 |
| SDK-AUTH-NFR-003 | Availability | SPEC-AUTH-003 | EPIC-002 | US-011 | 3 |
| SDK-AUTH-NFR-004 | Reliability | SPEC-AUTH-013 | EPIC-001, EPIC-009 | US-004, US-034 | 5 |
| SDK-AUTH-NFR-005 | Compatibility | SPEC-AUTH-001 | EPIC-001 | US-002 | 3 |
| SDK-AUTH-NFR-006 | Maintainability | SPEC-AUTH-001 | EPIC-001, EPIC-009 | US-001, US-003, US-004, US-044, US-045 | 16 |
| SDK-AUTH-NFR-007 | Portability | SPEC-AUTH-004 | EPIC-009 | US-041 | 2 |
| SDK-AUTH-NFR-008 | Usability | SPEC-AUTH-015 | EPIC-009 | US-043 | 2 |
| SDK-AUTH-NFR-009 | Disaster recovery | SPEC-AUTH-002 | EPIC-001 | US-006 | 2 |
| SDK-AUTH-SEC-001 | Security | SPEC-AUTH-003 | EPIC-001 | US-004 | 3 |
| SDK-AUTH-SEC-002 | Security | SPEC-AUTH-014 | EPIC-001, EPIC-008 | US-035, US-036 | 5 |
| SDK-AUTH-SEC-003 | Security | SPEC-AUTH-002 | EPIC-001 | US-006 | 2 |
| SDK-AUTH-SEC-004 | Security | SPEC-AUTH-003 | EPIC-001 | US-005 | 3 |
| SDK-AUTH-SEC-005 | Security | SPEC-AUTH-001 | EPIC-001, EPIC-009 | US-004, US-044 | 7 |
| SDK-AUTH-OBS-001 | Observability | SPEC-AUTH-014 | EPIC-008 | US-037 | 2 |
| SDK-AUTH-OBS-002 | Observability | SPEC-AUTH-014 | EPIC-008 | US-037 | 2 |
| SDK-AUTH-OBS-003 | Observability | SPEC-AUTH-014 | EPIC-008 | US-038 | 2 |

## SDK share of Part A

| Requirement | Title | Stories |
|---|---|---|
| SS-IAM-FR-005 | External system clients | US-014 |
| SS-IAM-FR-006 | Workload identity per service | US-031 |
| SS-IAM-FR-007 | Alternative sign-in route | US-021 |
| SS-IAM-FR-008 | Tenants per environment class | US-006 |
| SS-IAM-FR-010 | Single token source | US-009 |
| SS-IAM-FR-012 | API resources, scopes and audiences | US-008, US-033 |
| SS-IAM-FR-013 | Token lifetimes | US-008 |
| SS-IAM-FR-014 | Signing key rollover | US-011 |
| SS-IAM-FR-016 | Assurance level claim | US-012, US-013, US-021, US-023 |
| SS-IAM-FR-021 | Group-based workforce roles | US-028, US-029, US-046 |
| SS-IAM-FR-040 | Acting user only | US-023 |
| SS-IAM-FR-041 | TAMM as a channel | US-001, US-009, US-027 |
| SS-IAM-FR-051 | Local token validation | US-008 |
| SS-IAM-FR-053 | Protected API | US-001, US-007, US-017, US-018 |
| SS-IAM-FR-060 | Workforce leaver | US-028, US-029, US-046 |
| SS-IAM-FR-064 | Audit of identity administration | US-025 |
| SS-IAM-FR-065 | Disable and enable customer accounts | US-028, US-029, US-046 |
| SS-IAM-FR-082 | Validation at entry and boundary | US-008, US-017 |
| SS-IAM-NFR-005 | Portability | US-012, US-013, US-041 |

## From specification criterion to story

| Criterion | Requirement | Story |
|---|---|---|
| AC-001-01 | SDK-AUTH-NFR-005 | US-002 |
| AC-001-02 | SDK-AUTH-NFR-006 | US-045 |
| AC-001-03 | SDK-AUTH-NFR-006 | US-004 |
| AC-001-04 | SDK-AUTH-SEC-005 | US-004 |
| AC-001-05 | SDK-AUTH-FR-036 | US-004 |
| AC-001-06 | SDK-AUTH-NFR-006 | US-003 |
| AC-001-07 | SDK-AUTH-NFR-006 | US-045 |
| AC-002-01 | SDK-AUTH-FR-006 | US-017 |
| AC-002-02 | SDK-AUTH-FR-007 | US-006 |
| AC-002-03 | SDK-AUTH-FR-007 | US-006 |
| AC-002-04 | SDK-AUTH-SEC-003 | US-006 |
| AC-002-05 | SDK-AUTH-SEC-003 | US-006 |
| AC-002-06 | SDK-AUTH-NFR-009 | US-006 |
| AC-003-01 | SDK-AUTH-FR-001 | US-008 |
| AC-003-02 | SDK-AUTH-FR-001 | US-008 |
| AC-003-03 | SDK-AUTH-FR-002 | US-011 |
| AC-003-04 | SDK-AUTH-FR-002 | US-011 |
| AC-003-05 | SDK-AUTH-FR-003 | US-009 |
| AC-003-06 | SDK-AUTH-FR-003 | US-009 |
| AC-003-07 | SDK-AUTH-FR-004 | US-010 |
| AC-003-08 | SDK-AUTH-FR-004 | US-010 |
| AC-003-09 | SDK-AUTH-NFR-001 | US-042 |
| AC-003-10 | SDK-AUTH-NFR-003 | US-011 |
| AC-003-11 | SDK-AUTH-SEC-001 | US-004 |
| AC-003-12 | SDK-AUTH-SEC-004 | US-005 |
| AC-004-01 | SDK-AUTH-FR-010 | US-012 |
| AC-004-02 | SDK-AUTH-FR-011 | US-015 |
| AC-004-03 | SDK-AUTH-FR-012 | US-014 |
| AC-004-04 | SDK-AUTH-FR-013 | US-012 |
| AC-004-05 | SDK-AUTH-FR-014 | US-012 |
| AC-004-06 | SDK-AUTH-FR-016 | US-012 |
| AC-004-07 | SDK-AUTH-FR-017 | US-013 |
| AC-004-08 | SDK-AUTH-FR-026 | US-012 |
| AC-004-09 | SDK-AUTH-NFR-007 | US-041 |
| AC-004-10 | SDK-AUTH-FR-010 | US-013 |
| AC-005-01 | SDK-AUTH-FR-050 | US-008 |
| AC-005-02 | SDK-AUTH-FR-050 | US-008 |
| AC-005-03 | SDK-AUTH-FR-051 | US-016 |
| AC-005-04 | SDK-AUTH-FR-051 | US-016 |
| AC-005-05 | SDK-AUTH-FR-052 | US-011 |
| AC-006-01 | SDK-AUTH-FR-005 | US-017 |
| AC-006-02 | SDK-AUTH-FR-005 | US-018 |
| AC-006-03 | SDK-AUTH-FR-005 | US-018 |
| AC-006-04 | SDK-AUTH-FR-005 | US-018 |
| AC-006-05 | SDK-AUTH-FR-023 | US-017 |
| AC-006-06 | SDK-AUTH-FR-024 | US-017 |
| AC-007-01 | SDK-AUTH-FR-020 | US-019 |
| AC-007-02 | SDK-AUTH-FR-021 | US-023 |
| AC-007-03 | SDK-AUTH-FR-021 | US-021 |
| AC-007-04 | SDK-AUTH-FR-022 | US-022 |
| AC-007-05 | SDK-AUTH-FR-025 | US-021 |
| AC-007-06 | SDK-AUTH-FR-027 | US-020 |
| AC-007-07 | SDK-AUTH-FR-028 | US-021 |
| AC-007-08 | SDK-AUTH-FR-028 | US-021 |
| AC-008-01 | SDK-AUTH-FR-040 | US-023 |
| AC-008-02 | SDK-AUTH-FR-040 | US-023 |
| AC-008-03 | SDK-AUTH-FR-041 | US-024 |
| AC-008-04 | SDK-AUTH-FR-041 | US-024 |
| AC-008-05 | SDK-AUTH-FR-041 | US-024 |
| AC-008-06 | SDK-AUTH-FR-044 | US-023 |
| AC-009-01 | SDK-AUTH-FR-042 | US-025 |
| AC-009-02 | SDK-AUTH-FR-042 | US-025 |
| AC-009-03 | SDK-AUTH-FR-043 | US-025 |
| AC-009-04 | SDK-AUTH-FR-045 | US-026 |
| AC-009-05 | SDK-AUTH-FR-045 | US-026 |
| AC-010-01 | SDK-AUTH-FR-015 | US-027 |
| AC-010-02 | SDK-AUTH-FR-015 | US-027 |
| AC-010-03 | SDK-AUTH-FR-015 | US-027 |
| AC-010-04 | SDK-AUTH-FR-015 | US-027 |
| AC-011-01 | SDK-AUTH-FR-008 | US-046 |
| AC-011-02 | SDK-AUTH-FR-008 | US-028 |
| AC-011-03 | SDK-AUTH-FR-008 | US-028 |
| AC-011-04 | SDK-AUTH-FR-008 | US-029 |
| AC-011-05 | SDK-AUTH-FR-008 | US-028 |
| AC-011-06 | SDK-AUTH-FR-008 | US-028 |
| AC-012-01 | SDK-AUTH-FR-030 | US-031 |
| AC-012-02 | SDK-AUTH-FR-031 | US-031 |
| AC-012-03 | SDK-AUTH-FR-032 | US-033 |
| AC-012-04 | SDK-AUTH-FR-032 | US-033 |
| AC-012-05 | SDK-AUTH-FR-033 | US-032 |
| AC-012-06 | SDK-AUTH-FR-034 | US-032 |
| AC-012-07 | SDK-AUTH-NFR-002 | US-032 |
| AC-013-01 | SDK-AUTH-FR-035 | US-023 |
| AC-013-02 | SDK-AUTH-FR-035 | US-023 |
| AC-013-03 | SDK-AUTH-FR-046 | US-034 |
| AC-013-04 | SDK-AUTH-NFR-004 | US-034 |
| AC-013-05 | SDK-AUTH-NFR-004 | US-004 |
| AC-014-01 | SDK-AUTH-FR-060 | US-036 |
| AC-014-02 | SDK-AUTH-FR-060 | US-036 |
| AC-014-03 | SDK-AUTH-FR-061 | US-036 |
| AC-014-04 | SDK-AUTH-FR-062 | US-038 |
| AC-014-05 | SDK-AUTH-SEC-002 | US-036 |
| AC-014-06 | SDK-AUTH-OBS-001 | US-037 |
| AC-014-07 | SDK-AUTH-OBS-002 | US-037 |
| AC-014-08 | SDK-AUTH-OBS-003 | US-038 |
| AC-015-01 | SDK-AUTH-FR-070 | US-039 |
| AC-015-02 | SDK-AUTH-FR-070 | US-040 |
| AC-015-03 | SDK-AUTH-NFR-008 | US-043 |
