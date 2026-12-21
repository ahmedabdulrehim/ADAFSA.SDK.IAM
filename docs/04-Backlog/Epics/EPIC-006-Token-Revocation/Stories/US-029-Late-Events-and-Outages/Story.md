# US-029 Show late events and cache outages

| Field | Value |
|---|---|
| ID | US-029 |
| Parent Epic | [EPIC-006](../../Epic.md) Token revocation |
| Phase | P6 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-16 |
| Related specifications | SPEC-AUTH-011 |
| Related SRS requirements | SDK-AUTH-FR-008 |
| SDK share of Part A | SS-IAM-FR-021, SS-IAM-FR-060, SS-IAM-FR-065 |
| Depends on | US-028 |
| Blocking questions | OQ-16 |
| Questions with an interim rule | OQ-02, OQ-14, OQ-15, OQ-37 |

## User Story

As an operations engineer, I want to see when revocation is late, so that I can act before the limit is missed.

## Business Context

The SRS asks for degraded health on lag but does not say what happens without the shared cache.

## Description

Let each instance measure its own lag and continue with known data if the cache is down.

## Acceptance Criteria

1. **Given** an event delayed beyond `MaxLagSeconds`, **when** it arrives, **then** health is degraded in all instances.
2. **Given** the shared cache is not available, **when** requests arrive, **then** known revocations still work and health is degraded.

### Specification criteria to prove

- AC-011-04: An event delayed beyond `MaxLagSeconds` turns health to degraded.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-076](Tasks/TASK-076.md) | Implement the lag and outage signals | Implementation |
| [TASK-077](Tasks/TASK-077.md) | Describe the limits for operations | Documentation |
