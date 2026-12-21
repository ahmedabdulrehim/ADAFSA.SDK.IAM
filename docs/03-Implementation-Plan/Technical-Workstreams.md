# Technical Workstreams

Four workstreams can run at the same time after phase 2. During phase 2, workstream A leads. US-030 (workstream B), and US-016 and US-039 (workstream D), run next to it. Folders show who changes what, so that teams do not block each other.

| Workstream | Stories | Folders in `src/` |
|---|---|---|
| A Inbound security | US-008, US-009, US-010, US-011, US-012, US-013, US-014, US-015, US-017, US-018, US-047, US-019, US-020, US-021, US-022 | `Validation`, `Principal`, `Authorization`, `Authentication` |
| B Outbound and resilience | US-030, US-031, US-032, US-033 | `Outbound`, `Resilience`, `Caching` |
| C Delegation and revocation | US-023, US-024, US-025, US-026, US-027, US-028, US-029 | `Delegation`, `ActorContext`, `AssertedUser`, `Revocation` |
| D Platform and quality | US-001, US-002, US-003, US-004, US-005, US-006, US-007, US-035, US-039, US-016, US-036, US-037, US-038, US-034, US-040, US-041, US-042, US-043, US-044, US-045, US-046 | `Configuration`, `Errors`, `Telemetry`, `Health`, test kit, `build/`, `docs/` |

## Shared points

| Shared item | Rule |
|---|---|
| `OutcomeMapper.cs` and the decision order | Workstream A owns them. Others ask for a change |
| `AuthOptions.cs` | Each workstream changes its own nested class only |
| `AuthTelemetry.cs` | Each workstream adds methods; D reviews names |
| `PublicApi.approved.txt` | Every change needs an API review by a second workstream |

Workstream C starts with phase 6, because phase 5 waits for phases 3 and 4.

With fewer than four people, follow the phase order.
