# Specifications Dependency Map

An arrow points from a specification to one that needs it. There are no cycles.

```mermaid
flowchart LR
  S001["001 Solution, packaging and release"]
  S002["002 Configuration, registration and start-up guards"]
  S003["003 Token validation and signing keys"]
  S004["004 UDP principal and claims mapping"]
  S005["005 Error responses"]
  S006["006 Endpoint protection and PublicRead"]
  S007["007 Permission-based authorization and step-up"]
  S008["008 Delegation (acting-for) verification"]
  S009["009 Actor context for audit and messages"]
  S010["010 Asserted end-user from TAMM"]
  S011["011 Token rejection after revocation events"]
  S012["012 Outbound identity"]
  S013["013 Resilience, caching rules and concurrency"]
  S014["014 Observability"]
  S015["015 Test kit, conformance and developer guide"]
  S001 --> S002
  S002 --> S003
  S013 --> S003
  S002 --> S004
  S003 --> S004
  S002 --> S005
  S002 --> S006
  S003 --> S006
  S004 --> S006
  S005 --> S006
  S002 --> S007
  S004 --> S007
  S005 --> S007
  S006 --> S007
  S002 --> S008
  S004 --> S008
  S005 --> S008
  S007 --> S008
  S012 --> S008
  S013 --> S008
  S004 --> S009
  S008 --> S009
  S002 --> S010
  S004 --> S010
  S005 --> S010
  S002 --> S011
  S003 --> S011
  S004 --> S011
  S005 --> S011
  S013 --> S011
  S002 --> S012
  S003 --> S012
  S004 --> S012
  S013 --> S012
  S002 --> S013
  S002 --> S014
  S003 --> S014
  S005 --> S014
  S007 --> S014
  S008 --> S014
  S011 --> S014
  S012 --> S014
  S013 --> S014
  S002 --> S015
  S003 --> S015
  S004 --> S015
  S007 --> S015
  S012 --> S015
```

## Levels

Specifications on one level do not need each other.

| Level | Specifications |
|---|---|
| 0 | SPEC-AUTH-001 |
| 1 | SPEC-AUTH-002 |
| 2 | SPEC-AUTH-005, SPEC-AUTH-013 |
| 3 | SPEC-AUTH-003 |
| 4 | SPEC-AUTH-004 |
| 5 | SPEC-AUTH-006, SPEC-AUTH-010, SPEC-AUTH-011, SPEC-AUTH-012 |
| 6 | SPEC-AUTH-007 |
| 7 | SPEC-AUTH-008, SPEC-AUTH-015 |
| 8 | SPEC-AUTH-009, SPEC-AUTH-014 |

## Table

| Specification | Needs | Needed by | External dependencies |
|---|---|---|---|
| SPEC-AUTH-001 | - | 002 | - |
| SPEC-AUTH-002 | 001 | 003, 004, 005, 006, 007, 008, 010, 011, 012, 013, 014, 015 | DEP-06 |
| SPEC-AUTH-003 | 002, 013 | 004, 006, 011, 012, 014, 015 | - |
| SPEC-AUTH-004 | 002, 003 | 006, 007, 008, 009, 010, 011, 012, 015 | - |
| SPEC-AUTH-005 | 002 | 006, 007, 008, 010, 011, 014 | - |
| SPEC-AUTH-006 | 002, 003, 004, 005 | 007 | - |
| SPEC-AUTH-007 | 002, 004, 005, 006 | 008, 014, 015 | - |
| SPEC-AUTH-008 | 002, 004, 005, 007, 012, 013 | 009, 014 | DEP-03, DEP-05, DEP-08, DEP-11 |
| SPEC-AUTH-009 | 004, 008 | - | DEP-05, DEP-08 |
| SPEC-AUTH-010 | 002, 004, 005 | - | DEP-13 |
| SPEC-AUTH-011 | 002, 003, 004, 005, 013 | 014 | DEP-05, DEP-08 |
| SPEC-AUTH-012 | 002, 003, 004, 013 | 008, 014, 015 | DEP-07 |
| SPEC-AUTH-013 | 002 | 003, 008, 011, 012, 014 | - |
| SPEC-AUTH-014 | 002, 003, 005, 007, 008, 011, 012, 013 | - | DEP-08 |
| SPEC-AUTH-015 | 002, 003, 004, 007, 012 | - | - |

## Build order is not the same as this map

Two parts are needed earlier than their level suggests. The telemetry facade of 014 and the test issuer of 015 are built first in a basic form and completed later. The implementation plan shows how.
