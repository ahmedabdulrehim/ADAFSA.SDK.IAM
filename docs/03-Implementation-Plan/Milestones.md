# Milestones

Milestones have no dates, for the reasons given in the [Implementation-Plan](Implementation-Plan.md).

| Milestone | Reached after | Result | Evidence | Who confirms |
|---|---|---|---|---|
| M0 Decisions ready | Phase 0 | Blocking questions answered or dated | Decision records | Solution architect |
| M1 Pipeline green | Phase 1 | Empty SDK passes all gates, with at least one executed test and coverage data | Validation-only run | Release manager |
| M2 Tokens accepted | Phase 2 | Services can authenticate users | Integration test report | Solution architect |
| M3 Endpoints protected | Phase 3 | All decision order tests pass except steps 3, 4 and 9 | Decision table tests | Security |
| M4 Service calls secured | Phase 4 | Calls without secrets | DEV proof record | Security |
| M4b Preview | US-045 | Pilot teams can install packages from the feed | Release run and pilot feedback | Release approver |
| M5 Delegation complete | Phase 5 | Company representatives can act | Delegation tests | Product owner |
| M6 Fast revocation | Phase 6 | Old tokens refused in time | Measured time | Security |
| M7 Operable | Phase 7 | Leak scan clean; eight metrics visible in DEV; alert rules confirmed | Leak scan and DEV record | Operations |
| M8 First complete version | Phase 8 | All features in the feed | Release evidence and signed reviews | Release approver |

A preview is published from the pipeline at the start of phase 5 (US-045).

Use in production is a separate decision. It needs OQ-22 (signing) and all Must requirements to be accepted. This includes US-027 (TAMM) and US-046 (five-minute rule), which the first complete version does not wait for.
