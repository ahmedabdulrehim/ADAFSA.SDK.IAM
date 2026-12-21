# Correction Log

Audit trail of every correction round. Documents are produced by a generator in the session scratchpad; each round is one atomic script that writes nothing if any edit does not match. Before each round the generator, and where needed the documents, were copied. No backup was deleted.

| Round | Triggered by | Main changes | Backup before the round | Verification |
|---|---|---|---|---|
| patch1 | Analysis review (20 Majors) | Dispositions defined; OQ-36 to OQ-38; DP-21 to DP-23; template analysis corrections (TPL-09 wording, validator conflicts, Git state) | gen_bak, tpl_bak | Regenerated 01; validator; checksums |
| patch2 | Stage 5 (1 Blocker, 18 Majors) | OQ-39 and CF-31 for BFFs; refusal of unchecked acting-for headers at step 9; preview release US-045; specification map and Epic assignments; US-016 split; Must priorities restored | gen_before_stage5, docs_before_stage5 (218 files, compared identical) | Regenerated 01 to 04; Epics folder rewritten only; three requested corrections confirmed |
| patch3 | Stage 6 (15 Majors) | Correlation source, health recognition, TokenIdHash interim rule, outbound mode, test issuer shape, revocation read and thresholds, Terms glossary | No separate copy. The state before it is gen_before_stage5 with patch2 applied | Validator; checksums |
| patch4 | Stage 7 (22 Majors) | Composite handler DP-24; 503 for dependency failures; on-behalf-of audience; 401 drop limit; risk and alternative tables in all specifications; one wording for start-up failure; DP-03 and DP-09 register columns repaired | gen_before_stage7 | Validator; checksums |
| patch5 | Stage 8 (5 Majors, 10 Nits) | Preview gating, DP-25 constants, health on any port, shared resolver call removed, revocation layout after OQ-16, Epic cycle removed | gen_before_stage8 | Validator; checksums |
| patch6 | Stage 9 (1 Blocker, 25 Majors, 34 Nits) | Criterion mapping corrected and pinned (acpin.json); ID-token check; DP-26 to DP-31; OQ-40; exact pipeline entrypoint and build files; preview marking and limits; checklist items 18 to 22; wording fixes | gen_before_stage9, docs_before_stage9 | Validator 18 of 18 PASS; checksums unchanged |

## Generator defects found by reviewers

- **Renumbered criteria (stage 9).** A criterion inserted in SPEC-AUTH-003 at stage 7 shifted five IDs, and the backlog kept the old mapping. Fixed in patch6. `render04.py` now compares every criterion ID with the requirement it had before (`acpin.json`) and stops if one changes meaning or disappears.
- **Duplicated phrase (stage 9).** A replacement in patch5 doubled "design proposals" in US-001 and the import file. Fixed in patch6.
- **Register columns (stage 7).** patch2 had written the corrected DP-03 and DP-09 text into the reason column. Fixed in patch4.

## Source protection

`source_hashes.txt` holds SHA-256 checksums of the SRS PDF and every template file. They were compared after each round and never changed.
