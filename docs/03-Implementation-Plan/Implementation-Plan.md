# Implementation Plan

The SDK is built in nine phases, from the foundation to the release. The order comes from the dependencies between stories. 47 stories and 119 tasks are assigned to the phases.

This plan has no dates. The team size is unknown, and 17 stories cannot be estimated before open questions are answered.

## Phases

| Phase | Name | Objective | Depends on | Stories |
|---|---|---|---|---|
| P0 | Readiness | Close the decisions that block design and get access. | - | 1 |
| P1 | Foundation | Have a buildable, checked solution that refuses unsafe settings. | P0 | 7 |
| P2 | Authentication core | Accept valid tokens only and give services one principal. | P1 | 11 |
| P3 | Authorization | Protect every endpoint and decide by named permission. | P2 | 7 |
| P4 | Outbound identity | Call other services with the right token and without secrets. | P1, P2 | 3 |
| P5 | Delegation and actor context | Let users act for others only with a verified grant, and show who acted. | P1, P2, P3, P4 | 6 |
| P6 | Revocation | Refuse older tokens within 5 minutes after a role change or account block. | P2 | 2 |
| P7 | Observability | Show every decision and every dependency state without leaking data. | P1, P2, P3, P4, P6 | 3 |
| P8 | Hardening and release | Prove the qualities and publish the first complete version. | P2, P3, P4, P5, P6, P7 | 7 |

Phases 3, 4 and 6 need only phase 2 and can run at the same time. Phase 5 needs phases 3 and 4.

## Reasons for the order

1. **Foundation first.** The quality gates and the telemetry facade must exist before features are built.
2. **Test issuer before token validation.** No authentication test can run without tokens.
3. **Authentication before authorization.** Permissions work on the principal.
4. **Outbound before delegation.** The default resolver call needs the service's workload token.
5. **Preview before delegation.** Pilot teams get user token validation and permissions without waiting for the contracts of other teams. Workload calls reach only services without the SDK until OQ-05 is answered.
6. **Proof at the end.** Conformance, performance and cache safety cross all features.

## Longest chain

The longest chain of stories that must follow each other is: US-001 → US-002 → US-005 → US-007 → US-016 → US-008 → US-009 → US-010 → US-012 → US-015 → US-017 → US-019 → US-020 → US-023 → US-024 → US-040 → US-041 → US-044. It has 18 stories. It counts stories and not effort, because many are not estimated.

## Can start without blocking answers

US-001, US-002, US-003, US-004, US-005, US-006, US-007, US-035, US-039, US-016, US-008, US-009, US-010, US-012, US-013, US-015, US-017, US-019, US-020, US-022

All other stories either wait for an answer or need a story that waits. They can start with interim rules and fakes, but cannot be accepted.

## Related documents

| Document | Content |
|---|---|
| [Implementation-Phases](Implementation-Phases.md) | Details of each phase |
| [Milestones](Milestones.md) | Checkpoints |
| [Dependency-Graph](Dependency-Graph.md) | Story dependencies |
| [Technical-Workstreams](Technical-Workstreams.md) | Parallel work and file ownership |
| [Risk-Register](Risk-Register.md) | Risks |
| [Definition-of-Done](Definition-of-Done.md) | Quality rules |
| [Backlog-Index](../04-Backlog/Backlog-Index.md) | Epics, stories and tasks |
