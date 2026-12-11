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

## Latest checkpoint: B6 (partial)

B6 preliminary 5 x 3 x 7.3 mm box in AK-10: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/150c3f14234a9a064b1e1563
Height interpreted as 5.3 mm body plus 2 mm projection; fitted note remains open. Label appearance and Sheet 7 source comparison for B5 and B6 remain unverified. Independent measurements pending. No Git commit.

## Latest checkpoint: Sheet 7 review and B7

B5/B6 hover review: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/258b06a2af9d02e5d5f1e2b9
Source image: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/c224e8a45928c6047d230832
Both bounding boxes overlay side views; calibration preliminary, detailed forms omitted. B6 label is visibly legible; B5 label still needs close verification. Started Sheet 8 with B7 bounding cylinder OD20 x 13.9: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/3f6438b07efcd8fa29ccd784
B7 label and source overlay pending. Preserve the existing B7 interpretation issue. No Git commit.

## Latest checkpoint: Sheet 8 B7-B10

Created B8 (OD1.5 x 6.2; fitted 5.5 noted), B9 (OD2 x 3.5), B10 (OD30 x 2). Sheet 8 hover review: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/f5681cad875d751747884e25
B7/B10 over plan and B8/B9 over end views; simplified models omit holes/steps. Label legibility and independent dimension checks pending. Preserve B7 interpretation and B10 hole-spacing findings. No Git commit.

## Latest checkpoint: B11

B11 16 x 24 x 3 mm box envelope: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/af6b3d0f38c6a7c1fa2c7de8
Sheet 9 overlay: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/57c03b818e26de8307bc18bc
Visible label verified; rounded corners and openings omitted. Review nominal calibration, independent dimensions and assembly callout identity remain open. Continue with B12. No Git commit.


### B12 — Sheet 9 static envelope

- Created [B12 pin envelope](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/fd084003860a4de28c1939d2) and added one instance to the [B11/B12 hover review](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/57c03b818e26de8307bc18bc). The sheet calls for two pins, diameter 3 mm and length 9 mm. Rounded end deferred.
- Separate flush label feature exists; verify legibility and independent measurements. Sheet assembly callout identity discrepancies remain open. Native drawing and other sheet parts remain pending.


### B13 — Sheet 9 static envelope

- Created [B13 roller envelope](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/de6d8699aa65bf3ffeb3f866) and added it to the [Sheet 9 hover review](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/57c03b818e26de8307bc18bc). Outside diameter is 5 mm; axial length 5 mm is an estimate from the side view and earlier model, not a verified dimension.
- Bore and edge rounding deferred; flush label feature created, independent measurements and close label verification pending. Preserve historical B13 discrepancy for later review.


### B14 — Sheet 9 static envelope

- Created [B14 sleeve envelope](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/82120b7bbfa4806012605c98) and placed it in the [Sheet 9 hover review](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/57c03b818e26de8307bc18bc). Source dimensions: outside diameter 1.5 mm, length 5 mm; 0.4 mm bore deferred.
- Label feature created but legibility and independent measurements need checks. Preserve historical B14 discrepancy for later review.


### B15 — Sheet 9 static proxy

- Created [B15 wire proxy](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/ff84b2109ab8bb68fcbb187b) and added it to the [Sheet 9 hover review](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/57c03b818e26de8307bc18bc). Its diameter is 0.4 mm and span 17 mm. Straight cylinder omits return bends and is not a complete bent-wire bounding envelope.
- Face label suppressed because of its tiny diameter; identify by part list and drawing callout. Independent measurement and historical B15 discrepancy remain open.


B15 update: the owning model now includes two right-angle return ends as a single body. Return length 0.9 mm is estimated, and bend junctions are simplified intersections. The sheet review updates from the owning model. Feature Studio 9 contains the return feature; Onshape V1 is a working checkpoint, not a completed review gate.


B15 revised after overlay feedback: return length is now 2 mm estimated from drawing proportions; 17 mm interpreted provisionally between inside faces, giving a 17.8 mm outer length for 0.4 mm wire. The review placement was adjusted. Interpretation and independent measurements remain open.


2026-11-03: B16 envelope (2 mm diameter, 3 mm length) added to DRW-002 Sheet 9 hover review with B11-B15. Taper and rounding deferred. B13 length and B15 return dimensions remain provisional; the sheet also references B17 in an assembly callout. Independent measurements and native drawing remain pending.

2026-11-03: B17 5 x 4 x 18.9 mm box created and placed over Sheet 10 end view. Source calls for 4 and fitting for clearance; length is provisional and Sheet 9 B17 callout remains unresolved. B18 remains next.

2026-11-03: B18 plate bounding box 124 x 24 x 1.6 mm added to Sheet 10 hover review. Cutout, holes, rounded corners and independent measurements remain pending.

2026-11-03: DRW-004 IP1 318 x 184 x 2 mm envelope created in AK-20 with S08 overlay; face ID, independent measurements, holes and identity reconciliation remain pending.

- DRW-004 S09: C1 static disc (19.64 mm diameter x 2 mm; 38 teeth per S02, teeth deferred) and source overlay created in AK-40. Face label, independent measurements and other S09 parts remain pending. Review image is nominally scaled and placement approximate. Next candidate C2; confirm source details before modeling.

- DRW-004 S09: C2 static disc (22.50 mm diameter x 2 mm) added to AK-40 and derived into the existing C1 source overlay. The reusable feature currently retains its C1 feature name, though the part itself is named C2. Labels and independent measurements pending; next candidate C3.

- DRW-004 S09: C3 rivet cylinder (1.5 mm diameter x 4 mm long; two assembly occurrences) created in AK-40 and overlaid on its end view. Label and independent measurement pending. The reusable feature retains its C1 feature name; part named C3. Next candidate C4.

- DRW-004 S09: C4 cylindrical envelope (5.9 mm maximum diameter x 8.5 mm overall length) created in AK-40 and overlaid on its end view. Steps, label and independent measurements pending. The reusable feature retains its C1 name; part named C4. Next candidate C5.

- DRW-004 S09: C5 washer (OD 12 mm, ID 6 mm, thickness 0.1 mm) created in AK-40 and overlaid on its front view. Face label and independent measurements pending; FeatureScript has fixed dimensions. Next candidate C6.

- DRW-004 S09: C6 envelope (8 mm diameter x 2.5 mm overall thickness) created in AK-40 and overlaid on its front view. Central bore, groove, label and independent measurements pending. User clarified cp-f3 is a fork referenced in this assembly and defined elsewhere; candidate definition DRW-005 S03. The separate cp15 title-block listing remains to be checked.


2026-11-05: User-created D5-D6, E1-E6 and E8-E12 added to S10, S11, S12, S13 and S16 overlays in AK-40. D6 overall height corrected to 6 mm; prior 2.2 mm instruction misread a partial height. E3 S12 outline visibly larger than 60.8 mm legacy proxy; E4 S13 annular gear R50.19 differs from 105.2 mm proxy matching S12 cut-pattern radius R52.60. Reconcile before revising owning geometry. Face labels and independent measurements remain pending.

2026-11-06: Imported Housing pages 4-9 to AK-20. Created HOU2 sheet 4 hover review at https://cad.onshape.com/documents/929f285185cbfb2cdd5483a1/w/76cd4c714a4e07fd46328198/e/75eca0df28acd47b10670bae using Feature Studio 6 and WIP version. Placement visually approximate; independent dimensional check pending. Other HOU3-HOU15 overlays remain outstanding. No HOU10 Part Studio was visible in the tab inventory; reconcile before creating a duplicate. HOU2 owner and source imports are captured in onshape/features/housing_sheet4_review.fs.

2026-11-06: Created preliminary DRW-011 hover review tabs in AK-20: S05 HOU3-HOU10 https://cad.onshape.com/documents/929f285185cbfb2cdd5483a1/w/76cd4c714a4e07fd46328198/e/06830d139f1761f6ec5abf2e ; S06 HOU11 https://cad.onshape.com/documents/929f285185cbfb2cdd5483a1/w/76cd4c714a4e07fd46328198/e/3a1e06fa7167d56831e52f7d ; S07 HOU12 https://cad.onshape.com/documents/929f285185cbfb2cdd5483a1/w/76cd4c714a4e07fd46328198/e/1ea0d449f603688028cb2566 ; S08 HOU13 https://cad.onshape.com/documents/929f285185cbfb2cdd5483a1/w/76cd4c714a4e07fd46328198/e/c8a3ddc8d72babc3045a7491 ; S09 HOU14/HOU15 https://cad.onshape.com/documents/929f285185cbfb2cdd5483a1/w/76cd4c714a4e07fd46328198/e/3505fe8e4178cfcb41a41618 . Feature Studio 6 working version WIP - Housing sheets 5-9 review features. All placements preliminary and not close-verified; check owning origins and orientation, especially HOU8/HOU9 and HOU14/HOU15. Complete Feature Studio 6 source has not yet been captured locally; housing_sheet4_review.fs reflects the earlier S04-only version. HOU10 owner was found and included.

2026-11-06: Corrected DRW-011 S09 review placements with separate review-only transforms: HOU14 X -183.1 mm, Y +31.2 mm; HOU15 X +183.1 mm, Y -31.2 mm. Top-view visual check shows both envelopes over their respective source views. Offsets are approximate presentation adjustments; independent dimension checks remain open. Owning geometry unchanged.

2026-11-07: Created WIP Jupiter/Mars source reviews in AK-70 using Feature Studio 1 and named WIP version. Reviews: Jupiter S05 https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/12b50a68e6a54e16e29db263 ; S06 https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/7381b732a9b511305816a689 ; S07 https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/fc29a46cb05881a346a10deb ; S08 small https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/f2e710886bb0b40d1ad5fb96 ; S08 pointer https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/11d8651c72fb550c9e4e5a21 ; S09 https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/90d201e8c86100a34c9edf73 ; Mars S04 https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/fe0faed8d157e0fc223701ae ; S05 https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/3fdfb9dea22c1b16d85bfd3d ; S06 https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/9b7b523818065721faf5c31a ; S07 https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/9417ab17c3e08c8d61ce2110 . Placements preliminary; close visual calibration and source tracking outstanding. JUP1 has two same-name owning tabs and was excluded pending reconciliation; no S04 overlay yet. Feature Studio source remains in Onshape, not captured locally. Source image scales differ across views; Jupiter S08 pointer uses a separate view. JUP11 conflict across Jupiter sheets remains unresolved.

2026-11-07: Created preliminary DRW-014 Mercury source reviews in AK-80 using Feature Studio 1 and named version WIP - Mercury source comparison features: S06 https://cad.onshape.com/documents/476abd06a91e47f0d8a0a229/w/8edbeae86e20b5157b1facbb/e/4861c3fc10b734e2250a4695 ; S07 https://cad.onshape.com/documents/476abd06a91e47f0d8a0a229/w/8edbeae86e20b5157b1facbb/e/38798c290194f42158fb4ed0 ; S08 https://cad.onshape.com/documents/476abd06a91e47f0d8a0a229/w/8edbeae86e20b5157b1facbb/e/3be278c4f662e1491719fd52 ; S09 https://cad.onshape.com/documents/476abd06a91e47f0d8a0a229/w/8edbeae86e20b5157b1facbb/e/c36822a45942fa180d146b78 ; S10 https://cad.onshape.com/documents/476abd06a91e47f0d8a0a229/w/8edbeae86e20b5157b1facbb/e/0337e17056b4bd4fbae0d05f . All 22 selected source parts appear in review part lists; S09 MER16 appears as Part 1. Placements are approximate and need close visual alignment and source scale checks; independent measurements and local FeatureScript capture remain pending. MER10/13 lever on S08 remains unresolved and was not added.

2026-11-07: Created preliminary Metonic DRW-015 reviews in AK-50: S05 MET1/MET3 https://cad.onshape.com/documents/59cf259ecdd63a35aae22c02/w/a2a4085ada037543127b7444/e/0cc2871f3141fcbbe62a638b and S06 N1-N5 https://cad.onshape.com/documents/59cf259ecdd63a35aae22c02/w/a2a4085ada037543127b7444/e/ab25661b7a442fc226644d4d . Feature Studio 1 and named version WIP - Metonic source comparison features; source retained in Onshape. Seven part instances verified in the review part lists. Review-only placements are provisional; close top-view alignment, individual view scale, and independent dimensional checks remain pending. MET2 not found among Metonic parts at review time; source sheet 5 labels the pointer and pin, with MET2 unresolved. No owning geometry was modified.

2026-11-08: Created WIP DRW-016 Moon source reviews in AK-40 from Feature Studio 7 and version WIP - Moon source comparisons. S06 MOO1/MOO2 https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/125d8585280e61843e22f9c7 ; S07 base/MOO6/spindle https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/6b1fbcaca291073df13a66b0 ; S08 MOO11/MOO12/MOO13/MA1 https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/20aa1dca2f17a799fb5399ef ; S09 dome/MOO8 https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/326c6b94bcddff8137c5fe9d ; S10 axle https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/32938c922d286500d9918234 . All 12 part entries visible. Placement and orientation are preliminary; check source-view scales, part origins, and axle side views. S06 source identity conflict and other Moon ID discrepancies remain unresolved. FeatureScript source retained in Onshape, not locally captured. Network reported poor connection during final operations; confirm persistence when returning.

2026-11-08: Created preliminary Olympiad DRW-018 S04 review in AK-60: https://cad.onshape.com/documents/3330ebe9c7cda52ce36e2e08/w/6c8fa23dc0ec316d3a25828b/e/96f8c8176d784324f6031630 . O1, O2, OLY1 visible in part list; linked feature in Feature Studio 3, version WIP - Olympiad sheet 4 comparison. Positions approximate, cylindrical parts presented over end views; close alignment and dimensional checks pending. Source script retained in Onshape. CP1 shared identity and oly1/oly2 discrepancy remain open.

2026-11-08: Created preliminary Saros DRW-019 reviews in AK-60: S04 SAR1/SAR2 https://cad.onshape.com/documents/3330ebe9c7cda52ce36e2e08/w/6c8fa23dc0ec316d3a25828b/e/58938b9b444709c9c7087a9b ; S05 G1/G2/G3 https://cad.onshape.com/documents/3330ebe9c7cda52ce36e2e08/w/6c8fa23dc0ec316d3a25828b/e/5b6fe8bccfc1e118abbea1a0 . All five part entries verified; Feature Studio 4 and named version WIP - Saros source comparisons. Positions approximate, shafts shown over end views, and source scale/close alignment and independent measurements pending. Script remains in Onshape.


2026-11-08: Created DRW-020 Saturn source reviews in AK-70 from Feature Studio 2 (52825dc211e0fa0a33601338), named version "WIP - Saturn source comparison features". Source captured locally in onshape/features/saturn_sheet_reviews.fs. Review links:
- S04: https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/608c17a9aabd0a9c04e7fd48 (6 parts)
- S05: https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/4ad36abff1266145e433c649 (4 parts; SAT12 owner absent)
- S06: https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/95a29013906b50e5aed2e71c (6 parts)
- S07 small parts: https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/83e188741200cfd0b5fc0f32 (6 parts)
- S07 pointer: https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/591e7f5321c6a321864a4a06 (1 part; full page width 420 mm for pointer view versus 210 mm for small-part views)
- S08: https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/cb2ad5827667928ff56125cf (2 parts)
All 25 available owner instances verified by review part counts. S08 owning SAT6 studio produces a part named SAT5; this naming mismatch remains unresolved. Pointer SAT18 appears as Part 1. Review-only offsets estimated from raster centers, source geometry unchanged. Independent measurements, labels, native dimensioned drawings, and folder organization remain pending. Uploads experienced long stalls. Next user build table: DRW-021 Sun in AK-30; SUN5 omitted pending dial dimensions, SUN13/SUN17 fitting-length notes unresolved.


2026-11-08: Created four preliminary DRW-021 Sun source reviews in AK-30 using Feature Studio 2 (ff26ff7c10efa79bad0023da) and named version WIP - Sun source comparison features. FeatureScript captured in onshape/features/sun_sheet_reviews.fs.
- S04: https://cad.onshape.com/documents/4493fa6153af4c4cfcfa797b/w/63073cc4b1939c5a86352c90/e/ede57b21f81f7a266ac3ea23 (SUN1-SUN4; 4 parts)
- S05: https://cad.onshape.com/documents/4493fa6153af4c4cfcfa797b/w/63073cc4b1939c5a86352c90/e/471e508882df28acbe58e879 (SUN6-SUN10; 5 parts)
- S06: https://cad.onshape.com/documents/4493fa6153af4c4cfcfa797b/w/63073cc4b1939c5a86352c90/e/71b5c7ac80a51835919afe05 (SUN11-SUN15; 5 parts)
- S08: https://cad.onshape.com/documents/4493fa6153af4c4cfcfa797b/w/63073cc4b1939c5a86352c90/e/7c97b429a87c8db0833660b3 (SUN16 and SUN19 candidate for SUN17; 2 parts)
All 16 selected owner instances verified in live part lists. SUN19 owner fdca2e921de52a19a8b2a75a has Extrude 1 depth 54.8 mm, matching the requested SUN17 length. Identity remains a candidate: no owning rename or automatic merge. Owner edit dialogs canceled without changes. SUN5 intentionally absent pending dial diameter calibration. Sheet 5 page width 420 mm; sheets 4/6/8 page width 210 mm. Review-only positions estimated from raster view centers. Top-view overview checks completed for S04-S06; independent measurements, detailed close alignment, labels, folder organization, and native dimensioned drawings remain pending. No owning geometry changed. Next build table supplied: DRW-022 Superior Planet Plate SP1-SP10 in AK-70; SP1 outside diameter and SP9 height estimated, SP8 overall/fitted length discrepancy retained.


2026-11-08: Created four DRW-022 Superior Planet Plate preliminary source reviews in AK-70 with Feature Studio 3 (a5e703b29fb8b4ee9cdd31bd), named version WIP - Superior Planet Plate source comparisons. FeatureScript captured in onshape/features/superior_planet_plate_sheet_reviews.fs.
- S05 small parts SP1/SP6/SP7 (3): https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/357ad6ff0654061a20a48c17
- S05 SP5 plate (1): https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/857f34000549bf3ecd52fc3d
- S06 SP2/SP8/SP9/SP10 (4): https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/813e509a4f7879616917079f
- S07 SP3/SP4 (2): https://cad.onshape.com/documents/d1211be2de197ea59f74b743/w/775ba28dc378ac1df3864ce6/e/612b6aa07a5d81af14f3fce0
All ten owning instances verified by part lists and top-view overview screenshots. SP1 owner produces a part named SP2; naming discrepancy left unresolved. S05 small parts and S06 use 210 mm page width, S05 plate and S07 use 420 mm page width; owning geometry not scaled or changed. Review-only placements approximate raster centers. Independent measured dimensions, labels, folder organization and native dimensioned drawings remain pending. SP1 outside diameter, SP9 bounding height and SP8 overall/fitted length remain provisional. Next user build table: DRW-023 Venus in AK-90, 24 named candidates VEN1-VEN25 excluding unresolved VEN11 (mentioned in S06 title but absent from BOM); CP parts reused. Estimates explicitly flagged for VEN8 X/Y, VEN15 Y, VEN17 thickness, VEN19 thickness and symmetric span. VEN12 34.3 versus Fitted 38.7 unresolved.


2026-11-08: Created six preliminary DRW-023 Venus source reviews in AK-90 Source Reviews folder, using Feature Studio 1 (508a22e61e64349bba0f9e6d) and named version WIP - Venus source comparisons. FeatureScript captured in onshape/features/venus_sheet_reviews.fs.
- S04 VEN1/VEN2/VEN5/VEN6 (4): https://cad.onshape.com/documents/69dc842bb45aff61a4d4847e/w/82b1b4b249fd02adcb324d6a/e/60e934ef1e335aef17992c5f
- S05 VEN3/VEN7/VEN8 (3): https://cad.onshape.com/documents/69dc842bb45aff61a4d4847e/w/82b1b4b249fd02adcb324d6a/e/2294e5f28816ca7cf01ed792
- S06 VEN4/VEN9/VEN10 (3): https://cad.onshape.com/documents/69dc842bb45aff61a4d4847e/w/82b1b4b249fd02adcb324d6a/e/d05fd749e3f87cd87f3fa381
- S07 VEN15/VEN16/VEN17/VEN18 (4): https://cad.onshape.com/documents/69dc842bb45aff61a4d4847e/w/82b1b4b249fd02adcb324d6a/e/73acb2a344b8944485e86d58
- S08 VEN19-VEN25 (7): https://cad.onshape.com/documents/69dc842bb45aff61a4d4847e/w/82b1b4b249fd02adcb324d6a/e/c3822203ff4bd255a5357ebb
- S09 VEN12/VEN13/VEN14 (3): https://cad.onshape.com/documents/69dc842bb45aff61a4d4847e/w/82b1b4b249fd02adcb324d6a/e/7068867313c60060488a6caf
All 24 selected instances verified in live part lists; top-view overview screenshots saved for all six sheets. Pages scaled to 210 mm width using 2:1 detail views. Raster-centered offsets are approximate; independent measurements and close alignment remain pending. Owning geometry unchanged. VEN11 remains unresolved; shared CP parts not duplicated in this batch. Native dimensioned drawings and flush ID labels pending.
Next table fills previously known gaps only: SAT12 cylinder diameter 6 x overall 10.3 mm in AK-70, and SUN5 ring estimated OD82.5/ID75.5 x dimensioned 1 mm thickness in AK-30. Check absence before creating. SUN5 diameters estimated from S05 raster proportions calibrated against SUN6 39.5 mm station distance, not explicit source dimensions. No further numbered family follows DRW-023; full live inventory reconciliation is needed before issuing a broader gap batch. Historical progress.json counts are stale and must not be reported as current physical-part coverage.


2026-11-08: Added user-created SAT12 and SUN5 to existing sheet 5 reviews. SAT12 owner f966e8113905ed3230ab3dd4 imported at microversion 561502bdb0222596bafdd121; Saturn S05 review now has 5 instances at existing URL 4ad36abff1266145e433c649. SUN5 owner e5e699ddf0b7296ba69effb9 imported at microversion fae60b73dbe3cc36a69e7543; Sun S05 review now has 6 instances at existing URL 471e508882df28acbe58e879. Updated local saturn_sheet_reviews.fs and sun_sheet_reviews.fs to match the edited live sources. Named WIP checkpoints requested for each addition. Top-view overview screenshots show the added bodies over their source views; independent measurements remain pending. SUN5 diameter estimates remain unverified source interpretations. No owning geometry changed.
Saturn S05 existing owner/part-name discrepancies newly noticed: review list has two SAT10 names and two SAT14 S05 names. In import order this suggests SAT11 owner displays SAT10, and SAT13 S05 owner displays SAT14 S05. Review also lacks an obvious SAT11 box envelope in overview. Inspect owning geometry and identity before correcting; no automatic rename or merge performed.
Next requested build batch: one drawing-qualified missing lever, DRW-014 S08 mer10 callout / mer13 face-text conflict. Live AK-80 Parts folder has MER13 but that owner was visually checked as a tube, not the S08 lever; no MER10 owner found. Create PS - MER10 S08 - Provisional lever envelope, part MER10 S08 - ID unresolved, centered box X8 x Y19.5 x Z1 mm. Overall Y derived from 14 mm between centers + R1.5 + R4. Omit holes and projecting pin. Preserve unresolved source identity. Jupiter BOM jup6/jup12 were not found in current AK-70 owner names, but no unambiguous corresponding dimensioned details found; do not invent dimensions. Full inventory reconciliation remains outstanding.


2026-11-10: User is cleaning up names: owning Part Studio tabs and parts now use the source ID alone (e.g. MAR10), retaining drawing/sheet qualifiers for conflicting IDs. Reviewed AK-30 live after user reported SUN1-SUN19 available. Parts/DRW-021-Sun currently lists SUN1-SUN16 and SUN19 (17 owners); SUN17/SUN18 tabs not present in that folder. Existing source reviews confirmed live: S04 SUN1-SUN4 (4); S05 SUN5-SUN10 (6); S06 SUN11-SUN15 (5); S08 SUN16/SUN19 (2). No missing available owner required insertion. SUN19 remains provisionally placed over source SUN17; S08 original drawing names SUN16 and SUN17. No owner rename, merge, or geometry changes performed. Review tabs currently reside in Assemblies, not Source Reviews. Existing review placements and independent dimension checks remain provisional.


2026-11-10: Created four DRW-017 Node source reviews in AK-40 Source Reviews folder using Feature Studio 8 (9789fd6dd86ec77648cb1d09). Source captured in onshape/features/node_sheet_reviews.fs. Linked owning parts preserved; no geometry changes. S04 NOD1/NOD2/NOD3/NOD6/NOD7 (5): https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/91adf8a231da38755f89943f ; S05 NOD10/NOD11 rings (2): https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/ea4cf4e94283c6623f46372b ; S05 NOD9 pointer (1): https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/666c4cf9c38d4d0e6c6cf05d ; S06 NOD4/NOD5 (2): https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/e67f4ea59bd82a8f3adf3874. All ten instances visibly generated; top-view overview inspections completed. S04/S06 and S05 rings page width210 mm calibrated to diameter callouts; S05 pointer page width420 mm calibrated to 67+68 mm span. Offsets approximate raster centers; independent measurements, close alignment, labels and native dimensioned drawings pending. NOD8 owner absent from Node folder, not fabricated. WIP feature version created and final WIP - Node sheets 4-6 envelope comparisons checkpoint requested. New Feature Studio and PNG imports currently in Parts/DRW-017-Node and may be reorganized later.


2026-11-11: Began native static assembly pass. DRW-001 S05 A1 pilot is ready for review: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/123749fd104070ba0ec177c1 ; assembled hover: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/fc718e70fc5546a56a14ca08. One A1 and one provisional A3, with explicit origin references and editable 2 mm fastened offset. A4 on the subassembly illustration conflicts with its rectangular part detail; A3 matches the pictured cylinder. The overlap represents the omitted key and bore, not verified fit. Saved WIP - A1 envelope static review. See onshape/assemblies/register.csv and a1_subassembly.json for placements and follow-up. Next detail-sheet batch is the A8 subassembly on DRW-001 S06, with A8 pin quantity and rivet callouts to reconcile before building.


DRW-001 S06 A8 static subassembly saved in AK-10: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/33e5f010354a295fd291475b . Assembled hover: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/d804f85f4b43c9d6dc7a447d . Saved WIP - A8 envelope static review. Sheet 2 BOM and exploded view show one A8 through-pin. Sheet 6 lists two and its rivet leaders conflict with the detailed A9 shaft and A10 disc. One pin modeled provisionally. Full shaft envelope conceals the pin. See onshape/assemblies/a8_subassembly.json for the placement recipe. Next, reconcile the A6 sleeve and nested subassembly placement for DRW-001 S07.


2026-11-12: Created DRW-002 S06 B2 static assembly https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/ad2fa97e4076a9e043cea18f and review assembly https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/fdc7f61c36395cf83eb2a336. One B2 and four B4 instances, pin centers at 10 mm radial offsets. B4 quantity conflicts between illustration/detail (four) and rivet note (two). Axial placement provisional. Review uses existing b_page06 decal board and linked assembly, positioned over the illustration. Board and isometric illustration differ in displayed scale. WIP version saved.

2026-11-12: Corrected B2 review scale using a separate [board copy](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/7403f51042f20089f8c711ae): 210 x 148.5 mm with a 210 mm decal, consistent with the sheet's 2:1 scale. Replaced the board instance and adjusted the review mate offsets to -189.5, -42.5, -10 mm. Original board and owning B2 geometry are unchanged. The face-on envelope and isometric illustration have different projections; alignment is approximate and does not verify the assembly dimensions.

2026-11-12: Started [DRW-002 S08 B7 assembly](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/172fe61065d188654052b8da). Inserted B7 x1, B8 x2, B9 x2 and fixed B7. Two origin mate connectors were added. No fastened mates were successfully completed: the four small instances remain unpositioned and overlap the solid B7 envelope. Assembly is in Source Reviews temporarily; move to Assemblies when continuing. No assembly comparison or named version has been created. B7 is a simplified solid cylinder, so source pin interfaces are not visible in its geometry; placement requires provisional references informed by the source drawing.

2026-11-12: Started [DRW-002 S09 B11 plate assembly](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/4b84ec513b153d20829636d8) in Source Reviews temporarily. Inserted B11 x1, B12 x2, B13/B14/B15/B16 x1 each. B11 is fixed; B12 instances have provisional fastened origin mates with X offsets -4 and +4 mm and Y offset -8 mm; verify their positions and axial engagement against drawing and actual part origins. B13-B16 are unpositioned and overlap. No review assembly or named version yet. Sheet calls the plate B12 and the assembly b9 despite the detailed plate being B11; a note mentions B17 whereas sheet 10 defines B17 as a spacer. These conflicts remain unresolved and B17 was not inserted.

2026-11-12: User confirmed the Sheet 9 assembly illustration mislabels the B11 plate as B12, and that B14 and B16 lie flat along the plate. Added provisional 90-degree fastened mates for B14 and B16 in the B11 assembly. Their positions remain approximate; B13 and B15 remain unpositioned and the solid plate envelope omits the slot. The B17 callout remains unresolved. No source comparison has yet been made.

2026-11-12: User adjusted the B11 assembly and identified the intended relationship as B16 riveting B15 to B11. The drawing's assembly labels and depicted attachment are inconsistent; this interpretation and attachment require review when B11 is modeled in detail, including its slot and attachment features. Preserve the user's current placements, and do not treat the attachment or fit as validated. The earlier statement that B15 was unpositioned predates the user's adjustment. No source comparison has yet been recorded.

2026-11-12: Started [DRW-004 S09 C1/C2 subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/2c2598c31db5c986d738bf4b) in AK-40 Source Reviews temporarily. C1 x1 fixed, C2 x1, C3 x2 and C4 x1 inserted; two origin connectors exist, but no mates or validated placements. Parts overlap at insertion positions; source comparison not created. C5, C6 and CP-F3 belong to the larger assembly shown on the same sheet, not this initial riveted subassembly. An empty mistaken AK-20 tab was renamed EMPTY - C1 C2 draft - use AK-40; it contains no instances.

2026-11-12: Added [Sheet 9 comparison board](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/1ea27f814015785cad4ae663) with the existing ip_page9.png as a 210 mm wide decal on a 210 x 148.5 mm board (sheet title block 2:1). [Review assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/f00d33dd05f524b6839147ba) contains the fixed board and linked C1/C2 subassembly. A provisional review mate targets the illustration, but the unconstrained source subassembly components remain at the sheet corner: overlay alignment is incomplete. The source assembly geometry and placements were not changed. Isometric illustrations require independent scale verification.

2026-12-10: Rechecked the Sheet 9 review after fastening C2, both C3 rivets and C4 to C1. The linked stack sits over the center of the upper-right c1/c2 subassembly illustration. The existing review mate places it there. Top and transparent views were checked visually. The illustration is enlarged and oblique; its silhouette does not provide a dimensional check.

2026-11-13: Created [DRW-004 S10 D1 subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/9479bab4743c1528335c36f5) in AK-40 Source Reviews temporarily: D1 x1 fixed and D3 x1, with an origin-based fastened mate named provisional - D1 to D3 and a 6 mm Z mate offset. The axial position is estimated from the source illustration and must be checked against detailed D3 and D1 bores; the solid envelopes overlap. The source calls for a tight friction fit, which is not validated. Existing individual-part Sheet 10 comparison is available at f66d5bcb55aca8e25e68a96f; an assembled hover review remains outstanding. No named accepted version.

2026-11-24: Built the [D1/D3 assembled comparison](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/5fe507ade68941a6fb9e30d8)
in AK-40 Source Reviews. The [1 mm source board](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/c91c831577d4c28d28786ff3)
uses the full `ip_page10.png` as a 210 mm wide decal. The D2 edge view spans about 56.3 mm
on the raster at this scale against the dimensioned 56.2 mm diameter (R28.1). The comparison
uses the fixed board and one linked D1 subassembly instance. The review-only Fastened mate
`D1 hover over Sheet 10` connects the board face center and the existing D1 connector.
Its dialog offsets are X 80.9 mm, Y 28 mm and Z 40.3 mm with a 73 degree X rotation.
The D1 connector sits about 15 mm above the board in the review. Top and edge-on checks
showed approximate registration with the assembled illustration and a positive gap.
The working assembly retains its 6 mm internal mate. Sheet 10 shows D1 beneath the D3 head
and calls for a tight friction fit. The assembled axial offset and the fit remain unverified.
The individual-part comparison remains available. The grouped native drawing and independent
CAD dimension checks are the next Sheet 10 work.

2026-11-24: Renamed the same tab [REV - DRW-004 S10 - Source comparison](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/5fe507ade68941a6fb9e30d8)
and inserted the owning D1-D6 parts as six individual instances. Each detail has a Fastened
mate from its instance origin to the shared decal origin at the page's upper-left corner.
The XY positions come from the plan-view centers in `onshape/features/d1_sheet_review.fs`,
with Y running down the page as negative. The editable Z offset is 8 mm above the decal for
each detail. Top and edge-on views confirmed alignment and separation from the board.
The original linked D1/D3 assembled comparison remains over its illustration. The former
individual-part review is retained as a Part Studio reference. The grouped native drawing,
independent CAD dimension checks and D2 subassembly are still pending.

### DRW-004 Sheet 10 native drawing check

2026-11-24: Created the [D1-D6 envelope drawing](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/594c27808f317b43d02267a7)
in AK-40 Native Drawings. The ISO A3 sheet has linked front and top views from the six owning parts
and 14 associative dimensions. I read the values below from the saved Onshape drawing and compared
them with the dimension callouts on source Sheet 10.

| Part | Source dimensions (mm) | Onshape drawing dimensions (mm) |
| --- | --- | --- |
| D1 | Outside diameter 11.7 from R5.85, thickness 2 | Outside diameter 11.7, thickness 2 |
| D2 | Outside diameter 56.2 from R28.1, thickness 1 | Outside diameter 56.2, thickness 1 |
| D3 | Head diameter 9, overall length 9.5 | Envelope diameter 9, overall length 9.5 |
| D4 | Outside diameter 12, bore 5, thickness 0.1 | Outside diameter 12, bore 5, thickness 0.1 |
| D5 | Outside diameter 9, bore 6, thickness 0.1 | Outside diameter 9, bore 5, thickness 0.1 |
| D6 | Outside diameter 20, overall height 6 | Outside diameter 20, overall height 6 |

The initial CAD review found a 1 mm discrepancy in D5's bore, as recorded above.
D1/D2 teeth and bore details and D3/D6 profiles remain pending.

### DRW-004 Sheet 10 D2 subassembly

2026-11-24: Built the [D2 working subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/96871698f097fc5bb6ae979f)
from one D2 gear and one D6 axle. Sheet 2 identifies D6 as the D2 axle. The editable
Fastened mate aligns their axes and places the base of the 1 mm D2 gear 5 mm above the
fixed D6 base, using D6's 6 mm overall height and the 1 mm pilot height as the basis
for a provisional shoulder position. The envelope solids overlap until the D2 bore
and the D6 profile are detailed. The fit remains unverified.

The existing [Sheet 10 review](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/5fe507ade68941a6fb9e30d8)
links the subassembly as a unit. The [assembly-scale source board](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/f1e5ebe4c75374dddd3a3773)
is 420 × 297 × 1 mm and uses the same full-page decal. Its Fastened mate holds
it 230 mm to the right of the detail board origin. At this decal width the D2
assembly illustration spans about 56.5 mm across its major axis, close to the
source gear diameter of 56.2 mm. The separate review mate places the D6 datum at
X 357.2 mm, Y −147.4 mm, Z 28 mm relative to the new decal origin, with 40° about
X. Top and edge-on views showed close silhouette registration and positive
clearance.

### DRW-004 Sheet 10 combined D1/D2 assembly

2026-11-25: The [combined working assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/52f2b59dc9f2994971d4b2cf)
reuses the D1/D3 and D2/D6 subassemblies and adds D5 and the shared CP-F2
envelope. Sheet 10 calls the retainer `cp16`. The Sheet 2 exploded view
labels the retainer above D2 `cp-f2`, and DRW-005 Sheet 3 gives the CP-F2
fork profile. This supports the provisional identification. The
[versioned CP-F2 envelope](https://cad.onshape.com/documents/03ea55f86c49b28793056507/v/cdeda53b8169e3a5df6de207/e/adc50e9fb2629bef80f62a48)
is a 1 mm rectangular proxy. The fork slot, the retainer seat and D4's
place in the stack still need review.

The D2 stack defines the assembly axis. Relative to its base, the D1
subassembly is flipped 180° about X with a 1.4 mm Z offset and the D5
washer sits at Z 1.4 mm. The legacy stack and Sheet 2 exploded order
inform these estimates. The CP-F2 envelope sits on the simplified
D2/D6 face at Z 6 mm with X −1.5 mm and 90° about Z. At this checkpoint,
D5's bore measured 5 mm versus 6 mm on Sheet 10. Simplified volumes
overlap and the fits remain unverified.

The combined stack appears as one linked instance over the lower-right
illustration on the existing 420 × 297 × 1 mm decal board. The raster
ellipse spans about 56.65 mm along its major axis at this scale, close
to the dimensioned Ø56.2 mm. The board connector is at X 340.1 mm,
Y −219.95 mm and Z 30 mm from the board's upper-left base origin, with
−18.1° about Z. The review-only Fastened mate adds 44° about X.
The top view showed close silhouette alignment and the edge-on view
showed a positive board gap. The
[provisional Onshape checkpoint](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/v/ccce2f7067cfa14dec549407/e/5fe507ade68941a6fb9e30d8)
preserves the review and its shared CP-F2 reference.

### DRW-004 Sheet 10 D5 bore correction

2026-11-25: Changed the inner-circle constraint in the
[owning D5 sketch](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/2e957d30a6a9ecf7ef3db4af)
from Ø5 to the source Ø6. Updated the
[native drawing](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/594c27808f317b43d02267a7)
and verified its associative D5 dimensions of Ø6 bore, Ø9 outside
diameter and 0.1 mm thickness. All 14 checked envelope dimensions
now agree with Sheet 10. Removed the discrepancy note from the drawing.

Onshape Measure reported Ø6.000 mm on the D5 bore edge in both the
combined working assembly and the Sheet 10 review assembly. The
working and review mates remained in place. D4 placement and the
detailed axial fit still need review.

### DRW-004 Sheet 10 D4 placement and D2 bore

2026-11-25: The Sheet 2 parts list names one D4 as the first D1 gear
washer. Its exploded illustration identifies D5 between D1 and the
internal plate and shows no D4 leader. Sheet 10 gives D4's Ø12 outside
diameter, Ø5 bore and 0.1 mm thickness. The assembly illustrations on
Sheet 10 and the photos in the manual (Rev 1.1, pp. 54, 58 and 187)
do not establish an axial seat for D4. D4 remains available as an
individual part in the Sheet 10 review. Its occurrence in the working
stack is pending a source-supported placement.

Added a concentric Ø17 through bore to the
[owning D2 model](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/6517b6fa227cf7075090bc1c)
using the explicit Sheet 10 callout. The bore sketch and cut are
separate features and the Ø56.2 outside diameter and 1 mm thickness
remain in the [native drawing](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/594c27808f317b43d02267a7).
The drawing now has an associative Ø17 callout. Onshape Measure
reported Ø17.000 mm in the owning model, D2/D6 working subassembly
and individual D2 instance in the Sheet 10 review.

### DRW-004 Sheet 10 D6 stepped axle and D2 seating

2026-11-25: Added a concentric pilot, lower boss and upper recess to the
[owning D6 model](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/65c163da26dbff69c89962d6).
The overall height is 6 mm. The Ø17 pilot is 1 mm tall, the Ø20 flange
is 2.7 mm thick, and the Ø6.9 lower boss is 2.3 mm tall by subtraction
from the overall height. Read the partial 2.2 mm callout as the depth
of the Ø14 upper recess. Used the 2.7 mm flange callout for the nominal
model. The separate “Fitted 3.2” note, keyed opening and R0.5 fillet
remain open for the detailed fit pass. The regenerated
[native drawing](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/594c27808f317b43d02267a7)
shows the stepped side view, Ø17 pilot and Ø14 recess.

Onshape Measure reported Ø17.000 mm on the D6 pilot. In the
[D2/D6 working subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/96871698f097fc5bb6ae979f),
the existing coaxial Fastened mate seats the 1 mm D2 against the D6
flange at Z = 5 mm. The two nominal diameters give zero diametral
clearance. Onshape interference detection reported no interferences
for the two-part assembly. The updated individual D6 and linked stacks
were observed above the existing boards in the
[Sheet 10 review](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/5fe507ade68941a6fb9e30d8).
D2/D6 manufacturing tolerances, D1/D3 detailed fit and the combined
stack’s washer and retainer seating remain open.

### DRW-004 Sheet 14 E3/E4 assembly started

2026-11-26: Created [E3/E4 working assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/55defd1412e1763fdc450c56) in AK-40. E3 and the existing E4 are coaxial, with E3 fixed and an editable provisional origin mate using -1.6 mm Z offset. The offset uses the provisional 1.6 mm E3 thickness, not a verified assembly dimension. The E4 owner is a full disc associated with the Sheet 12 cut-pattern outline, not the annular R50.19 gear shown on Sheet 13; its identity and geometry require reconciliation. Sheet 14 calls out e7 x4 in the part detail but labels four rivets e12; the Sheet 2 BOM calls e7 the e3/e4 pins and e12 a washer. No E7 Part Studio matched a current-document search, so no pin instances were inserted. The central hardware and other placements also remain unresolved.

A duplicated [board draft](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/98e18d001ad5e2ffce132264) is named WIP - S14 board - S10 image still present. Editing its copied decal produced Onshape's message that the workspace feature library must be updated before Decal can be used; the board still displays Sheet 10 and must not be used as Sheet 14 evidence. No Sheet 14 review assembly, calibration, named accepted version or mechanical validation was completed.

2026-11-26 continuation: Created [E7](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/4bb43be0ae6f1181605e98cc) as a simple diameter 5 mm by 4.8 mm cylinder, using the Sheet 14 overall dimensions. The diameter 3 mm stem and rounded head remain to be detailed. The 1.10 mm and 3.20 mm axial callouts do not sum to the stated 4.8 mm overall, so their interpretation remains open. Four E7 instances were inserted into the working assembly; they are unconstrained and have not been positioned at the four holes. Sheet 13 shows a 65.1 mm vertical hole spacing; reconcile the full hole pattern and the E4 owner before claiming correct placement. The E7 studio was created in Source Reviews and still needs moving to Parts. The Sheet 14 source board and comparison remain pending.

Continuation: Added four named provisional Fastened mates from the E3 origin to the E7 instance origins, with X and Y offsets at the four combinations of ±32.55 mm and Z offset 1.6 mm. The 65.1 mm spacing is explicit in the Sheet 13 vertical view; the horizontal spacing and symmetry are inferred from the illustration, and axial seating is an estimate. The top view shows four separated instances, but their fit against the incorrect full-disc E4 envelope and detailed holes has not been verified. Resolve the E4 identity and the E7 axial dimensions before treating this assembly as accurate.

Next continuation: The user imported ip_page14.png. Replaced the old decal on the [Sheet 14 board](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/98e18d001ad5e2ffce132264) and renamed both the board and its studio. Created [Sheet 14 review assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/d35e364831032223e7342bc7), inserted the fixed board and linked E3/E4 working assembly. A review Fastened mate failed to retain its second reference and is suppressed; the linked assembly is not yet positioned or calibrated. The board's 210 mm decal width is inherited and is not a calibration of the isometric illustration. Complete the review mate and verify hover and alignment before describing the comparison as complete.

Further continuation: Added `REVIEW ONLY - E3 E4 hover`, a Fastened mate between the board and subassembly origin connectors, with mate offsets X -101 mm, Y 106 mm, Z -20 mm and rotation 35 degrees about X. A front view showed positive board clearance; top view showed an approximate overlay over the assembly illustration. The illustration is isometric and its size and angle are not calibrated against source dimensions; the silhouettes do not match exactly. The earlier failed `Fastened 1` remains suppressed. This comparison does not resolve E4 geometry, pin seating or mechanical fit.

### DRW-004 Sheet 16 E1 subassembly

Created [E1 subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/cc33673383f26f9378e0f39c) from the existing E1 and E8 envelopes, following the Sheet 16 `press fit e1 to e8` callout. E8 is fixed and the origin-based static Fastened mate uses a -2 mm Z offset as a provisional seat. E8's simplified cylinder lacks its source shoulder and E1 is filled, so the envelopes overlap and the fit is not verified. Created a [Sheet 16 source board](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/fecba7a4dd692f2b40c53c91) using ip_page16.png and a [source review assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/574f673d27f013df25bcaccf). The fixed board and linked E1 subassembly are joined by a review-only mate (X -30 mm; Y 160 mm; Z -15 mm; 35 degrees about X). Top view shows an approximate placement over the E1 illustration and a front view shows board clearance. Isometric scale and detailed alignment are unverified. The assembly was created in Source Reviews and should be organized under Assemblies; no accepted version has been created. Other Sheet 16 subassemblies remain pending.

### DRW-004 Sheet 16 E2 subassembly

Created [E2 subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/a9142f01ae6a353de278dfbd) from E2 and E9 per the `press fit e2 to e9` callout. E9 is fixed and E2 is coaxially fastened with a provisional -0.7 mm Z mate offset, using the E9 drawing's 0.7 mm thickness as a simple seating assumption. Detailed press fit and interfaces remain unverified. The linked assembly appears over its illustration on the existing Sheet 16 source review; its review-only mate uses X -143 mm; Y 145 mm; Z -15 mm and 35 degrees about X. Front view showed board clearance; the isometric overlay is approximate and uncalibrated. The working tab is currently in Source Reviews and needs organizing under Assemblies. The E1/E6 and E2/E5 assemblies and any associated hardware remain pending.

### DRW-004 Sheet 16 E1/E6 stack and E9 conflict

Created [E1/E6 rough stack](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/4e0841ba09c6847597c7effc) using the linked E1/E8 subassembly and one E6 envelope. The provisional Fastened mate places E6 using -9.6 mm Z offset, an approximation informed by Sheet 11's 6 mm section spacing and the existing E1 seat; interfaces and actual washer stack remain unresolved. The E6 envelope overlaps the solid E8 shaft. The combined linked instance hovers over the E1/E6 illustration on the Sheet 16 review with review-only X -80 mm; Y 145 mm; Z -15 mm and 35 degrees about X. A front view showed board clearance; the isometric image is not calibrated.

Sheet 16 labels E9 in the E1/E6 illustration but also says `press fit e2 to e9`; Sheet 2's BOM calls E9 the E1 gear guard and E11 the E2 gear guard. The prior E2/E9 subassembly follows the Sheet 16 note but is therefore an unresolved interpretation, not a confirmed E9 allocation. Avoid counting E9 twice when assembling the mechanism. Sheet 2 lists two E13 E6 washers; their seats and Sheet 16's cp13 fork callout remain to be resolved. The combined stack currently omits those components and the E9 guard pending reconciliation. No accepted named version was created.

### DRW-004 Sheet 18 K1 subassembly

### DRW-004 Sheet 18 E3/K2 preliminary stack

Continuation: Inserted one existing K7 axle envelope in the working assembly and mated its instance-origin connector to the K2 subassembly origin using `provisional - K7 to K2` with zero offset. This places the axle on the provisional K2 axis; its axial seat and interface are not verified and may be obscured by the filled discs. The existing linked Sheet 18 review reflects the working assembly. K8 through K11 and the retainer remain pending.

Continuation: Inserted the linked K1/K3 subassembly once into the E3/K2 working assembly and added `provisional - K1 to K2`, an origin-based Fastened mate with zero lateral offset and -1.5 mm axial offset. These are static placeholder assumptions; actual axis eccentricity, pin-slot phase, axial ordering and clearances remain to be established from the source. The linked instance updates the existing Sheet 18 review; K1 may be concealed by the solid simplified discs, so inspect or temporarily hide them to assess placement. K7 through K11 and the retainer remain absent; no motion is claimed.

Continuation: Fixed the nested E3 instance in the E3/K2 parent assembly. The carrier now follows the review mate; top view shows its center approximately over the assembly illustration and front view shows separation above the board. The full-size envelope appears larger than the uncalibrated isometric illustration. The internal K2 placement remains estimated and the stack incomplete; this does not verify dimensions or fit.

Started [E3/K2 provisional assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/7805cc6f9ac03e3285394da2) with linked E3/E4 and K2 child assemblies. An origin-based Fastened mate has Y -27 mm and Z -3 mm: the radial offset is a rough estimate from Sheet 12's orthographic view and the axial offset is assumed. Both require confirmation against actual connector locations. K1/K3, K7 through K11 and the retainer are not yet included; K4/K5 identities and E4 geometry remain unresolved. Added the linked preliminary stack to the [Sheet 18 review](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/50576b7491afa1df78816013) with a review mate entered as X -112 mm, Y 140 mm, Z -45 mm and 35 degrees about X. The carrier was not clearly aligned in the resulting view: verify that mate, registration and board clearance before calling the comparison complete. The working tab is in Source Reviews and should be moved to Assemblies; no accepted named version exists.

The next [K2 placeholder assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/737e13356d3223f790e7c320) contains only the fixed K2 envelope. Sheet 18 says to rivet K4 and K5 to K2 but supplies no K4 or K5 details there; neither has been substituted or assumed. The linked placeholder was added to the Sheet 18 review with approximate review offsets X -66 mm; Y 150 mm; Z -15 mm and 35 degrees about X. The isometric illustration is uncalibrated and board clearance has not been checked. Resolve hardware identities and locations before treating this as a complete subassembly. Move the working tab to Assemblies; no accepted version was created.

Created the [K1 subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/af4f3992c9c27c1c7d160540) from K1 and K3. K1 is fixed; the provisional Fastened mate places the K3 pin 6.7 mm from its axis, as dimensioned on Sheet 18. The -1 mm axial offset and angular phase are provisional; the disc has no detailed teeth or hole, and fit is unverified.

Created the [Sheet 18 source board](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/7956dd836a30940ed54ffabb) and [source review](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/50576b7491afa1df78816013), with the linked assembly positioned using a review mate at X -22 mm; Y 150 mm; Z -15 mm and 35 degrees about X. Top view shows approximate placement over the K1 illustration; the isometric view is uncalibrated and board clearance still needs verification. Move the working assembly tab from Source Reviews to Assemblies. No accepted named version was created.

### DRW-004 Sheet 16 E2/E5 rough stack

Created [E2/E5 rough assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/362c0d23cc9c14e0024b50e4), reusing the provisional E2/E9 subassembly and adding E5, E10 and E11. Three named provisional Fastened mates use Z offsets -8.3 mm for E5 and -2.3 mm for E10 and E11 relative to the E2 subassembly origin; these are rough estimates and overlapping envelopes do not demonstrate seating or fit. E12 washer remains pending. E9's conflicting allocation remains unresolved and must not be counted twice. Added the linked stack to the existing Sheet 16 review with a review-only mate at X -172 mm; Y 145 mm; Z -15 mm and 35 degrees about X. Top view indicates approximate placement over the E2/E5 illustration; no dimensional calibration or reliable detailed silhouette comparison was performed. Check positive board clearance and placement after the provisional internal interfaces are corrected. The working assembly tab was created in Source Reviews and needs moving to Assemblies. No accepted version has been created.

Sheet 18 continuation: Added one K8 lower washer to the E3/K2 assembly using the origin-based Fastened mate `provisional - K8 below K1`. X and Y are zero. Mate Z is +0.5 mm for the provisional lower seat, based on the Sheet 18 K8 thickness. Confirmed the K8 occurrence propagated to the linked review and checked board separation from Front. The thin washer seat remains obscured by the rough geometry. K9 through K11 and the retainer are pending.

Sheet 18 continuation: Added one K9 upper washer with the Fastened mate `provisional - K9 above K1`. The origin-based mate uses zero lateral offset and Z -1 mm, taking the Sheet 18 K1 thickness as the provisional seating reference. Confirmed the K9 occurrence in the linked Sheet 18 review and observed clearance above the source board from Front. K9 is still a simple ring, so its stepped seat and fit are unresolved. K10, K11 and the retainer remain pending.

Sheet 18 continuation: Added one K10 lower washer with the Fastened mate `provisional - K10 below K2`. The mate uses zero lateral offset and Z +0.1 mm, based on the source washer thickness. Confirmed K10 in the linked Sheet 18 review and observed board clearance from Front. The gear envelopes obscure the washer seat. K11 and the retainer remain pending.

Sheet 18 continuation: Added one K11 axle washer with the Fastened mate `provisional - K11 to K7 axle`. The mate uses zero lateral offset and Z -1 mm as a provisional estimate based on K2 thickness and the coincident K7 and K2 reference origins. Confirmed K11 in the linked Sheet 18 review and observed board clearance from Front. K11 is a solid envelope and its exact seating depends on the detailed axle and washer geometry. The retainer remains pending.

Sheet 18 continuation: The DRW-004 Sheet 2 exploded view specifically identifies CP-F3 above K2 at K11. Sheet 18 labels that fork CP16. The same CP16 label occurs at the separate D2 retainer on Sheet 10, where Sheet 2 identifies CP-F2, so CP16 is not treated as a global alias. Inserted one existing AK-01 CP-F3 envelope from the named version displayed in the insert dialog and added `provisional - CP-F3 to K11` with X and Y zero and Z -2.6 mm using K11 overall thickness as a placeholder seat. Actual groove engagement and retainer clocking remain unresolved. Confirmed the occurrence and board clearance in the linked Sheet 18 Front view.

### DRW-004 Sheet 19 L1/L2 subassembly

The larger Sheet 19 assembly is prepared for placement. Reuse the linked L1/L2/L3 subassembly and one each of the existing L4, L5 and L6 envelopes. With the L3 base as the axial datum, start L4 at +4.0 mm behind L2, L5 at +6.3 mm at the end of the L3 collar, and L6 at +6.4 mm against L5. These are provisional placements derived from the two 2 mm gears, 2.3 mm axle collar and 0.1 mm washer. Check orientation and seating against the rightmost assembly illustration before accepting the offsets. Treat the retainer callout as unresolved: Sheet 19 says CP-F6 and the Sheet 2 BOM omits CP-F6. Compare the shared fork definitions and the illustrated L6 groove before selecting a versioned part. Add the combined assembly over the rightmost illustration in the existing Sheet 19 review. Placement was completed after sign-in as recorded below.

Built the [L1/L2 subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/1f7c6905b2defbea86c0df10) with L1 and L2 stacked on the fixed L3 axle. Origin-based Fastened mates use Z 0 mm at L1 and Z -2 mm at L2, based on the two 2 mm gear thicknesses and the shown order. The Front view shows L2 against L1 and the axle projecting from the L2 side. The filled envelopes overlap internally and leave press fit, riveted seating and keyed details unverified. Added the linked stack to the [Sheet 19 review](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/b2c95b2af449d07d36b1a983) over the lower-left illustration on the [source board](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/0a06461c30bccc28f175d61c) using X -49 mm, Y 119 mm, Z -15 mm and 35 degrees about Y. The illustration is uncalibrated. An edge-on view verified positive separation from the board. Working assembly tab is in Source Reviews. The larger L1/L2 assembly with L4, L5, L6 and its fork remains pending. Sheet 2 parts-list descriptions for L3/L4 conflict with Sheet 19 details and assembly callouts. These mates follow Sheet 19 and use the live L3 axle envelope.

### DRW-004 Sheet 19 larger L1/L2 assembly

Built the [larger L1/L2 assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/70d0769e62eda35c1e80d468) from the linked L1/L2/L3 subassembly and one each of L4, L5, L6 and CP-F6. The nested L3 is fixed in the parent. Static mate Z offsets from the subassembly origin are -4 mm, -6.3 mm, -6.4 mm and -7.4 mm respectively. L4 through L6 follow the planned rough seats. The fork is positioned 1 mm into the L6 envelope for the nominal groove location. This creates an intentional overlap with the solid proxy. Linked CP-F6 from the existing AK-01 version named WIP - CP-F2 static envelope. CP-F6 honors the Sheet 19 leader provisionally while the missing Sheet 2 BOM entry and groove fit remain unresolved. The [Sheet 19 review](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/b2c95b2af449d07d36b1a983) reuses the same stack at the rightmost illustration with review-only mate offsets X -76 mm, Y 116 mm, Z +81 mm and rotation 65 degrees about Y. Top view confirms approximate alignment. A side view showed board separation during placement. The working assembly tab is currently in Source Reviews. No accepted named version exists.

### DRW-004 Sheet 20 M1/M4 subassembly

Built the [M1/M4 subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/eef595fb987f2cad150ee81a) from the two existing envelopes. M1 is fixed. The mate `provisional - M4 to M1` aligns the part origins with zero offset. The M4 cylinder overlaps the solid M1 disc at the assumed press fit seat. The exact step, bore and fit remain open. The drawing specifies a 1 mm diameter by 3.5 mm pin when fitting to the axle. The Sheet 2 CP9 reference is a candidate for that pin and remains to be checked during the full assembly. Created the [Sheet 20 source board](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/56ad110ed63e33445680c95d) and [linked drawing review](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/d96ca8e2df6ef028143804c7). The review-only mate uses X -36 mm, Y 76 mm, Z +48 mm and rotation 55 degrees about X. The linked stack approximately overlays the lower-left illustration, and a side view showed board clearance. The working tab is in Source Reviews. The M2/M3 axle subassembly is next.

### DRW-004 Sheet 20 M2/M3 axle subassembly

Built the [working axle subassembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/3c1f54bdddae3a9ef8d6a2a1) from M8, M3, M7, M2 and M6. The 22 mm M8 axle detail places the top of its flange 12 mm from the upper end. Using that flange as the first assumed seat, the provisional Fastened mates use Z offsets -10 mm for M3, -12 mm for M7, -13.6 mm for M2 and -15.6 mm for M6. M3 is the larger lower gear inferred from the illustration and the dimensioned 13 mm versus 8.42 mm diameters. The lower leader repeats M2 on Sheet 20. Solid envelopes overlap, and press fits remain unverified.

Inserted the linked axle stack into the existing [Sheet 20 review](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/d96ca8e2df6ef028143804c7) with a review mate at X -114 mm, Y 21 mm, Z -128 mm and -65 degrees about X. The gears and washers approximately align with the lower-center illustration in Top view. M8 is hidden only in the review so its unstepped cylinder does not obscure the other parts. The final board gap remains unmeasured. The working tab is currently in Source Reviews.

### DRW-004 Sheet 20 full M1/M2/M3 axle assembly

Built the [combined axle assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/290196ed131130938d8ba6e8) from both linked subassemblies, M5, shared CP-F6 and [CP9](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/48bfb705a36a7efe8306d82c). Fixed the nested M8 in the parent. M1/M4, M5 and CP-F6 use provisional Z mate offsets of -19 mm, -18.5 mm and -20 mm from the axle origin. The pin uses X -1.5 mm, Y 0 mm and Z -19 mm as a placeholder near the M4 key. Its 1 mm diameter and 3.5 mm length match the Sheet 20 callout and Sheet 2 CP9 entry. The source pin is linked from the shared version named CP9 static envelope. CP-F6 follows the Sheet 20 leader provisionally because Sheet 2 omits that fork. The solid M8 and small hardware overlap the simplified component volumes. Actual seating, phase and press fits remain open.

Added a linked instance in the existing [Sheet 20 comparison](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/d96ca8e2df6ef028143804c7) over the lower-right illustration. Review mate X -163 mm, Y 84 mm, Z +101 mm and 65 degrees about X. Verified the overlay in Top view and saw separation from the board in a side view. The projected M1 envelope is about twice the drawn width on the existing board. Its nominal geometry was retained. The working tab is currently in Source Reviews.

### E4 annular correction 2026-11-28

Corrected existing E4 owner to S13 OD100.38 mm and ID85 mm; thickness1.6 mm retained provisionally by user instruction. Added native centered bore sketch and through-all Remove; one annular part and propagation into S14 E3/E4 assembly visually observed. Independent Measure results, drawings, joining holes, labels and seating remain pending. E3 untouched; its dimensions and S12 pattern identity remain unresolved. See [source review](E3_E4_SOURCE_REVIEW.md#e4-correction-applied-2026-11-28).

### E4 joining holes and alignment

Four diameter3 mm through-holes added to existing E4 owner on a centered65.1x65.1 mm square. Native cut name flags width and centered symmetry PROVISIONAL. Lower centers explicitly constrained to construction vertices after measured offsets were corrected. All four E7/hole circular center distances now measure0.000 mm in the S14 working assembly. E7 remains a diameter5 envelope; detailed stem/head fit, axial seating and E3 joining holes remain pending. See [reconciliation evidence](E3_E4_SOURCE_REVIEW.md#four-joining-holes-added-and-aligned).

### E7 axial detail review

S14 endpoints resolve the nominal profile: diameter3 stem length3.20 mm, diameter5 head total height1.60 mm, outer top round R0.5 leaving1.10 mm straight wall, total height4.80 mm. The former axial conflict is resolved; E7 geometry is still an envelope. Preserve the existing datum before detailing and then verify linked pin seating. See [reconciliation](E3_E4_SOURCE_REVIEW.md#e7-axial-dimensions-reconciled).


### E7 detailed profile and seating check 2026-11-28

E7 owner detailed to D3x3.20 stem, D5x1.60 head and R0.5 top round, retaining axis and stem-end datum. Independent diameters and axial coordinates match the nominal profile. All four linked head undersides measure assembly Z1.600 while E4 outer face is Z3.200: seating fails. Next: correct pins +1.600 mm in assembly Z, resolve E3 matching holes, then recheck both plates. Existing mates retained; no fit acceptance. See [evidence](E3_E4_SOURCE_REVIEW.md#e7-detailed-model-and-seating-check-2026-11-28).


### Four E7 heads seated 2026-11-28

Applied requested +1.60 mm axial movement to all four existing E7 mates (local Z offset1.6 ->0 with existing connector orientation). Each head underside independently measures assembly Z3.200, matching E4 outer plane; XY retained. Nominal head seating passes. E3 still lacks joining holes. Next: separately suppressible four D3 through-holes on provisional65.1x65.1 square transferred from E4; keep S12 identity/40.0 diagonal, E3 center/off-axis holes and finished dimensions unresolved. E3 was reviewed but not modified. See [evidence and implementation plan](E3_E4_SOURCE_REVIEW.md#e7-mates-corrected-and-e3-joining-hole-plan-2026-11-28).


### E3 joining holes and nominal fit verified 2026-11-29

Reconnected successfully. E3 already contained the exact provisional four-hole sketch and through-all Remove; inspected and retained it without duplication or edits. Independently measured all four E3 and E4 D3 hole centers and E7 stem/shoulder centers: shared XY +/-32.550 mm. E3 upper hole edges Z1.600; E4 upper hole edges and all head undersides Z3.200; all stem ends and E3 underside Z0.000. Native interference detection on all six instances returned No interferences. Nominal static joining fit passes; zero diametral clearance and no projecting riveting stock remain explicit limitations. All instances restored visible. Source confidence and finished dimensions remain provisional; central/off-axis interfaces and grouped native dimensions remain pending. See E3_E4_SOURCE_REVIEW.md for full evidence. No geometry edits, named version or Git commit this session.


### E3 center/off-axis source review 2026-11-29

Reviewed S12 against S15/S16/S18, gear-spacing S05/S06 and manual pp191-195. Centered circular through-bore topology is clear; diameter9 on disputed S12 pattern is corroborated by E10 R4.5 external step. Recommended next native feature: separately suppressible D9 center through, explicitly provisional S12 transfer. Off-axis D4 agrees with K7 mounting-end reference, but K4/K7 note conflict and hole position remain unresolved. S05/S06 show27.1/27.10 gear-axis spacing versus27.01 arithmetic; do not automatically apply that to the mounting-hole axis. No CAD edits. Full decision table and next checks in E3_E4_SOURCE_REVIEW.md.


### E3 D9 bore added; E10 envelope fit fails 2026-11-29

Added Sketch2 and separately suppressible native through-all Remove `E3 - D9 center through - PROVISIONAL S12 pattern transfer`; suppression/restore verified, feature active. Independent bore diameter9.000 at X/Y0 and both Z0/1.600. E10 owner is still a solid D12x6.3 cylinder, measured independently. New check-only two-owner assembly41b4fe5e9d889834b85c7154 uses coincident origins with positive axial engagement. Bore and E10 axes measure X/Y0; native interference check reports E10 and E3 overlap. This is an envelope fit failure, not a failure of the source stepped design. No E10 geometry or existing working-assembly mates changed. Next detail existing E10 to sourced steps/shoulders and bore, preserving datum, then repeat fit/seating. No accepted version or Git commit. Full evidence in E3_E4_SOURCE_REVIEW.md.


### E10 stepped axial profile and seated E3 check 2026-11-29

Existing E10 owner detailed natively: D12 flange Z0-1.1, D9 body Z1.1-4.7, D7.5 upper section Z4.7-6.3, D6 through-bore. One solid, original axis/flange underside preserved. Corrected initially measured sketch offsets with explicit concentric constraints; final measured edge centers all XY0 and nominal Z levels match. Small keyed lobes/R0.5/R0.75 and0.8 axial detail remain for separate review;0.4 surface-texture marks were not made into chamfers.

Existing check assembly41b4fe5e9d889834b85c7154 now uses local mate Z+1.1, placing E10 origin at assembly Z-1.1 and flange top atZ0 against E3 underside. D9 body measured XY0,Z3.6 at upper edge; top D7.5 XY0,Z5.2. Native two-part interference: No interferences. Nominal axial-profile fit passes; zero diametral clearance and provisional E3 bore source remain. Existing working mates untouched. Next review keyed E10 details and mating interfaces before full acceptance. No accepted version or Git commit. See E3_E4_SOURCE_REVIEW.md.


### E10 keyed-lobe source review 2026-11-29

S16 supports two upper R0.5 protrusions and two lower R0.75 protrusions, opposed pairs apparently90 degrees apart. Nominal upper center coordinates(+/-3.75,0), Z4.7-6.3 and lower coordinates(0,+/-4.5), Z1.1-1.9 are flagged reconstructions;0.8 lower height has an explicit axial callout. S11 E5 R3.8 bore and R0.5 relief pair corroborate upper keyed interface, not final clearance. Lower R0.75 lobes on R4.5 would protrude0.75 into E3's plain D9 bore across assembly Z0-0.8 at current seat. Do not silently add E3 reliefs or move stack. Recommend upper pair as separate provisional increment; resolve lower pair/E3 interface before full keyed fit acceptance. No CAD edits. See E3_E4_SOURCE_REVIEW.md.


### E10 upper R0.5 pair complete 2026-11-30

Completed Sketch4 and native Add feature `E10 - upper 2x R0.5 lobes - PROVISIONAL centers and extent`. Measured R0.500 arcs at X+/-3.750,Y0,Z6.300; right lower arc Z4.700. One solid, datum preserved. Suppress/restore verified; feature active. Lower R0.75 pair remains deferred. E5 live-inspected: solid envelope only, no keyed opening. Next E5 increment: centered D7.6 through-bore and two R0.5 reliefs with separately flagged center/phase assumptions; verify1.6 thickness and actual relief centers, then align and test at E10's upper section. Round-bore0.05 radial clearance does not establish keyed-flank clearance. No E5 geometry edits or keyed fit pass. See E3_E4_SOURCE_REVIEW.md.


### E5 opening implemented; keyed fit fails 2026-11-30

Added separate provisional native through-all bore D7.6 and paired R0.5 relief cuts in existing E5. Measured bore axisXY0,Z1.6; relief centers(0,+/-3.8,1.6), R0.500. Datum/one solid preserved; both cuts restored active after suppression check. Relief sketch depends on bore and temporarily fails if bore is suppressed. New isolated check assembly75bbddc125c033d305982fde in Source Reviews: E10 fixed, E5 coaxial at Z4.7-6.3 with90-degree phase. Measured E5 bore topXY0,Z6.3 agrees with E10 top and candidate shoulder seat. Native interference finds four keyed-flank regions: fit fails. Circular0.05 radial clearance does not clear the equal-radius offset key flanks. Resolve source center positions and intended allowance before modifying geometry. Working assembly mates unchanged. No accepted version/commit. See E3_E4_SOURCE_REVIEW.md.


### E5/E10 flank failure reviewed against sources 2026-11-30

Review only; no native changes. S11/S16 support D7.6/D7.5 and R0.5 arcs but do not dimension arc centers or numerical friction-fit allowance. Ideal-circle analysis of current center radii3.8 versus3.75 predicts four flank wedges and about0.000799 mm excess relative to relief radius at bore/key junctions; this is calculated, not native penetration measurement. No source-backed numeric correction established. Next safe modeling improvement: explicit editable E5 relief-center radius initialized3.8, preserving shape. Optional later provisional trial: E5 centers3.75 to coincide with current E10 centers, retaining radii/bore/seat; collision-free equal arcs would still have zero nominal key clearance and would not validate physical fit. Do not enlarge/shrink geometry merely to force pass. Full decision table in E3_E4_SOURCE_REVIEW.md.


### E5 editable3.75 center-radius trial passes nominal check 2026-11-30

Existing Sketch2 now has two explicit driving origin-to-center dimensions on vertically aligned centers; bore-boundary coincidence references removed. Active values3.75 each, D1 reliefs unchanged. Revert BOTH dimensions to3.80 to restore baseline geometry. No shared Variable feature; two dimensions must be edited together. Trial changes owning E5 and linked workspace instances. Independent assembly measurements: R0.500 relief centers(-3.750,0,6.300)/(3.750,0,6.300); R3.800 bore axisXY0, upperZ6.300/lowerZ4.700. E10 D6 top axisXY0,Z6.300. Existing mate phase/seat unchanged, axes and candidate shoulder seat agree. Native exact two-owner interference: No interferences. Nominal trial passes; coincident keys have zero designed flank clearance and do not validate physical friction fit. Source-center hypothesis remains provisional. Full evidence/reversal instructions in E3_E4_SOURCE_REVIEW.md. No accepted version/commit.


### E10 lower pair reviewed before addition 2026-11-30

No native changes. S16 supports R0.75 additive opposed lower protrusions and a0.8 short axial detail; center radius4.5,90-degree relative phase and association with localZ1.1-1.9 remain provisional interpretations. At current E3 seat the proposed pair extends0.75 beyond D9 bore and overlaps E3 across assemblyZ0-0.8 (analytical, not new native check). S12/S14 show plain opening; S15 supplies no dimensioned matching relief. Manual printedp195 calls for spinning E3 while holding E1/E6, arguing against automatic E3 keyway coupling. Can next model a separate explicitly provisional additive pair with editable center/phase/start/height and preserve the upper E5 trial; suppress in checked configuration until mating role/seat resolved. Do not enlarge bore, bury lobes or move stack to force fit. See full evidence/decision table in E3_E4_SOURCE_REVIEW.md.


### E10 lower provisional pair added and left suppressed 2026-12-01

Existing E10 Sketch5 + native Add0.8 on flange top: `E10 - lower 2x R0.75 lobes - PROVISIONAL centers phase extent`. Explicit4.5 center offsets/vertical alignment, D1.5/equal radii. Saved arc measurements R0.750 at(0,+/-4.500,1.900); intended localZ1.1-1.9, one part/datum preserved. Existing E3/E10 check, unchanged mate: active lower feature gives two native interference entries; suppressed gives No interferences. Verified Unsuppress menu and left lower feature suppressed in owner/current linked workspace geometry. Upper E5 trial unchanged, not rerun. No accepted version/commit. See E3_E4_SOURCE_REVIEW.md for conditional acceptance limits and measurements.


### E11/E12 stack review 2026-12-01

No native changes. S02/S16 support E11 one E2 guard OD22/ID9/t0.4 on E2 side of E3, E12 one E5 washer OD20/ID9/t0.5 on E5 side. Best-supported order E11 -> E3 -> E12 -> E5, but contact/gaps unresolved. Plain D9 holes would conflict if overlapping lower keys; washers are not documented keyed mates. Main D9 length3.6 minus0.4+1.6+0.5 thicknesses leaves1.1 unresolved budget. Existing flange/E3 direct seat omits both. Key-top support hypothesis puts packed E11/E3/E12 at1.9-4.4 with0.3 remaining to E5; diagnostic only, not sourced seat or clearance. Next measure existing annuli and map contact chain in isolated study before changing E3/seat. Lower lobes remain suppressed. Full evidence/alternatives in E3_E4_SOURCE_REVIEW.md.


### Verified E11/E12; isolated stack candidates compared 2026-12-01

Native owner measurements match S16: E11 OD22/ID9/t0.4, E12 OD20/ID9/t0.5, centeredXY0 and lowerZ0. New four-owner studyfe582a318514ddec00eac220 in E folder copies original check then adds E11/E12. Final E11 spans studyZ-0.4..0 (Fastened1 offset0, reversed orientation); E3 0..1.6; E12 1.6..2.1 (Fastened2 Z-1.6). Corrected initial reversed-guard placement before final comparisons. Hub mateA1.5 gives active-lobe four collisions (E11x2,E3x2); B2.3 gives No interferences. B local stack E11 1.9-2.3/E3 2.3-3.9/E12 3.9-4.4; calculated0.3 remaining to candidate E5 underside4.7, not sourced clearance. Final study B, lower feature restored suppressed and final four-part No interferences. Original check mate independently verified still1.1, unchanged. No physical fit/mating-role acceptance. See E3_E4_SOURCE_REVIEW.md.


### Lobe-top seat not yet accepted; E2 keyed interface identified 2026-12-01

Review only. Enlarged S11 E2 shows R4.5 opening/opposed R0.8 reliefs and concentric D12 face feature; this is a stronger lower E10 R0.75 mate candidate than plain E11. E2 recess depth/axial engagement unresolved. Candidate B collision-free result remains conditional; key-top plane might coincide with E2 face rather than E11 resting on keys. E10-local1.9 to E5 underside4.7 leaves2.8 available vs E11+E3+E12 thickness2.5:0.3 is unallocated axial budget, not accepted E12/E5 clearance. S15 small gaps/2.95 leaders need named-face mapping; do not sum unrelated central/off-axis values. E5 cannot move down0.3 over D9 shoulder with its D7.6 bore. Next inspect/detail E2 keyed opening and D12 recess provisionally, then extend isolated study with E2/E5 and gap allocations. No native edits; lower keys suppressed and original seat unchanged. See E3_E4_SOURCE_REVIEW.md.


### E2 current geometry verified; study extension reviewed 2026-12-01

Live E2 is solid original envelope only: measured D17.200, XY0, Z0-1.600, no keyed opening or recess. OD matches S11 R8.60 but conflicts with edge-view16.9; keep conflict recorded. S11 supports centered D9 opening, opposed R0.8 reliefs and D12 face enlargement; centers(+/-Y4.5), phase, recess side/depth remain reconstruction. Next detail as separate suppressible cuts; do not treat candidate0.8 recess depth as source dimension. Review-only six-part plan: add existing E2 owner at candidateE10-local0.3-1.9/recess0.8 and existing E5 at tested4.7-6.3, preserving four-part candidate and original seat. E2/E9 rough subassembly not suitable due guard allocation/offset conflicts. Need actual geometry/phase and active-lobe full-stack checks;0.3 remains unallocated. No native edits or insertions. See E3_E4_SOURCE_REVIEW.md.


### E2 cuts completed; six-owner stack extended 2026-12-02

Completed native E2 cuts as three separately suppressible features: `E2 - D9 through bore - S11`, `E2 - 2x R0.8 reliefs - PROVISIONAL centers +/-4.5`, and `E2 - D12 x0.8 recess Z0 - PROVISIONAL depth and side`. All active. Native measurements: bore R4.500 at XY0/Z1.600; relief arcs R0.800 centered (0,+/-4.500,1.600); recess D12.000 mouth Z0 and floor Z0.800 at XY0. Original D17.2 x1.6 envelope/datum retained; S11 OD16.9 conflict unresolved. Relief centers/phase and recess depth/side remain provisional. Individual native cut features provide suppression controls; suppression cycles were not tested.

Extended isolated study fe582a318514ddec00eac220 with owning E2/E5, now six instances and eleven mate features. Existing four-part candidate-B mates preserved. Added origin connectors5/6 and Fastened3/4: E2 relative E10 offsetZ-0.3, rotation0; E5 offsetZ-4.7, rotation90 aboutZ, with alignment flipped after initial interference exposed reversed axial orientation. E2 measured outer-edge centers studyZ-2.000/-0.400; E5 origin studyZ2.400 and final bore upper arc R3.800 centered(0,0,4.000). Final E5 spans2.4..4.0; E12 top2.1 leaves calculated0.3 unallocated axial budget. E2 recess floor at studyZ-1.2 matches candidate flange top nominally.

Native interference detection explicitly analyzed E3/E10/E11/E12/E2/E5 and returned `No interferences` after E5 orientation correction. E10 lower lobe feature remained suppressed throughout this extension and remains suppressed; this result does not establish active lower-key engagement with E2. All six instances restored visible. Original E3/E10 seat and isolated candidate-B hub seat unchanged; no new seat accepted, no version or commit created. Next diagnostic: compare the full six-part study with lower lobes active, then restore suppressed, and resolve source seating/gap assignments before acceptance.


### Six-part lower-lobe comparison 2026-12-02

Toggled only owning E10 `E10 - lower 2x R0.75 lobes - PROVISIONAL centers phase extent`; no mate/seat edits. Active native interference detection explicitly analyzed all six instances E3/E10/E11/E12/E2/E5: No interferences. Isolated E2/E10 visually for keyed-interface measurement. Native active E10 lower arc R0.750 center(0,-4.500,-0.400); E2 matching relief R0.800 center(0,-4.500,-0.400), and opposed E2 relief R0.800 center(0,+4.500,-0.400), in study coordinates. These confirm measured near-side phase/center and upper-plane agreement; existing symmetric owner construction supplies opposite lobe. Nominal concentric relief-minus-key radius is0.050 mm (calculated, not an independently measured minimum flank distance). With established local axial spans E2 keyed land1.1..1.9 and lower keys1.1..1.9 relative to E10, nominal keyed engagement is0.8 mm; this is derived from provisional side/depth/seat assumptions, not acceptance of source intent. D9 circular portions and D12 flange/recess remain nominal zero-clearance boundaries.

Restored lower feature suppressed and verified context menu Unsuppress. Returned to six-part study and reran all-six native interference detection: No interferences. All six visible. Both original seat and candidate-B study seat preserved; no other geometry or mates changed. Remaining0.3 mm axial budget unchanged and unresolved. This supports provisional E2 keyed compatibility at the existing study placement, not manufacturing fit, motion validation, or acceptance of a revised seat. No version or commit created.


### Remaining0.3 axial budget reviewed against S15 2026-12-02

Review only; original S11/S15/S16 re-inspected. Named E10-local chain: flange/E2 recess floor1.1; E2 top/E11 bottom1.9; E11 top/E3 bottom2.3; E3 top/E12 bottom3.9; E12 top4.4; E5 underside/upper shoulder4.7. Accept0.3 as calculated residual2.8-(0.4+1.6+0.5), not sourced E12/E5 clearance. Four intervening gaps must sum0.3 under this candidate; packed(0,0,0,0.3) allocation remains provisional. F-F two0.05/2.95 leaders cannot yet be confidently assigned to named mating faces; remote0.15 and off-axis H-H values must not be summed to close the chain. E2 recess depth/side remain provisional; E5 cannot move down onto D9 shoulder through D7.6 opening. Prior active/suppressed No interferences supports geometric compatibility, not final bearing seating/end play. No native changes; current seat and suppressed lower keys preserved. Full face table/acceptance gate in E3_E4_SOURCE_REVIEW.md.


### S15 high-resolution leader audit; E2 depth remains conditional 2026-12-02

Original PDF F-F rendered at600 dpi. Two0.05 groups can be localized to opposite sides of central plate, but exact owner-face pairs and2.95 endpoints remain unresolved amid crossing extensions; no source-qualified mapping or seat acceptance claimed. Conditional flange-seat relation E2top=2.7-d; with E5 underside4.7 and middle thickness2.5, total gap budget=d-0.5. Current d0.8 therefore produces0.3 by construction, not independent source confirmation. Nonnegative budget and non-proud keys give conditional diagnostic bounds0.5<=d<=0.8, not a source tolerance. No geometry/seat/suppression edits. Full endpoint audit in E3_E4_SOURCE_REVIEW.md.


### Manual/exploded seating roles reviewed 2026-12-02

S02 BOM/exploded and S16 support E2/E11/E3/E12/E5 topology and E10 outer-bush role; facing surfaces can be named by side, but not all are confirmed contacts. Manual189-190 shows nested axle bearing/retention assembly; step5's e2-to-e1 riveting wording remains an identity conflict, not a recess-depth instruction. Manual54/195 explicitly requires E3 free rotation relative to held E1/E6. No reviewed manual/view supplies E2 recess depth0.8 or uniquely resolves S15 crossing0.05/2.95 endpoints. Accept topology/function; keep numerical gap/depth/seat provisional. No native changes; current seat and suppressed lower keys preserved. Full evidence and named-face map in E3_E4_SOURCE_REVIEW.md.


### Separate gap allocation study 2026-12-02

Created check-only copy e5d7310a7ac670d0390cb3cf. Changed only copied E12 Fastened2: -1.9 gives E3/E12 gap0.3 and E12/E5 gap0; -1.75 gives0.15/0.15, left final. Both all-six native checks No interferences with lower lobes suppressed. Final E12 edges independently measured studyZ1.750/2.250. Previous study/current seat, E2 recess0.8 and owner geometry preserved. Lower feature verified suppressed; all six visible. Diagnostic allocations only; no source/functional seat acceptance. Full evidence/link in E3_E4_SOURCE_REVIEW.md.


### Two-sided E3 axial clearance compared 2026-12-02

Separate study e5d7310a7ac670d0390cb3cf only: copied hub2.4, E11 Fastened1+0.1; E12 Fastened2-1.7 gives E11/E3,E3/E12,E12/E5 gaps0.10/0.10/0.10; -1.65 gives0.10/0.05/0.15, final. Both all-six checks No interferences, lower lobes suppressed throughout and verified final. Independently measured final E11 topZ-0.100 and E12 bottomZ1.650. Baseline/current seat, E2 recess0.8 and E2/E5-to-hub seats preserved. Positive axial gaps only; motion/radial running fit and source numerical allocation unaccepted. Full evidence in E3_E4_SOURCE_REVIEW.md.


### Both two-sided allocations checked active/suppressed 2026-12-07

Separate study e5d7310a7ac670d0390cb3cf: A0.10/0.10/0.10 and B0.10/0.05/0.15 each returned No interferences with lower lobes active AND suppressed, all six instances analyzed. Shared E2/E10 mate independently inspected unchanged X/Y0,Z-0.3,rotation0; nominal keyed compatibility retained. No new arc/minimum-flank measurement. Restored B and lower lobes suppressed (Unsuppress verified). Baseline seat and E2 provisional recess0.8 unchanged. Full evidence in E3_E4_SOURCE_REVIEW.md; no version/commit.


### E3/E10 radial running fit reviewed 2026-12-07

S12/S16 and manual189/195 reviewed. Stored native bore/journal both9.000 -> nominal radial and diametral clearance0. Free E3 rotation supported, but no nonzero E3/E10 radial allowance or fit class sourced. Do not transfer S15 axial0.05, E2 key radius difference0.05 or other-bearing manual0.5. Future estimated parameter should distinguish radius from diameter: E3D=9+2*c_r; illustrative0.025/0.05 radial meansD9.05/D9.10, unmodeled and unaccepted. Prefer reversible E3-only trial over changing shared E10 journal; owner changes propagate even in check assemblies. No native changes; seats/recess/suppression retained. Full evidence in E3_E4_SOURCE_REVIEW.md.


### E3 radial trial added and compared 2026-12-07

Separate Sketch3/Through-all Remove `E3 - radial clearance bore - PROVISIONAL D9.05 D9.10 trial`. D9 baseline retained. Native measurements D9.050 at(0,0,0), D9.100 at(0,0,1.6); both all-six No interferences in unchanged separate-study allocation B. Calculated radial0.025/0.050 versus D9 E10 journal. Final trial active9.10; lower lobes verified suppressed; all seats/E2 recess unchanged. Sketch3 not fully defined; measured axis preserved but constraint audit remains. No running-fit acceptance/version/commit. Full evidence/reversal in E3_E4_SOURCE_REVIEW.md.


### E3 radial sketch constraint audit resolved 2026-12-07

Removed unused unconstrained inner circle from Sketch3. Remaining D9.10 circle already origin-coincident; black geometry/center coincidence shown and underdefined warning cleared. Saved trial bore independently measured D9.100 center(0,0,1.600); six-part allocationB No interferences. Nominal radial0.050 to unchanged D9 journal. Seats/E2 recess unchanged; lower lobes verified suppressed. Full evidence in E3_E4_SOURCE_REVIEW.md.


## Constrained D9.10 bore: both allocations and lobe states rechecked 2026-12-07

After Sketch3 cleanup/full-definition verification, performed four fresh native all-six interference analyses in separate study e5d7310a7ac670d0390cb3cf. A (E11/E3,E3/E12,E12/E5=0.10/0.10/0.10; Fastened2-1.7) and B(0.10/0.05/0.15;-1.65) each returned No interferences with E10 lower lobes active and suppressed. Every analysis explicitly listed E3/E10/E11/E12/E2/E5. Sequence B suppressed -> B active -> A active -> A suppressed; then restored B-1.65. Lower feature final suppressed, independently confirmed Unsuppress context menu. E3 constrained9.10 trial retained active; no bore/owner changes during this increment. Baseline seat, copied hub/E11 placements, E2 recess0.8 and E2/E5 keyed mates untouched. No new dimensions measured; prior constrained bore measurement and nominal0.050 radial allowance remain applicable. Results establish nominal static compatibility only; source-correct seat, physical running fit and motion remain unverified. No version or commit.


### Acceptance boundary reviewed 2026-12-07

Accept constrained coaxial E3D9.10, calculated radial0.050 and A/B four-state collision-free compatibility as provisional static geometry only. Neither result selects final seat. Remaining gates: identify axial retention/contact chain; resolve or explicitly retain E2depth/S15 assumptions; choose allocation and independently measure named face gaps/engagement; test E3 cut suppression/reversal; record chosen configuration before provisional checkpoint. Apparent E3 gap sums are not proven end play. Motion/manufacturing validation remains separate/deferred. No CAD changes; baseline seat retained, study B, lower keys suppressed. Full decision in E3_E4_SOURCE_REVIEW.md.


### E11/E12 stop and retention evidence reviewed 2026-12-07

S02/S16 and manual189-190 reviewed. Accept one E11 guard/E12 washer, source dimensions and split-side order; no explicit self-retaining feature or unambiguous E11/E12 fastening operation found. E2 face can support E11, E5 underside can bound E12, but contacts do not prove attachment. E12ID9 cannot seat on E10D9-to-D7.5 shoulder (no annular overlap); distinguish E5's smaller bore/shoulder seat. Current floating E12 mate-held gaps are snapshots, not guaranteed running gaps. E5/E10 friction fit explicit; E2/E9 and riveting identity conflicts retained. No added hardware/geometry/mates; baseline unchanged, lower keys suppressed. Full evidence in E3_E4_SOURCE_REVIEW.md.


## E12 limiting-contact positions compared 2026-12-07

Separate study e5d7310a7ac670d0390cb3cf only; changed copied Fastened2 while E3 fixed0..1.6, E5 underside2.3, hub offset2.4 and E11 offset0.1 retained. Constrained E3D9.10 trial active. E2 recess0.8/baseline seats/owner geometry untouched. E10 lower lobes suppressed throughout and final Unsuppress menu verified.

| Limit | Fastened2 | Nominal E12 studyZ range | E3/E12 gap | E12/E5 gap | Native all-six interference |
| --- | --- | --- | --- | --- | --- |
| Lower: E12 on E3 | -1.6 |1.6..2.1|0|0.20|No interferences|
| Upper: E12 against E5 | -1.8 |1.8..2.3|0.20|0|No interferences|

Both native analyses explicitly included E3/E10/E11/E12/E2/E5. Nominal contact/gap coordinates calculated from saved mate values and previously measured faces/thickness; no new independent face-distance measurements. With E3/E5 fixed at those positions, plain E12 thickness0.5 fits within0.7 separation and can occupy a0.20 axial translation interval. This conditional geometric travel is not measured physical end play or validated retention; each limit eliminates positive gap at one face, so B's separate0.05/0.15 gaps are not guaranteed if E12 is free to move. Friction/contact torque or rotation were not tested. No active-lobe checks performed in this increment.

Restored prior B Fastened2-1.65 after comparison; all six visible, lower keys suppressed. No replacement seat/version/commit accepted. The contact-limit feasibility supports a loose-washer envelope hypothesis only; attachment/capture evidence remains unresolved.


## E12 contact limits: active/suppressed lower keys 2026-12-07

Four fresh native all-six interference checks in separate study e5d7310a7ac670d0390cb3cf with constrained E3D9.10 active. E12-on-E3 limit Fastened2-1.6 (E12Z1.6..2.1; gaps0/0.20) returned No interferences both lower-key suppressed and active. E12-against-E5 limit-1.8 (E12Z1.8..2.3; gaps0.20/0) also returned No interferences both active and suppressed. Every analysis explicitly included E3/E10/E11/E12/E2/E5. Sequence lower suppressed -> lower active -> upper active -> upper suppressed. Lower owner feature restored suppressed and Unsuppress menu verified. Finally restored allocationB Fastened2-1.65, saved and left all six visible. No new geometry/dimension measurements; contact bounds follow previously recorded mate/thickness arithmetic. Baseline seat, copied hub/E11 placements, E2 recess0.8 and constrained bore preserved. Results establish static nominal compatibility, not retention/end-play/motion acceptance. No version or commit.


## E11 attachment and E2/E5 stop prerequisite review 2026-12-07

Review only; re-inspected S11 E2/E5, S16 component/assembly notes, prior S02 identity evidence and manual190 step5/photos. No new native actions or seat changes.

E11: accept its identity as E2 guard and its adjacency to E2 from S02/S16. Do not accept a particular attachment. S16's press-fit E2/E9 note conflicts with the E11 allocation; manual190's riveting sentence names E1 axle rather than E10/E11 and cannot resolve the guard attachment. Photos do not identify a dimensioned E11 attachment interface. A coincident E2/E11 face is a candidate one-sided support, not a bond or two-sided axial restraint.

E2: D12 E10 flange versus E2 D9 keyed land provides a positive geometric stop if the flange top seats on the D12 recess floor. This is the strongest candidate lower stop pair. Its axial coordinate still depends on unsourced recess depth/side0.8; keys provide angular engagement, not proof of axial pull-off retention. No explicit upper-side retainer, axial fit tolerance or quantitative E2 press/rivet depth is established by reviewed evidence. E2/E10 must not be described as fully axially fixed solely because the diagnostic mate is Fastened.

E5: S16 explicitly supports friction fit E5/E10. E5D7.6 opening overlaps the annulus of E10's D9-to-D7.5 shoulder, so E5 underside/shoulder is a credible geometric insertion stop. The modeled fully seated position is compatible, but source does not quantify installation depth or frictional axial holding. Shoulder prevents further insertion in one direction; friction-fit intent is the only explicit holding mechanism identified here, and its strength is unvalidated. Do not confuse keying/torque transfer with axial retention.

Before E12 capture can be treated as fixed geometry, establish or explicitly assume: (1) E2 is retained against its flange/recess stop; (2) E11 is attached to that gear or is deliberately loose, with stated axial bounds; (3) E5 is retained at its shoulder position. Then E5 underside is a stable candidate upper capture boundary; lower washer boundary E3 is itself free-running and not an independently fixed axial stop without the E11/E2 chain. Current washer0.20 travel remains conditional on fixed study boundaries, not complete-stack end play.

Accept mechanical roles, plausible one-direction stop pairs and explicit E5 friction-fit intent. Keep E11 attachment, E2 recess depth/retention and quantitative E5 holding provisional. Do not invent rivets/clips/grooves or alter baseline. If stronger source evidence is unavailable, the next useful study must declare those three retention assumptions explicitly rather than presenting them as drawing-confirmed. Current baseline unchanged; B restored, E3 constrainedD9.10 trial active and E10 lower keys suppressed. No accepted seat/version/commit.


## Provisional E12 capture: E11 held to E2 versus loose 2026-12-07

Static contact-envelope comparison in separate study e5d7310a7ac670d0390cb3cf. Explicit assumptions: E2/E5 remain at existing hub stops; E2 recess0.8 retained; E3 constrainedD9.10 active. Baseline seats untouched. This is not a physical attachment model or motion simulation: existing E3-referenced Fastened study mates were used only to sample locations; no bonding/press-fit hardware or new E2/E11 mate was introduced.

Held/attached-to-E2 hypothesis uses E11 global-0.5..-0.1 (Fastened1+0.1), its lower face coincident with assumed E2 top-0.5. Reused the immediately preceding all-six contact-limit results at E12 Fastened2-1.6/-1.8: both No interferences suppressed (and previously active). This hypothesis fixes the guard relative to the stop group by assumption, not source proof.

Loose-guard hypothesis samples the opposite E11 limit: global-0.4..0 (Fastened1=0), upper face contacting fixed E3 lower face0 and leaving0.10 to E2. Fresh all-six native interference checks with lower lobes suppressed:

| E11 condition | E12 position | E3/E12 gap | E12/E5 gap | Result/evidence |
| --- | --- | --- | --- | --- |
| Held on E2 | E12 on E3,1.6..2.1 |0|0.20|Prior recorded No interferences |
| Held on E2 | E12 against E5,1.8..2.3 |0.20|0|Prior recorded No interferences |
| Loose, at E3 limit | E12 on E3,1.6..2.1 |0|0.20|Fresh No interferences |
| Loose, at E3 limit | E12 against E5,1.8..2.3 |0.20|0|Fresh No interferences |

Both fresh analyses explicitly included E3/E10/E11/E12/E2/E5. Locations/gaps derive from mate inputs and previously measured thicknesses/faces; no new independent gap measurements. With E3 artificially fixed, E11 can translate0.10 between its two contact bounds, while E12's conditional interval stays0.20. If E3 is also free, these intervals are coupled; they must not be treated as independent measured operating end plays. Making E11 loose adds a degree of freedom and permits gap redistribution but does not add space to the fixed0.30 total axial budget. Holding E11 to E2 stabilizes the lower guard reference; it does not prove E12 is bonded, preloaded or held at B's intermediate position.

No new active-lobe tests for the loose E11 endpoint: prior held-guard active results do not establish that untested configuration. Lower lobes remained suppressed and final Unsuppress menu verified. Restored Fastened1+0.1 and Fastened2-1.65 (allocationB); all six visible. No owner geometry changes, baseline-seat edits, source retention acceptance, version or commit. Capture can be described only as a provisional bounded stack conditional on the assumed stops and guard behavior.


## Loose E11 at E3: lower-lobe contact-limit checks 2026-12-08

Completed four fresh native all-six interference checks in separate study `e5d7310a7ac670d0390cb3cf`. E11 was sampled against E3 using Fastened1=0 (E11 global Z -0.4..0), leaving 0.10 to E2. E3's constrained D9.10 bore remained active; E2's provisional 0.8 recess, E2/E5 stops, copied hub offset2.4 and baseline seats were preserved.

| E12 contact limit | Fastened2 offset mm | Lower lobes | Native result |
| --- | --- | --- | --- |
| Against E3 | -1.6 | Suppressed | No interferences |
| Against E3 | -1.6 | Active | No interferences |
| Against E5 | -1.8 | Active | No interferences |
| Against E5 | -1.8 | Suppressed | No interferences |

Each dialog explicitly included E3/E10/E11/E12/E2/E5. Active state was confirmed by the subsequent Suppress menu; final suppressed state was confirmed by Unsuppress. These results close the previously untested active-lobe cases with loose E11 at E3. Contact coordinates/gaps remain mate-and-thickness arithmetic from earlier measurements, with no new independent face-distance measurements. They establish nominal static compatibility at the sampled endpoints, not physical attachment, validated retention, operating end play or motion clearance.

Saved final allocation B: Fastened1=+0.1 (E11 on E2 with 0.10 to E3), Fastened2=-1.65 (E12 gaps0.05 to E3 and0.15 to E5). E10 lower lobe feature left suppressed. No geometry dimension edits, baseline-seat changes, accepted new seat, version or commit.


## Clearance suppression cycle and direct B interface measurements 2026-12-08

Native UI work in E3 owner and separate six-part allocation study `e5d7310a7ac670d0390cb3cf`. No assembly mate offsets or owner dimensions edited. Original baseline seat and E2 provisional recess depth preserved.

E3 trial `E3 - radial clearance bore - PROVISIONAL D9.05 D9.10 trial` was suppressed, regenerated and its circular bore edge directly measured Diameter9.000. Unsuppress control then used; regenerated bore edge measured Diameter9.100. One E3 solid remained, with no visible regeneration failure. Trial left active; original nominal D9 feature retained. This closes the previously unrecorded suppression/regeneration cycle, without claiming a new sketch-constraint audit.

Used a temporary Front section and selective visibility to access actual native faces/edges; no placement changes. Native Measure selections explicitly identified owning instances. Circular boundary-center separations provide axial face-plane separation; do not confuse the larger shortest edge distances, which also include unequal radii, with face gaps.

| Interface in allocation B | Direct native evidence (mm) | Interpretation |
| --- | --- | --- |
| E11 upper / E3 lower | E3/E11 circular edges: center distance0.100, XY deltas0, Z delta-0.100; edge minimum0.112 | Axial gap0.100; differing bore radii explain edge minimum |
| E3 upper / E12 lower | E3/E12 circular edges: center distance0.050, XY deltas0, Z delta+0.050; edge minimum0.071 | Axial gap0.050 |
| E12 upper / E5 lower | E5 lower bore edge R3.800 at center(0,0,2.300), E12 upper planar face: center distance0.150, XY deltas0, Z delta-0.150; edge-to-face minimum0.716 | Axial gap0.150; bore edge lies radially inside washer opening |
| E2 upper / E11 lower | E11 D9 boundary center(0,0,-0.500) versus E2 upper face: center distance0.000, minimum0.000 | Nominal supporting-face coincidence, not attachment |
| E2 recess floor / E10 flange top | E2 D9 land lower edge R4.500 center(0,0,-1.300) versus E10 flange annular face area49.480: center distance0.000, minimum0.000 | Nominal flange seating coincidence |
| E2 keyed land | D9 lower/upper edges: center and minimum distance0.800, XY deltas0, Z delta0.800 | Land spans Z-1.300..-0.500; existing recess hypothesis preserved |
| E5 lower / E10 upper shoulder | E5 lower R0.500 relief edge center(-3.750,0,2.300) versus E10 shoulder face area18.631: center distance0.000, minimum0.000 | Nominal shoulder seating coincidence |

Upper key measurement sampled the negative-X lobe/relief in the section: E10 upper arc R0.500 center(-3.750,0,3.900). Its lower section vertex is1.600 below the top arc (native minimum1.600 and Z delta-1.600). Matching E5 upper arc R0.500 has the same center(-3.750,0,3.900); E10/E5 arc comparison center distance0.000, minimum0.000, intersection angle0.000deg. E5 lower matching arc has center(-3.750,0,2.300); upper/lower relief edges center and minimum distance1.600, XY deltas0, Z delta-1.600. Thus the sampled upper keyed interface overlaps through1.600 axial length with aligned end planes. Matching R0.500 centers/radii provide nominal coincident flank arcs, not positive manufactured flank clearance. The opposite lobe was not independently remeasured in this increment; prior symmetric construction and all-six interference checks remain its evidence.

E10 lower lobes remained suppressed throughout this increment, verified by their owner's Unsuppress menu at the end. Consequently E2 has no active lower-lobe engagement in the saved configuration. The measured0.800 keyed land is available for the prior provisional0.800 lower-lobe span; the earlier active-key R0.750 versus E2 R0.800 study remains historical evidence, not a fresh active-key measurement here. No lower-lobe activation or acceptance was implied.

After E3 regeneration, fresh native interference detection explicitly listed all six E3/E10/E11/E12/E2/E5 and returned No interferences. Restored all six visible, turned off diagnostic section and used Zoom to fit. B offsets unchanged (Fastened1+0.1, Fastened2-1.65, hub2.4). E3 trial active, E2 recess0.8 unchanged, E10 lower lobes suppressed. No replacement seat, source-confirmed retention, physical end-play acceptance, version or commit. Direct gap measurements and reversibility gates are now recorded; retention assumptions and recess/source interpretation remain open.


## Allocation B provisional static-seat checkpoint recorded 2026-12-08

User authorized recording B with explicit assumptions. Created and verified named Onshape version `E-stack B - PROVISIONAL static seat - assumed retention`, version ID `d1488879a78dab0a1114b2f1`. Immutable study: [allocation B](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/v/d1488879a78dab0a1114b2f1/e/e5d7310a7ac670d0390cb3cf). Full record: `onshape/qa/e_stack_b_provisional_static_seat.md`; register ID `E-STACK-B-PROVISIONAL-2026-12-08` in `onshape/checkpoints.csv`.

Adopted assumptions for the static pose: E11 held against E2 without claiming source-confirmed physical attachment; E2 retained against its flange/recess floor using unchanged provisional lower-face D12 x0.8 recess; E5 retained at its shoulder under unquantified source friction-fit intent; E12 loose and sampled at B rather than self-retained. These unresolved physical/source questions are recorded in both version description and local evidence. The version snapshots the whole document but accepts only the separate-study static pose. Prior statements that no seat was accepted remain historical; this increment accepts a provisional static checkpoint only, without replacing baseline.

Pre-version read-only native inspection reconfirmed study Fastened1+0.1, Fastened2-1.65 and lower-lobe Unsuppress menu. Earlier recorded measured gaps, seating contacts, upper-key span and successful E3 suppression cycle supply the validation evidence; no additional geometry edits or fresh interference claim made while recording the version. Preserved E3 constrainedD9.10 active, E2 recess0.8, baseline seats and all mate offsets; E10 lower keys suppressed. No motion/end-play/manufacturing acceptance or Git commit. Changes to assumptions require a successor checkpoint and affected static rechecks.


## Post-checkpoint E11/E2/E5 retention source audit 2026-12-08

Review only; allocation B immutable version `d1488879a78dab0a1114b2f1` and original baseline preserved. No Onshape operations, geometry edits, mate moves, suppression changes or new fit tests. Re-inspected complete DRW-004 S02 BOM/exploded, S11 E2/E5 and S16 details/assembly annotations, manual8.11.17 printed189-190,192-193,195 (fresh renders for192-193,195), and manual6.2 printed54-55. Original PDF text extraction was used for locating instructions; images were inspected for their photographs and leader context.

Confident resolutions:
- E11 is E2's b3 guard (S02), with S16 plain D22/D9/t0.4 annular geometry. This resolves identity and adjacency, not fastening. No named E11-specific attachment operation or retaining feature was identified in the reviewed pages.
- E5-to-E10 friction-fit intent is explicit in S16. The measured shoulder contact and1.600 upper-key overlap are compatible with that intent. The D9-to-D7.5 shoulder provides a one-direction insertion stop against E5's smaller opening. Keys transfer angular load; neither keying nor shoulder contact alone supplies pull-off retention.
- Manual189 step3 explicitly describes E2's axle as a bush bearing around E1's axle. Manual190 step5 explicitly calls for riveting the E2 gear but names the E1 axle. Thus an E2 gear riveting operation is present in the source; its correct axle/part mapping and resulting retained profile cannot be accepted from that sentence. The small gear/collar photographs support a formed-attachment interpretation as a hypothesis only; no E11 attachment, formed-head dimension or E2 recess depth is identified.
- Manual195 and54 require E3 to rotate freely relative to held E1/E6. Retention must preserve that relative rotation. The five-turn hand-spin procedure is a source operating requirement, not a CAD result or a prescribed numerical face gap. Manual55 places E2 against D2 in the assembly sequence but adds no E11 attachment or E2/E5 retention dimensions.

Remaining contradictions and limits:
- S16 press-fit E2-to-E9 annotation conflicts with S02 assigning E9 to E1 and E11 to E2. Do not silently relabel it E11 or E10, merge E9/E11, or invent a press fit based on it.
- S11 specifies E2's D12 face feature without its depth. The lower-face0.8 recess and E10 flange seating remain B assumptions, not source-confirmed retained geometry. E2 pull-off restraint and any formed/riveted profile remain unresolved.
- E11 may be attached or loose; adjacency/photos do not decide. B's held-against-E2 snapshot remains an explicit static assumption. No clip, groove, rivet, adhesive, interference allowance or new mate is authorized by this review.
- E5 friction-fit intent can be treated as source-supported, but actual interference, axial holding capacity, installation-depth tolerance and pull-off resistance remain unquantified. B's assumption that E5 remains seated is therefore still provisional.

The audit narrows what is source-supported but does not remove B's attachment/recess/retention assumptions. Next decisive evidence would be a corrected owner-labeled E2/E10/E11 assembly section/operation showing the riveted/retained interface and E11 status, plus a dimensioned E2 recess and E5 fit/depth specification. If unavailable, retain these as explicit reconstruction assumptions and validate a separately chosen retention design later. No successor seat/version is justified solely by these repeated source ambiguities; current B checkpoint remains valid within its stated static scope, E3D9.10 active, E2 recess0.8 preserved and lower lobes suppressed.


## E2 riveting target: E10 versus E1 interpretation 2026-12-08

Review only; no Onshape changes, version edits, baseline moves or suppression changes. Compared high-resolution original manual8.11.17 printed189 step3 and190 step5 photos with DRW-004 S02 BOM/exploded, S11 E1/E2 openings and S16 E8/E10 details. Rendered PDF pages8-9 at240dpi to temporary files and enlarged the gear/bush photos; did not calibrate manufacturing dimensions from the photo grid.

The intended target is strongly inferred to be E10 (the E2/E5 outer bush), rather than the E1/E6 axle E8. This is an evidence-based interpretation of conflicting wording, not a verified author erratum:
- S02 explicitly names E8 as E1/E6 axle and E10 as E2/E5 outer bush bearing. E1 is the gear ID, not a separate axle owner.
- S16 E10 is a short hollow flanged bush, with D6 through-opening, D9 journal, D12 flange and opposed key pairs. E8 is a long stepped axle with an approximately D5.9 bearing region that can enter E10's nominal D6 bore.
- Manual189 step3 calls for the E2 axle ID to run as a bush bearing around the E1 axle OD. Its accompanying photo shows a separate small ring gear and a short hollow flanged bush with opposed small pin/key details. Manual190 shows that same type of bush installed in the ring gear, photographed from both sides, retaining a conspicuous central through-opening. That morphology agrees with E10 rather than the long E8 axle. No pixel-derived dimensions are accepted.
- S11 E2 D9 opening, R0.8 reliefs at radius4.5 and D12 face feature correspond to E10's D9 body/lower R0.75 key pair/D12 flange. E1 instead has its nominal D6/R1 keyed opening corresponding to the smaller E8 interface. Directly interpreting the photographed E2 attachment as E2 bonded to E8 would leave its D9 opening unsupported and defeat the separately described nested bearing role unless an unshown intermediate part were invented.

Confidence boundary: accept E10 as the best-supported intended meaning of the E2 axle in this riveting operation, and record an inferred E2-to-E10 fixed attachment intent for future assembly modeling. This is stronger than the earlier blanket statement that the target could not be identified; the original conflicting sentence remains preserved as source evidence. It does not establish the precise attachment manufacturing method/profile. Photos show opposed small pin-like pieces/details and formed-looking areas, but do not uniquely distinguish separate rivets, keyed inserts or peened integral lobes. Do not automatically interpret the currently modeled lower lobes as finished rivet heads.

What can confidently be modeled from this review: retain separate E2 and E10 owners, their coaxial/keyed mating role and existing drawing-qualified nominal profiles. A future isolated assembly may explicitly represent the inferred E2-to-E10 fixed relationship without inventing retaining hardware. The E2 gear and E10 bush should not be rigidly joined to E8 merely to follow the manual's E1 wording. Current B mates already provide a static snapshot; no additional mate is needed or added here.

What cannot yet be modeled as source-confirmed: rivet hole diameter/pitch, pin count/length, head diameter/height, peening allowance, formed lobe profile, local countersinks, axial clamp preload or holding strength. E2 recess depth/side0.8 and exact retained axial seat remain provisional. E11 does not appear as a uniquely identified component in the riveting photos, so this operation does not establish E11 attachment. S16's E2/E9 press-fit annotation remains a separate unresolved identity conflict, not automatically corrected by the E10 interpretation. E5 friction-fit retention assumptions are unchanged.

Allocation B immutable checkpoint `d1488879a78dab0a1114b2f1` and baseline preserved. Its explicit assumption description is not rewritten retrospectively. E3 constrainedD9.10 remains active, E2 recess0.8 unchanged, lower lobes remain suppressed. No new geometry or successor checkpoint is justified until the retained detail is specified or separately adopted as a reconstruction decision.


## Separate E2/E10 inferred fixed-attachment study 2026-12-08

Created [CHK - E2 E10 inferred fixed attachment - B - PROVISIONAL](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/5f71b93ef3f532548a522003), a duplicated six-part assembly tab in Main with the same owning geometry and B pose. Inspected copied Fastened3: E10 connector2 to E2 connector5, X/Y0, Z-0.3, rotation0, Fastened. Renamed it `CHECK ONLY - E2 to E10 fixed - INFERRED riveting intent`; it already supplies the fixed relationship, so no redundant constraint or hardware geometry was added. Native assembly Description records the inference and limitations. New copy retains six instances and11 mate features.

Read-only inspection confirmed copied hub2.4, E11+0.1 and E12-1.65. Fresh native all-six interference check explicitly listed E3/E10/E11/E12/E2/E5: No interferences. E10 lower feature Unsuppress menu verified final suppression. No owner geometry/dimension edits, suppression toggles or mate-offset changes. E3 constrainedD9.10 and E2 recess0.8 preserved. Original B study, immutable version d1488879a78dab0a1114b2f1 and baseline seats untouched. No new face-gap measurements claimed.

Evidence: `onshape/qa/e2_e10_inferred_attachment_study.md`; tab register `CHK:DRW-004:E2-E10-INFERRED-FIXED`. Qualitative inferred E2/E10 attachment is represented only in the copy. Rivet/formed geometry, source-correct E2 retained axial seat, E11 attachment and E5 holding remain unresolved. No new seat acceptance, successor version, motion/strength validation or Git commit.
