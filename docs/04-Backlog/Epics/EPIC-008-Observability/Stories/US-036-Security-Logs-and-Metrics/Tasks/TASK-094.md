# TASK-094 Scan telemetry for secrets

| Field | Value |
|---|---|
| ID | TASK-094 |
| Parent Story | [US-036](../Story.md) Log refusals and count outcomes |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-014 |
| Depends on | TASK-093 |

## Detailed Description

Search everything that the collector captured.

## Technical Implementation Steps

1. Collect logs, spans, metric labels, exception texts and responses of the whole run.
2. Search for each test token, its three parts and the sensitive test claims.
3. Plant one token to prove that the search works.

## Expected Output

Leak scan.

## Testing Requirements

The planted token is found; the real run is clean.

## Completion Criteria

The scan is part of every pull request build.
