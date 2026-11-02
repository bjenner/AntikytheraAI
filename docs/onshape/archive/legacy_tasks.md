# Tasks (next actions)

## Active Milestone
- `Milestone D`: complete and normalize `DRW-002` (`b wheel/frame assembly`) in strict sheet order.

## DRW-002 snapshot
- Source drawing: `ref/drawings/DRW-002-B-Wheel-Frame-Assembly/b.pdf`
- Source page PNGs: `ref/drawings/DRW-002-B-Wheel-Frame-Assembly/b_page*.png`
- Target sheets: `1,2,3,4,5,6,7,8,9,10`
- Current file presence: all 10 assembly sheet files exist
- Current priority: quality + ordering + metadata consistency
- Known focus areas from prior review:
  - `b1` hole-field reconciliation against the source
  - `b0` tooth silhouette refinement
  - `b7` vertical stack interpretation review
  - `b8` / `b9` / `b10` sheet-2 callout mismatch handling
  - Sheet 4 and 5 traceability decision for drawing-only geometry

## Ordered execution plan (do in sequence)

### 1) Baseline and ordering
- [x] Verify `drw002_sheet1..drw002_sheet10.scad` each compile standalone.
- [x] Normalize assembly module naming and main-guard consistency in all 10 sheet files.
- [x] Reorder `use <assemblies/drw002_sheetX.scad>` lines in `scad/main.scad` to 1..10 (contiguous).
- [x] Ensure `mode == "drw002_sheetX"` branches are present and ordered 1..10 in `scad/main.scad`.
- [x] Ensure `presets.scad` mode comment list contains ordered `drw002_sheet1..drw002_sheet10`.

### 2) Part quality pass (b-series only)
- [ ] Review `b0..b18` against `b_page*.png` references for obvious proportion and feature mismatches.
- [ ] Fix high-confidence geometry issues only.
- [ ] Prioritize the known gaps already identified for `b0`, `b1`, `b7`, and `b10`.
- [ ] Keep each part file compliant with project standard:
  - [ ] `part_<id>()` top-level module.
  - [ ] main guard block present.

### 3) Sheet quality pass (1 to 10)
- [ ] Sheet 1: composition and assembly readability sanity.
- [ ] Sheet 2: parts-list layout, exploded stack interpretation, and callout sanity.
- [ ] Sheet 3: `b2` / `sp2` / `dat1` mounting-hole overlay sanity.
- [ ] Sheet 4: gear-clearance diagram sanity and traceability decision.
- [ ] Sheet 5: gear-clearance diagram sanity and traceability decision.
- [ ] Sheet 6: `b0..b4` detail layout sanity.
- [ ] Sheet 7: `b5..b6` detail layout sanity and `b6` uncertainty note review.
- [ ] Sheet 8: `b7..b10` detail layout sanity with center-stack interpretation check.
- [ ] Sheet 9: `b11..b16` continuity preview and roller/carrier subassembly sanity.
- [ ] Sheet 10: `b17..b18` detail layout sanity.
- [ ] Ensure sheet files reuse part modules and do not duplicate part geometry unless the sheet is intentionally drawing-only.

### 4) Metadata synchronization
- [ ] Confirm `drawing_index.csv` row `DRW-002` has:
  - `scad_status=complete`
  - `scad_sheets_done="1,2,3,4,5,6,7,8,9,10"`
- [ ] Confirm `parts_list.csv` contains stable rows for `b`-series IDs used in `DRW-002`.
- [ ] Add/update `scad_file=...` evidence for updated/added entries.
- [ ] Preserve the current sheet-2 interpretation note around `b8`, `b9`, and `b10` if metadata wording needs refinement.

### 5) QA gate
- [ ] Run OpenSCAD compile checks for changed b-series parts (`__LIB_MODE__=1`).
- [ ] Run OpenSCAD compile checks for all 10 `drw002_sheetX` modes.
- [ ] Validate no broken mode routing for `DRW-002` in `main.scad` and `presets.scad`.
- [ ] Capture any remaining uncertain interpretations in `docs/project/QA_FINDINGS.md` instead of leaving them only in chat.

## Definition of done for Milestone D
- [ ] All ten `DRW-002` sheets render from their own files and via `main.scad` modes.
- [ ] `DRW-002` routing and mode declarations are in strict numeric order everywhere.
- [ ] `b`-series parts used by `DRW-002` pass compile checks.
- [ ] Metadata rows for `DRW-002` and its parts are consistent and traceable.
- [ ] Known interpretation risks are documented where they remain unresolved.
- [ ] Checkpoint commit created.

## Commit cadence (for this milestone)
- [ ] `checkpoint 1`: ordering + routing cleanup
- [ ] `checkpoint 2`: part quality fixes for priority B-series parts
- [ ] `checkpoint 3`: sheet quality + metadata + QA
