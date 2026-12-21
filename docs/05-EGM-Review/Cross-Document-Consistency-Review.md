# Cross-Document Consistency Review

## Machine checks

The validator reads only the delivered documents and the SRS text. All 18 checks pass: unique IDs (288), existing references, no cycles, phase order, links, import file against backlog, and register definitions (OQ 40, DP 31, CF 31, WA 4, R 13).

## Inconsistencies found by reviewers and fixed

| Inconsistency | Where | Stage |
|---|---|---|
| DP-03 and DP-09 text in the wrong register column | Assumptions Register vs specifications | 7 |
| Default outbound mode and on-behalf-of tenant rule | SPEC-AUTH-012 sections | 6 |
| "Revocation disabled" defined two ways | SPEC-AUTH-011 vs plan | 6 |
| Start-up failure described four ways | Several specifications | 7 |
| Marker lifetime | Architecture Analysis vs SPEC-AUTH-008 | 8 |
| Phase Definition of Done exceptions copied into wrong phases | Implementation Phases | 8, 9 |
| Workstream ownership of `Errors` | Technical Workstreams | 9 |
| AKS client ID and audience | TASK-087 vs SPEC-AUTH-012 | 9 |
| "Needs" vs "Depends on" | Plan vs backlog | 9 |

## Known remaining differences

- "Represented party" (SRS term) and "establishment" (user wording in stories) both appear; they mean the same, as the glossary states.
- Earlier Nits were not tracked one by one; some wording differences of that kind can remain.
