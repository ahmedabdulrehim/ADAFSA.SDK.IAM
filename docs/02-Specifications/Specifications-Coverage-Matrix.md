# Specifications Coverage Matrix

Every SDK requirement, its owner and its acceptance criteria.

| Requirement | Title | Priority | Owner | Acceptance criteria | Readiness |
|---|---|---|---|---|---|
| SDK-AUTH-FR-001 | Validate every access token | Must | SPEC-AUTH-003 | AC-003-01, AC-003-02 | Blocked by OQ-03 |
| SDK-AUTH-FR-002 | Signing key discovery and rollover | Must | SPEC-AUTH-003 | AC-003-03, AC-003-04 | Accept after OQ-30 |
| SDK-AUTH-FR-003 | Several trusted issuers | Must | SPEC-AUTH-003 | AC-003-05, AC-003-06 | Blocked by OQ-19 |
| SDK-AUTH-FR-004 | Access tokens only | Must | SPEC-AUTH-003 | AC-003-07, AC-003-08 | Blocked by OQ-05 |
| SDK-AUTH-FR-005 | Protected by default | Must | SPEC-AUTH-006 | AC-006-01, AC-006-02, AC-006-03, AC-006-04 | Blocked by OQ-05, OQ-06; accept after OQ-07, OQ-08, OQ-39 |
| SDK-AUTH-FR-006 | One-line registration | Must | SPEC-AUTH-002 | AC-002-01 | Blocked by OQ-02; accept after OQ-01 |
| SDK-AUTH-FR-007 | Environment issuer guard | Must | SPEC-AUTH-002 | AC-002-02, AC-002-03 | Blocked by OQ-19 |
| SDK-AUTH-FR-008 | Reject tokens issued before a revocation event | Must | SPEC-AUTH-011 | AC-011-01, AC-011-02, AC-011-03, AC-011-04, AC-011-05, AC-011-06 | Blocked by OQ-02, OQ-14, OQ-15, OQ-16, OQ-37 |
| SDK-AUTH-FR-010 | Map to the UDP principal | Must | SPEC-AUTH-004 | AC-004-01, AC-004-10 | Accept after OQ-17, OQ-18 |
| SDK-AUTH-FR-011 | Principal accessor | Must | SPEC-AUTH-004 | AC-004-02 | Ready |
| SDK-AUTH-FR-012 | Principal type | Must | SPEC-AUTH-004 | AC-004-03 | Blocked by OQ-05 |
| SDK-AUTH-FR-013 | Stable identity key | Must | SPEC-AUTH-004 | AC-004-04 | Blocked by OQ-14 |
| SDK-AUTH-FR-014 | Identity tenant | Must | SPEC-AUTH-004 | AC-004-05 | Ready |
| SDK-AUTH-FR-015 | Asserted end-user from TAMM | Must | SPEC-AUTH-010 | AC-010-01, AC-010-02, AC-010-03, AC-010-04 | Blocked by OQ-09; accept after OQ-27, OQ-28 |
| SDK-AUTH-FR-016 | No business tenant from tokens | Must | SPEC-AUTH-004 | AC-004-06 | Ready |
| SDK-AUTH-FR-017 | Organizational unit | Must | SPEC-AUTH-004 | AC-004-07 | Accept after OQ-17 |
| SDK-AUTH-FR-020 | Permission-based policies | Must | SPEC-AUTH-007 | AC-007-01 | Ready |
| SDK-AUTH-FR-021 | Standard requirement types | Must | SPEC-AUTH-007 | AC-007-02, AC-007-03 | Blocked by OQ-05; accept after OQ-17, OQ-26, OQ-27 |
| SDK-AUTH-FR-022 | Resource-level extension point | Must | SPEC-AUTH-007 | AC-007-04 | Ready |
| SDK-AUTH-FR-023 | Enforce at the boundary | Must | SPEC-AUTH-006 | AC-006-05 | Ready |
| SDK-AUTH-FR-024 | No trust from network location | Must | SPEC-AUTH-006 | AC-006-06 | Ready |
| SDK-AUTH-FR-025 | Privileged access | Must | SPEC-AUTH-007 | AC-007-05 | Blocked by OQ-04; accept after OQ-17 |
| SDK-AUTH-FR-026 | Never trust identity headers | Must | SPEC-AUTH-004 | AC-004-08 | Blocked by OQ-09 |
| SDK-AUTH-FR-027 | Access decisions in-process | Must | SPEC-AUTH-007 | AC-007-06 | Ready |
| SDK-AUTH-FR-028 | Step-up for insufficient assurance | Must | SPEC-AUTH-007 | AC-007-07, AC-007-08 | Blocked by OQ-04; accept after OQ-17, OQ-26, OQ-27 |
| SDK-AUTH-FR-030 | Workload identity for own calls | Must | SPEC-AUTH-012 | AC-012-01 | Blocked by OQ-35 |
| SDK-AUTH-FR-031 | One workload credential | Should | SPEC-AUTH-012 | AC-012-02 | Blocked by OQ-02, OQ-35 |
| SDK-AUTH-FR-032 | Outbound handler per client | Must | SPEC-AUTH-012 | AC-012-03, AC-012-04 | Blocked by OQ-35; accept after OQ-13, OQ-20, OQ-21, OQ-39 |
| SDK-AUTH-FR-033 | Propagate trace context | Must | SPEC-AUTH-012 | AC-012-05 | Blocked by OQ-03 |
| SDK-AUTH-FR-034 | No user tokens outside UDP | Must | SPEC-AUTH-012 | AC-012-06 | Accept after OQ-20 |
| SDK-AUTH-FR-035 | Resilient dependency calls | Must | SPEC-AUTH-013 | AC-013-01, AC-013-02 | Blocked by OQ-25 |
| SDK-AUTH-FR-036 | User information only via IAM APIs | Must | SPEC-AUTH-001 | AC-001-05 | Ready |
| SDK-AUTH-FR-040 | Verify acting-for context | Must | SPEC-AUTH-008 | AC-008-01, AC-008-02 | Blocked by OQ-10, OQ-11; accept after OQ-12 |
| SDK-AUTH-FR-041 | Cache positive delegation decisions | Should | SPEC-AUTH-008 | AC-008-03, AC-008-04, AC-008-05 | Blocked by OQ-02, OQ-11 |
| SDK-AUTH-FR-042 | Actor and represented party | Must | SPEC-AUTH-009 | AC-009-01, AC-009-02 | Accept after OQ-28 |
| SDK-AUTH-FR-043 | Actor context for the Audit Trail SDK | Must | SPEC-AUTH-009 | AC-009-03 | Blocked by OQ-02, OQ-05; accept after OQ-28 |
| SDK-AUTH-FR-044 | Delegation scope covers the permission | Must | SPEC-AUTH-008 | AC-008-06 | Blocked by OQ-11; accept after OQ-12 |
| SDK-AUTH-FR-045 | Actor context for message consumers | Must | SPEC-AUTH-009 | AC-009-04, AC-009-05 | Blocked by OQ-02, OQ-29 |
| SDK-AUTH-FR-046 | What is cached where | Must | SPEC-AUTH-013 | AC-013-03 | Ready |
| SDK-AUTH-FR-050 | Generic 401 | Must | SPEC-AUTH-005 | AC-005-01, AC-005-02 | Blocked by OQ-03 |
| SDK-AUTH-FR-051 | Generic 403 | Must | SPEC-AUTH-005 | AC-005-03, AC-005-04 | Blocked by OQ-03 |
| SDK-AUTH-FR-052 | Fail closed with 503 | Must | SPEC-AUTH-005 | AC-005-05 | Blocked by OQ-03; accept after OQ-30 |
| SDK-AUTH-FR-060 | Security log events | Must | SPEC-AUTH-014 | AC-014-01, AC-014-02 | Blocked by OQ-02 |
| SDK-AUTH-FR-061 | Metrics | Must | SPEC-AUTH-014 | AC-014-03 | Blocked by OQ-02 |
| SDK-AUTH-FR-062 | Health contribution | Should | SPEC-AUTH-014 | AC-014-04 | Accept after OQ-23 |
| SDK-AUTH-FR-070 | Test kit | Must | SPEC-AUTH-015 | AC-015-01, AC-015-02 | Accept after OQ-36 |
| SDK-AUTH-NFR-001 | Performance | Must | SPEC-AUTH-003 | AC-003-09 | Blocked by OQ-32 |
| SDK-AUTH-NFR-002 | Performance | Must | SPEC-AUTH-012 | AC-012-07 | Ready |
| SDK-AUTH-NFR-003 | Availability | Must | SPEC-AUTH-003 | AC-003-10 | Ready |
| SDK-AUTH-NFR-004 | Reliability | Must | SPEC-AUTH-013 | AC-013-04, AC-013-05 | Ready |
| SDK-AUTH-NFR-005 | Compatibility | Must | SPEC-AUTH-001 | AC-001-01 | Ready |
| SDK-AUTH-NFR-006 | Maintainability | Must | SPEC-AUTH-001 | AC-001-02, AC-001-03, AC-001-06, AC-001-07 | Blocked by OQ-03, OQ-22 |
| SDK-AUTH-NFR-007 | Portability | Must | SPEC-AUTH-004 | AC-004-09 | Blocked by OQ-32 |
| SDK-AUTH-NFR-008 | Usability | Should | SPEC-AUTH-015 | AC-015-03 | Ready |
| SDK-AUTH-NFR-009 | Disaster recovery | Must | SPEC-AUTH-002 | AC-002-06 | Ready |
| SDK-AUTH-SEC-001 | Security | Must | SPEC-AUTH-003 | AC-003-11 | Ready |
| SDK-AUTH-SEC-002 | Security | Must | SPEC-AUTH-014 | AC-014-05 | Ready |
| SDK-AUTH-SEC-003 | Security | Must | SPEC-AUTH-002 | AC-002-04, AC-002-05 | Blocked by OQ-19 |
| SDK-AUTH-SEC-004 | Security | Must | SPEC-AUTH-003 | AC-003-12 | Ready |
| SDK-AUTH-SEC-005 | Security | Must | SPEC-AUTH-001 | AC-001-04 | Ready |
| SDK-AUTH-OBS-001 | Observability | Must | SPEC-AUTH-014 | AC-014-06 | Blocked by OQ-02 |
| SDK-AUTH-OBS-002 | Observability | Must | SPEC-AUTH-014 | AC-014-07 | Blocked by OQ-03 |
| SDK-AUTH-OBS-003 | Observability | Should | SPEC-AUTH-014 | AC-014-08 | Accept after OQ-34 |

## SDK share of Part A

| Requirement | Title | Specifications | Through SDK requirement |
|---|---|---|---|
| SS-IAM-FR-005 | External system clients | SPEC-AUTH-004 | SDK-AUTH-FR-012 |
| SS-IAM-FR-006 | Workload identity per service | SPEC-AUTH-012 | SDK-AUTH-FR-030, SDK-AUTH-FR-031 |
| SS-IAM-FR-007 | Alternative sign-in route | SPEC-AUTH-007 | SDK-AUTH-FR-028 |
| SS-IAM-FR-008 | Tenants per environment class | SPEC-AUTH-002 | SDK-AUTH-FR-007 |
| SS-IAM-FR-010 | Single token source | SPEC-AUTH-003 | SDK-AUTH-FR-003 |
| SS-IAM-FR-012 | API resources, scopes and audiences | SPEC-AUTH-003, SPEC-AUTH-012 | SDK-AUTH-FR-001, SDK-AUTH-FR-032 |
| SS-IAM-FR-013 | Token lifetimes | SPEC-AUTH-003 | SDK-AUTH-FR-001 |
| SS-IAM-FR-014 | Signing key rollover | SPEC-AUTH-003 | SDK-AUTH-FR-002 |
| SS-IAM-FR-016 | Assurance level claim | SPEC-AUTH-004, SPEC-AUTH-007 | SDK-AUTH-FR-010, SDK-AUTH-FR-021 |
| SS-IAM-FR-021 | Group-based workforce roles | SPEC-AUTH-011 | SDK-AUTH-FR-008 |
| SS-IAM-FR-040 | Acting user only | SPEC-AUTH-008 | SDK-AUTH-FR-040 |
| SS-IAM-FR-041 | TAMM as a channel | SPEC-AUTH-003, SPEC-AUTH-010 | SDK-AUTH-FR-003, SDK-AUTH-FR-015 |
| SS-IAM-FR-051 | Local token validation | SPEC-AUTH-003 | SDK-AUTH-FR-001 |
| SS-IAM-FR-053 | Protected API | SPEC-AUTH-002, SPEC-AUTH-006 | SDK-AUTH-FR-005, SDK-AUTH-FR-006 |
| SS-IAM-FR-060 | Workforce leaver | SPEC-AUTH-011 | SDK-AUTH-FR-008 |
| SS-IAM-FR-064 | Audit of identity administration | SPEC-AUTH-009 | SDK-AUTH-FR-043 |
| SS-IAM-FR-065 | Disable and enable customer accounts | SPEC-AUTH-011 | SDK-AUTH-FR-008 |
| SS-IAM-FR-082 | Validation at entry and boundary | SPEC-AUTH-003, SPEC-AUTH-006 | SDK-AUTH-FR-001, SDK-AUTH-FR-023 |
| SS-IAM-NFR-005 | Portability | SPEC-AUTH-004 | SDK-AUTH-FR-010, SDK-AUTH-NFR-007 |

## Validation and error rules

| Rule | Condition | Specification |
|---|---|---|
| SDK-AUTH-VE-001 | No Authorization header on a protected endpoint | SPEC-AUTH-003, SPEC-AUTH-006 |
| SDK-AUTH-VE-002 | Token expired or not yet valid | SPEC-AUTH-003 |
| SDK-AUTH-VE-003 | Invalid signature or unknown key after one metadata refresh | SPEC-AUTH-003 |
| SDK-AUTH-VE-004 | Untrusted issuer, wrong audience or disallowed algorithm | SPEC-AUTH-003 |
| SDK-AUTH-VE-005 | ID token or other non-access token presented | SPEC-AUTH-003 |
| SDK-AUTH-VE-006 | Valid token without the required permission | SPEC-AUTH-007 |
| SDK-AUTH-VE-007 | Acting-for context not confirmed or not covering the permission | SPEC-AUTH-008 |
| SDK-AUTH-VE-008 | Delegation resolver unavailable or circuit open | SPEC-AUTH-007, SPEC-AUTH-008 |
| SDK-AUTH-VE-009 | Issuer metadata unreachable, cached keys still valid | SPEC-AUTH-003 |
| SDK-AUTH-VE-010 | Issuer metadata unreachable, no valid cached keys | SPEC-AUTH-003 |
| SDK-AUTH-VE-011 | Outbound token acquisition fails | SPEC-AUTH-012 |
| SDK-AUTH-VE-012 | Test issuer configured in UAT, PROD or DR | SPEC-AUTH-002 |
| SDK-AUTH-VE-013 | Non-production issuer configured in UAT, PROD or DR | SPEC-AUTH-002 |
| SDK-AUTH-VE-014 | Asserted end-user from a client not trusted for assertion | SPEC-AUTH-010 |
| SDK-AUTH-VE-015 | User below the minimum assurance level of the permission | SPEC-AUTH-007 |
| SDK-AUTH-VE-016 | Token issued before a RoleAssignmentChanged or IdentityDisabled event of its subject | SPEC-AUTH-011 |

Totals: 63 of 63 requirements have an owner and at least one acceptance criterion. 98 acceptance criteria.
