# Six-part source overlay review

In progress. Compare existing owning envelopes only; no new mechanism parts.

- A1/A2: DRW-001 S05, original 2482 x 1755 raster.
- B1: DRW-002 S06 large view.
- B0/B2/B3: DRW-002 S06 smaller views.

Different views on B sheet use different scales. Source-page review widths are
210mm for A views and small B views, 420mm for large B1 view. These are preliminary
nominal raster calibration settings, not an accepted measurement result.
Part placements use raster centers and 5mm hover with scale1. Owners are unchanged.
Native review uses linked instances of recorded owner microversions; no copied
reconstructed geometry. Fine omissions remain intentional and need callouts.

Review source Feature Studio4 element2601ffb316086f2d437e759b in AK-10.
Source code: onshape/features/six_part_source_reviews.fs.

## Native views created and visually checked

- [REV - DRW-001 S05 - A1 A2 overlay](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/f17e48af6ee47109b7e9852a): A1;A2. Evidence: onshape/qa/evidence/overlay_a1_a2_top.png.
- [REV - DRW-002 S06 - B1 overlay](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/5e1094d9a75fbc65ac19c9da): B1. Evidence: onshape/qa/evidence/overlay_b1_top.png.
- [REV - DRW-002 S06 - B0 B2 B3 overlay](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/c69ee18d751ce3f04589fa1e): B0;B2;B3. Evidence: onshape/qa/evidence/overlay_b_small_top.png.

All six linked instances are visible above their source orthographic views. Three
review tabs contain 2, 1 and 3 solids respectively; these presentation copies are
not additional physical definitions. The source images remain visible through
translucent bodies. Top view removes hover parallax; orbit shows 5mm separation.

Visual findings: A1 and B gear discs follow outside-tip envelopes, without teeth.
A2 outside/inside circles appear aligned. B1/B2 bore circles appear aligned.
B1 spoke windows and noncentral holes, B2 small holes and A1/B0/B3 keyed bores
remain intentionally absent. No fine-profile, axial-section or manufacturing
acceptance is claimed. Native dimension comparisons remain unchecked.

The source raster coordinates and page width settings are presentation calibration,
not engineering dimensions. Nominal scale was checked visually against labeled
outer diameters and ring bores in each used view. No owning body was scaled.
Small raster centering/line-width differences remain possible; do not use this
overlay as a substitute for dimension measurements.

Owner imports are fixed microversions captured after the six labels were created.
Refresh them deliberately after owner edits. No named source-accepted version was
created, and no remaining-sheet coverage was marked complete.

User requested this comparison before more parts. Do not proceed to A3-A6 until
the user has reviewed these overlays. No new physical parts were created here.

## Expanded S05 review - 2026-11-01

After user review, added four owning envelopes A3-A6. The existing S05 review
now includes A1-A6; tab renamed `REV - DRW-001 S05 - A1 A6 envelopes`.
There are now ten owning envelopes across the three source review tabs.

| Owner | Envelope (mm) | Omitted detail |
| --- | --- | --- |
| A3 | OD9.8, overall length16.6 | key, diameter steps, grooves |
| A4 | 16 x 8 x 34.2 | rounds, holes, separate projection shapes |
| A5 | OD12, ID8, thickness1 | finishing detail |
| A6 | OD11.8, ID8, length17 | slots, grooves, bore steps |

A4 height is derived from body32.2 plus upper projections2.0. A6 bore diameter
is derived from R4.0. Other selected dimensions are explicit S05 callouts.
Native generator inputs recorded in dimensions.csv; independent measured values
remain blank/unchecked. No fabrication or fit acceptance is claimed.

Each new owner has one solid and a separately suppressible flush black ID. The
label feature guards unchanged envelope bounds and solid count. A4 is the first
native exercise of the reusable box generator. Source review compiled and
regenerated with six linked A solids. Captured native import-picker microversions
are stored in six_part_source_reviews.fs; owner edits require deliberate refresh.

New raster plan centers (2482 x1755 source pixels): A3(1300,418), A4(2164,301),
A5(741,1579), A6(1858,1031). These are presentation alignment references, not
engineering dimensions. All instances hover5mm; owning geometry is unscaled.

Visual checks: top view outer boundaries and ring bores align with source plans;
hover view shows cylinder/tube/box extents and labels. Evidence:
`onshape/qa/evidence/overlay_a1_a6_top.png`, `overlay_a1_a6_hover.png`, and
individual `a3_flush_label.png` through `a6_flush_label.png`.

A12 and A7 coverage, grouped native drawing, and independent measurements remain
open. The complete sheet and envelope milestone are not accepted yet.

## A12 addition - 2026-11-01

A12 provisional static envelope (29 x 10 x 1 mm) added to the sheet 5 overlay.
Length is a tentative 7 + 19.5 + 2.5 interpretation and width estimated from
the R5 callout; neither bounding dimension is a source-verified measurement.
Thickness 1 mm is explicit. Larger hole center is local XY origin; bbox extends
from X=-7 to +22 mm. The nominal tongue dimension endpoints and extreme contour
need further interpretation. Holes and curves are omitted in this static pass.
The A11-to-A12 reconciliation remains unchanged.

The owner, editable Feature Studio 5 and flush label were regenerated in Onshape.
The seven-part sheet view uses A12 pivot raster coordinates (1198,1483) with
5mm hover; top-view image shows the box surrounding the drawing outline.
Evidence: onshape/qa/evidence/overlay_a12_top.png and overlay_a12_hover.png;
independent numerical measurements remain unchecked.

## A7 addition - 2026-11-01

DRW-001 S06 gives A7 plan size 16 x 8 mm, body height 35.2 mm,
and top projection 5 mm. The rough box height is derived as 40.2 mm.
The separately labeled one-solid owner omits the bore, rounded sides,
groove and post shape. Sheet 6 uses the 1:1 source raster at 420 mm page
width, with the owning geometry unscaled, centered at pixel (340,854),
hover 5 mm. Plan view aligns visually; independent measurement is unchecked.
The other sheet parts and grouped native drawing remain pending.
Evidence: onshape/qa/evidence/overlay_a7_top.png and overlay_a7_hover.png.

## A8 addition - 2026-11-01

A8 is a reusable 3 mm diameter by 11 mm long pin envelope. Source sheet 6
marks A8 x2; the review shows one instance over the end view, while the
two physical occurrences remain for assembly. Small end features are deferred.
One solid with readable flush ID (height 0.6 mm, local face offset 0.3,0.3).
Review position pixel (766,680); hover 5 mm. Visual alignment is approximate,
and independent measurements remain unchecked. Evidence: overlay_a8_top.png,
overlay_a8_hover.png and a8_flush_label.png. Owner reference uses its captured
microversion; review will need deliberate update if the owner changes.

## A9 addition - 2026-11-01

A9 is an axle envelope of diameter 14 mm and overall length 46.4 mm,
both explicit S06 callouts. The stepped ends and cross-hole are omitted.
One solid and separately suppressible flush ID. Review centered on the source
end view at pixel (1166,290), hover 5 mm. The outer diameter aligns visually;
independent measurements remain unchecked. Evidence: overlay_a9_top.png,
overlay_a9_hover.png and a9_flush_label.png. Owner import is a captured
microversion and must be refreshed deliberately after editing the owner.

## A10 addition - 2026-11-01

A10 is a disc envelope, diameter 111 mm and thickness 3 mm, both explicit
S06 callouts. Keyed center opening and edge details are omitted. One solid
with separately suppressible flush ID. Review centered on the source end
view at pixel (1989,950), hover 5 mm. The outer diameter aligns visually;
independent measurements remain unchecked. Evidence: overlay_a10_top.png,
overlay_a10_hover.png and a10_flush_label.png. Owner import is a captured
microversion and must be refreshed deliberately after editing the owner.

## B4 addition - 2026-11-01

B4 is a pin envelope, diameter 3 mm and length 4 mm, explicit S06 callouts.
The sheet labels b4 x4 and separately says rivet b4 x2 to b2; both claims
are recorded pending reconciliation of occurrences. One owner and one review
instance. The small end label is flush (height 0.6 mm, face offset -0.3,
-0.3 mm). Review centered at pixel (1921,1437), hover 5 mm; independent
dimensional measurements remain unchecked. Evidence: overlay_b4_top.png,
overlay_b4_hover.png and b4_flush_label.png.
