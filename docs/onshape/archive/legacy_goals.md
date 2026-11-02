# Current Goal: DRW-002 cleanup and ordering (Milestone D)

## Status update
- Milestone C is complete.
- Active focus is now `DRW-002`.

## Outcome
Deliver a clean, complete, and ordered Drawing 2 implementation across parts, assembly sheets, router modes, and metadata.

## Acceptance criteria
- `DRW-002` sheets `1..10` compile and render through `scad/main.scad` modes.
- `DRW-002` page order is consistent across:
  - `scad/assemblies/`
  - `scad/main.scad` `use` lines
  - `scad/main.scad` mode branches
  - `scad/configs/presets.scad` mode comment list
- All `b`-series part files used by Drawing 2 compile in library mode.
- `ref/meta/drawing_index.csv` has correct `scad_status` and ordered `scad_sheets_done` for `DRW-002`.
- `ref/meta/parts_list.csv` entries for Drawing 2 parts contain stable IDs and `scad_file` evidence.
- Checkpoint commits are made at agreed milestones.

## Next milestone (after D)
Proceed to `DRW-003` cleanup using the same page-ordered workflow.
