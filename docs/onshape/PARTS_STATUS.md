# Onshape part envelope status

Generated from `ref/meta/onshape_components.csv` and `ref/meta/onshape_drawing_pages.csv`. Tracks rough static envelope creation and review state; not manufacturing acceptance.

## Summary

- Unique source part IDs in component catalog: 352
- Native envelopes created: 84
- Not yet created: 268
- Created with verified flush label: 18
- Created with unverified label: 12
- Created with no label recorded: 54
- Source sheets reviewed as rough outlines: 171

## Reviewed source sheets

| Sheet | Parts | Review status | Notes |
|---|---|---|---|
| DRW-001-S01 |  | not_reviewed |  |
| DRW-001-S02 |  | not_reviewed | Part-list source label a11 reconciles to a12; see source register |
| DRW-001-S03 |  | not_reviewed |  |
| DRW-001-S04 |  | not_reviewed |  |
| DRW-001-S05 | a1;a2;a3;a4;a5;a6;a12 | rough_outlines_verified_by_user | Live GUI review 2026-10-31: PDF page 5 is printed Sheet 5 of 7, title block Rev 8.0 (catalog family revision retained). Hover and native drawing created in retained sandbox; no source fidelity acceptance. See onshape/qa/a1_presentation_review.md Core map audit records actual page Rev 8.0, superseding family revision label.; six-envelope source overlay created; no dimensional acceptance User review 2026-11-09: all envelopes on Sheet 5 verified as rough outlines created; no dimensional or source-fidelity acceptance. |
| DRW-001-S06 | a7;a8;a9;a10 | rough_outlines_verified_by_user | A7 through A10 envelopes and original source page visible together; independent dimensions and grouped native drawing pending. User review 2026-11-09: all envelopes on Sheet 6 verified as rough outlines created; no dimensional or source-fidelity acceptance. |
| DRW-001-S07 |  | not_reviewed |  |
| DRW-002-S01 |  | not_reviewed |  |
| DRW-002-S02 |  | not_reviewed |  |
| DRW-002-S03 |  | not_reviewed |  |
| DRW-002-S04 |  | not_reviewed |  |
| DRW-002-S05 |  | not_reviewed |  |
| DRW-002-S06 | b0;b1;b2;b3;b4 | rough_outlines_verified_by_user | ; six-envelope source overlay created; no dimensional acceptance; small B overlay https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/c69ee18d751ce3f04589fa1e; B4 added to small-part overlay; x4 and rivet x2 claims require reconciliation. User review 2026-11-09: all envelopes on Sheet 6 (B1 and B0/B2/B3/B4 overlays) verified as rough outlines created; no dimensional or source-fidelity acceptance. User review 2026-11-09: all envelopes on Sheet 6 (B1 and B0/B2/B3/B4 overlays) verified as rough outlines created; no dimensional or source-fidelity acceptance. |
| DRW-002-S07 | b5;b6 | rough_outlines_verified_by_user | B5 and B6 side-view overlay; native drawing and independent measurements pending. User review 2026-11-09: all envelopes on Sheet 7 verified as rough outlines created; no dimensional or source-fidelity acceptance. |
| DRW-002-S08 | b7;b8;b9;b10 | rough_outlines_verified_by_user | Four simplified envelopes over source views. B7 interpretation and B10 hole spacing remain unresolved; native drawing and independent measurements pending. User review 2026-11-09: all envelopes on Sheet 8 verified as rough outlines created; no dimensional or source-fidelity acceptance. |
| DRW-002-S09 | b11;b12;b13;b14;b15;b16 | rough_outlines_verified_by_user | B11 plate and B12 pin envelopes over source detail views. B12 quantity two. Assembly callouts require identity reconciliation; other parts and native drawing pending. B13 roller over end view; axial length estimated pending confirmation. B14 sleeve added over end view; bore deferred. B15 straight wire proxy over side view; bends deferred. Update: B15 now includes two provisional right-angle returns. B16 cylinder envelope added over end view; taper and rounding deferred. B17 is also referenced in assembly annotation and requires reconciliation. Independent measurements and native drawing pending. User review 2026-11-09: all envelopes on Sheet 9 verified as rough outlines created; no dimensional or source-fidelity acceptance. |
| DRW-002-S10 | b17;b18 | rough_outlines_verified_by_user | B17 post and B18 plate envelopes shown over detail views. B18 cutout, rounded corners and holes deferred; B17 fitted length remains open. Independent measurements and native drawing pending. User review 2026-11-09: all envelopes on Sheet 10 verified as rough outlines created; no dimensional or source-fidelity acceptance. |
| DRW-003-S01 |  | not_reviewed |  |
| DRW-004-S01 |  | not_reviewed |  |
| DRW-004-S02 |  | not_reviewed |  |
| DRW-004-S03 |  | not_reviewed |  |
| DRW-004-S04 |  | not_reviewed |  |
| DRW-004-S05 |  | not_reviewed |  |
| DRW-004-S06 |  | not_reviewed |  |
| DRW-004-S07 |  | not_reviewed |  |
| DRW-004-S08 |  | rough_outlines_verified_by_user | IP1 318 x 184 x 2 mm envelope; hole positions and detailed geometry deferred. Face label and independent verification pending. User review 2026-11-09: rough outline (IP1) verified as created; no dimensional or source-fidelity acceptance. |
| DRW-004-S09 |  | rough_outlines_verified_by_user | C1 through C6 outlines overlaid. User identifies cp-f3 as a fork referenced by the assembly and defined elsewhere; common-parts candidate detail DRW-005 S03. Title block also lists cp15; its meaning remains to be checked. Labels and independent measurements pending. User review 2026-11-10: rough outlines verified as created; no dimensional or source-fidelity acceptance. |
| DRW-004-S10 | d1;d2;d3;d4;d5;d6 | rough_outlines_verified_by_user | D1-D6 overlays; D6 overall height corrected to 6 mm. Drawing image placement and independent measurements pending. User review 2026-11-10: rough outlines verified as created; no dimensional or source-fidelity acceptance. |
| DRW-004-S11 | e1;e2 | rough_outlines_verified_by_user | E1, E2, E5 and E6 overlays. Approximate 2:1 view calibration. Independent dimensions, labels and native drawing pending. User review 2026-11-10: rough outlines verified as created; no dimensional or source-fidelity acceptance. |
| DRW-004-S12 | e3 | rough_outlines_verified_by_user | E3 overlay; model 60.8 mm instructed from legacy, visibly smaller than S12 depiction. Source size and identity require reconciliation; do not treat as verified. User review 2026-11-10: rough outlines verified as created; no dimensional or source-fidelity acceptance. |
| DRW-004-S13 | e4 | rough_outlines_verified_by_user | E4 overlay; model 105.2 mm differs from S13 annular E4 R50.19 (100.38 mm diameter); S12 cut pattern has R52.60. Identity and dimensions require reconciliation. User review 2026-11-10: rough outlines verified as created; no dimensional or source-fidelity acceptance. |
| DRW-004-S14 |  | not_reviewed |  |
| DRW-004-S15 |  | not_reviewed |  |
| DRW-004-S16 |  | rough_outlines_verified_by_user | E8-E12 overlaid; source views approximately calibrated to title-block 2:1 scale. Labels and independent measurements pending. User review 2026-11-10: rough outlines verified as created; no dimensional or source-fidelity acceptance. |
| DRW-004-S17 |  | not_reviewed |  |
| DRW-004-S18 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-004-S19 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-004-S20 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-005-S01 |  | not_reviewed |  |
| DRW-005-S02 |  | not_reviewed |  |
| DRW-005-S03 |  | not_reviewed |  |
| DRW-006-S01 |  | not_reviewed |  |
| DRW-006-S02 |  | not_reviewed |  |
| DRW-006-S03 |  | not_reviewed |  |
| DRW-006-S04 |  | reviewed_link_issue_resolved | User review 2026-11-09: sheet reviewed; no new rough outlines created. ISSUE: BP1 part changes (including simplified/renamed part) are not reflected in the DRW-006 S04 drawing; derived/link appears stale. See https://cad.onshape.com/documents/929f285185cbfb2cdd5483a1/w/76cd4c714a4e07fd46328198/e/b186139b95e24611b0fdb706 Resolved by user 2026-11-09: linked-document version updated; drawings now reflect part changes. |
| DRW-006-S05 |  | not_reviewed |  |
| DRW-006-S06 |  | reviewed_link_issue_resolved | ISSUE: BP2 part changes are not reflected in the DRW-006 S06 drawing; derived/link appears stale. Resolved by user 2026-11-09: linked-document version updated; drawings now reflect part changes. |
| DRW-006-S07 |  | reviewed_link_issue_resolved | ISSUE: DRW-006 S07 parts BP3-BP7 appear to be copies rather than live links; updating the parts does not update the drawing. Resolved by user 2026-11-09: linked-document version updated; drawings now reflect part changes. |
| DRW-007-S01 |  | not_reviewed |  |
| DRW-007-S02 |  | not_reviewed |  |
| DRW-007-S03 |  | not_reviewed |  |
| DRW-007-S04 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-007 S04 - CAL1 overlay reviewed; no new rough outlines created. |
| DRW-007-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-007 S05 - P1 P2 P3 Q1 Q2 overlay reviewed; no new rough outlines created. |
| DRW-008-S01 |  | not_reviewed |  |
| DRW-008-S02 |  | not_reviewed |  |
| DRW-008-S03 |  | not_reviewed |  |
| DRW-008-S04 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-008-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-009-S01 |  | not_reviewed |  |
| DRW-009-S02 |  | not_reviewed |  |
| DRW-009-S03 |  | not_reviewed |  |
| DRW-009-S04 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-009 S04 - EXE1 overlay reviewed; no new rough outlines created. |
| DRW-009-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-009 S05 - H1 H2 H3 overlay reviewed; no new rough outlines created. |
| DRW-009-S06 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-009 S06 - I1 I2 overlay reviewed; no new rough outlines created. |
| DRW-010-S01 |  | not_reviewed |  |
| DRW-010-S02 |  | not_reviewed |  |
| DRW-010-S03 |  | not_reviewed |  |
| DRW-010-S04 |  | reviewed_link_issue_resolved | ISSUE: DRW-010 S04 FP1 part changes are not reflected in the drawing; derived/link appears stale. Resolved by user 2026-11-09: linked-document version updated; drawings now reflect part changes. |
| DRW-010-S05 |  | reviewed_link_issue_resolved | ISSUE: DRW-010 S05 FP2 part changes are not reflected in the drawing; derived/link appears stale. Resolved by user 2026-11-09: linked-document version updated; drawings now reflect part changes. |
| DRW-010-S06 |  | reviewed_no_new_envelopes | User review 2026-11-09: sheet reviewed; no new rough outlines created. |
| DRW-010-S07 |  | reviewed_no_new_envelopes | User review 2026-11-09: sheet reviewed; no new rough outlines created. |
| DRW-010-S08 |  | reviewed_no_new_envelopes | User review 2026-11-09: sheet reviewed; no new rough outlines created. |
| DRW-010-S09 |  | reviewed_no_new_envelopes | User review 2026-11-09: sheet reviewed (FP9 and FP10 calibrated review); no new rough outlines created. |
| DRW-011-S01 |  | not_reviewed |  |
| DRW-011-S02 |  | not_reviewed |  |
| DRW-011-S03 |  | reviewed_no_new_envelopes | User review 2026-11-09: sheet reviewed; no new rough outlines created. |
| DRW-011-S04 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-011-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-011-S06 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-011-S07 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-011-S08 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-011-S09 |  | reviewed_no_new_envelopes | User review 2026-11-10: sheet reviewed; no new rough outlines created. |
| DRW-012-S01 |  | not_reviewed |  |
| DRW-012-S02 |  | not_reviewed |  |
| DRW-012-S03 |  | not_reviewed |  |
| DRW-012-S04 |  | not_reviewed |  |
| DRW-012-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-012 S05 - Jupiter overlay reviewed; no new rough outlines created. |
| DRW-012-S06 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-012 S06 - Jupiter comparison reviewed; no new rough outlines created. |
| DRW-012-S07 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-012 S07 - Jupiter comparison reviewed; no new rough outlines created. |
| DRW-012-S08 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-012 S08 - Jupiter small parts comparison reviewed; no new rough outlines created. User review 2026-11-10: REV - DRW-012 S08 - Jupiter pointer comparison also reviewed; same sheet, separate pointer view. |
| DRW-012-S09 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-012 S09 - Jupiter comparison reviewed; no new rough outlines created. |
| DRW-013-S01 |  | not_reviewed |  |
| DRW-013-S02 |  | not_reviewed |  |
| DRW-013-S03 |  | not_reviewed |  |
| DRW-013-S04 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-013 S04 - Mars comparison reviewed; no new rough outlines created. |
| DRW-013-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-013 S05 - Mars comparison reviewed; no new rough outlines created. |
| DRW-013-S06 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-013 S06 - Mars comparison reviewed; no new rough outlines created. |
| DRW-013-S07 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-013 S07 - Mars comparison reviewed; no new rough outlines created. |
| DRW-014-S01 |  | not_reviewed |  |
| DRW-014-S02 |  | not_reviewed |  |
| DRW-014-S03 |  | not_reviewed |  |
| DRW-014-S04 |  | not_reviewed |  |
| DRW-014-S05 |  | not_reviewed |  |
| DRW-014-S06 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-014 S06 - Mercury comparison reviewed; no new rough outlines created. |
| DRW-014-S07 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-014 S07 - Mercury comparison reviewed; no new rough outlines created. |
| DRW-014-S08 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-014 S08 - Mercury comparison reviewed; MER14 duplicate names on S08 and S09. No new rough outlines created. |
| DRW-014-S09 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-014 S09 - Mercury comparison reviewed; includes duplicate-named MER14 (also on S08). No new rough outlines created. |
| DRW-014-S10 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-014 S10 - Mercury comparison reviewed; no new rough outlines created. |
| DRW-015-S01 |  | not_reviewed |  |
| DRW-015-S02 |  | not_reviewed |  |
| DRW-015-S03 |  | not_reviewed |  |
| DRW-015-S04 |  | not_reviewed |  |
| DRW-015-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-015 S05 - Metonic comparison reviewed; no new rough outlines created. |
| DRW-015-S06 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-015 S06 - Metonic comparison reviewed; no new rough outlines created. |
| DRW-016-S01 |  | not_reviewed |  |
| DRW-016-S02 |  | not_reviewed |  |
| DRW-016-S03 |  | not_reviewed |  |
| DRW-016-S04 |  | not_reviewed |  |
| DRW-016-S05 |  | not_reviewed |  |
| DRW-016-S06 |  | not_reviewed |  |
| DRW-016-S07 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-016 S07 - Moon comparison reviewed; no new rough outlines created. |
| DRW-016-S08 |  | reviewed_no_new_envelopes | Core source audit: PDF page 8 prints Sheet 5; use PDF key, not printed sheet as unique identity. User review 2026-11-10: REV - DRW-016 S08 - Moon comparison reviewed; no new rough outlines created. |
| DRW-016-S09 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-016 S09 - Moon comparison reviewed; second MOO7 variant named "MOO7 dome". No new rough outlines created. |
| DRW-016-S10 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-016 S10 - Moon comparison reviewed; second MOO11 variant named "MOO11 axle". No new rough outlines created. |
| DRW-017-S01 |  | not_reviewed |  |
| DRW-017-S02 |  | not_reviewed |  |
| DRW-017-S03 |  | not_reviewed |  |
| DRW-017-S04 |  | reviewed_no_new_envelopes | 2026-11-10: Linked Node envelopes visible; approximate raster-centered review placement; independent dimensions, face labels and native drawings pending. User review 2026-11-11: REV - DRW-017 S04 - Node comparison reviewed; no new rough outlines created. |
| DRW-017-S05 |  | reviewed_no_new_envelopes | 2026-11-10: Linked Node envelopes visible; approximate raster-centered review placement; independent dimensions, face labels and native drawings pending. Rings use 210 mm page width; pointer uses 420 mm page width in separate review: https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/666c4cf9c38d4d0e6c6cf05d User review 2026-11-11: REV - DRW-017 S05 - Node rings reviewed; no new rough outlines created. User review 2026-11-11: REV - DRW-017 S05 - Node pointer reviewed; same sheet, separate pointer view (420 mm page width). |
| DRW-017-S06 |  | reviewed_no_new_envelopes | 2026-11-10: Linked Node envelopes visible; approximate raster-centered review placement; independent dimensions, face labels and native drawings pending. User review 2026-11-11: REV - DRW-017 S06 - Node comparison reviewed; no new rough outlines created. |
| DRW-018-S01 |  | not_reviewed |  |
| DRW-018-S02 |  | not_reviewed |  |
| DRW-018-S03 |  | not_reviewed |  |
| DRW-018-S04 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-018 S04 - Olympiad comparison reviewed; no new rough outlines created. |
| DRW-019-S01 |  | not_reviewed |  |
| DRW-019-S02 |  | not_reviewed |  |
| DRW-019-S03 |  | not_reviewed |  |
| DRW-019-S04 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-019 S04 - Saros comparison reviewed; no new rough outlines created. |
| DRW-019-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-019 S05 - Saros comparison reviewed; no new rough outlines created. |
| DRW-020-S01 |  | not_reviewed |  |
| DRW-020-S02 |  | not_reviewed |  |
| DRW-020-S03 |  | not_reviewed |  |
| DRW-020-S04 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-020 S04 - Saturn comparison reviewed; no new rough outlines created. |
| DRW-020-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-020 S05 - Saturn comparison reviewed; SAT11 missing. No new rough outlines created. ISSUE: SAT11 missing from REV - DRW-020 S05 - Saturn comparison. |
| DRW-020-S06 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-020 S06 - Saturn comparison reviewed; includes distinct SAT13/SAT14 (S06 variants). No new rough outlines created. |
| DRW-020-S07 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-020 S07 - Saturn small parts reviewed; no new rough outlines created. User review 2026-11-10: REV - DRW-020 S07 - Saturn pointer reviewed; same sheet, separate pointer view. |
| DRW-020-S08 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-020 S08 - Saturn comparison reviewed; no new rough outlines created. |
| DRW-021-S01 |  | not_reviewed |  |
| DRW-021-S02 |  | not_reviewed |  |
| DRW-021-S03 |  | not_reviewed |  |
| DRW-021-S04 |  | not_reviewed |  |
| DRW-021-S05 |  | not_reviewed |  |
| DRW-021-S06 |  | not_reviewed |  |
| DRW-021-S07 |  | not_reviewed |  |
| DRW-021-S08 |  | not_reviewed |  |
| DRW-022-S01 |  | not_reviewed |  |
| DRW-022-S02 |  | not_reviewed |  |
| DRW-022-S03 |  | not_reviewed |  |
| DRW-022-S04 |  | not_reviewed |  |
| DRW-022-S05 |  | not_reviewed |  |
| DRW-022-S06 |  | not_reviewed |  |
| DRW-022-S07 |  | not_reviewed |  |
| DRW-023-S01 |  | not_reviewed |  |
| DRW-023-S02 |  | not_reviewed |  |
| DRW-023-S03 |  | not_reviewed |  |
| DRW-023-S04 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-023 Venus comparison reviewed; no new rough outlines created. |
| DRW-023-S05 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-023 Venus comparison reviewed; no new rough outlines created. |
| DRW-023-S06 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-023 Venus comparison reviewed; no new rough outlines created. |
| DRW-023-S07 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-023 Venus comparison reviewed; no new rough outlines created. |
| DRW-023-S08 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-023 Venus comparison reviewed; no new rough outlines created. |
| DRW-023-S09 |  | reviewed_no_new_envelopes | User review 2026-11-10: REV - DRW-023 Venus comparison reviewed; no new rough outlines created. |

## Created envelopes

| Part ID | Owner doc | Kind | Label status | Onshape element | Notes |
|---|---|---|---|---|---|
| a1 | AK-10 | disc | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/18a6631fc3737158724d366f) | Bore/key omitted; axial tooth form omitted; no fine teeth |
| a10 | AK-10 | disc | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/769df258780c086c8856adec) | DRW-001 S06 disc diameter 111 mm, thickness 3 mm; keyed bore and edge rounding omitted; independent measurements unchecked. |
| a12 | AK-10 | box | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/8ffc695f6fb85a6da27d0ceb) | Provisional box 29x10x1mm; bounds estimates; pivot at larger hole center; holes and curves omitted. Preserve A11-to-A12 reconciliation. Native measurement unchecked. |
| a2 | AK-10 | ring | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/c970a2bea404b9b84bc2d517) | Sheet5 explicit OD16 ID10 thickness0.7; native ring generated; dimensional measurement still unchecked |
| a3 | AK-10 | cylinder | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/e83d42673422f0f2738daa18) | Cylinder OD9.8 length16.6 including upper projection; steps/key/grooves omitted. Flush label verified; S05 plan overlay visually checked; independent measurement unchecked. |
| a4 | AK-10 | box | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/ffff220bbf40b148dded6d7c) | Box16x8x34.2; overall height32.2+2.0 upper projections; holes/rounding omitted. Flush label verified; S05 plan overlay visually checked; independent measurement unchecked. |
| a5 | AK-10 | ring | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/c5174e67066c7748393183e9) | Ring OD12 ID8 length1. Flush label verified; S05 plan overlay visually checked; independent measurement unchecked. |
| a6 | AK-10 | ring | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/1a2b9182ddb9bacc79f8991b) | Tube OD11.8 ID8 length17; slots/grooves and bore steps omitted. Flush label verified; S05 plan overlay visually checked; independent measurement unchecked. |
| a7 | AK-10 | box | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/8448f2dd1e22c65724e9804e) | DRW-001 S06 box 16 x 8 x 40.2 mm; height derived from 35.2 body plus 5 projection; holes and rounded profile omitted; independent measurement unchecked. |
| a8 | AK-10 | cylinder | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/f3fed23212964e797b6b988b) | DRW-001 S06 pin diameter 3 mm, length 11 mm; drawing shows a8 x2 occurrences; end details deferred. Native dimension measurement unchecked. |
| a9 | AK-10 | cylinder | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/0654e402a9e256854cf80873) | DRW-001 S06 cylinder diameter 14 mm, overall length 46.4 mm; steps, end pins and cross-hole omitted; independent measurements unchecked. |
| b0 | AK-10 | disc | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/452d8cad5c07686a80fee32c) | One owning geometry; b0 mounts on true-Sun axle and b3 is independently rotating. Integration must not rigidly group b0/b3 with b1. Bore and compound axial tooth form omitted; no fine teeth |
| b1 | AK-10 | disc | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/e6f4ab56550e02b97e1e292e) | One owning geometry; b0 mounts on true-Sun axle and b3 is independently rotating. Integration must not rigidly group b0/b3 with b1. Solid annular envelope; spoke windows and noncentral holes omitted; rim section simplified |
| b10 | AK-10 | cylinder | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/4e8c9147022dfbe64ce985ab) | Disc; holes omitted. Preserve documented outer-hole pitch discrepancy 20 versus 8 mm. Independent measurement and label checks pending. |
| b11 | AK-10 | box | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/af6b3d0f38c6a7c1fa2c7de8) | Sheet 9 plate envelope 16 x 24 x 3 mm; openings, rounded corners and reliefs omitted. Drawing assembly callouts b12/b9 require later identity reconciliation. Independent measurements pending. |
| b12 | AK-10 | cylinder | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/fd084003860a4de28c1939d2) | Sheet 9 pin envelope diameter 3 mm x length 9 mm; two called for. Rounded end omitted; independent measurement and label visibility pending. Assembly callout identities require reconciliation. |
| b13 | AK-10 | cylinder | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/de6d8699aa65bf3ffeb3f866) | Sheet 9 roller outside diameter 5 mm; axial length 5 mm estimated from side view and legacy model. Bore and edge rounding deferred. Independent measurement and label inspection pending; historical B13 discrepancy remains open. |
| b14 | AK-10 | cylinder | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/82120b7bbfa4806012605c98) | Sheet 9 sleeve envelope outside diameter 1.5 mm x length 5 mm; 0.4 mm bore omitted. Independent measurements and label legibility pending; historical B14 discrepancy remains open. |
| b15 | AK-10 | cylinder | not_created | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/ff84b2109ab8bb68fcbb187b) | B15 uses 0.4 mm wire, with 17 mm interpreted provisionally as distance between inner faces of returns, yielding 17.8 mm overall. Return length 2 mm estimated from drawing image. Bend junctions simplified; measurements and interpretation remain unverified. ID in source callout and part list. |
| b16 | AK-10 | cylinder | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/433bbde1a28849504dd7dc24) | Sheet 9 B16 cylinder envelope diameter 2 mm x length 3 mm. Taper 10 degrees and R0.5 rounding deferred; historical B16 discrepancy remains open. Independent measurement and label legibility pending. |
| b17 | AK-10 | box | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/c107fe54c44d51a40e3858b8) | Sheet 10 post: 5 x 4 x 18.9 mm bounding box; stepped ends, bore and rounding deferred. Drawing calls out 4 and fitted length for 0.5 mm clearance between dat1 and ven13; overall 18.9 mm provisional until assembly checked. Sheet 9 reference identity remains to be reconciled. Independent measurements pending. |
| b18 | AK-10 | box | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/2d36efa58e81d8e792e072ad) | Sheet 10 plate bounding box 124 x 24 x 1.6 mm. R23 cutout, corner radii and holes deferred; independent measurements and label inspection pending. |
| b2 | AK-10 | disc | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/c72eb443a428c5094cf21ca7) | One owning geometry; b0 mounts on true-Sun axle and b3 is independently rotating. Integration must not rigidly group b0/b3 with b1. Rivet holes omitted; no fine teeth |
| b3 | AK-10 | disc | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/21d3960198f401fb220f52c1) | One owning geometry; b0 mounts on true-Sun axle and b3 is independently rotating. Integration must not rigidly group b0/b3 with b1. Noncircular bore/key omitted; no fine teeth |
| b4 | AK-10 | cylinder | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/9340fa127657e58beacc8c7c) | DRW-002 S06 pin diameter 3 mm, length 4 mm. Source labels b4 x4 and also rivet b4 x2 to b2; preserve both claims pending placement reconciliation. Independent dimensions unchecked. |
| b5 | AK-10 | box | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/32b3fd81271146a7e3bfcc03) | DRW-002 S07 box envelope 4.5 x 7 x 29.7 mm; fitted length 29.2 also noted on drawing. Four occurrences called out. Label appearance and comparison review pending; independent measurements unchecked. |
| b6 | AK-10 | box | verified_flush_label | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/150c3f14234a9a064b1e1563) | DRW-002 S07 preliminary box 5 x 3 x 7.3 mm; height interpreted as 5.3 body plus 2 projection. Source fitted note requires interpretation. Face label and hover review unverified; independent measurement pending. |
| b7 | AK-10 | cylinder | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/3f6438b07efcd8fa29ccd784) | DRW-002 S08 bounding cylinder OD20 x overall length13.9; stepped hub and bore omitted. Existing B7 interpretation finding remains open; label and review pending. |
| b8 | AK-10 | cylinder | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/38160da2f0d4682aabb4e494) | Pin, source calls for two; fitted 5.5 mm noted. Independent measurement and label checks pending. |
| b9 | AK-10 | cylinder | created_unverified | [link](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/3973607065dfa84ef7107474) | Pin, source calls for two. Independent measurement and label checks pending. |
| c1 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/c621102fe9345f47f3889618) | 38 teeth per DRW-004 S02; diameter 19.64 and thickness 2 mm per S09. Teeth and holes deferred. Face label and independent measurements pending. |
| c2 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/3d73d5fa5dfb006bd2342b4f) | DRW-004 S09 diameter 22.50 x thickness 2 mm. Teeth and holes deferred; face label and independent measurements pending. Reuses C1 gear envelope feature with C2 diameter; part renamed C2. |
| c3 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/b35e3e619e2c0f174cbfd290) | DRW-004 S09 rivet, diameter 1.5 mm and length 4 mm, two occurrences shown. Face label and independent measurements pending. Reuses C1 cylinder feature with dimensions adjusted; part renamed C3. |
| c4 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/617f7023ae68cdc4ffaaa09b) | DRW-004 S09 C4 cylindrical envelope diameter 5.9 mm x overall length 8.5 mm. Shaft steps and recesses deferred; face label and independent measurements pending. Reuses C1 envelope feature with dimensions adjusted. |
| c5 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/ecd976a77cbec02c781dd684) | DRW-004 S09 washer OD 12 mm, ID 6 mm, thickness 0.1 mm. Face label and independent measurements pending. Feature dimensions currently fixed in FeatureScript. |
| c6 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/f49780420207242c2675a500) | DRW-004 S09 C6 envelope diameter 8 mm x thickness 2.5 mm. Central bore and groove deferred; face label and independent measurements pending. Reuses C1 envelope feature with dimensions adjusted. |
| cp-r1 | AK-01 | cylinder | not_created | [link](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/422621ce19b7e7cf1a1ae4ee) | User-created bounding cylinder; detailed rivet shape and face label deferred. Independent measurements pending. |
| cp-r2 | AK-01 | cylinder | not_created | [link](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/03b43d3c8b3060fd9efe75e7) | User-created bounding cylinder; detailed rivet shape and face label deferred. Independent measurements pending. |
| cp-r3 | AK-01 | cylinder | not_created | [link](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/25e3c56cb56d219e541446e8) | User-created bounding cylinder; detailed rivet shape and face label deferred. Independent measurements pending. |
| cp-r4 | AK-01 | cylinder | not_created | [link](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/bb3312fb3a98390f5403a5a7) | User-created bounding cylinder; detailed rivet shape and face label deferred. Independent measurements pending. |
| cp-r5 | AK-01 | cylinder | not_created | [link](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/953ee0bcf0aa58b876ffd72f) | User-created bounding cylinder; detailed rivet shape and face label deferred. Independent measurements pending. |
| cp-r6 | AK-01 | cylinder | not_created | [link](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/e39f648354c6ef47cb42cecc) | User-created bounding cylinder; detailed rivet shape and face label deferred. Independent measurements pending. |
| d1 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/6b62cf3d2e4c754a11337ade) | DRW-004 S10: outside radius 5.85 mm gives 11.7 mm diameter; thickness 2 mm. Teeth and bore deferred. Face label and independent measurements pending. |
| d2 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/6517b6fa227cf7075090bc1c) | DRW-004 S10: radius R28.1 gives 56.2 mm outside diameter; thickness 1 mm. Bore and teeth deferred. Label and independent measurement pending. |
| d3 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/e1d4398bdbeae78b3100b7b5) | DRW-004 S10: maximum diameter 9 mm, overall length 9.5 mm. Stem steps, shoulders and recess deferred. Label and independent measurements pending. |
| d4 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/4bc9f2c44b977a86c548acac) | DRW-004 S10 washer: outside diameter 12 mm, inside diameter 5 mm, thickness 0.1 mm. Label and independent measurements pending. |
| d5 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/2e957d30a6a9ecf7ef3db4af) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| d6 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/65c163da26dbff69c89962d6) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. Overall height corrected to 6 mm from S10; 2.2 mm is upper section height. |
| e1 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/c06785f6d7782b30789bbe98) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| e10 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/ea16c4643ee4ee76eff65a00) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| e11 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/815a6628fa3ff17c68dbe60c) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| e12 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/13ee5fc0d4983398f0c13a8f) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| e13 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/202437b8b88845db38f3d8f2) | Created from Sheet 16 as OD 20 mm, ID 6 mm, thickness 0.5 mm; face label and independent measurement pending. |
| e2 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/e5dcbc32511b651de47cf6a1) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| e3 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/53105066fcc354dba33b5105) | Sheet 12 diameter not called out; 105 mm is a provisional image-based estimate. Replaces legacy 60.8 mm for comparison. Thickness 1.6 mm inferred from adjacent pattern; verify independently. Face label pending. |
| e4 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/9273d2e7f3a7d2bf2f1de58a) | Existing OD 105.2 mm disc corresponds in outline to Sheet 12 E4 sheet-metal cut pattern R52.60, not Sheet 13 annular E4 R50.19. Relationship and identity remain unresolved. S13 review rings are review-only proxies. |
| e5 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/dcba3d4d43ad0993ffd92c39) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| e6 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/4987cf311ec3d0ed5f597938) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| e8 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/8ace80ebed90350cb642efe0) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| e9 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/2432e72bbb037812ee4608e9) | User-created envelope present and shown in source overlay; independent dimensional measurement and face label pending. |
| ip1 | AK-20 | box | not_created | [link](https://cad.onshape.com/documents/929f285185cbfb2cdd5483a1/w/76cd4c714a4e07fd46328198/e/35bf55b79f206bc41a00e348) | DRW-004 S08 internal mounting plate, 318 x 184 x 2 mm. Centered box; holes deferred. Face ID pending. Independent measurements pending. Manual p77 also calls a separate 51T planetary gear ip1; never merge them. Other drawing-qualified ip1 candidates require identity reconciliation. |
| k1 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/8851366ed99314378124982e) | User-created envelope shown in Sheet 18 review; dimensions and face label independently unchecked. |
| k10 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/0a2c3f08630ca0f80dd47305) | Sheet 18 washer OD8 ID5 thickness 0.1 mm; source overlay in Sheet 18 review. Face label and independent measurement pending. |
| k11 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/b2a6096921a6fd4dfd0bf71c) | Sheet 18 envelope OD8 mm, overall thickness 2.6 mm; steps and openings deferred. Overlay in Sheet 18 review; label and measurement pending. |
| k2 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/82d0ccef44c09b7c3ab7daea) | User-created envelope shown in Sheet 18 review; dimensions and face label independently unchecked. |
| k3 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/2a72ea6c4e6f8362ac181cce) | User-created envelope shown in Sheet 18 review; dimensions and face label independently unchecked. |
| k7 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/ee765b0e788a2d9bdb19095d) | User-created envelope shown in Sheet 18 review; dimensions and face label independently unchecked. |
| k8 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/c73a460bbe3865e79df80695) | User-created envelope shown in Sheet 18 review; dimensions and face label independently unchecked. |
| k9 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/effff293b43a84c3c10dbce2) | Sheet 18 rough ring: OD11, ID6, overall axial extent 3.05 mm; stepped surfaces deferred. Sheet 18 overlay present; face label and independent measurement pending. |
| l1 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/5ad7540b7e83b0925bb706d4) | Sheet 19 R9.82 gives OD19.64 mm, thickness 2 mm; source-qualified candidate. Previously planned AK-50; modeled in AK-40 with neighboring lunar parts. Face label and independent measurement pending. |
| l2 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/1e753a91b198c082c4dff3ac) | Sheet 19 R13.75 gives OD27.5 mm; thickness 2 mm. Source-qualified candidate; created in AK-40 alongside L1. Tooth form, bore, label and independent measurement pending. |
| l3 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/6f7f19b0bb09ac7bd3c0f9d5) | Sheet 19: cylindrical proxy uses indicated diameter 4.4 mm and length 9.3 mm. Whether 4.4 bounds all steps is unverified; stepped/keyed form and face label deferred. Independent measurement pending; preserve source-qualified identity. |
| l4 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/3a18c724635e203b450609e2) | Sheet 19 washer OD12 ID5 thickness 0.1 mm; derived from K10 studio with OD edited. Independent measurement and flush face label pending; source-qualified identity retained. |
| l5 | AK-40 | ring | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/4ab2a2e533f7869dc11920d8) | Sheet 19 washer OD8 ID5 thickness 0.1 mm; copied matching K10 geometry without merging identities. Independent measurement and flush face label pending. |
| l6 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/33d323791ae5cb73f933f1ce) | Sheet 19 cylinder OD8 mm by 3 mm overall thickness; center hole, groove and rounding deferred. Independent measurement and flush label pending; source-qualified identity retained. |
| m1 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/b5085c665855318c84541561) | Sheet 20 outer R24.50 gives OD49 mm; thickness 1 mm. Teeth and bore deferred. Source-qualified candidate; identity relative to DRW-015 remains unresolved. Independent measurement and face label pending. |
| m2 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/49c6b362704bd438fd8f56f9) | Sheet 20 outer R4.21 gives OD 8.42 mm; thickness 2 mm. Teeth and bore deferred. Source-qualified candidate; identity relative to DRW-015 remains unresolved. Independent measurement and face label pending. |
| m3 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/6a879114010c7b3ca21d88dc) | User-created envelope per instructions: diameter 13 mm, length/thickness 2 mm; independent CAD measurement pending. Details and label deferred; source-qualified identity remains unresolved. |
| m4 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/0646ed111c00dbf9d7fc7e99) | User-created envelope per instructions: diameter 8 mm, length/thickness 3.5 mm; independent CAD measurement pending. Details and label deferred; source-qualified identity remains unresolved. |
| m5 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/2c63d4631992c10b3f1193ee) | User-created envelope per instructions: diameter 16 mm, length/thickness 0.5 mm; independent CAD measurement pending. Details and label deferred; source-qualified identity remains unresolved. |
| m6 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/ace896e5a94fe6dd87238ede) | User-created envelope per instructions: diameter 8 mm, length/thickness 0.7 mm; independent CAD measurement pending. Details and label deferred; source-qualified identity remains unresolved. |
| m7 | AK-40 | disc | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/6446cd9741dfbd2f53760e21) | User-created envelope per instructions: diameter 9 mm, length/thickness 1.6 mm; independent CAD measurement pending. Details and label deferred; source-qualified identity remains unresolved. |
| m8 | AK-40 | cylinder | not_created | [link](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/0ac5d93ca29eecb361a64fca) | User-created envelope per instructions: diameter 14 mm, length/thickness 22 mm; independent CAD measurement pending. Details and label deferred; source-qualified identity remains unresolved. |
| sat11 | AK-70 | box | created_unverified |  | SAT11 envelope created but missing from DRW-020 S05 drawing. |

## Not yet created (by owner document)

### AK-01 (28)

cp-f1, cp-f2, cp-f3, cp-f4, cp-f5, cp-f6, cp-fp6, cp1, cp2, cp3, cp4, cp5, cp6, cp7, cp8, cp9, cpf1, cpf2, cpf3, cpf4, cpf5, cpf6, cpr1, cpr2, cpr3, cpr4, cpr5, cpr6

### AK-20 (38)

bp1, bp2, bp3, bp4, bp5, bp6, bp7, bp8, e4_alt, e4_cut, f1, f2, f3, fp1, fp10, fp2, fp3, fp4, fp5, fp6, fp7, fp8, fp9, hou1, hou10, hou11, hou12, hou13, hou14, hou15, hou2, hou3, hou4, hou5, hou6, hou7, hou8, hou9

### AK-30 (27)

dat1, dat10, dat2, dat3, dat4, dat5, dat6, dat7, dat8, dat9, sun1, sun10, sun11, sun12, sun13, sun14, sun15, sun16, sun17, sun2, sun3, sun4, sun5, sun6, sun7, sun8, sun9

### AK-40 (43)

e7, ma1, mar10, mar11, mar12, mar13, mar14, mar15, mar16, mar17, mar18, mar2, mar3, mar4, mar5, mar6, mar7, mar8, mar9, moo1, moo10, moo11, moo12, moo13, moo14, moo2, moo3, moo5, moo6, moo7, moo8, moo9, nod1, nod10, nod11, nod2, nod3, nod4, nod5, nod6, nod7, nod8, nod9

### AK-50 (8)

met1, met2, met3, n1, n2, n3, n4, n5

### AK-60 (20)

cal1, exe1, g1, g2, g3, h1, h2, h3, i1, i2, o1, o2, oly1, p1, p2, p3, q1, q2, sar1, sar2

### AK-70 (56)

jup1, jup10, jup11, jup12, jup13, jup14, jup15, jup16, jup17, jup18, jup19, jup2, jup3, jup4, jup5, jup6, jup7, jup8, jup9, mar1, sat1, sat10, sat12, sat13, sat14, sat15, sat16, sat17, sat18, sat19, sat2, sat20, sat21, sat22, sat23, sat24, sat25, sat26, sat3, sat4, sat5, sat6, sat7, sat8, sat9, sp1, sp10, sp2, sp3, sp4, sp5, sp6, sp7, sp8, sp9, spp17

### AK-80 (24)

mer1, mer10, mer11, mer12, mer13, mer14, mer15, mer16, mer17, mer18, mer19, mer2, mer20, mer21, mer22, mer23, mer24, mer3, mer4, mer5, mer6, mer7, mer8, mer9

### AK-90 (24)

ven1, ven10, ven12, ven13, ven14, ven15, ven16, ven17, ven18, ven19, ven2, ven20, ven21, ven22, ven23, ven24, ven25, ven3, ven4, ven5, ven6, ven7, ven8, ven9

## Notes

- Rows in `onshape_components.csv` are drawing-qualified candidates; a single physical part may appear under multiple drawings. Only the owning definition row carries the created envelope link.
- `verified_flush_label` indicates the flush source-ID label has been checked; `created_unverified` means the label exists but is not yet verified; `not_created` means no label recorded yet.
- Regenerate with `python3 scripts/generate_parts_status.py` after catalog changes.
