# Dependency Graph

An arrow points from a story to one that needs it. The graph has no cycles, and no story needs a story of a later phase.

```mermaid
flowchart LR
  subgraph P0["P0 Readiness"]
    US001["US-001"]
  end
  subgraph P1["P1 Foundation"]
    US002["US-002"]
    US003["US-003"]
    US004["US-004"]
    US005["US-005"]
    US006["US-006"]
    US007["US-007"]
    US035["US-035"]
  end
  subgraph P2["P2 Authentication core"]
    US030["US-030"]
    US039["US-039"]
    US016["US-016"]
    US008["US-008"]
    US009["US-009"]
    US010["US-010"]
    US011["US-011"]
    US012["US-012"]
    US013["US-013"]
    US014["US-014"]
    US015["US-015"]
  end
  subgraph P3["P3 Authorization"]
    US017["US-017"]
    US018["US-018"]
    US047["US-047"]
    US019["US-019"]
    US020["US-020"]
    US021["US-021"]
    US022["US-022"]
  end
  subgraph P4["P4 Outbound identity"]
    US031["US-031"]
    US032["US-032"]
    US033["US-033"]
  end
  subgraph P5["P5 Delegation and actor context"]
    US023["US-023"]
    US024["US-024"]
    US025["US-025"]
    US026["US-026"]
    US027["US-027"]
    US045["US-045"]
  end
  subgraph P6["P6 Revocation"]
    US028["US-028"]
    US029["US-029"]
  end
  subgraph P7["P7 Observability"]
    US036["US-036"]
    US037["US-037"]
    US038["US-038"]
  end
  subgraph P8["P8 Hardening and release"]
    US034["US-034"]
    US040["US-040"]
    US041["US-041"]
    US042["US-042"]
    US043["US-043"]
    US044["US-044"]
    US046["US-046"]
  end
  US001 --> US002
  US002 --> US003
  US002 --> US004
  US002 --> US005
  US005 --> US006
  US005 --> US007
  US005 --> US030
  US002 --> US035
  US002 --> US039
  US007 --> US016
  US035 --> US016
  US007 --> US008
  US016 --> US008
  US039 --> US008
  US008 --> US009
  US009 --> US010
  US009 --> US011
  US030 --> US011
  US010 --> US012
  US012 --> US013
  US012 --> US014
  US012 --> US015
  US015 --> US017
  US016 --> US017
  US014 --> US018
  US017 --> US018
  US011 --> US047
  US016 --> US047
  US017 --> US047
  US017 --> US019
  US019 --> US020
  US013 --> US021
  US020 --> US021
  US019 --> US022
  US020 --> US023
  US030 --> US023
  US032 --> US023
  US023 --> US024
  US023 --> US025
  US025 --> US026
  US014 --> US027
  US017 --> US027
  US012 --> US028
  US016 --> US028
  US030 --> US028
  US028 --> US029
  US007 --> US031
  US015 --> US032
  US030 --> US032
  US031 --> US032
  US032 --> US033
  US021 --> US036
  US028 --> US036
  US033 --> US036
  US035 --> US036
  US036 --> US037
  US011 --> US038
  US029 --> US038
  US036 --> US038
  US024 --> US034
  US028 --> US034
  US033 --> US034
  US024 --> US040
  US028 --> US040
  US039 --> US040
  US033 --> US041
  US040 --> US041
  US028 --> US042
  US036 --> US042
  US026 --> US043
  US036 --> US043
  US040 --> US043
  US018 --> US044
  US034 --> US044
  US037 --> US044
  US038 --> US044
  US041 --> US044
  US042 --> US044
  US043 --> US044
  US045 --> US044
  US047 --> US044
  US003 --> US045
  US004 --> US045
  US006 --> US045
  US013 --> US045
  US017 --> US045
  US020 --> US045
  US022 --> US045
  US032 --> US045
  US028 --> US046
  US029 --> US046
```

## Table

| Story | Title | Phase | Needs | Blocking questions |
|---|---|---|---|---|
| US-001 | Close blocking decisions and get access | P0 | - | - |
| US-002 | Create the repository and solution | P1 | US-001 | - |
| US-003 | Connect the shared pipeline template | P1 | US-002 | - |
| US-004 | Stop unwanted dependencies and API breaks | P1 | US-002 | - |
| US-005 | Read and check the Auth settings | P1 | US-002 | - |
| US-006 | Refuse test issuers in protected environments | P1 | US-005 | - |
| US-007 | Register the SDK with two calls | P1 | US-005 | - |
| US-035 | Create safe telemetry from the start | P1 | US-002 | - |
| US-008 | Validate tokens of one issuer | P2 | US-007, US-016, US-039 | - |
| US-009 | Trust several issuers at once | P2 | US-008 | - |
| US-010 | Accept only access tokens | P2 | US-009 | - |
| US-011 | Survive key changes and issuer outages | P2 | US-009, US-030 | - |
| US-012 | Map claims to one principal | P2 | US-010 | - |
| US-013 | Map assurance level, unit and provider | P2 | US-012 | - |
| US-014 | Recognise services and external systems | P2 | US-012 | OQ-05 |
| US-015 | Read the principal anywhere in the request | P2 | US-012 | - |
| US-016 | Answer refusals from one place | P2 | US-007, US-035 | - |
| US-030 | Control remote calls and caches | P2 | US-005 | OQ-25 |
| US-039 | Create test tokens without a real tenant | P2 | US-002 | - |
| US-017 | Protect every endpoint by default | P3 | US-015, US-016 | - |
| US-018 | Allow controlled public reading | P3 | US-014, US-017 | OQ-05, OQ-06 |
| US-019 | Declare permissions and protect endpoints | P3 | US-017 | - |
| US-020 | Use standard requirement types | P3 | US-019 | - |
| US-021 | Ask for stronger sign-in | P3 | US-013, US-020 | OQ-04 |
| US-022 | Check access to a single resource | P3 | US-019 | - |
| US-047 | Use the common error envelope | P3 | US-011, US-016, US-017 | OQ-03 |
| US-031 | Use a workload identity without secrets | P4 | US-007 | OQ-02 |
| US-032 | Call other services through named clients | P4 | US-015, US-030, US-031 | - |
| US-033 | Call other services for the user | P4 | US-032 | OQ-35 |
| US-023 | Verify who the user acts for | P5 | US-020, US-030, US-032 | OQ-10, OQ-11 |
| US-024 | Cache grants and drop revoked ones | P5 | US-023 | OQ-02, OQ-11 |
| US-025 | Show who acted and for whom | P5 | US-023 | - |
| US-026 | Keep the actor in message handling | P5 | US-025 | OQ-02, OQ-29 |
| US-027 | Accept end-users named by TAMM | P5 | US-014, US-017 | OQ-05, OQ-09 |
| US-045 | Publish a preview for pilot teams | P5 | US-003, US-004, US-006, US-013, US-017, US-020, US-022, US-032 | - |
| US-028 | Reject tokens issued before a revocation event | P6 | US-012, US-016, US-030 | OQ-02, OQ-14, OQ-15, OQ-16 |
| US-029 | Show late events and cache outages | P6 | US-028 | OQ-16 |
| US-036 | Log refusals and count outcomes | P7 | US-021, US-028, US-033, US-035 | - |
| US-037 | Follow a request across services | P7 | US-036 | - |
| US-038 | Report health and define alerts | P7 | US-011, US-029, US-036 | - |
| US-034 | Prove safe caching and concurrency | P8 | US-024, US-028, US-033 | - |
| US-040 | Complete the test kit for service teams | P8 | US-024, US-028, US-039 | - |
| US-041 | Prove that the identity product can change | P8 | US-033, US-040 | OQ-05 |
| US-042 | Prove the latency target | P8 | US-028, US-036 | OQ-32 |
| US-043 | Explain the SDK to service teams | P8 | US-026, US-036, US-040 | - |
| US-044 | Release the first complete version | P8 | US-018, US-034, US-037, US-038, US-041, US-042, US-043, US-045, US-047 | OQ-22 |
| US-046 | Prove the five-minute rule end to end | P8 | US-028, US-029 | OQ-14, OQ-37 |

External dependencies (DEP) are in [Dependencies-Analysis](../01-Requirements-Analysis/Dependencies-Analysis.md).
