# OpenSCAD archive status

The OpenSCAD codebase is the comparison archive for parts and drawing sheets. Onshape owns
the current envelope geometry; SCAD remains the text-native, diffable model used for QA and
source comparison.

Checked 2026-12-09.

## Health

- `bash scripts/check_all.sh`: **221 / 221 files pass**.
- Repaired `scad/assemblies/parts_inventory.scad`: a stray `D33woods!` line before the
  header comment caused a parse error at line 1. No other changes to that scene.
- All DRW-001 and DRW-002 sheet and subassembly scenes render non-empty at 1600x1200.
- `python3 scripts/check_scad_dimensions.py`: **74 / 76** A/B ledger dimensions match;
  the remaining 2 are documented drawing/source conflicts.

## A/B dimension reconciliation

The A and B families are reconciled against `onshape/inventory/dimensions.csv`:

- Fixed `a5` ring axial length (`0.1` → `1.0` mm).
- Reworked `b15` wire-link defaults so the 17 mm inside span, 17.8 mm overall span and
  2.0 mm return match the ledger.
- Recorded two source conflicts (`b5` 29.8 vs 29.7 overall; `b17` 18.7 vs 18.9 cut
  length) in the checker instead of hiding them.

See `docs/project/SCAD_DIMENSION_RECONCILIATION.md` for the full mapping and results.

## Coverage of completed Onshape envelopes

| Family | Completed envelopes | SCAD part models |
| --- | --- | --- |
| A (DRW-001) | 11 | 11 / 11 |
| B (DRW-002) | 19 | 19 / 19 |
| C (DRW-004) | 6 | 6 / 6 |
| D (DRW-004) | 6 | 6 / 6 |
| E / IP / K / L / M / CP / SAT | 46 | 5 / 46 |
| **Total** | **88** | **47 / 88** |

## Revived DRW-001 / DRW-002 / DRW-004 scenes

- DRW-001 sheets 1-7 (`drw001_sheet1.scad` ... `drw001_sheet7.scad`)
- DRW-001 subassemblies: `drw001_a1_subassembly`, `drw001_a1_gear_assembly`, `drw001_a8_subassembly`
- DRW-002 sheets 1-10 (`drw002_sheet1.scad` ... `drw002_sheet10.scad`)
- DRW-002 subassemblies: `drw002_b2_subassembly`, `drw002_b7_subassembly`, `drw002_b9_subassembly`
- DRW-004 sheet 9 (`drw004_sheet9.scad`, c1 to c6 plus cp-f3) and sheet 10
  (`drw004_sheet10.scad`, d1 to d6 plus cp16), sharing `drw004_sheet_common.scad`
- DRW-004 subassemblies: `drw004_c1_c2_subassembly` (now with optional `show_c5`),
  `drw004_d1_subassembly`, `drw004_d2_subassembly`, `drw004_d1_d2_subassembly`

Every scene above compiles and renders. Sheet scenes include source-style labels, callouts,
leaders and a title block for traceability. The new DRW-004 sheet scenes use the supported
`Ø` glyph; `⌀` (U+2300) renders as a missing-glyph box in the bundled Liberation Sans font.

## DRW-004 sheet 2 BOM reconciliation

Sheet 2 (`Internal mounting plate (parts list)`) is the drawing's authoritative BOM: 53 numbered
rows totalling 60 manufactured pieces, plus `bp6` (4) and `ip1` (1) as supplemental references.
`onshape/inventory/bom_claims.csv` already carried all 55 claims (`BOM-0037` to `BOM-0091`), but
the part catalogs did not. All 55 IDs are now present in `ref/meta/parts_list.csv` and
`ref/meta/onshape_parts.csv`, so the 37 that were missing (`e5`-`e13`, `f1`-`f3`, `k1`-`k11`,
`l1`-`l6`, `m1`-`m6`, `cp-f2`, `cp-f3`, `cp-f4`, `bp6`, `ip1`) are registered as BOM-identified
with geometry still untranscribed.

Tooth counts now reconcile with the BOM for `c1` (38T) and `c2` (48T). `c1_gear.scad` was
corrected from 37T to 38T on the measured 19.64 OD, and `c2_gear.scad` from 42T to 48T on the
22.50 OD. Sheet 4 is what settled it: it dimensions both tip radii (`c1` R9.82, `c2` R11.25) and
gives centre distances from `b2` only (`c1` 24.57, `c2` 16.29, `e2` 39.28), each built as
radius + 0.2 clearance + radius. Since the source never pairs `c1` with `c2` and states no module,
the earlier "they must share a module" reading was an inference rather than a source requirement.
`CORE-15` records the corrected reading; module derivation still waits on a `b2` tooth count.

## DRW-004 sheet map

Every one of the 20 source sheets now carries its title-block subtitle in
`onshape_drawing_pages.csv` (`sheet_subtitle`), so the sheet you need is identifiable without
opening the PDF. The set breaks down as two assembly sheets (1 isometric, 2 parts list plus
exploded view), four gear-clearance studies (3-6), the `ip1`-to-`bp2` axle-hole alignment (7), the
`ip1` plate (8), and twelve part-group detail sheets (9, 10, 11-20). Sheet 11 carries no
title-block subtitle but is the `e1`/`e2`/`e5`/`e6` detail at 2:1 with a section C-C. Sheets 11-20
dimension `e1`-`e13`, `f1`-`f3`, `k1`-`k11`, `l1`-`l6` and `m1`-`m6`, which all have SCAD part
files now (detail for `e1`-`e4`, envelopes for the rest).

## Preview and export

```bash
# Open one scene directly in OpenSCAD
openscad scad/assemblies/DRW-001-A-Assembly/drw001_sheet5.scad

# Render to exports/ (gitignored)
bash scripts/export.sh --file scad/assemblies/DRW-001-A-Assembly/drw001_sheet5.scad

# Side-by-side source/render QA
python3 scripts/qa_preview.py drw001_sheet5
```

## Boundaries

- A and B dimensions are reconciled at the module-default level. Assembly placement,
  tooth contact, animation and manufacturing compensation are not verified.
- C/D and the remaining families are not reconciled yet; their SCAD or ledger coverage
  is incomplete.
- DRW-004 sheets 9 and 10 are recreated; the other 18 source sheets still have no
  sheet-level SCAD scene. A synthetic `drw004_envelope_inventory` mode lays out the 33
  envelope parts at 1:1 for visual QA (the `ip1` plate at 1:10); it is not source-sheet
  coverage.
- C, D, E, F, K, L, M and IP parts are registered in the catalogs and now all have SCAD part
  files. `c1`-`c6` and `d1`-`d6` carry modeled detail; `e5`-`e13`, `f1`-`f3`, `k1`-`k11`,
  `l1`-`l6`, `m1`-`m6` and `ip1` are envelope-only: plain discs, cylinders, washers, stepped
  axles and a plain plate. Tooth form, slots, keyways, guard lobes, pin holes and unread bores
  are deliberately not modeled.
- The DRW-004 sheet scenes place subassemblies for illustration; they do not assert
  mechanical fit, gear timing or cp-f2 / cp16 orientation.
- The `e5`-`e13`, `f1`-`f3`, `k1`-`k11`, `l1`-`l6`, `m1`-`m6` and `ip1` envelopes are
  dimension-driven where the source gives a value and explicitly estimated where it does not.
  The estimated splits are named in each file header. `e8` (1.0 / 16.0 / 1.4), `f3`
  (2.0 / 14.8 / 1.5), `e9` (1.5 thickness), `k7` (2.0 flange) and `k11` (1.0 / 1.6) are the
  five envelopes that carry an estimated value.
- E, IP, K, L, M, CP and SAT *assemblies* have no SCAD scenes; the new part files are
  envelopes, not assembled mechanisms.
- Every sheet-2 part with a DRW-004 detail sheet now carries transcribed dimensions in
  `parts_list.csv`: `e5`-`e13`, `f1`-`f3`, `k1`-`k11`, `l1`-`l6`, `m1`-`m6` and `ip1`.
  Two gaps are recorded rather than guessed: `e8` has no resolved axial substack and `e9`
  has no read thickness. The `cp-f2`/`cp-f3`/`cp-f4` forks are modeled in DRW-005 and their
  Sheet 3 callouts are now transcribed (slot 2.0, prong 6 or 8, body 7, R2.0 or R4, slot end
  R.4, thickness 1.0). The existing fork SCAD does not match those callouts yet: measured
  extents are 10.0 x 11.0 for `cp-f2`, 7.0 x 13.5 for `cp-f3` and 8.0 wide for `cp-f4`, so
  the shared fork scaffold needs a redraw pass.
- All eight DRW-006 back-plate parts now have SCAD envelopes in
  `scad/parts/DRW-006-Back-Plate/`, wired through `parts_drw006`. `bp1`/`bp2` are plain
  318.3 x 184.0 plates (1.60 / 2.0) with the six D5.0 mounting holes; `bp3` is a stepped
  D10.0 / D4.8 / D4.0 post (29.0); `bp4` a D10.0-head / D3.7-spigot handle (36.3); `bp5` a
  D12-flattened-to-10-A/F cap with a D5.0 bore; and `bp6` a 10 x 8 x 15 spacer.
  `bp7`/`bp8` are plain bounding plates (40.18 x 15 x 3.0 and 33.0 x 15 x 3.0) whose comb
  teeth (4.2 tooth / 3.0 gap / 7.2 pitch, R2) are recorded but deferred.
- The DRW-006 envelopes deliberately omit dial graphics, spiral grooves, axle/bearing holes,
  comb teeth, slots, grooves and counterbores. Two values are inferred rather than read: the
  `bp5` pin hole (D1.5 at +3.5/+2.5) and the `bp8` 3.0 thickness, both flagged in the part
  headers, `parts_list.csv` and `dimensions.csv`. `bp6`'s R6 corner and second concentric
  circle, and the `bp5` 2.0 step, remain open questions.
- A synthetic `drw006_envelope_inventory` QA sheet lays out `bp1`-`bp8` (plates at 1:10, the
  rest at 1:1); it is not source-sheet coverage.
- Rendered PNGs are local evidence only; `exports/` is gitignored.

## Next

1. Close the remaining shared-part gaps: `e8` axial substack, `e9` thickness, the `bp6` R6
   corner and blind-hole detail, and the DRW-005 fork scaffold redraw against the transcribed
   S03 values.
2. Add sheet-level SCAD assemblies for the remaining DRW-004 sheets.
3. DRW-006 envelopes are complete for `bp1`-`bp8`; next DRW-006 work is source-sheet scenes
   and the deferred dial, spiral and comb detail, or move on to the next uncovered drawing.
4. Reconcile C/D dimensions as their ledger coverage completes.
