# Current checkpoint: virtual mechanism organization

The physical-pilot-first workflow is superseded. The active goal is the complete virtual mechanism;
first major milestone is input, Sun/date, Moon position/phase, and Metonic.
Prior goals, user-modified OpenSCAD tasks, vision, and physical-pilot notes are preserved in `archive/`.

## Completed locally

- Defined 12 planned Onshape documents; retained current input experiment as a separate sandbox.
- Recorded and live-inspected A1 sandbox: 48 teeth, phase 4 degrees, 2 mm thickness.
  Completed source hover and native drawing presentation proof; no source fidelity acceptance.
- Indexed all 171 engineering PDF pages across DRW-001 to DRW-023. Printed sheet/page equivalence is
  explicitly assumed pending title-block verification. Depicted part callouts are mostly not yet indexed.
- Classified 342 legacy entries: 137 named component candidates and 205 observations. Proposed owners
  are based on source family; they are not verified unique-part counts or accepted identity merges.
- Added source/assembly/motion/manufacturing status columns, work queue, connection-map seed,
  output-checkpoint template, checkpoint manifest, and local searchable navigator.
- Prepared the source-image hover and native-dimensioned-drawing proof on DRW-001 Sheet 5/A1.
- Updated active guidance to remove physical meshing as a virtual development gate.

## Verification

- Local catalog checks: all pages and approved documents covered, named candidates have proposed owners,
  cross references valid, no document-definition/work-queue cycles.
- Nine regression tests: pass, including rejected missing pages, unknown owners, accidental promotion
  of observations, and circular document/task dependencies.
- Agent policy and whitespace checks: pass.
- Original SCAD files, source metadata, QA_FINDINGS.md, and original untracked A8 PNG: unchanged by this work.
- No SCAD modes/geometry were changed, so the legacy compiler was not rerun. Its earlier Qt processor
  failure remains documented in `archive/physical_pilot_status.md`.

## Live Onshape checkpoints

- AK-00 exists with a.pdf and Sheet 5 PNG imported.
- A1 hover review and native drawing exist in the retained sandbox; links are in the catalogs.
- AK-01 and AK-02 exist. LINK-01 passed: versioned subassembly insertion, inherited motion,
  deliberate V1-to-V2 update, visible rotor-marker animation, and named source/consumer versions.
  Evidence and limits: `onshape/qa/link01_cross_document_proof.md`.
- These are disposable test parts, not physical mechanism components. Other planned subsystem
  documents and mechanism assemblies have not yet been created or accepted.

Next tasks are CAT-01 and KIN-01: reconcile actual core component identities, source pages,
connections, and output schedules before modeling the input/B-wheel assembly skeleton.

No Git commit created. Local navigator rebuild: `python3 scripts/build_onshape_navigation.py`.

## Core mapping draft

See [Core review map](CORE_MAP.md): drawing-qualified component candidates, source tooth claims, candidate connections, open issues and dependency-based modeling batches. CAT-01/KIN-01 are ready for source review, not accepted motion. No legacy IDs were promoted or merged.
