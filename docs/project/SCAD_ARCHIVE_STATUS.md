# OpenSCAD archive status

The OpenSCAD codebase is the comparison archive for parts and drawing sheets. Onshape owns
the current envelope geometry; SCAD remains the text-native, diffable model used for QA and
source comparison.

Checked 2026-12-09.

## Health

- `bash scripts/check_all.sh`: **218 / 218 files pass**.
- Repaired `scad/assemblies/parts_inventory.scad`: a stray `D33woods!` line before the
  header comment caused a parse error at line 1. No other changes to that scene.
- All DRW-001 and DRW-002 sheet and subassembly scenes render non-empty at 1600x1200.

## Coverage of completed Onshape envelopes

| Family | Completed envelopes | SCAD part models |
| --- | --- | --- |
| A (DRW-001) | 11 | 11 / 11 |
| B (DRW-002) | 19 | 19 / 19 |
| C (DRW-004) | 6 | 6 / 6 |
| D (DRW-004) | 6 | 6 / 6 |
| E / IP / K / L / M / CP / SAT | 46 | 5 / 46 |
| **Total** | **88** | **47 / 88** |

## Revived DRW-001 / DRW-002 scenes

- DRW-001 sheets 1-7 (`drw001_sheet1.scad` ... `drw001_sheet7.scad`)
- DRW-001 subassemblies: `drw001_a1_subassembly`, `drw001_a1_gear_assembly`, `drw001_a8_subassembly`
- DRW-002 sheets 1-10 (`drw002_sheet1.scad` ... `drw002_sheet10.scad`)
- DRW-002 subassemblies: `drw002_b2_subassembly`, `drw002_b7_subassembly`, `drw002_b9_subassembly`

Every scene above compiles and renders. Sheet scenes include source-style labels and a
title block for traceability.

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

- This pass verifies that the archive compiles and renders. It does not re-reconcile SCAD
  dimensions against `onshape/inventory/dimensions.csv`.
- DRW-004 has C/D part models but no sheet-level SCAD assembly yet.
- E, IP, K, L, M, CP and SAT envelopes have no SCAD part models yet.
- Rendered PNGs are local evidence only; `exports/` is gitignored.

## Next

1. Reconcile A/B SCAD dimensions against the envelope dimension ledger.
2. Add sheet-level SCAD assemblies for C/D in DRW-004.
3. Generate simple parametric SCAD envelopes for the remaining 41 completed parts.
