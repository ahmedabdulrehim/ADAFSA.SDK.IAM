# Review Strategy

## Method

The review uses the EGM plugin (version 0.2.0) and its `egm-review` skill, uninterrupted flow. The Elephant (the authoring session) wrote the baseline. Fresh reviewers (Goldfish) read it without the authoring conversation. They used the persona files in `agents/` and the document standards in `resources/document_standards/`. Each stage report was saved unchanged in [Stage-Reports](Stage-Reports/).

## Stages

| Stage | Lens | Reviewers | Read | Standard | Report |
|---|---|---|---|---|---|
| Analysis review | Scope and accuracy before specifications | egm-zoom-out, egm-codebase-details | 01-Requirements-Analysis, 00-Template-Analysis, SRS text, template | zoom-out standard | analysis_review_report.md |
| 5 | Zoom-out and inventive transforms | egm-zoom-out, egm-inventive-catalyst | 01 to 04 | zoom-out standard | zoom_out_report.md |
| 6 | Comprehension | egm-comprehension | 02, 03, sample of 04 | None, and no context, as the skill requires | comprehension_report.md |
| 7 | Critic | egm-design, egm-structural, egm-style | 02-Specifications | feature-spec standard for structure | critic_report.md |
| 8 | Intermediate zoom-out | egm-zoom-out | 01 to 04 after corrections; earlier reports as context | zoom-out standard | intermediate_zoom_out_report.md |
| 9 | Implementation readiness | egm-implementation-readiness, egm-codebase-details, egm-style | 03, 04; specifications, template and SRS as context | implementation-readiness standard | implementation_readiness_report.md |

Dimensions A to F of the mission map to these stages:

| Dimension | Covered by |
|---|---|
| A Requirements coverage and traceability | Analysis review (codebase details), stage 5, stage 9 (codebase details), validator checks 1, 2, 12 and 14 |
| B Specification quality | Stages 6 and 7 |
| C Architecture and design | Analysis review (zoom-out), stages 5, 7 (design) and 8 |
| D Implementation plan and backlog | Stages 6 and 9 |
| E Template compliance | Analysis review and stage 9 (codebase details) |
| F Consistency across documents | Stages 6, 8 and 9, validator checks 10, 11, 17 and 18 |

## Rules applied to findings

- Every Blocker and Major was fixed, or recorded as an open question when the decision belongs to another owner. Nothing was decided to make a finding disappear: new rules are design proposals (DP) that wait for approval in TASK-002.
- Findings were checked against the SRS and template before acting. One finding was declined with evidence (stage 8 N10).
- Corrections were applied by atomic patches to the generator; see the [Correction Log](Correction-Log.md). After each patch, documents 01 to 04 were regenerated, the 18 validator checks were run, and the SRS and template checksums were compared.
- The SRS and the SDK Template were never changed.

## Limits

- Reviewers are language models. Claims marked [LIB] in the reports come from their knowledge of Microsoft libraries and were not checked against documentation; such points are written as spikes or proposals, not as facts.
- The corrections of stage 9 were checked by the validator and by reading the changed documents, but not by another independent review round.
- The SRS PDF was read as extracted text plus page images; reviewers had the extracted text only.
