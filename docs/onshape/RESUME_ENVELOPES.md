# Resume checkpoint - 2026-11-01

User is pausing while usage credits recover. No Git commits were made.

## Completed this session

- Created all eight explicitly approved public owner documents. All twelve document
  links are recorded in `ref/meta/onshape_documents.csv`.
- Created Parts, Source Reviews, Native Drawings and Assemblies folders in all twelve
  native documents. Filing tabs and drawing-family subfolders remains unfinished.
- Preserved the five existing A/B envelopes and legacy research.
- Extracted 400 source BOM quantity claims and 21 common-part definition rows.
- Created a register of 443 drawing-qualified candidates, a 171-page review coverage
  matrix, dimension provenance, occurrence groups and planned tabs. These counts
  do not establish the unique physical-part count. Visual reconciliation remains.
- Replaced the active motion-first work queue with envelope/static batches; archived
  the old queue. Added catalog checks and negative tests; rebuilt the navigator.
- Catalog validation, all 21 Onshape unit tests and agent policy checks passed.

## Latest continuation checkpoint

The connection recovered after reloading. The final local flush-ID source is now
committed in native Feature Studio2. B1 label visibility, open counters and
suppress/restore passed. A1, B0, B2 and B3 were also labeled and visually verified.
All six current owning envelopes including new A2 have readable flush IDs and one
solid each; label guards check unchanged bounds and solid count.

New A2 owner:
https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/c970a2bea404b9b84bc2d517

A2 uses OD16, ID10 and thickness0.7 from DRW-001 S05. Its source comparison and
independent native measurements remain unchecked. The selected planes in the
saved A2 view may be cleared or hidden for presentation.

Reusable static generator Feature Studio3:
https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/2877fdd20639d428549cd054

Local source: onshape/features/static_envelopes.fs. Cylinder/ring path exercised;
box path not yet exercised. Preserve existing virtual disc source and owner links.

Next: continue DRW-001 S05 with A3 cylinder (OD9.8, overall length16.6), A4 box
(16x8x34.2 including 2mm upper projections), A5 ring (OD12 ID8 length1), and A6
ring envelope (OD11.8 ID8 length17). These dimensions are recorded with their
source basis in dimensions.csv; no model/measurement result is claimed yet.
Check the source image again for axial extents before building. A7 is not detailed
on S05 despite its title block. A12 needs a carefully sourced bounding envelope;
do not silently guess its outer shape dimensions. Continue S06 afterward.

Label inputs in mm: B1 height8 X0/Y20; A1 height5 X0/Y0; B2 height2.5 X0/Y9;
B3 height3 X0/Y0; B0 height2.5 X0/Y0; A2 height1.2 X0/Y6.4. Labels are separate
features, and native Feature Studio source matches local source.

See onshape/qa/flush_part_id.md and screenshot evidence. No source sheet review,
native drawing or static assembly gate was completed during this continuation.

## Remaining milestone work

- Visually reconcile source claims, repeated hardware, aliases and quantities.
- Resolve ownership before creating more physical definitions; candidate tab slots
  are provisional and must not become duplicate parts.
- Build remaining labeled envelopes, with dimension provenance and editable flagged
  estimates, then source hover comparisons and grouped native drawings.
- Build static subsystem/integration assemblies with explicit provisional placements.
- Record named envelope/static review versions only after each gate actually passes.

The complete envelope milestone is not complete. Animation, detailed geometry,
gear contact and manufacturing remain deferred. See ENVELOPE_WORKFLOW.md and the
active work queue. Existing user SCAD changes must be preserved.

## Latest checkpoint: A3-A6 and expanded S05 review

User approved further parts after the six-part overlay review. Created A3-A6
with the dimensions above, one labeled native solid each, preserving bottom Z=0.
A3 label height2.5 centered; A4 height3 centered; A5/A6 height1 at X0/Y5.
Box generator exercised successfully in native Onshape. Total ten owning envelopes.

S05 review now named `REV - DRW-001 S05 - A1 A6 envelopes`, same element URL.
All six A owners are linked at captured microversions, translucent above plan views.
Source width210mm; review transforms only, no owner scaling. Top view outlines
visually align; independent dimensions remain unchecked. Evidence: overlay_a1_a6_top.png
and overlay_a1_a6_hover.png. Catalog links recorded for all new owners.

Next: resolve A12 envelope extent, locate A7 detail, continue S06 and grouped
native drawing/measurements. Do not repeat A3-A6. No Git commit made.

## Latest checkpoint: A12

A12 provisional 29 x 10 x 1 mm box, label and pivot datum created in AK-10,
with owning link recorded in catalogs. Length, width and left extent are flagged
as estimates; thickness explicit. Source review now includes A12. The A11-to-A12
reconciliation is retained. A7 source detail, native dimensions and drawing
remain open. User prefers one part at a time. No Git commit.

## Latest checkpoint: A7

A7 labeled 16 x 8 x 40.2 mm envelope created from DRW-001 S06; 40.2
is body 35.2 plus projection 5. Source sheet 6 review added and linked.
Twelve owning envelopes total. User prefers one part at a time. The
other S06 parts, grouped native drawing, measurements and assembly remain.
No Git commit.

## Latest checkpoint: A8

A8 labeled 3 mm diameter x 11 mm pin envelope created in AK-10 and linked to
the S06 A7/A8 overlay. Drawing says A8 x2; only one owning definition exists.
Thirteen owning envelopes total. Continue one part at a time with A9 on S06.
Native dimensions, grouped drawing and assemblies remain. No Git commit.

## Latest checkpoint: A9

A9 labeled 14 mm diameter x 46.4 mm axle envelope created in AK-10 and
linked to the S06 A7/A8/A9 overlay. Fourteen owning envelopes total.
Continue one part at a time with A10 on S06. Native dimensions, grouped
drawing and assemblies remain. No Git commit.

## Latest checkpoint: A10

A10 labeled 111 mm diameter x 3 mm disc envelope created in AK-10 and
linked to the S06 A7-A10 overlay. Fifteen owning envelopes total. Continue
one part at a time from the inventory, observing A11/A12 reconciliation.
Native dimensions, grouped drawings and assemblies remain. No Git commit.

## Latest checkpoint: B4

B4 labeled 3 mm diameter x 4 mm pin created in AK-10, linked to the B0/B2/B3/B4
S06 review. Preserve the source x4 and rivet-to-B2 x2 claims for occurrence
reconciliation. Sixteen owning envelopes total. Continue one part at a time on
DRW-002 S07; grouped drawings, measurements and assemblies remain. No Git commit.

## Latest checkpoint: B5 (partial)

B5 native box envelope 4.5 x 7 x 29.7 mm in AK-10: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/32b3fd81271146a7e3bfcc03
The sheet also notes fitted length 29.2 mm and calls for four. The flush label was created but its appearance has not been visually verified. Sheet 7 hover comparison and independent measurements remain outstanding. Do these before proceeding to B6. No Git commit.
