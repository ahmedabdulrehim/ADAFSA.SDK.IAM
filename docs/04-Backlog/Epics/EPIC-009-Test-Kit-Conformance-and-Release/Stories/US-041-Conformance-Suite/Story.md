# US-041 Prove that the identity product can change

| Field | Value |
|---|---|
| ID | US-041 |
| Parent Epic | [EPIC-009](../../Epic.md) Test kit, conformance and release |
| Phase | P8 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-05 |
| Related specifications | SPEC-AUTH-004, SPEC-AUTH-015 |
| Related SRS requirements | SDK-AUTH-NFR-007 |
| SDK share of Part A | SS-IAM-NFR-005 |
| Depends on | US-033, US-040 |
| Blocking questions | OQ-05 |
| Questions with an interim rule | OQ-32 |

## User Story

As an enterprise architect, I want proof that another identity product needs only settings, so that ADAFSA is not tied to one supplier.

## Business Context

The second issuer is simulated. On-behalf-of with another product is not proven (OQ-32).

## Description

Run the same scenarios against two issuers with different claim names.

## Acceptance Criteria

1. **Given** two issuers with different claim names, **when** the suite runs, **then** all scenarios pass for both.
2. **Given** the second issuer, **when** it is configured, **then** no line of code is changed.

### Specification criteria to prove

- AC-004-09: The conformance suite passes with a second issuer that uses other claim names, with configuration changes only.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-104](Tasks/TASK-104.md) | Build the scenario suite | Testing |
| [TASK-105](Tasks/TASK-105.md) | Add the suite to the pipeline | CI/CD |
