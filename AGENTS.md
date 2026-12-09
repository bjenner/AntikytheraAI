# Agents Configuration

This repository is restarting in native parametric Onshape for a complete virtual mechanism before manufacturing refinement. The OpenSCAD codebase remains a comparison archive for parts and drawing sheets.
Agents should keep changes checkpoint-friendly and preserve drawing/part traceability.

## Project

- Name: `AntikytheraAI`
- Primary stack: Onshape native CAD and FeatureScript (`.fs`), Markdown (`.md`), CSV metadata (`.csv`); legacy OpenSCAD (`.scad`)
- Supporting tools: Bash scripts, small Python utilities, GitHub Actions, Git LFS
- Core folders:
  - `scad/parts/<drawing-folder>/` reusable parts grouped by origin drawing
  - `scad/assemblies/<drawing-folder>/` drawing sheets and subassemblies grouped by drawing
  - `ref/drawings/<drawing-folder>/` source drawing PDFs and page PNGs used for modeling and QA
  - `scad/configs/presets.scad` render mode selector
  - `scad/main.scad` top-level router for all modes
  - `ref/meta/drawing_index.csv` drawing coverage metadata
  - `ref/meta/parts_list.csv` part metadata and reconciliation evidence

## Commands

Prerequisites:
- `openscad` in `PATH`, or the macOS app at `/Applications/OpenSCAD.app/Contents/MacOS/OpenSCAD`
- `bash`
- `python3` for helper scripts
- `git-lfs` if using repo hooks or working with tracked LFS assets

Codex runtime note:
- In some Codex/macOS sandbox environments, launching OpenSCAD can fail before startup with a Qt CPU-feature error such as `Incompatible processor... neon`.
- This is a runtime compatibility issue, not usually a repo path or script configuration issue.
- When that happens, run OpenSCAD validation commands in your normal local macOS Terminal or the OpenSCAD GUI instead of relying on the in-agent runtime.
- The repo wrapper at `scripts/openscad.sh` surfaces this failure mode with a clearer diagnostic message.

Build / export:
- Full compile check: `bash scripts/check_all.sh`
- Stop on first compile failure: `bash scripts/check_all.sh --stop-on-error`
- Export changed `.scad` files: `bash scripts/export.sh --changed`
- Export one file explicitly: `bash scripts/export.sh --file scad/parts/DRW-001-A-Assembly/a1.scad`
- Python wrapper for local exports: `python3 scripts/export.py --changed`
- Side-by-side QA preview: `python3 scripts/qa_preview.py drw001_sheet2`
- Cycle all rendered sheets for one drawing: `python3 scripts/qa_preview.py DRW-001`
- Side-by-side part QA preview: `python3 scripts/qa_preview.py b0_gear`
- Sheet PNG exports use a fixed orthographic camera for closer source-drawing alignment
- Example direct STL export: `openscad -o exports/DRW-001-A-Assembly/part_a1.stl scad/parts/DRW-001-A-Assembly/a1.scad`
- Example direct PNG export: `openscad -o exports/DRW-001-A-Assembly/drw001_sheet1.png scad/assemblies/DRW-001-A-Assembly/drw001_sheet1.scad`

Lint / policy:
- Validate root agent policy file: `bash scripts/check_agents_policy.sh`

Tests in this repo are primarily compile checks:
- Compile one part file: `openscad --export-format csg -o /tmp/scad_check.csg -D '__LIB_MODE__=1' scad/parts/<drawing-folder>/<file>.scad`
- Compile one assembly file: `openscad --export-format csg -o /tmp/scad_check.csg -D '__LIB_MODE__=1' scad/assemblies/<drawing-folder>/<file>.scad`
- Compile one router mode through `main.scad`: `openscad --export-format csg -o /tmp/scad_check.csg -D '__LIB_MODE__=1' -D 'mode="part_a1"' scad/main.scad`
- Compile one sheet mode through `main.scad`: `openscad --export-format csg -o /tmp/scad_check.csg -D '__LIB_MODE__=1' -D 'mode="drw001_sheet1"' scad/main.scad`

Single-test guidance:
- For part geometry issues, compile the part file directly first.
- For wiring issues, compile `scad/main.scad` with the relevant `mode` override.
- For broad QA before handoff, run `bash scripts/check_all.sh`.

Local hooks:
- Install repo hooks: `bash scripts/install-hooks.sh`
- Current hooks run AGENTS policy checks and Git LFS integration.

CI:
- GitHub Actions validates AGENTS policy via `.github/workflows/agents-policy.yml`.

Cursor / Copilot rules:
- No `.cursor/rules/`, `.cursorrules`, or `.github/copilot-instructions.md` files exist in this repository at the time of writing.

## Role Invocation

When a user starts a chat with a role request, treat it as an instruction to load the matching prompt file in `docs/agents/` and follow that role for the rest of the chat unless the user changes scope.

Suggested trigger phrases:
- `Take the role of planner` -> read `docs/agents/planner.md`
- `Take the role of part-modeler` -> read `docs/agents/part-modeler.md`
- `Take the role of assembly-modeler` -> read `docs/agents/assembly-modeler.md`
- `Take the role of metadata-curator` -> read `docs/agents/metadata-curator.md`
- `Take the role of qa-reviewer` -> read `docs/agents/qa-reviewer.md`

Recommended user pattern:
- Start the chat with one of the trigger phrases above.
- Add the immediate target after it, for example:
  - `Take the role of planner. Target: DRW-004 Sheet 9.`
  - `Take the role of part-modeler. Target: scad/parts/DRW-004-IP-Plate-Gear-Assembly/c1_gear.scad.`

Agent behavior for role invocation:
- Read the referenced role file before doing substantial work.
- Keep the chat scoped to that role by default.
- If the user later asks for a different role, switch roles and read the new role file.
- If the user gives no role, fall back to the default behavior in this root `AGENTS.md`.

## Goals

- Build reusable part modules from source drawings.
- Recreate engineering sheets as OpenSCAD assembly scenes.
- Keep part metadata and drawing metadata synchronized.
- Maintain checkpoint-friendly commits.

## Agent Roles

### 1) `planner`

- Purpose: break work into small, testable tasks.
- Inputs: user intent, current drawing/sheet target.
- Outputs: task list, scope boundaries, checkpoints.
- Rules:
  - Prefer one drawing sheet at a time.
  - Call out assumptions explicitly.
  - Avoid mixing unrelated refactors with drawing work.

### 2) `part_modeler`

- Purpose: create/update part files under `scad/parts/<drawing-folder>/`.
- Outputs: `part_<id>()` modules with main-guard preview behavior.
- Rules:
  - File naming: `<part_id>_<slug>.scad`.
  - Keep units in mm.
  - Include short header metadata comments.
  - Keep geometry parametric where practical.

### 3) `assembly_modeler`

- Purpose: create/update drawing sheet scenes under `scad/assemblies/<drawing-folder>/`.
- Outputs: `drwXXX_sheetY()` module + main guard.
- Rules:
  - Reuse part modules; do not duplicate part geometry in assembly files.
  - Include simple title block + labels for traceability.
  - Keep layout readable over exact artistic fidelity.

### 4) `metadata_curator`

- Purpose: maintain source-of-truth CSV metadata.
- Outputs:
  - `drawing_index.csv` rows for newly covered drawings/sheets.
  - `parts_list.csv` rows for new part IDs and reconciliation fields.
- Rules:
  - Always add/update `scad_file=...` evidence or equivalent notes.
  - Keep part IDs stable once introduced.

### 5) `qa_reviewer`

- Purpose: run compile and consistency checks.
- Outputs: pass/fail status + issue list.
- Minimum checks:
  - `bash scripts/check_agents_policy.sh`
  - `bash scripts/check_all.sh`
  - Compile changed router modes through `scad/main.scad` when wiring was touched.
  - Confirm CSV rows exist for new parts and new sheets.

## Code Style Guidelines

General:
- Prefer small, local edits over broad refactors.
- Keep source files ASCII unless an existing file already requires otherwise.
- Use millimeters for all dimensions.
- Favor explicit geometry and readable layout over clever compactness.

Formatting:
- Use 4-space indentation.
- Keep braces on the same line for `module`, `if`, `for`, `union`, `difference`, and `intersection`.
- Split long parameter lists across lines when readability improves.
- Preserve existing style in touched files when it is already consistent.

Imports and includes:
- Use `use <...>` for part and assembly dependencies.
- Use `include <...>` only when importing shared variables/configs such as presets.
- In assembly files, prefer relative paths such as `use <../parts/a1.scad>`.
- When adding a new file, wire it in `scad/main.scad` and update the mode comment list in `scad/configs/presets.scad`.

Types and parameters:
- OpenSCAD is dynamically typed; use clear parameter names instead of relying on implicit meaning.
- Suffix dimensions consistently where practical: `_d`, `_r`, `_h`, `_w`, `_th`, `_count`.
- Prefer parameters over magic numbers for dimensions that are likely to change.
- Use helper functions/modules for repeated geometric patterns.

Naming conventions:
- Part files: lowercase snake_case, ASCII only, no spaces.
- Part IDs should preserve source IDs when available: `a1`, `b1`, `sp3`, `mar12`.
- Part modules: `part_<part_id>()`.
- Assembly files: `drwXXX_sheetY.scad`.
- Assembly modules: `drwXXX_sheetY()` or a clearly scoped assembly name.
- Helper modules/functions: lowercase snake_case.

Headers and main guards:
- Start files with a brief description and `SPDX-License-Identifier: MIT` when matching surrounding files.
- Every part file must include:
  - `// ---- "main guard" ----`
  - `if (is_undef(__LIB_MODE__)) { part_<id>(); }`
- Every assembly file must include the same main-guard pattern for its top-level module.

Error handling:
- Bash scripts should use `set -euo pipefail`.
- Fail fast on invalid project state or missing prerequisites.
- Print actionable error messages to stderr.
- In OpenSCAD, use `assert(...)` only when invalid inputs would otherwise create misleading geometry.

Metadata and traceability:
- New parts must be reflected in `ref/meta/parts_list.csv`.
- New drawing coverage must be reflected in `ref/meta/drawing_index.csv`.
- Keep `scad_file=...` evidence populated for traceability.
- Do not rename stable part IDs casually; metadata continuity matters.

Origins, transforms, and animation:
- New and rebuilt parts should use a consistent local origin that matches the part's functional reference.
- Prefer centered, rotation-friendly part coordinates over corner-based coordinates.
- For rotational parts, place the origin on the rotation axis.
- For plate and bracket parts, prefer the XY center as origin and use a clear Z reference such as the bottom face at `z=0` unless the drawing strongly suggests a better datum.
- Keep raw part geometry in the part file; do not bake assembly placement transforms into part geometry.
- Apply `translate(...)` and `rotate(...)` at the assembly level or in a thin placement helper, not inside the core part definition.
- When a reusable transform helper is needed, keep it small and generic so the same part can be used in static, exploded, and animated assemblies.
- Keep animation logic at the assembly level. Do not couple animation state to part geometry by default.
- When animation is added, rotate moving parts about their local functional origin and only then translate them into assembly position.
- When touching older parts, prefer moving them toward these origin conventions instead of introducing new corner-based or assembly-baked coordinate systems.

## Workflow Per Drawing Sheet

1. Confirm target sheet (`DRW-### Sheet #`) and scope.
2. Open the source drawing assets under `ref/drawings/<drawing-folder>/` and identify the PDF plus page PNGs for the target sheet.
3. Identify new vs existing parts.
4. Create/update part files.
5. Create/update assembly sheet file.
6. Wire `main.scad` modes and imports.
7. Update `parts_list.csv` and optionally `drawing_index.csv`.
8. Run compile checks.
9. Commit checkpoint.

## Definition of Done

- All new parts have standalone files and render via main guard.
- Sheet assembly renders from its own file and via `main.scad` mode.
- CSV metadata updated for new parts and drawing coverage.
- No syntax/compile errors in modified files.
- `bash scripts/check_agents_policy.sh` passes.
- `bash scripts/check_all.sh` passes.
- Checkpoint commit created with a clear message when the user asks for one.

## Commit Conventions

- Suggested format: `type(scope): why`
- Examples:
  - `feat(drw013-s5): add mar3 mar4 and sheet assembly`
  - `chore(metadata): reconcile parts_list for DRW-013 Sheet 5`
  - `fix(scad): repair manifold issue in mar3 tooth ring`

## Handoff Template

When an agent finishes, report:

- Scope completed
- Files added/modified
- Modes added
- Metadata updates
- Validation run + result
- Known gaps / next recommended sheet

## Project-Specific Defaults

- Primary fidelity priority: dimensional fidelity
- Default render quality: preview
- Preferred checkpoint cadence: every drawing sheet
- Include source PNGs in git: yes, via Git LFS where tracked
- Branching strategy: main only unless the user requests otherwise

## Onshape Virtual Mechanism Workflow

- Read `docs/onshape/README.md`, `START_HERE.md`, and `SOURCE_REGISTER.md` before Onshape work.
- Current first milestone: complete labeled static envelope model of ALL mechanism parts, full inventory/document tree, source-page hover comparisons and grouped native dimensioned drawings. Core time/calendar is a later functional milestone. Rotation animation, motion validation and tooth contact are deferred until after detailed geometry.
- Operate Onshape through authorized native UI when available; prepare code, evidence, and explicit guidance. Do not assume API access. All12 public owner documents are authorized and created; retain exact links in the directory.
- Organize by the12-document directory in `ref/meta/onshape_documents.csv`. Cover drawings in source order; jump as needed for dependencies. Track full-pass candidates, BOM claims, dimensions, planned tabs and page reviews under `onshape/inventory/` and `ref/meta/onshape_components.csv`. Counts of source-qualified candidates are not unique physical counts.
- Each physical part has one owner. Treat legacy observations and candidate aliases separately; do not count them as confirmed unique parts or silently merge them.
- Use simplified discs for gears; record tooth counts, axes, reference sizes, and source confidence. Fine teeth, print compensation, and physical meshing are deferred and do not gate virtual assemblies.
- First pass uses simple discs/cylinders/rings/boxes and flush contrasting source-ID face labels with separately suppressible features. Detail features, explicit slots/carriers and functional motion follow later. Keep functional origins and stable part identities.
- Use editable, explicitly flagged estimates for missing dimensions/placements; keep source, model and actual measured values separate. Static constraints are temporary and do not establish mechanical correctness. Later motion must be checked independently.
- Keep source, assembly, motion, and future manufacturing status separate. No fabricated pass results or links.
- Use one Onshape review Assembly tab per original source sheet. Insert a fixed 1 mm solid source board made in a separate Part Studio with the original page PNG applied as a Decal. Add individual parts and linked subassemblies to that same review as they are ready.
- Place and mate components together once in the working assembly. Insert it as a linked subassembly in the sheet review and position it as a unit with a review-only mate. Insert owning parts directly for individual detail views. Follow `docs/onshape/ENVELOPE_WORKFLOW.md#source-sheet-review-assemblies` and consolidate older comparisons as their sheets are revisited.
- Provide grouped native dimensioned drawings and rough STATIC assemblies from the same owning geometry. Preserve prior motion research as historical evidence.
- Dependencies run Layout/shared -> Subsystems -> Integration. Use source versions across documents; record deliberate updates and rerun affected checks. Avoid circular links.
- Keep stable IDs and legacy evidence; preserve existing user changes and QA findings. Prior physical-pilot-first instructions are superseded; archive is historical only.
- Run `python3 scripts/check_onshape.py`, `python3 -m unittest discover -s tests -p 'test_onshape.py'`, and `bash scripts/check_agents_policy.sh` for organization/script changes. Local checks do not execute Onshape.
- Regenerate `onshape/navigation/index.html` with `python3 scripts/build_onshape_navigation.py` after catalog changes.
- Existing SCAD checks apply when modifying SCAD geometry or routing; this organization work adds no SCAD modes.
- Create named Onshape versions when their gates pass; commit on main only when requested.
