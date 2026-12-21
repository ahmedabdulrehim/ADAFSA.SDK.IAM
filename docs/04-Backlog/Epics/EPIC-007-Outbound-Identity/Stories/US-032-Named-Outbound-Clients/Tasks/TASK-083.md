# TASK-083 Implement the named client

| Field | Value |
|---|---|
| ID | TASK-083 |
| Parent Story | [US-032](../Story.md) Call other services through named clients |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Outbound` |
| Specifications | SPEC-AUTH-012 |
| Depends on | Stories US-015, US-030, US-031 |

## Detailed Description

`AddUdpOutbound` and its handler.

## Technical Implementation Steps

1. Create `OutboundServiceCollectionExtensions.cs` and `OutboundTokenHandler.cs`.
2. Choose the mode by the table of SPEC-AUTH-012 section 9.
3. Throw `OutboundTokenException` and send nothing if no token is available.
4. Remove the Authorization header on a redirect to another host.
5. Leave trace context to HttpClient, which sends `traceparent`; send no separate correlation header while OQ-03 is open.

## Expected Output

Working client in workload mode.

## Testing Requirements

Unit test for each row of the mode table.

## Completion Criteria

No call is sent without its token.
