# Restart checkpoint - 2026-10-27

## Implemented

- Preserved starting revision 1a951ad96ef4b60971430b4d5060bf75ee84f3f6, original tracked diff, and untracked asset hash. Original tracked changes and PNG hash were compared after implementation and match.
- Added migration mapping for all 342 stable part IDs and file-versus-metadata audit of all 63 drawing/reference records.
- Recorded A1-B1 as the earliest explicit input mesh from DRW-001 Sheet 3, with perpendicular axes. Placement and axial tooth form remain unresolved.
- Prepared experimental radial-profile blank FeatureScript, A1/B0 parameter sets, traceability checks, geometric boundary checks, and regression tests.
- Added source interpretation register, guided Onshape workflow, physical test record template, and updated project guidance.

## Validation

- `bash scripts/check_agents_policy.sh`: PASS.
- `python3 scripts/check_onshape.py`: PASS for 342 mappings and both experimental profile boundaries.
- `python3 -m unittest discover -s tests -p 'test_onshape.py'`: PASS, three tests covering repetition, phase rotation, and invalid parameters.
- `git diff --check`: PASS.
- `bash scripts/check_all.sh --stop-on-error`: BLOCKED at A1; bundled Qt runtime rejected the processor environment. No successful legacy compilation is claimed. Run the legacy check in normal macOS Terminal or OpenSCAD GUI as documented in AGENTS.md.
- FeatureScript compilation, Onshape document creation, source-profile acceptance, STEP/STL export, printing, and physical meshing: NOT PERFORMED.

No Git commit created. No OpenSCAD modes added or geometry changed by this restart work.

## Audit findings

- DRW-004: actual part/assembly files exist despite legacy `not_started` status.
- DRW-021: legacy metadata claims Sheet 8, but no matching sheet file was found under the expected drawing folder. Investigate routing/naming before deciding whether metadata or location is wrong.
- Reference PDFs and source drawing PNGs are local ignored assets, not guaranteed recoverable from Git alone.

## Next required interaction

The agreed workflow has the user operating Onshape. Create the pilot document and paste `onshape/features/source_profile_blank.fs` into a Feature Studio, following PILOT_GUIDE.md. Return compilation diagnostics and the document link so the next pass can work from actual CAD results. No live Onshape document or connector was supplied for this implementation.

The blank generator is deliberately labeled experimental. Its straight axial extrusion does not complete the source's tooth geometry. Resolve A1/B1 tooth counts, axial sections, and perpendicular engagement datums before building the fixture or releasing print geometry. Do not proceed to mechanism migration until the pilot gates pass.
