# Epic Dependency Map

An arrow points from an Epic to one that needs at least one of its stories. The Epics have no cycles. **Plan by story dependencies, which are finer.**

```mermaid
flowchart LR
  EPIC001["EPIC-001 Foundation and delivery pipeline"]
  EPIC002["EPIC-002 Token validation and principal"]
  EPIC003["EPIC-003 Endpoint protection and error responses"]
  EPIC004["EPIC-004 Permission-based authorization"]
  EPIC005["EPIC-005 Delegation and actor context"]
  EPIC006["EPIC-006 Token revocation"]
  EPIC007["EPIC-007 Outbound identity"]
  EPIC008["EPIC-008 Observability"]
  EPIC009["EPIC-009 Test kit, conformance and release"]
  EPIC001 --> EPIC002
  EPIC001 --> EPIC003
  EPIC001 --> EPIC005
  EPIC001 --> EPIC006
  EPIC001 --> EPIC007
  EPIC001 --> EPIC008
  EPIC001 --> EPIC009
  EPIC002 --> EPIC003
  EPIC002 --> EPIC004
  EPIC002 --> EPIC005
  EPIC002 --> EPIC006
  EPIC002 --> EPIC007
  EPIC002 --> EPIC008
  EPIC002 --> EPIC009
  EPIC003 --> EPIC004
  EPIC003 --> EPIC005
  EPIC003 --> EPIC009
  EPIC004 --> EPIC005
  EPIC004 --> EPIC008
  EPIC004 --> EPIC009
  EPIC005 --> EPIC009
  EPIC006 --> EPIC008
  EPIC006 --> EPIC009
  EPIC007 --> EPIC005
  EPIC007 --> EPIC008
  EPIC007 --> EPIC009
  EPIC008 --> EPIC009
```

## Stories behind each arrow

| Needed Epic | Epic that needs it | Story links (needed to dependent) |
|---|---|---|
| EPIC-001 | EPIC-002 | US-007 to US-008, US-016 to US-008, US-039 to US-008, US-030 to US-011 |
| EPIC-001 | EPIC-003 | US-016 to US-017, US-016 to US-047 |
| EPIC-001 | EPIC-005 | US-030 to US-023 |
| EPIC-001 | EPIC-006 | US-016 to US-028, US-030 to US-028 |
| EPIC-001 | EPIC-007 | US-007 to US-031, US-030 to US-032 |
| EPIC-001 | EPIC-008 | US-035 to US-036 |
| EPIC-001 | EPIC-009 | US-039 to US-040, US-003 to US-045, US-004 to US-045, US-006 to US-045 |
| EPIC-002 | EPIC-003 | US-015 to US-017, US-014 to US-018, US-011 to US-047 |
| EPIC-002 | EPIC-004 | US-013 to US-021 |
| EPIC-002 | EPIC-005 | US-014 to US-027 |
| EPIC-002 | EPIC-006 | US-012 to US-028 |
| EPIC-002 | EPIC-007 | US-015 to US-032 |
| EPIC-002 | EPIC-008 | US-011 to US-038 |
| EPIC-002 | EPIC-009 | US-013 to US-045 |
| EPIC-003 | EPIC-004 | US-017 to US-019 |
| EPIC-003 | EPIC-005 | US-017 to US-027 |
| EPIC-003 | EPIC-009 | US-018 to US-044, US-047 to US-044, US-017 to US-045 |
| EPIC-004 | EPIC-005 | US-020 to US-023 |
| EPIC-004 | EPIC-008 | US-021 to US-036 |
| EPIC-004 | EPIC-009 | US-020 to US-045, US-022 to US-045 |
| EPIC-005 | EPIC-009 | US-024 to US-034, US-024 to US-040, US-026 to US-043 |
| EPIC-006 | EPIC-008 | US-028 to US-036, US-029 to US-038 |
| EPIC-006 | EPIC-009 | US-028 to US-034, US-028 to US-040, US-028 to US-042, US-028 to US-046, US-029 to US-046 |
| EPIC-007 | EPIC-005 | US-032 to US-023 |
| EPIC-007 | EPIC-008 | US-033 to US-036 |
| EPIC-007 | EPIC-009 | US-033 to US-034, US-033 to US-041, US-032 to US-045 |
| EPIC-008 | EPIC-009 | US-036 to US-042, US-036 to US-043, US-037 to US-044, US-038 to US-044 |
