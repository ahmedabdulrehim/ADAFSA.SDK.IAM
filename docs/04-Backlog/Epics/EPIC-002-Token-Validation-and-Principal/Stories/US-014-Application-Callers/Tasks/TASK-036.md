# TASK-036 Implement the classification rule

| Field | Value |
|---|---|
| ID | TASK-036 |
| Parent Story | [US-014](../Story.md) Recognise services and external systems |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Principal` |
| Specifications | SPEC-AUTH-004 |
| Depends on | Stories US-012 |

## Detailed Description

Apply the rule from the decision on OQ-05 through settings.

## Technical Implementation Steps

1. Add the decided marker to the mapping profile.
2. Create `ApplicationCallerClassifier.cs` with the results service, external system, channel client and unknown.
3. Record the channel client fact inside the SDK for SPEC-AUTH-006.
4. Fail mapping for unknown.

## Expected Output

Classifier and setting.

## Testing Requirements

One unit test per result.

## Completion Criteria

The security reviewer confirms that no application token is accepted without a rule.
