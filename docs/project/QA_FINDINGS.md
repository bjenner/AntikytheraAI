# QA Findings

Active QA findings captured during review so they do not get lost in chat history.

## Open

### DRW-002

- Status: open
- Scope: DRW-002 part quality pass
- File: `scad/parts/DRW-002-B-Wheel-Frame-Assembly/b10_disc.scad`
- Issue: `b10` places its two outer holes at a 20 mm center-to-center pitch, but the source detail shows the hole centers 4.0 mm above and below the disc center, which implies an 8.0 mm pitch.
- Evidence: `ref/drawings/DRW-002-B-Wheel-Frame-Assembly/b_page08.png` dimensions the two `Ø4.0` holes relative to the centerline with a `4.0` offset, while `b10_profile_2d()` defaults `hole_pitch = 20` and then places the holes at `±hole_pitch / 2`
- Confidence: high
- Next action: reduce the default hole pitch to match the source offset and recheck Sheet 8 composition after the part update

- Status: open
- Scope: DRW-002 part quality pass
- File: `scad/parts/DRW-002-B-Wheel-Frame-Assembly/b13_roller.scad`
- Issue: `b13` under-models the chamfered end detail; the drawing calls out `0.4` end chamfers, but the current part uses `edge_chamfer = 0.1`.
- Evidence: `ref/drawings/DRW-002-B-Wheel-Frame-Assembly/b_page09.png` shows `0.4` chamfer notes at both ends of `b13`, while `part_b13()` defaults to `edge_chamfer = 0.1`
- Confidence: high
- Next action: update the default chamfer depth to the source value and recompile the part plus any affected sheet mode

- Status: open
- Scope: DRW-002 part quality pass
- File: `scad/parts/DRW-002-B-Wheel-Frame-Assembly/b14_pin.scad`
- Issue: `b14` is currently 5.0 mm long, but the source detail dimensions the sleeve length as 4.0 mm.
- Evidence: `ref/drawings/DRW-002-B-Wheel-Frame-Assembly/b_page09.png` gives a `4` length for `b14`, while `part_b14()` defaults to `h = 5.0`
- Confidence: high
- Next action: reduce the default length to 4.0 mm and verify the `b11`/`b12`/`b14` subassembly still reads correctly on Sheet 9

- Status: open
- Scope: DRW-002 part quality pass
- File: `scad/parts/DRW-002-B-Wheel-Frame-Assembly/b15_wire_link.scad`
- Issue: `b15` is modeled as a straight span with two short downward return legs, but the source detail is a bent wire link with offset end tabs in the drawing plane rather than two matching same-direction drops.
- Evidence: `ref/drawings/DRW-002-B-Wheel-Frame-Assembly/b_page09.png` shows `b15` as a planar zig-zag link with a 17 mm main leg and `0.4` wire, while `part_b15()` builds one straight segment plus two vertical hook segments from the same baseline
- Confidence: high
- Next action: rebuild `b15` from the 2D wire path shown on Sheet 9 before treating the part as dimensionally complete

- Status: open
- Scope: DRW-002 part quality pass
- File: `scad/parts/DRW-002-B-Wheel-Frame-Assembly/b16_rivet.scad`
- Issue: `b16` overstates the rounded tip; the source detail calls out `R0.5`, but the current part defaults `tip_r = 0.75`.
- Evidence: `ref/drawings/DRW-002-B-Wheel-Frame-Assembly/b_page09.png` labels the rivet tip `R.5`, while `part_b16()` defaults to `tip_r = 0.75`
- Confidence: high
- Next action: reduce the default tip radius to 0.5 mm and recheck the Sheet 9 subassembly silhouette

- Status: open
- Scope: DRW-002 part quality pass
- File: `scad/parts/DRW-002-B-Wheel-Frame-Assembly/b7_hub.scad`
- Issue: `b7` still has an unresolved feature-interpretation risk; the current model treats the lower and upper side features as vertical bores, but the Sheet 8 views suggest a more specific turned/relieved stack that may not be captured by those cuts.
- Evidence: `ref/drawings/DRW-002-B-Wheel-Frame-Assembly/b_page08.png` shows multiple concentric step changes plus side-feature outlines in both plan and elevation, while `part_b7()` currently subtracts three simple vertical cylinders for those features
- Confidence: medium
- Next action: reconcile the Sheet 8 top and side views together before making geometry changes, so the next revision does not lock in the wrong stack interpretation

### DRW-001

- Status: resolved
- Scope: DRW-001 source-label reconciliation
- File: `scad/assemblies/DRW-001-A-Assembly/drw001_sheet2.scad`
- Issue: DRW-001 Sheet 2 appears to mislabel the existing link part as `a11`; the source set does not provide evidence for a distinct `a11` part, and the callout should be treated as `a12`.
- Evidence: `ref/drawings/DRW-001-A-Assembly/a_page02.png` labels the flat link-like part as `a11`, while `ref/drawings/DRW-001-A-Assembly/a_page05.png` provides the matching dimensioned link geometry tracked in-project as `a12`; no separate `a11` drawing/detail has been found
- Confidence: high
- Next action: none for label reconciliation; keep future DRW-001 review notes aligned with the `a12` interpretation

- Status: resolved
- Scope: DRW-001 assembly note cleanup
- File: `scad/assemblies/DRW-001-A-Assembly/drw001_a8_subassembly.scad`
- Issue: The reusable A8 subassembly previously referenced a nonexistent `a11`; the code has been reconciled to the project interpretation and should now be reviewed only for layout/fidelity, not missing-part placement.
- Evidence: `scad/assemblies/DRW-001-A-Assembly/drw001_a8_subassembly.scad` now declares only `(a8, a9, a10)`, matching the current interpretation that the mislabelled link belongs to `a12`
- Confidence: high
- Next action: none for note cleanup; any remaining work belongs under sheet fidelity/composition review

- Status: resolved
- Scope: DRW-001 sheet reuse / maintainability
- File: `scad/assemblies/DRW-001-A-Assembly/drw001_sheet1.scad`
- Issue: Sheet 1 duplicates assembly geometry locally via `a1_subassembly()`, `a8_subassembly()`, and `a1_gear_assembly()` instead of reusing the existing DRW-001 reusable assembly modules.
- Evidence: local helper modules in `drw001_sheet1.scad` recreate the same assembly structures that already exist in `drw001_a1_subassembly.scad`, `drw001_a8_subassembly.scad`, and `drw001_a1_gear_assembly.scad`
- Confidence: high
- Next action: none for reuse cleanup; review Sheet 1 composition visually against the source layout after the module swap

- Status: resolved
- Scope: DRW-001 sheet reuse / maintainability
- File: `scad/assemblies/DRW-001-A-Assembly/drw001_sheet5.scad`
- Issue: Sheet 5 recreates `a1` geometry locally with `a1_gear()` and `a1_gear_2d()` instead of projecting or reusing the `part_a1()` module.
- Evidence: local `a1_gear()` and `a1_gear_2d()` modules in `drw001_sheet5.scad` duplicate the gear body rather than sourcing it from `scad/parts/DRW-001-A-Assembly/a1.scad`
- Confidence: high
- Next action: none for reuse cleanup; review Sheet 5 composition and A1 orthographic fidelity against the source layout

- Status: resolved
- Scope: DRW-001 sheet fidelity
- File: `scad/assemblies/DRW-001-A-Assembly/drw001_sheet6.scad`
- Issue: Sheet 6 calls the reusable A8 subassembly with `a8_hole_z = 200`, which is far outside the part scale and makes the subassembly placement inconsistent with the source drawing.
- Evidence: `drw001_sheet6.scad` passes `drw001_a8_subassembly(a8_hole_z = 200)` even though the reusable subassembly comment describes `a8_hole_z` as the A8 pin cross-hole center measured from the axle bottom face; the DRW-001 Sheet 6 source shows a compact A8/A9/A10 cluster, not a pin offset by hundreds of millimeters
- Confidence: high
- Next action: none for the internal-override fix; review Sheet 6 composition visually and adjust outer placement only if the page still needs tuning

- Status: resolved
- Scope: DRW-001 metadata synchronization
- File: `ref/meta/parts_list.csv`
- Issue: DRW-001 metadata needed an explicit decision on whether `a11` remained a distinct tracked part or should be folded into `a12`.
- Evidence: the DRW-001 source set provides dimensioned geometry for the flat link tracked as `a12`, while no separate confirmed `a11` part definition has been found in project sources
- Confidence: high
- Next action: none; project policy is now explicit that all DRW-001 references to `a11` should be treated as `a12`, and `parts_list.csv` should continue tracking only `a12`

- Status: resolved
- Scope: DRW-001 part quality pass
- File: `scad/parts/DRW-001-A-Assembly/a8_rivet_pin.scad`
- Issue: `a8` was flagged as a possible geometry mismatch, but the DRW-001 detail confirms it is fundamentally a simple cylindrical pin.
- Evidence: the Sheet 6 detail shows `a8 x 2` with `Ø3.0` and `11` length, matching the current plain-cylinder interpretation; the remaining `R.3 / 0.4` note appears to be a minor end-detail refinement rather than a different overall shape
- Confidence: high
- Next action: none for primary geometry; optional future refinement only if end-edge detail becomes important

- Status: resolved
- Scope: DRW-001 part quality pass
- File: `scad/parts/DRW-001-A-Assembly/a10_disc.scad`
- Issue: `a10` is modeled with `th = 2`, but the DRW-001 detail sheet indicates a `3.0` thickness for the disc.
- Evidence: `ref/drawings/DRW-001-A-Assembly/a_page06.png` shows the A10 side/detail view with a `3.0` thickness callout, while `part_a10()` defaults to `th = 2`
- Confidence: high
- Next action: none for the thickness default; recheck DRW-001 assembly placements only if any visual alignment issues remain

- Status: resolved
- Scope: DRW-001 sheet quality pass
- File: `scad/assemblies/DRW-001-A-Assembly/drw001_sheet2.scad`
- Issue: Sheet 2 label/content sanity is not fully reconciled with the repo decision that all DRW-001 `a11` references should be treated as `a12`.
- Evidence: prior reviewed Sheet 2 code state still used `a11` in the parts table and callout text for the flat link, while the project QA decision now treats that item as `a12`
- Confidence: medium
- Next action: none; Sheet 2 now uses `a12` in generated content and the DRW-001 design notes explicitly document the source-sheet `a11` mislabel interpretation
