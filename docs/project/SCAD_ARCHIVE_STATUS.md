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
corrected from 37T to 38T on the measured 19.64 OD. `c2_gear.scad` stays at 42T because the 48T
claim conflicts with the 22.50 OD measured on sheet 9, which would put `c1` and `c2` on different
modules; that conflict is recorded as `CORE-15` and blocks `c2` tooth-form acceptance.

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
  sheet-level SCAD scene.
- C, D and E envelope parts are all registered in the catalogs now, but only `c1`-`c6` and
  `d1`-`d6` have SCAD models; the `e`/`f`/`k`/`l`/`m` groups are metadata only.
- The DRW-004 sheet scenes place subassemblies for illustration; they do not assert
  mechanical fit, gear timing or cp-f2 / cp16 orientation.
- E, IP, K, L, M, CP and SAT envelopes have no SCAD part models yet.
- Rendered PNGs are local evidence only; `exports/` is gitignored.

## Next

1. Add sheet-level SCAD assemblies for the remaining DRW-004 sheets.
2. Generate simple parametric SCAD envelopes for the remaining 41 completed parts.
3. Reconcile C/D dimensions as their ledger coverage completes.
