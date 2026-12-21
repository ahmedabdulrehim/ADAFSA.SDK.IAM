# TASK-082 Prove it in AKS

| Field | Value |
|---|---|
| ID | TASK-082 |
| Parent Story | [US-031](../Story.md) Use a workload identity without secrets |
| Type | Security |
| Projects or packages | DEV cluster |
| Specifications | SPEC-AUTH-012 |
| Depends on | TASK-081 |

## Detailed Description

The real identity path cannot be tested in process.

## Technical Implementation Steps

1. Deploy the reference service to DEV with a federated identity.
2. Get a token for a test API.
3. Connect to Service Bus with the credential.
4. Check that no secret exists in the deployment.

## Expected Output

Test record in `docs/evidence/`.

## Testing Requirements

Manual run, repeated for each release candidate.

## Completion Criteria

The security reviewer signs the record.
