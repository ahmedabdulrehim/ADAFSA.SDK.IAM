# Backlog Review

Sources: stage 6 (comprehension, sample of 04), stage 9 (implementation readiness, codebase details, style) and validator checks 6 to 11 and 18.

## Structure

9 Epics, 47 stories, 119 tasks; 175 work items in the import file. Every story has tasks and Given/When/Then criteria; every task has its parent; no dependency cycles; no story depends on a later phase. 30 stories are estimated (116 story points); 17 are not, because a blocking question is open.

## Findings and changes

| Area | Finding | Change |
|---|---|---|
| Criterion mapping | Five SPEC-AUTH-003 criteria on wrong stories; criteria on stories that cannot prove them in their phase | Remapped; AC-007-02 and AC-013-01/02 moved to US-023; US-031 waits for OQ-02 |
| Security | TASK-026 would accept an ID token because of roles | Accept only delegated scope or the positive application marker; refuse ID-token claims |
| Hidden decisions | Test framework, analyzers, configuration keys, API shapes, hook points, outbound libraries left to tasks | DP-26 to DP-31, approved with TASK-002 |
| Pipeline tasks | TASK-008 cited a README rule that does not exist and left out validator-checked keys | Exact keys and values from the template |
| Release | Preview not marked by version; no task wrote the description; no protected tag | TASK-114 and TASK-112 extended; SPEC-AUTH-001 states the version consequence |
| Phase gates | Preview and later phases waited for other teams | Phase exit means merged; acceptance tracked separately; P7 entry names stories |
| Wording | One concept with several names; vague completion criteria | Fixed in the quoted places |

## Not changed

- Exact file lists per task wait for the folder layout decision of OQ-33 (interim layout in DP-26).
- No interim acting-for header format was invented; OQ-10 stays blocking for US-023.

## Import

The import guide and CSV match in columns and counts (validator check 18). The import has not been run against an Azure DevOps project.
