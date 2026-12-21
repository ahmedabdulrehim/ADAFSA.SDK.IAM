# Risk Register

Probability and impact are first estimates of the authors. Review them at each milestone.

| ID | Risk | Probability | Impact | Response | Owner | Phases |
|---|---|---|---|---|---|---|
| R-01 | Contracts of other teams come late (Common SRS, SDKs, Delegation Service, events, TAMM) | High | High | Interfaces and fakes first; blocking questions have owners and dates; blocked stories are visible. Acceptance of phase 5 and the first complete release wait for OQ-10, OQ-11 and OQ-29: this is the critical path | Solution architect | P0, P2, P3, P5, P6 |
| R-02 | The scope assumption WA-01 is wrong and Part A is expected from this team | Medium | High | Confirm in phase 0. A separate baseline would be needed | Project sponsor | P0 |
| R-03 | The template has no signing step, but the SRS requires signed packages | High | High | Decide OQ-22 early; no production use before that | Template owners | P1, P8 |
| R-04 | The template validator rejects the new SDK or a version increase | High | Medium | Pull request in phase 1 (TCN-07, TCN-15) | Template owners | P1 |
| R-05 | Library defaults differ from the SRS, for example the lifetime of old keys | Medium | High | Set values explicitly and test with a controlled clock | Auth SDK team | P2 |
| R-06 | Identity of application callers and client registrations stay undefined | High | High | Refuse unknown callers (DP-21); proof in both tenants at the start of phase 4 | IAM team | P2, P4 |
| R-07 | The choice between 403 and 401 step-up changes late | Medium | Low | One function holds the choice (DP-08) | Solution architect | P3 |
| R-08 | On-behalf-of does not work with the workload identity in one tenant | Medium | High | Technical proof before implementation | Auth SDK team; IAM team | P4 |
| R-09 | The assertion from TAMM is used without protection | Low | High | Feature off by default; no release before OQ-09 | Security | P5 |
| R-10 | The 5-minute limit is missed because of late or missing events | Medium | High | Measure the SDK share; show lag; clarify OQ-37 with IAM and DGE | IAM integration team | P6 |
| R-11 | Tokens or personal data in telemetry | Low | High | Facade without token input; leak scan in each build | Auth SDK team | P7 |
| R-12 | The 2 ms target cannot be met or cannot be measured | Medium | Medium | Memory-only request path; agree on the method before measuring | Solution architect | P8 |
| R-13 | BFFs cannot use the SDK for browser calls, although the SRS names them as users | High | High | Decide OQ-39 first. It can change the fallback policy and the outbound design | Solution architect | P0 |
