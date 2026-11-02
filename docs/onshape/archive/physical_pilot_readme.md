# Onshape restart

Status: repository preparation implemented; Onshape regeneration and physical pilot pending.
First deliverable: source-faithful original-scale A1-B1 input mesh, FDM gears and metal shafts.
The user operates Onshape; the assistant prepares code, dimensions, and verification instructions.
Do not migrate further assemblies until the pilot passes CAD and physical checks.

## Start here

1. Review `SOURCE_REGISTER.md`, especially the perpendicular A1-B1 mesh.
2. Follow `PILOT_GUIDE.md` to compile the experimental blank generator in Onshape.
3. Record CAD and physical results in `onshape/qa/pilot_results.csv`.
4. Update `ref/meta/onshape_parts.csv` with actual links and acceptance evidence.

## Repository interfaces

- `onshape/features/source_profile_blank.fs`: experimental v0.1 radial profile generator, pinned to FeatureScript/standard library 1890. Not compiled in Onshape yet.
- `onshape/gear_profiles.json`: A1 and B0 experimental parameter sets. Dimensions and inherited assumptions are distinguished in the source register. These are not accepted manufacturing presets.
- `ref/meta/onshape_parts.csv`: one row per stable source part ID. Blank links mean no Onshape artifact exists. Source sheets use `DRW-001:5`; multiple values and legacy paths use semicolons. Statuses: `not_started`, `experimental`, `cad_verified`, `physical_verified`, `accepted`. Accepted requires source sheets, document/element/version links, and evidence in QA records. Document deviations explicitly.
- `ref/meta/onshape_coverage_audit.csv`: snapshot of actual files versus legacy drawing coverage. Presence never establishes fidelity or successful compilation.
- `baseline/snapshot.json` and `baseline/pre_restart.patch`: starting revision, working-tree inventory, untracked asset hash, and tracked differences. Do not apply the patch to this already-modified tree. The untracked PNG remains in its original location; its bytes are not backed up by the patch.

Run `python3 scripts/check_onshape.py` and `python3 -m unittest discover -s tests -p 'test_onshape.py'`.
These validate metadata and experimental profile mathematics, not FeatureScript compilation, source fidelity, tooth contact, or printability.
Legacy checks remain `bash scripts/check_agents_policy.sh` and `bash scripts/check_all.sh`.

## Ownership and checkpoints

Native geometry lives in Onshape; source evidence, FeatureScript, parameters, exports, and measured QA live in Git.
Use separate document tabs for source parameters, each gear, fixture, and assembly.
Keep origin on each rotational axis with the nominal bottom face at Z=0. Apply assembly placement using mates.
Keep holes, keying, hubs, and axial tooth shaping as separate named features.
Create Nominal and Print configurations; Nominal compensation is always zero.
Name Onshape versions `pilot-generator-v0.1`, `pilot-cad-verified`, and `pilot-physical-verified` only after each respective gate passes.
Record version URLs rather than relying on mutable workspace links. Save STEP and STL exports under `onshape/exports/<version>/` only after CAD validation.
Commit only when requested, on main. Preserve the existing SCAD implementation and source CSVs.

## Sources and availability

Sources are local reference assets; PDFs and drawing PNGs are ignored by current Git rules. Audit their availability before moving this project to another machine. Existing attribution and THIRD_PARTY_NOTICES.md still apply; the new MIT FeatureScript header does not relicense drawings.

Technical references:
- https://cad.onshape.com/FsDoc/library.html (skPolyline, newSketchOnPlane, opExtrude)
- https://cad.onshape.com/FsDoc/tutorials/create-a-slot-feature.html
- https://cad.onshape.com/help/Content/Assembly/gear_relation.htm

After pilot acceptance: DRW-001 then DRW-002 in source sheet order; later trains in dependency order. Keep moving carriers and pin-slot motion explicit. Defer sheet reproduction, exploded instructions, and presentation animation until functional validation.
