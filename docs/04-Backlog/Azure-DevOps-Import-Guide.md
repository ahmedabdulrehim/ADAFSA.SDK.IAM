# Azure DevOps Import Guide

The file `Azure-DevOps-Import.csv` holds all 175 work items. It was not test-imported, because no Azure DevOps access was available. Try it in a test project first.

## Before the import

1. Find out which process the project uses. The file uses the names of the **Agile** process.

| Process | Change in the file |
|---|---|
| Agile | None |
| Scrum | Rename `User Story` to `Product Backlog Item` and `Story Points` to `Effort` |
| CMMI | Rename `User Story` to `Requirement` and `Story Points` to `Size`. Check the field for acceptance criteria |

2. Agile normally has a Feature level between Epic and User Story. This backlog has none. If the team wants to use the portfolio boards, import the Epics as Features and create one Epic above them.
3. Check that you may create work items in the target area.

## Import

1. Open **Boards > Queries > Import work items**.
2. Choose the CSV file. The columns `Title 1` to `Title 3` create the parent links.
3. Set area and iteration for all items.
4. Review the list and save. Items get their Azure DevOps numbers now.

## After the import

1. Compare the counts: 9 Epics, 47 stories, 119 tasks.
2. Add the links between stories. CSV import does not create predecessor links. The text "Depends on" in each description names them, and the [Backlog-Index](Backlog-Index.md) lists them.
3. Add links from the stories to the specifications, if those are stored in the project wiki or repository.
4. Filter by the tag `blocked-` to see the stories that wait for an answer.

## Field mapping

| File column | Source |
|---|---|
| Title 1, 2, 3 | Epic, story and task, each with its ID |
| Description | Story statement, context and description; for tasks also steps, output, tests and completion criteria |
| Acceptance Criteria | Given, when, then |
| Priority | 1 for Must, 2 for Should |
| Story Points | Empty if a blocking question is open |
| Tags | Epics and stories: `IAM-SDK`, phase, specifications, blocking questions. Tasks: `IAM-SDK` and task type. Task priority is inherited from the story. Descriptions keep Markdown backticks for code names |

The IDs in the titles stay the link between Azure DevOps and these documents. Do not remove them.
