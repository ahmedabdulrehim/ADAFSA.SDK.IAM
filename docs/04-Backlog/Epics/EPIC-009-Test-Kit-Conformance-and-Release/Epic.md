# EPIC-009 Test kit, conformance and release

| Field | Value |
|---|---|
| ID | EPIC-009 |
| Related specifications | SPEC-AUTH-001, SPEC-AUTH-003, SPEC-AUTH-004, SPEC-AUTH-011, SPEC-AUTH-013, SPEC-AUTH-015 |
| Related SRS requirements | SDK-AUTH-FR-008, SDK-AUTH-FR-046, SDK-AUTH-FR-070, SDK-AUTH-NFR-001, SDK-AUTH-NFR-004, SDK-AUTH-NFR-006, SDK-AUTH-NFR-007, SDK-AUTH-NFR-008, SDK-AUTH-SEC-005 |
| Dependencies | EPIC-001, EPIC-002, EPIC-003, EPIC-004, EPIC-005, EPIC-006, EPIC-007, EPIC-008 (through the stories; see the [Epic-Dependency-Map](../../Epic-Dependency-Map.md)) |
| Phases | P5, P8 |

## Business Value

Teams can test and adopt the SDK without help, and ADAFSA has proof that the identity product can be replaced.

## Description

Preview release, complete test kit, conformance suite, proofs, guide and first complete release.

## Objectives

- Test every access path without real accounts
- Prove configuration-only replacement for inbound tokens
- Publish the first version with full evidence

## Scope

SPEC-AUTH-015 except the test issuer, the proofs of SPEC-AUTH-003, 004, 011 and 013, and the release part of SPEC-AUTH-001.

Out of scope: the points listed as out of scope in those specifications, and everything in the [Out-of-Scope-Register](../../../01-Requirements-Analysis/Out-of-Scope-Register.md).

## Success Criteria

- The conformance suite passes for both issuers
- A developer without IAM knowledge protects a service with the guide
- The first complete version is in the internal feed

## Child Stories

| Story | Title | Phase | Priority | Story points |
|---|---|---|---|---|
| [US-034](Stories/US-034-Concurrency-and-Cache-Safety/Story.md) | Prove safe caching and concurrency | P8 | Must | 3 |
| [US-040](Stories/US-040-Complete-Test-Kit/Story.md) | Complete the test kit for service teams | P8 | Must | 3 |
| [US-041](Stories/US-041-Conformance-Suite/Story.md) | Prove that the identity product can change | P8 | Must | Not estimated: blocked by OQ-05 |
| [US-042](Stories/US-042-Performance-Proof/Story.md) | Prove the latency target | P8 | Must | Not estimated: blocked by OQ-32 |
| [US-043](Stories/US-043-Developer-Guide/Story.md) | Explain the SDK to service teams | P8 | Should | 3 |
| [US-044](Stories/US-044-First-Release/Story.md) | Release the first complete version | P8 | Must | Not estimated: blocked by OQ-22 |
| [US-045](Stories/US-045-Preview-Release/Story.md) | Publish a preview for pilot teams | P5 | Must | 3 |
| [US-046](Stories/US-046-Five-Minute-Rule/Story.md) | Prove the five-minute rule end to end | P8 | Must | Not estimated: blocked by OQ-14, OQ-37 |
