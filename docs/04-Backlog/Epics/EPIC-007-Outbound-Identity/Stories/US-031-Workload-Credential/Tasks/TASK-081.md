# TASK-081 Implement the credential

| Field | Value |
|---|---|
| ID | TASK-081 |
| Parent Story | [US-031](../Story.md) Use a workload identity without secrets |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Outbound` |
| Specifications | SPEC-AUTH-012 |
| Depends on | TASK-080 |

## Detailed Description

No dependency on `Auth.*` settings (DP-16).

## Technical Implementation Steps

1. Create `UdpWorkloadCredential.cs` around the Azure Identity workload credential.
2. Read only the AKS environment.
3. Register it with TryAdd as the dedicated type `UdpWorkloadCredential`, and as `TokenCredential` only if the host has not registered one.
4. Offer a factory for use before dependency injection.

## Expected Output

Public credential.

## Testing Requirements

Unit tests with a fake token endpoint and with missing values.

## Completion Criteria

It works without an `Auth` section.
