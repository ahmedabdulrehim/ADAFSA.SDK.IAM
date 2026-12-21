# US-036 Log refusals and count outcomes

| Field | Value |
|---|---|
| ID | US-036 |
| Parent Epic | [EPIC-008](../../Epic.md) Observability |
| Phase | P7 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-014 |
| Related SRS requirements | SDK-AUTH-FR-060, SDK-AUTH-FR-061, SDK-AUTH-SEC-002 |
| SDK share of Part A | - |
| Depends on | US-021, US-028, US-033, US-035 |
| Blocking questions | None |
| Questions with an interim rule | OQ-02 |

## User Story

As a security analyst, I want one clear record per refusal and useful metrics, so that I can find attacks and wrong settings.

## Business Context

FR-061 is Should. The log and leak rules are Must. Delegation outcomes are added when US-023 is merged, so this story does not wait for the Delegation Service contracts.

## Description

Complete the events of all features and prove that nothing sensitive is written.

## Acceptance Criteria

1. **Given** any 401 or 403, **when** the log is searched by correlation ID, **then** exactly one record is found.
2. **Given** the complete integration run, **when** all telemetry and responses are scanned, **then** no token, secret or sensitive claim is found.
3. **Given** the reference service in DEV, **when** Azure Monitor is opened, **then** all metrics of SPEC-AUTH-014 are visible.

### Specification criteria to prove

- AC-014-01: Each 401 and 403 has one structured log record with the same correlation ID.
- AC-014-02: A key refresh is logged with issuer and result.
- AC-014-03: All metrics in the table are visible in Azure Monitor for the reference service.
- AC-014-05: A scan of all captured logs, traces, metric labels, exceptions and responses finds no token, secret or Sensitive claim.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-093](Tasks/TASK-093.md) | Complete log events and metrics | Implementation |
| [TASK-094](Tasks/TASK-094.md) | Scan telemetry for secrets | Security |
| [TASK-095](Tasks/TASK-095.md) | Check the metrics in Azure Monitor | Testing |
