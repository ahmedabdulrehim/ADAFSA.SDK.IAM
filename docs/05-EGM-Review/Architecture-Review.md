# Architecture Review

Sources: analysis review (zoom-out), stage 5 (zoom-out, inventive catalyst), stage 7 (design) and stage 8 (intermediate zoom-out).

## Confirmed by review

- Three packages: core, AspNetCore and TestKit. The core has no ASP.NET Core dependency and serves workers (DP-04, DP-28).
- One fixed decision order of ten steps, run by one composite handler (DP-03, DP-24). Dependency failures give 503, not 403.
- Revocation is checked from memory on the request path; remote work is in the background (DP-09).
- Outbound calls never fall back from a user token to the workload token (DP-18).
- Health and readiness do not turn one issuer outage into a full outage (stage 5 M7, stage 7 M6).

## Changed by review

| Topic | Before | After | Finding |
|---|---|---|---|
| BFF hosts | Implicitly supported | Out of the inbound model until OQ-39; BFFs use `AddUdpAuthCore` only | Stage 5 B1 |
| Acting-for header without permission | Unowned | Refused at step 9 on every endpoint until US-023 checks it | Stage 5 M2, stage 7 M1 |
| Shared resolver call | Designed in detail | Removed; parallel calls limited by the resolver pipeline | Stage 8 M4 |
| Revocation layout | Fixed key layout | Invariants only; layout after OQ-16 | Stage 7 M4, stage 8 M5 |
| ASP.NET Core integration | Left to tasks | Hook points in DP-29 | Stage 9 IR M7 |
| API changes in 0.x | In conflict with the template gate | Snapshots only grow until the stable version (DP-27, OQ-40) | Stage 9 codebase B1 |

## Open architecture decisions

OQ-05 (caller classification), OQ-10 and OQ-11 (delegation contracts), OQ-16 (revocation distribution), OQ-35 (outbound client registration), OQ-39 (BFF) and the proposals DP-21 to DP-31. They are owned and dated in the Open Questions Register and Assumptions Register.
