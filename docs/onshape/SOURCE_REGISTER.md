# Source interpretation register

Active scope: virtual mechanism first. The tooth-form findings below are retained for future refinement; they do not block simplified discs or assembly/kinematic work. Resolve axes, shaft groups, and engagement placement only to the accuracy needed for meaningful motion. Earlier physical-pilot priority is superseded.

Reviewed local PDFs and full page PNGs on 2026-10-27. Distinguish explicit callouts from inferred profile geometry. No part is source-verified yet.

## Earliest input mesh: A1-B1

DRW-001 Sheet 3 (`ref/drawings/DRW-001-A-Assembly/a.pdf`, page 3; `a_page03.png`) is titled "a1 to b1 gear clearance". Its elevation and plan views show perpendicular rotational axes: A1 stands against B1's rim. This is the earliest explicit mating-pair evidence in drawing order. It is not a conventional parallel-axis spur pair.

The sheet calls out 1.90, .49, .05, .01 and .00 at specific features. These are not a complete axis-to-axis placement specification. Do not treat any one as a conventional center distance or derive placement from the sum of outside radii. Resolve axis offsets and tooth engagement using the plate/axle datums and DRW-001 Sheets 3-5, DRW-002 Sheet 6, and the general assembly references before producing a fixture. Pilot placement remains blocked on this reconciliation, not on pair identity.

## A1: DRW-001 Sheet 5

Explicit callouts: R14.1, R13.7, R12.8, R12.4, thickness 2.0, central R2.5 and R1.0 details, and 78 degrees in the side view. The four radii describe axial/profile information together; they do not alone define four angular profile stations.

The 56 teeth and station half-widths [0.48, 0.34, 0.21, 0.07] of one angular pitch in the experimental JSON are inherited SCAD assumptions. Count teeth independently against the drawing or gear schedule before acceptance. The existing SCAD interprets 78 degrees as a uniform extrusion taper. This has not been established from the drawing and must not be carried into accepted geometry. The initial FeatureScript produces a straight-sided radial blank only, with no claim to reconstruct that axial form. The bore/key geometry is intentionally separate.

## B0: DRW-002 Sheets 2 and 6

Sheet 2 names the source model `b0 Gear 20T cut.ipt`, explicit evidence for 20 teeth. Sheet 6 labels the cut pattern with outer R5.75, root R4.58, tooth detail 1.0, thickness 1.60, and R2.0/R2.3 center details. The opposite-face view also labels R4.48 and R3.28; these cannot be represented faithfully by the existing global 0.92 scale factor.

Experimental middle radii 4.92 and 5.32 and angular widths are legacy approximations, not source callouts. The JSON retains them for generator testing only. The tip half-angle follows the legacy arc-width interpretation of 1.0; verify whether the source means a straight chord width before using it. Do not use this straight blank to claim B0 is printable or complete.

## B1: DRW-002 Sheet 6

Explicit outer R66.0, 2.0 body thickness and 1.1 rim-related detail. Tooth count and full rim axial section must be independently reconciled before building the mating pilot. Use the existing B1 hole schedule (`docs/project/parts/b1_main_wheel.md`) to carry unresolved positions forward. Do not copy approximate SCAD hole positions into an accepted Onshape model.

## Manual section 8.8, pages 90-91

The manual distinguishes ancient triangular teeth, modern profiles, and the author's narrower hand-cut spokes. Its practical profile and the individual drawing details take precedence over a generic involute assumption. It highlights clearance and wobble sensitivity, especially at B0/MA1. The text's description of the smallest gear diameter differs from B0's detailed R5.75 outside callout: retain the dimensioned drawing and log this discrepancy rather than silently rescaling.

## Carried QA and identity decisions

The existing `docs/project/QA_FINDINGS.md` remains authoritative evidence, with no edits to its pre-existing working-tree changes:

- B1: unresolved center-cluster/rim holes and asymmetry; see its dedicated hole schedule.
- B7: turned/relieved stack and side feature interpretation remains unresolved.
- B10: documented outer-hole pitch discrepancy (20 versus 8 mm).
- B13: documented end chamfer discrepancy (0.1 versus 0.4 mm).
- B14: documented sleeve length discrepancy (5 versus 4 mm).
- B15: documented bent-wire path mismatch.
- B16: documented tip radius discrepancy (0.75 versus 0.5 mm).
- A11: preserve the project's A12 reconciliation, with no new A11 physical part.

These are carried findings, not newly resolved dimensions. Verify each source detail during migration.

## A1 tooth-count correction - 2026-10-28

The user identified excess teeth in the hover overlay. The experimental 56-tooth input was
inherited from OpenSCAD, not source-verified. Full-resolution a_page05.png orthographic
boundary sampling about image center (320,867), radii 150 to 171.75 pixels, 7200 angular
samples, produces dominant 48-fold periodicity and its 96-fold harmonic. Use 48 teeth
for the experimental A1 going forward. This image-derived count does not validate the
remaining flank geometry, axial detail, or mechanism ratio schedule. Historical references
to 56 describe the superseded assumption. Legacy SCAD is unchanged.

## Core mapping review - 2026-10-31

See CORE_MAP.md and `onshape/core_source_issues.csv` for the reviewed core candidate graph. Manual printed p22 independently corroborates A1=48 and B1=223. The Metonic n1/n2/n3 BOM claims 53/57/15 versus manual p77 table 52/15/63; neither claim is silently substituted. Source-qualified identities isolate plate ip1 from the unrelated 51T gear token and preserve l/m hardware suffix conflicts. Geometry and output motion remain unaccepted.
