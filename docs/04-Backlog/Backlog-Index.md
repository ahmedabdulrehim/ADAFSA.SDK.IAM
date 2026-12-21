# Backlog Index

9 Epics, 47 User Stories, 119 Tasks.

- 30 stories are estimated with 116 story points in total. This is an initial proposal, and the team must confirm it.
- 17 stories are not estimated, because a blocking question is open. The total is therefore not a project estimate.

IDs are unique in the whole backlog. Phases are explained in [Implementation-Phases](../03-Implementation-Plan/Implementation-Phases.md).

## [EPIC-001](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Epic.md) Foundation and delivery pipeline

| Story | Title | Phase | Priority | Points | Depends on | Tasks |
|---|---|---|---|---|---|---|
| [US-001](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-001-Decisions-and-Access/Story.md) | Close blocking decisions and get access | P0 | Must | 3 | - | TASK-001 to TASK-004 |
| [US-002](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-002-Repository-and-Solution/Story.md) | Create the repository and solution | P1 | Must | 5 | US-001 | TASK-005 to TASK-007 |
| [US-003](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-003-Pipeline-Entrypoint/Story.md) | Connect the shared pipeline template | P1 | Must | 5 | US-002 | TASK-008 to TASK-010 |
| [US-004](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-004-Dependency-and-API-Gates/Story.md) | Stop unwanted dependencies and API breaks | P1 | Must | 5 | US-002 | TASK-011 to TASK-013 |
| [US-005](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-005-Settings-and-Validation/Story.md) | Read and check the Auth settings | P1 | Must | 5 | US-002 | TASK-014 to TASK-016 |
| [US-006](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-006-Environment-Guard/Story.md) | Refuse test issuers in protected environments | P1 | Must | 3 | US-005 | TASK-017 to TASK-018 |
| [US-007](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-007-Service-Registration/Story.md) | Register the SDK with two calls | P1 | Must | 3 | US-005 | TASK-019 to TASK-020 |
| [US-030](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-030-Resilience-and-Cache-Base/Story.md) | Control remote calls and caches | P2 | Must | Not estimated: blocked by OQ-25 | US-005 | TASK-078 to TASK-079 |
| [US-035](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-035-Safe-Telemetry-Base/Story.md) | Create safe telemetry from the start | P1 | Must | 3 | US-002 | TASK-091 to TASK-092 |
| [US-039](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-039-Test-Issuer/Story.md) | Create test tokens without a real tenant | P2 | Must | 5 | US-002 | TASK-100 to TASK-101 |
| [US-016](Epics/EPIC-001-Foundation-and-Delivery-Pipeline/Stories/US-016-Uniform-Error-Responses/Story.md) | Answer refusals from one place | P2 | Must | 3 | US-007, US-035 | TASK-041 to TASK-042 |

## [EPIC-002](Epics/EPIC-002-Token-Validation-and-Principal/Epic.md) Token validation and principal

| Story | Title | Phase | Priority | Points | Depends on | Tasks |
|---|---|---|---|---|---|---|
| [US-008](Epics/EPIC-002-Token-Validation-and-Principal/Stories/US-008-Validate-Access-Tokens/Story.md) | Validate tokens of one issuer | P2 | Must | 5 | US-007, US-016, US-039 | TASK-021 to TASK-023 |
| [US-009](Epics/EPIC-002-Token-Validation-and-Principal/Stories/US-009-Several-Issuers/Story.md) | Trust several issuers at once | P2 | Must | 3 | US-008 | TASK-024 to TASK-025 |
| [US-010](Epics/EPIC-002-Token-Validation-and-Principal/Stories/US-010-Access-Tokens-Only/Story.md) | Accept only access tokens | P2 | Must | 3 | US-009 | TASK-026 to TASK-027 |
| [US-011](Epics/EPIC-002-Token-Validation-and-Principal/Stories/US-011-Signing-Key-Lifecycle/Story.md) | Survive key changes and issuer outages | P2 | Must | 5 | US-009, US-030 | TASK-028 to TASK-030 |
| [US-012](Epics/EPIC-002-Token-Validation-and-Principal/Stories/US-012-Principal-Mapping/Story.md) | Map claims to one principal | P2 | Must | 5 | US-010 | TASK-031 to TASK-033 |
| [US-013](Epics/EPIC-002-Token-Validation-and-Principal/Stories/US-013-User-Attributes/Story.md) | Map assurance level, unit and provider | P2 | Must | 3 | US-012 | TASK-034 to TASK-035 |
| [US-014](Epics/EPIC-002-Token-Validation-and-Principal/Stories/US-014-Application-Callers/Story.md) | Recognise services and external systems | P2 | Must | Not estimated: blocked by OQ-05 | US-012 | TASK-036 to TASK-037 |
| [US-015](Epics/EPIC-002-Token-Validation-and-Principal/Stories/US-015-Principal-Accessor/Story.md) | Read the principal anywhere in the request | P2 | Must | 3 | US-012 | TASK-038 to TASK-040 |

## [EPIC-003](Epics/EPIC-003-Endpoint-Protection-and-Errors/Epic.md) Endpoint protection and error responses

| Story | Title | Phase | Priority | Points | Depends on | Tasks |
|---|---|---|---|---|---|---|
| [US-017](Epics/EPIC-003-Endpoint-Protection-and-Errors/Stories/US-017-Default-Protection/Story.md) | Protect every endpoint by default | P3 | Must | 3 | US-015, US-016 | TASK-043 to TASK-046 |
| [US-018](Epics/EPIC-003-Endpoint-Protection-and-Errors/Stories/US-018-Public-Read/Story.md) | Allow controlled public reading | P3 | Must | Not estimated: blocked by OQ-05, OQ-06 | US-014, US-017 | TASK-047 to TASK-048 |
| [US-047](Epics/EPIC-003-Endpoint-Protection-and-Errors/Stories/US-047-Common-Error-Envelope/Story.md) | Use the common error envelope | P3 | Must | Not estimated: blocked by OQ-03 | US-011, US-016, US-017 | TASK-118 to TASK-119 |

## [EPIC-004](Epics/EPIC-004-Permission-Based-Authorization/Epic.md) Permission-based authorization

| Story | Title | Phase | Priority | Points | Depends on | Tasks |
|---|---|---|---|---|---|---|
| [US-019](Epics/EPIC-004-Permission-Based-Authorization/Stories/US-019-Declare-Permissions/Story.md) | Declare permissions and protect endpoints | P3 | Must | 5 | US-017 | TASK-049 to TASK-051 |
| [US-020](Epics/EPIC-004-Permission-Based-Authorization/Stories/US-020-Standard-Requirements/Story.md) | Use standard requirement types | P3 | Must | 5 | US-019 | TASK-052 to TASK-053 |
| [US-021](Epics/EPIC-004-Permission-Based-Authorization/Stories/US-021-Step-Up-and-Privileged/Story.md) | Ask for stronger sign-in | P3 | Must | Not estimated: blocked by OQ-04 | US-013, US-020 | TASK-054 to TASK-055 |
| [US-022](Epics/EPIC-004-Permission-Based-Authorization/Stories/US-022-Resource-Authorization/Story.md) | Check access to a single resource | P3 | Must | 3 | US-019 | TASK-056 to TASK-057 |

## [EPIC-005](Epics/EPIC-005-Delegation-and-Actor-Context/Epic.md) Delegation and actor context

| Story | Title | Phase | Priority | Points | Depends on | Tasks |
|---|---|---|---|---|---|---|
| [US-023](Epics/EPIC-005-Delegation-and-Actor-Context/Stories/US-023-Verify-Acting-For/Story.md) | Verify who the user acts for | P5 | Must | Not estimated: blocked by OQ-10, OQ-11 | US-020, US-030, US-032 | TASK-058 to TASK-061 |
| [US-024](Epics/EPIC-005-Delegation-and-Actor-Context/Stories/US-024-Grant-Cache-and-Revocation/Story.md) | Cache grants and drop revoked ones | P5 | Should | Not estimated: blocked by OQ-02, OQ-11 | US-023 | TASK-062 to TASK-064 |
| [US-025](Epics/EPIC-005-Delegation-and-Actor-Context/Stories/US-025-Actor-Context/Story.md) | Show who acted and for whom | P5 | Must | 3 | US-023 | TASK-065 to TASK-066 |
| [US-026](Epics/EPIC-005-Delegation-and-Actor-Context/Stories/US-026-Actor-in-Message-Consumers/Story.md) | Keep the actor in message handling | P5 | Must | Not estimated: blocked by OQ-02, OQ-29 | US-025 | TASK-067 to TASK-068 |
| [US-027](Epics/EPIC-005-Delegation-and-Actor-Context/Stories/US-027-Asserted-End-User/Story.md) | Accept end-users named by TAMM | P5 | Must | Not estimated: blocked by OQ-05, OQ-09 | US-014, US-017 | TASK-069 to TASK-071 |

## [EPIC-006](Epics/EPIC-006-Token-Revocation/Epic.md) Token revocation

| Story | Title | Phase | Priority | Points | Depends on | Tasks |
|---|---|---|---|---|---|---|
| [US-028](Epics/EPIC-006-Token-Revocation/Stories/US-028-Reject-Older-Tokens/Story.md) | Reject tokens issued before a revocation event | P6 | Must | Not estimated: blocked by OQ-02, OQ-14, OQ-15, OQ-16 | US-012, US-016, US-030 | TASK-072 to TASK-075 |
| [US-029](Epics/EPIC-006-Token-Revocation/Stories/US-029-Late-Events-and-Outages/Story.md) | Show late events and cache outages | P6 | Must | Not estimated: blocked by OQ-16 | US-028 | TASK-076 to TASK-077 |

## [EPIC-007](Epics/EPIC-007-Outbound-Identity/Epic.md) Outbound identity

| Story | Title | Phase | Priority | Points | Depends on | Tasks |
|---|---|---|---|---|---|---|
| [US-031](Epics/EPIC-007-Outbound-Identity/Stories/US-031-Workload-Credential/Story.md) | Use a workload identity without secrets | P4 | Must | Not estimated: blocked by OQ-02 | US-007 | TASK-080 to TASK-082 |
| [US-032](Epics/EPIC-007-Outbound-Identity/Stories/US-032-Named-Outbound-Clients/Story.md) | Call other services through named clients | P4 | Must | 5 | US-015, US-030, US-031 | TASK-083 to TASK-085 |
| [US-033](Epics/EPIC-007-Outbound-Identity/Stories/US-033-On-Behalf-Of-and-Forward/Story.md) | Call other services for the user | P4 | Must | Not estimated: blocked by OQ-35 | US-032 | TASK-086 to TASK-088 |

## [EPIC-008](Epics/EPIC-008-Observability/Epic.md) Observability

| Story | Title | Phase | Priority | Points | Depends on | Tasks |
|---|---|---|---|---|---|---|
| [US-036](Epics/EPIC-008-Observability/Stories/US-036-Security-Logs-and-Metrics/Story.md) | Log refusals and count outcomes | P7 | Must | 5 | US-021, US-028, US-033, US-035 | TASK-093 to TASK-095 |
| [US-037](Epics/EPIC-008-Observability/Stories/US-037-Traces-and-Correlation/Story.md) | Follow a request across services | P7 | Must | 3 | US-036 | TASK-096 to TASK-097 |
| [US-038](Epics/EPIC-008-Observability/Stories/US-038-Health-and-Alerts/Story.md) | Report health and define alerts | P7 | Must | 5 | US-011, US-029, US-036 | TASK-098 to TASK-099 |

## [EPIC-009](Epics/EPIC-009-Test-Kit-Conformance-and-Release/Epic.md) Test kit, conformance and release

| Story | Title | Phase | Priority | Points | Depends on | Tasks |
|---|---|---|---|---|---|---|
| [US-034](Epics/EPIC-009-Test-Kit-Conformance-and-Release/Stories/US-034-Concurrency-and-Cache-Safety/Story.md) | Prove safe caching and concurrency | P8 | Must | 3 | US-024, US-028, US-033 | TASK-089 to TASK-090 |
| [US-040](Epics/EPIC-009-Test-Kit-Conformance-and-Release/Stories/US-040-Complete-Test-Kit/Story.md) | Complete the test kit for service teams | P8 | Must | 3 | US-024, US-028, US-039 | TASK-102 to TASK-103 |
| [US-041](Epics/EPIC-009-Test-Kit-Conformance-and-Release/Stories/US-041-Conformance-Suite/Story.md) | Prove that the identity product can change | P8 | Must | Not estimated: blocked by OQ-05 | US-033, US-040 | TASK-104 to TASK-105 |
| [US-042](Epics/EPIC-009-Test-Kit-Conformance-and-Release/Stories/US-042-Performance-Proof/Story.md) | Prove the latency target | P8 | Must | Not estimated: blocked by OQ-32 | US-028, US-036 | TASK-106 to TASK-107 |
| [US-043](Epics/EPIC-009-Test-Kit-Conformance-and-Release/Stories/US-043-Developer-Guide/Story.md) | Explain the SDK to service teams | P8 | Should | 3 | US-026, US-036, US-040 | TASK-108 to TASK-109 |
| [US-044](Epics/EPIC-009-Test-Kit-Conformance-and-Release/Stories/US-044-First-Release/Story.md) | Release the first complete version | P8 | Must | Not estimated: blocked by OQ-22 | US-018, US-034, US-037, US-038, US-041, US-042, US-043, US-045, US-047 | TASK-110 to TASK-113 |
| [US-045](Epics/EPIC-009-Test-Kit-Conformance-and-Release/Stories/US-045-Preview-Release/Story.md) | Publish a preview for pilot teams | P5 | Must | 3 | US-003, US-004, US-006, US-013, US-017, US-020, US-022, US-032 | TASK-114 to TASK-115 |
| [US-046](Epics/EPIC-009-Test-Kit-Conformance-and-Release/Stories/US-046-Five-Minute-Rule/Story.md) | Prove the five-minute rule end to end | P8 | Must | Not estimated: blocked by OQ-14, OQ-37 | US-028, US-029 | TASK-116 to TASK-117 |

## Tasks by type

| Type | Tasks |
|---|---|
| Decision | 3 |
| CI/CD | 9 |
| Security | 24 |
| Implementation | 50 |
| Testing | 25 |
| Documentation | 8 |
