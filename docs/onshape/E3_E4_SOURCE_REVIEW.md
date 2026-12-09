# E3 and E4 source reconciliation

Reviewed 2026-11-28 for KIN-CARRIER-01. This is a visual source review of DRW-004 Rev 8.1 Sheets 2, 12, 13 and 14. Current CAD dimensions below come from recorded component evidence, not a new live measurement. Detailed modeling and acceptance remain pending.

## Main findings

E3 is the larger full carrier gear. E4 is the smaller annular gear fastened to it. Sheet 14 visibly shows the two concentric toothed outlines, the ring opening, and four joining pins. The Sheet 2 BOM lists one E3 223T, one E4 188T, and four E7 joining pins. These are explicit source claims; tooth geometry has not been independently counted or validated in this review.

The recorded E4 owner is a solid 105.2 mm disc. It does not represent the annular E4 on Sheet 13 and needs correction in its existing owning Part Studio. Preserve its stable identity and linked instances. Do not promote review-only proxies to duplicate physical owners.

## Dimension and identity decisions

| Item | Source evidence | Decision before detailed modeling |
| --- | --- | --- |
| E3 identity | S12 left view labeled E3; S02 BOM 223T | Retain E3 as the full carrier gear, quantity one |
| E3 diameter | S12 left E3 has no explicit diameter; existing 105 mm is image-based | Keep 105 mm visibly provisional. Do not replace it with 105.2 mm as a confirmed dimension |
| E3 thickness | S12 shows an undimensioned left edge view; 1.6 mm is dimensioned on the right pattern | Existing 1.6 mm remains inferred until corroborated for E3 |
| E3 holes | Left S12 visibly has central hole, four peripheral holes and a lower off-axis hole; dimensions appear on the right pattern | Detail these only after confirming which right-pattern callouts transfer to E3; record transferred dimensions as inferred |
| E4 outside diameter | S13 E4 outer radius R50.19 | Change recorded 105.2 mm envelope to nominal OD 100.38 mm; retain R49.77 root reference for later teeth |
| E4 opening | S13 E4 diameter 85 | Replace filled center with a through opening of diameter 85 mm |
| E4 joining holes | S13 diameter 3.0 and 65.1 mm vertical center spacing, four holes shown | Add four holes; vertical spacing is explicit, horizontal spacing and centering require confirmation. Existing +/-32.55 mm square placement is an inference |
| E4 thickness | S13 left E4 edge view is undimensioned; right template is 1.6 mm | Do not claim 1.6 mm is explicitly dimensioned for finished E4; verify against stack and other source evidence |
| E4 cut template | S13 note says 0.5 mm gear radius oversize; R50.69 outer reference | Treat as manufacturing reference, nominal OD 101.38 mm, not a second mechanism occurrence. Confirm other template dimensions separately |
| S12 right pattern | Label says e4 sheet metal cut pattern; R52.60/R51.89, center diameter 9, peripheral diameter 3, diagonal 40.0, off-axis diameter 4, thickness 1.6 | Conflict with S13 E4/template geometry. Its similarity to E3 suggests a possible source label error; this is an interpretation, not an accepted correction |
| E7 versus E12 | S14 detail labels E7 x4, assembly says rivet E12 x4; S02 calls E7 joining pins and E12 an E5 washer | Use E7 as the working joining-pin identity, supported by BOM and detail. Preserve conflicting E12 note as a source issue; do not insert four E12 washers as joining pins |
| E7 geometry | S14 head diameter 5, stem diameter 3, R0.5, overall 4.8, axial callouts 1.10 and 3.20 | Resolved by enlarged S14 detail:1.10 measures straight head wall to fillet tangent; add R0.5 axial extent for1.60 overall head height. Stem3.20 + head1.60 = total4.80 |

## Assembly manual follow up

Reviewed section 6.2 printed pp54-58 and section 8.11.17 printed pp182-195. Printed p191 and p192 were also rendered and inspected visually. The full manual text search found no direct statement identifying the disputed S12 pattern or separate finished thickness specifications for E3 and E4.

- **Identity corroborated:** p191 step 7 photographs E3 as a full disc with a central hole, four peripheral holes and one off-axis hole. P192 steps 9-10 photograph E4 as an annular blank and finished toothed ring. This supports the S12-left/S13-left identification and strengthens, but does not prove, the interpretation that S12-right is an E3 pattern mislabeled E4.
- **Thickness corroborated only at general level:** p191 step 6 discusses E3 warping and states that meshing gears are 1.6 mm thick. Together with the pattern thickness callouts this supports retaining 1.6 mm as a provisional nominal thickness for both E3 and E4. It does not establish individually specified or measured finished thicknesses. Keep both marked inferred, not source-dimension verified.
- **Oversize confirmed as fabrication allowance:** p192 step 9 calls for 1 mm oversize F1/E4 blanks. This is consistent with S13's 0.5 mm radial oversize (1 mm diametral); use S13's explicit radii rather than the prose alone to define the template. The blank is not an extra mechanism part.
- **Conflicting manual diameters:** p191 step 8 describes E3 diameter 100 mm and E4 diameter 120 mm, while its own E4 detail shows R50.19/R49.77 and S13 gives nominal OD100.38 mm. Do not use the prose diameters to resize either owner. They remain conflicting source evidence, potentially from another configuration or a text error; the cause is unconfirmed.
- **Gear interfaces:** p191 step 7 pairs E3 with M3 and step 8 pairs E4 with F1. Earlier prose on pp55 and 183 instead names M2/E3. Preserve that existing interface conflict; this review does not resolve it.

**Decision:** E4 can be corrected to the S13 annular envelope. Use 1.6 mm for each gear only as an editable, inferred thickness. Keep E3 OD105 mm provisional, and do not automatically transfer S12-right R52.60, holes or thickness as explicit E3 dimensions. Final resolution requires another dimensioned revision, original CAD or actual measurements; raster/photo proportions cannot establish finished thickness.

Manual source: [internal plate manufacturing section](../../ref/manual/pdfs/manual_sec81117%20Internal%20Mounting%20Plate_p182-195.pdf), especially printed pp191-192; [back/internal plate assembly](../../ref/manual/pdfs/manual_sec62_back_internal_plate_subassembly_p54-58.pdf).

## What changes in the model

1. Inspect the live E3 and E4 owners and record actual dimensions before edits. Preserve their rotation-axis origins and existing links.
2. Correct E4 to the S13 annular envelope: OD 100.38 mm and ID 85 mm. Keep teeth deferred and thickness explicitly provisional until reconciled.
3. Establish the shared four-pin hole pattern from S13 and matching E3 evidence. Confirm horizontal spacing instead of treating the square layout as dimensioned fact.
4. Detail E3 center and off-axis interfaces after the S12 pattern identity is resolved. Keep diameter and thickness estimates editable and flagged.
5. Detail E7 and verify stack thickness, stem engagement and head seating. Do not resolve the axial discrepancy by silently stretching a segment.
6. Revisit the existing E3/E4 working assembly. Its -1.6 mm mate offset is provisional; place the actual mating faces together and check pin engagement. Update the linked S14 review from that working assembly.
7. Prepare a grouped native drawing with E3, E4, E7 and an assembly section. Independently measure openings, hole centers, thicknesses and pin seats; record values separately from source callouts.

## Source questions still open

- Is the S12 right pattern actually an E3 blank mislabeled E4, or a different fabrication stage? Need corroboration from assembly instructions or another revision before transferring its dimensions.
- What are the finished E3 and E4 thicknesses and E3 outside diameter?
- Does the four-hole pattern have confirmed horizontal spacing and center symmetry?
- E7 nominal profile is now reconciled below. Riveted deformation and assembled axial seating remain unchecked.

These questions do not prevent correcting E4's clearly dimensioned annular bounds. They do prevent accepting the complete detailed carrier stack.

## Source pages and progress

- [Sheet 2 BOM and exploded assembly](../../ref/drawings/DRW-004-IP-Plate-Gear-Assembly/ip_page2.png)
- [Sheet 12 E3 and disputed pattern](../../ref/drawings/DRW-004-IP-Plate-Gear-Assembly/ip_page12.png)
- [Sheet 13 E4 and oversize template](../../ref/drawings/DRW-004-IP-Plate-Gear-Assembly/ip_page13.png)
- [Sheet 14 E3/E4 and E7](../../ref/drawings/DRW-004-IP-Plate-Gear-Assembly/ip_page14.png)

- [x] Visually compare the four source sheets and distinguish E4 from the cut templates.
- [x] Record required corrections and unresolved source dimensions.
- [ ] Corroborate remaining dimensions and resolve the S12 pattern label.
- [ ] Inspect live owner geometry and implement the reconciled detail package.
- [ ] Measure, draw and review the updated carrier assembly.

Return to the [carrier milestone tracker](CARRIER_MILESTONE.md). The overall source-reconciliation stage remains open.

## E4 correction applied 2026-11-28

User authorized the S13 annular correction with provisional thickness1.6 mm. In the existing [E4 owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/9273d2e7f3a7d2bf2f1de58a), changed the original envelope outside-diameter parameter from105.2 to100.38 mm and retained its1.6 mm thickness. Added a Top-plane sketch with an origin-centered diameter85 mm circle and a through-all Remove feature in the direction intersecting the part. The saved Part Studio visibly contains one annular E4 part. The corrected ring was also observed in the existing S14 E3/E4 working assembly.

Model parameters and ring appearance were checked in the UI; independent Measure values and native drawing dimensions remain pending. No holes, teeth, labels or mate offsets were changed, and no accepted named version was created. Existing provisional assembly seating remains unverified.

E3 was not edited. Its OD105 mm and thickness1.6 mm remain estimates; the S12 pattern identity and transfer of its hole dimensions remain unresolved. These earlier source questions remain open even though E4's annular bounds have now been corrected.

## E4 dimensional verification and joining hole review 2026-11-28

Onshape Measure on the saved E4 owner reported outside circular edge diameter100.380 mm and inside circular edge diameter85.000 mm. Selecting the two outer rim edges reported center distance1.600 mm, minimum distance1.600 mm, zero X/Y center offsets and Z separation1.600 mm in magnitude. These verify the modeled bounds and thickness independently of the feature input fields. The1.6 mm source thickness remains inferred; measurement does not resolve its historical finished value.

Sheet13 joining-hole findings:

| Property | Evidence classification | Modeling conclusion |
| --- | --- | --- |
| Four holes | Four circular holes in the finished E4 plan and isometric views; four E7 joining pins supported by S02/S14 | Four joining holes are supported |
| Diameter3.0 mm | Explicit leader to upper-right hole; no 4X/equal-hole note visible | Use3.0 mm as the working repeated-hole diameter, recording equal diameters for the other three as an interpretation supported by the matching pin stems |
| Right-hand vertical separation65.1 mm | Dimension extension lines terminate at upper-right and lower-right hole centers | Confident explicit center-spacing constraint |
| Horizontal separation65.1 mm | No corresponding width dimension | Provisional only; do not label source-dimension verified |
| Centered square and mirror symmetry | Illustrated arrangement about the gear center, no explicit locating dimensions or symmetry constraints | Reasonable editable reconstruction, not a fully dimensioned location |
| Countersinks or counterbores | No separate callout or stepped section | Do not add such features |

Recommended next geometry is a separately suppressible native hole feature: four straight through-holes with working diameter3 mm. A centered square layout at X/Y=+/-32.55 mm can be used if explicitly marked provisional, with independent horizontal and vertical spacing parameters so a later correction does not require rebuilding the feature. The vertical separation65.1 mm is explicit; centering, horizontal separation65.1 mm and three repeated diameters are inferred. Reference the common rotation-axis origin and keep the present assembly pins provisional until actual hole alignment and axial seating are checked. No holes were cut in this review.

For that provisional square, center radius is46.03265 mm. A1.5 mm hole radius leaves nominal radial ligaments2.03265 mm to the85 mm opening and2.65735 mm to the100.38 mm outside envelope (2.23735 mm to the S13 R49.77 root reference). This establishes geometric plausibility only, not source confirmation, strength or manufacturing acceptance. The S12 40.0 mm diagonal must not be substituted for this radius while the S12 pattern identity is unresolved.

- [x] Independently measure E4 OD, ID and axial thickness in Onshape.
- [x] Classify hole count, diameter and spacing evidence.
- [ ] Add the reviewed hole feature with inferred constraints visibly marked, when modeling proceeds.
- [ ] Verify the resulting holes against E7 instances and reconcile the E3 matching pattern.

## Four joining holes added and aligned

Added four diameter3 mm circles to Sketch2 on a centered construction rectangle, width65.1 mm and height65.1 mm, in the existing E4 owner. Each circle has a driving diameter3 mm dimension and its center is constrained to the corresponding construction corner. The lower two centers required explicit coincidence constraints after the first alignment check exposed an offset. The native sketch became fully defined after those corrections.

The separately suppressible through-all Remove is named `E4 - 4x D3 through - PROVISIONAL width and centered symmetry`. Horizontal spacing and centered symmetry remain inferred reconstruction choices authorized by the user. The65.1 mm vertical spacing is explicit on S13. These constraints define the model without upgrading source confidence. The1.6 mm thickness remains provisional; E3 geometry was unchanged.

In the existing S14 working assembly, Onshape Measure compared each E4 hole circular edge with the corresponding E7 envelope circular edge:

| E7 occurrence | Nominal hole XY in assembly mm | Measured center distance mm |
| --- | --- | --- |
| E7 <1> | -32.55, -32.55 | 0.000 after center correction |
| E7 <2> | +32.55, -32.55 | 0.000 after center correction |
| E7 <3> | +32.55, +32.55 | 0.000 |
| E7 <4> | -32.55, +32.55 | 0.000 |

Measure also reported E4 hole diameter3.000 mm and the selected circular edge centers at Z3.200 mm. All four holes propagated into the existing working assembly. No E7 mates or owning E7 geometry were changed.

**Acceptance limit:** axes align at the current provisional placements. E7 is still a diameter5 mm cylindrical envelope rather than a detailed diameter3 mm stem with diameter5 mm head. The measured1.000 mm minimum separation between the concentric circular boundaries reflects the diameter difference, not running clearance. Stem engagement, head seating, interference, rivet deformation, source hole-pattern acceptance and the matching E3 holes remain unchecked. No accepted named version or manufacturing claim was created.

- [x] Add four diameter3 mm through-holes on the authorized provisional square.
- [x] Mark horizontal spacing and symmetry provisional in the native feature name.
- [x] Verify all four E7 axes align with the holes by independent circular-center measurements.
- [ ] Detail E7 and E3 joining interfaces, then check axial seating and actual fit.

## E7 axial dimensions reconciled

Enlarged visual inspection of the vector S14 detail resolves the apparent4.8 versus4.3 conflict. The1.10 mm dimension's upper extension line aligns with the upper end of the straight cylindrical head wall, at the tangent to the R0.5 top-edge round. It does not align with the top planar face. Its lower extension line is the head underside. The3.20 mm dimension spans head underside to stem end, while4.8 spans top face to stem end.

| Parameter | Value mm | Source basis |
| --- | --- | --- |
| Stem diameter | 3.0 | Explicit plan-view callout |
| Head maximum diameter | 5.0 | Explicit plan-view callout |
| Stem length below head | 3.20 | Explicit axial endpoints |
| Straight head wall height | 1.10 | Explicit underside-to-fillet-tangent dimension |
| Top outer edge round | R0.5 | Explicit side-view radius leader |
| Head total height | 1.60 | Derived1.10 +0.50; independently agrees with4.80 -3.20 |
| Overall height | 4.80 | Explicit full-height dimension |
| Top planar diameter | 4.0 | Derived for an axisymmetric R0.5 outer round:5.0 -2*0.5 |

The nominal axisymmetric interpretation is internally consistent:3.20 +1.10 +0.50 =4.80 mm. The earlier conflict was caused by reading1.10 as the whole head thickness; that interpretation is superseded. The manual's internal plate section contains no separate E7 dimension resolving or contradicting this detail.

**Detailed modeling specification, not yet implemented:** retain the existing owner and rotation-axis origin. Make a diameter3 mm stem3.20 mm long, add a coaxial diameter5 mm head1.60 mm high, and round only the outer top circular edge R0.5. This leaves1.10 mm of straight head wall. Do not round the head underside or the stem shoulder without further evidence. Preserve the current owner's datum orientation when assigning Z so linked mates are not silently shifted; inspect its current geometry first. The final part should remain one solid with total height4.80 mm.

The two provisional1.6 mm gear thicknesses sum to3.20 mm, matching nominal stem length. This is a consistency check, not proof of finished gear thickness, press clearance or riveting stock. Do not add an uncalled0.5 mm stem allowance or change total length to explain the prior misreading. Riveted deformation, actual seating and joining-hole clearance require a later assembly check.

Next: detail E7 from this profile, measure the saved geometry, then recheck all four linked occurrences for axial seating and interference. The E7/E12 label conflict is unchanged; E7 remains the working identity supported by the S02 BOM and S14 pin detail.


## E7 detailed model and seating check 2026-11-28

Implemented in the [existing E7 owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/4bb43be0ae6f1181605e98cc). The original Top-plane sketch and Extrude1 now form the diameter3 mm stem, length3.20 mm. Sketch2 and Extrude2 add a coaxial diameter5 mm head, height1.60 mm; Fillet1 rounds only its outer top edge R0.5. One solid remains. The original axis and stem-end datum are preserved: local X=Y=0, stem end Z=0, head underside Z=3.20, top Z=4.80 mm. No assembly mates were edited.

Independent Onshape Measure observations on saved owner geometry:

| Entity | Measured diameter mm | Center Z mm |
| --- | --- | --- |
| Stem-end circular edge | 3.000 | 0.000 |
| Head underside outer edge | 5.000 | 3.200 |
| Top flat circular edge | 4.000 | 4.800 |

The head underside/top-flat circular centers also measured1.600 mm apart with zero XY offset. Stem length3.200 and overall4.800 mm follow from these measured datum coordinates. Fillet1's saved radius is0.5 mm; the measured top-flat diameter4.000 mm is consistent with that radius. Measure did not independently report the toroidal face's minor radius; radius verification is feature-input plus resulting profile consistency.

### Four-pin seating result: correction required

In the S14 working assembly, each diameter5 mm head underside circular edge measured at Z=1.600 mm:

| Occurrence | Measured center X mm | Measured center Y mm | Measured shoulder Z mm |
| --- | --- | --- | --- |
| E7 <1> | -32.550 | -32.550 | 1.600 |
| E7 <2> | 32.550 | -32.550 | 1.600 |
| E7 <3> | 32.550 | 32.550 | 1.600 |
| E7 <4> | -32.550 | 32.550 | 1.600 |

E4's outer top circular edge measured diameter100.380 mm, centered at X=Y=0, Z=3.200 mm. Temporarily hiding E3 and E4 exposed the linked stepped pins; both plates were restored afterwards. Front and isometric views show all four heads occupying E4's thickness. Their shoulders are1.600 mm below E4's outer face. The existing provisional mates therefore fail head seating. Required next correction is to move all four pins +1.600 mm along assembly Z so their head undersides meet E4 at Z=3.200; this would put the stem ends at Z=0 and nominal3.20 mm stems through the two provisional1.60 mm plates. This correction is documented, not applied.

The four measured XY centers retain the previously checked E4 hole alignment. Diameter3 stems and diameter3 holes have zero nominal diametral clearance; this is nominal geometry only. E3 is still a filled envelope without matching joining holes, so stem/E3 interference remains and full assembly fit is not accepted. E3 finished dimensions, E4 thickness, horizontal hole spacing, centered symmetry, and E7/E12 identity remain subject to their earlier qualifications. No interference-tool volume result, manufacturing fit, riveting deformation, accepted version, or motion validation is claimed.

- [x] Model E7 resolved profile while preserving datum.
- [x] Measure saved owner diameters and axial coordinates.
- [x] Check all four linked head shoulder locations against E4.
- [ ] Correct four provisional pin axial placements by +1.600 mm in assembly Z.
- [ ] Resolve/model E3 joining holes and recheck seating/interference with both plates.


## E7 mates corrected and E3 joining-hole plan 2026-11-28

User authorized +1.60 mm axial movement of all four E7 occurrences. Edited each existing `provisional - E7 1` through `provisional - E7 4` fastened mate. With their existing connector orientations, reducing the displayed local Z offset from1.6 mm to0 mm produces the requested +1.6 mm movement along assembly Z. Retained each mate's XY offsets, connector references and zero rotation. Owners and datums were unchanged.

Independent Measure on each saved head underside outer circular edge returned diameter5.000 mm and the following centers:

| Occurrence | X mm | Y mm | Z mm |
| --- | --- | --- | --- |
| E7 <1> | -32.550 | -32.550 | 3.200 |
| E7 <2> | 32.550 | -32.550 | 3.200 |
| E7 <3> | 32.550 | 32.550 | 3.200 |
| E7 <4> | -32.550 | 32.550 | 3.200 |

E4's outer top circular edge independently measured diameter100.380 mm, center(0,0,3.200). The four head undersides therefore coincide with E4's outer plane at their retained aligned XY centers: nominal head seating passes. All four heads visibly stand above the ring after correction. The upper pin's top-flat edge also measured diameter4.000 mm at Z4.800. Stem ends now nominally lie at Z0 from the preserved3.20 mm stem length. This supersedes the earlier seating-failure state; it does not establish whole-assembly fit. E3 still contains solid material along the four stems. No interference-volume or clearance acceptance is claimed.

### E3 matching joining holes: ready as a flagged reconstruction

Revisited the original Sheet12 PNG: the E3 left view visibly has four peripheral holes, a central hole and a lower off-axis hole. The right view remains labeled E4 sheet metal cut pattern and contains the diameter3 and40.0 diagonal callouts. Its identity is still unresolved; do not treat those dimensions as confirmed E3 values or substitute40.0 for the working assembly pattern.

Recommended implementation in the existing E3 owner, preserving its functional origin and links:

1. Add an origin-referenced, fully constrained sketch with four diameter3 mm circles at X/Y=+/-32.55 mm. Dimension horizontal and vertical spacing separately at65.1 mm. This transfers the current E4/E7 assembly pattern, rather than asserting a resolved Sheet12 E3 specification. Even the vertical65.1 mm is explicit for E4 only; its use on E3 is an assembly-derived inference.
2. Cut all four through the plate with a separately suppressible native Remove feature named `E3 - 4x D3 through - PROVISIONAL transferred E4 pattern`. Keep the existing provisional OD105 mm and thickness1.6 mm editable and unchanged.
3. Do not add the center diameter9 or lower off-axis diameter4 holes as part of this joining-hole task. Their dimension transfer and off-axis placement remain unresolved with the Sheet12 identity question.
4. Measure all four E3 hole centers against E4/E7 in the working assembly, confirm diameter3.000 and through thickness, inspect stem ends at the E3 outer face, and recheck head seating and interference. Nominal diameter3 stem/diameter3 hole gives zero diametral clearance; do not introduce fit allowance without a separate decision.

These four cuts are geometrically feasible within the current E3 envelope: center radius46.03265 mm plus hole radius1.5 mm leaves4.96735 mm to the provisional radius52.5 mm outside envelope. This is neither a tooth-root ligament check nor source confirmation. No E3 geometry was changed during this review. Matching holes can proceed as an explicitly provisional reconstruction; source acceptance still requires reconciliation of Sheet12 or another authoritative dimensioned source.

- [x] Apply +1.600 mm assembly Z correction to all four E7 mates.
- [x] Independently confirm all four head underside planes coincide with E4 at Z3.200.
- [x] Review and document the E3 matching-hole implementation and unresolved source evidence.
- [ ] Add provisional E3 joining holes and perform the combined fit check.


## E3 joining holes and six-part fit verification 2026-11-29

On reconnect, the existing [E3 owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/53105066fcc354dba33b5105) already contained Sketch 1 and the separately suppressible native feature `E3 - 4x D3 through - PROVISIONAL transferred E4 pattern`. Its creation was not observed in this session; no duplicate cut was added. Inspected the saved sketch: four diameter3 circles on a65.1 by65.1 construction pattern. Inspected the cut: Solid Remove, Through all, merge scope E3. Both inspection dialogs were canceled without edits. One E3 part remains.

Independent Measure in the [S14 working assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/55defd1412e1763fdc450c56) gave these circular-edge center coordinates. Every E3 and E4 hole measured diameter3.000 mm; each E7 stem-end edge measured diameter3.000 mm and each head underside edge diameter5.000 mm.

| E7 occurrence | Shared X mm | Shared Y mm | E3 upper hole Z mm | E4 upper hole Z mm | E7 stem end Z mm | E7 head underside Z mm |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | -32.550 | -32.550 | 1.600 | 3.200 | 0.000 | 3.200 |
| 2 | 32.550 | -32.550 | 1.600 | 3.200 | 0.000 | 3.200 |
| 3 | 32.550 | 32.550 | 1.600 | 3.200 | 0.000 | 3.200 |
| 4 | -32.550 | 32.550 | 1.600 | 3.200 | 0.000 | 3.200 |

The shared XY values were measured independently on all four holes in each plate and all four pin stem ends and shoulders. They establish coaxial alignment to the displayed0.001 mm precision, rather than zero 3D distance between edges on different axial planes. E3's underside outer circular edge independently measured diameter105.000 mm at center(0,0,0). E4's outer top circular edge measured diameter100.380 mm at center(0,0,3.200). Thus all stem ends are flush with E3's outer face and all head undersides coincide with E4's outer face at the current placements. The four holes were visibly open through both plates with the pins temporarily hidden.

Selected exactly E3, E4 and E7 occurrences1-4 and ran native Check interference. The returned six-instance analysis reported `No interferences`. Nominal static joining alignment, head seating and flush stem-end placement pass for this provisional geometry. This result does not establish source correctness, manufacturing fit, riveting retention or motion. Diameter3 stem/diameter3 holes give zero nominal diametral clearance; flush stems have no projecting riveting stock. No clearance or deformation allowance was added.

All six instances were restored visible after measurement; mate-connector graphics were hidden for inspection and the assembly left in isometric view. No geometry, mate placement, accepted named version or Git commit was created in this session. Remaining work: reconcile E3 finished dimensions and S12 identity, horizontal pattern spacing/centering and E4 finished thickness, then review the unresolved central/off-axis interfaces and prepare grouped native dimensions.


## E3 center and off-axis hole source review 2026-11-29

Scope: review only. No CAD geometry or mates changed. Visually inspected original DRW-004 Sheets3,5,6,11,12,15,16,17,18 and rendered manual printed pp191-195 (section8.11.17). The following separates feature existence, candidate diameter and mounting location.

| Feature | Direct evidence | Corroboration and limit | Modeling decision |
| --- | --- | --- | --- |
| Central circular through bore | S12 left E3 plan/isometric visibly shows a coaxial circular opening; disputed right pattern explicitly labels diameter9.0 | S16 E10 has a nominal R4.5 external step, consistent with a9 mm concentric interface. S15 section and manual p195 show the assembled concentric stack, but do not separately dimension E3's bore or fit | A simple coaxial diameter9 mm through-cut is a well-supported nominal reconstruction. Retain an explicit PROVISIONAL transferred-pattern flag: the numerical callout is still on the disputed right pattern, not independently labeled on finished E3 |
| Single off-axis circular through hole | S12 left E3 plan/isometric shows one additional hole on the vertical centerline below the rotation axis; disputed right pattern labels diameter4.0 | S18 K7 has a diameter4 mounting-end reference and1.6 mm lower axial extent consistent with the carrier plate; the carrier assembly and manual p195 corroborate a separate off-axis mounting location. S18 assembly note instead says rivet K4 base to E3, preserving a K4/K7 identity conflict | Diameter4 mm is a supported nominal candidate, still provisional as an E3 dimension. Exact location and hardware identity require further reconciliation before accepting a positioned cut |
| Off-axis radial position | No center-to-center dimension to the diameter4 hole appears on S12 | S05 and S06 explicitly show27.1 /27.10 mm between the illustrated gear axes, while their prose arithmetic12.81 +0.2 +14 gives27.01 mm. Eccentric/bearing components on S18 mean gear-axis spacing must not automatically be equated with the E3 mounting-hole axis. Existing27 mm placement is an estimate | Keep radius/XY and phase editable and unresolved. A27 or27.1 mm placement would be a flagged estimate, not a source-confirmed hole location |
| Hole form and clocking | S12 depicts plain circles; the extra hole lies on the displayed vertical centerline | No E3-specific countersink, counterbore, thread, keyway, fit tolerance or drilling-depth callout found in the reviewed sources. Raster orientation establishes a presentation convention rather than a dimensioned angular relation to the provisional joining pattern | Use simple through-cuts only. Preserve functional origin and label phase/clocking assumptions; add no manufacturing fit allowances |

The S12 diagonal40.0 dimension connects the center region to a peripheral joining-hole location on the disputed pattern. It does not locate the diameter4 off-axis hole, and must not be substituted for its radius. Its conflict with the current transferred65.1 mm joining square remains unresolved.

**Recommended next modeling increment:** add only the centered diameter9 mm through-bore as a separately suppressible native feature named `E3 - D9 center through - PROVISIONAL S12 pattern transfer`. Keep OD105, thickness1.6, the four joining holes and all mates unchanged. Independently measure the resulting bore and compare the E10 stepped interface before claiming assembled running clearance. The center position and simple through-hole topology are high-confidence; the9 mm nominal size is corroborated inference, not fully resolved finished-part source acceptance.

**Off-axis follow-up:** map the K7/K9/K11 support axes through S15 and S18, reconcile the K4 leader, and distinguish the27.10 mm drawn gear spacing from27.01 mm arithmetic before choosing an E3 hole offset. If a static placeholder is needed earlier, use a separately suppressible diameter4 feature with visibly estimated position; do not describe that as confidently dimensioned. The manual photographs support topology, not precise hole location or dimensional tolerance.

No source-confirmed diameter/offset was promoted to measured CAD metadata in this review. Legacy E3 SCAD bore3.20 and its approximate hole layout were inspected only as historical comparison and are not adopted.


## E3 D9 center bore implemented and E10 check 2026-11-29

User authorized the centered diameter9 through-bore and E10 alignment/fit check. Added native Top-plane Sketch2 with an origin-centered circle and driving diameter9 mm dimension in the existing E3 owner. Added a separate Solid Remove / Through all feature, reversed to intersect the plate, named `E3 - D9 center through - PROVISIONAL S12 pattern transfer`. Preserved the original E3 envelope, functional origin, four joining holes and existing working-assembly mates. One E3 part remains. Tested Suppress and Unsuppress on this new feature; restored it active and verified the context menu again offers Suppress.

Independent Measure on the E3 owner upper bore edge reported diameter9.000 mm at center(0,0,1.600). In the new check assembly, the upper and lower bore edges independently measured diameter9.000 mm at(0,0,1.600) and(0,0,0.000), confirming through thickness and the original axis.

### E10 remains an envelope; detailed fit does not pass

Inspected the existing E10 owner: its only non-default feature remains the simplified envelope. Independent Measure reported diameter12.000 mm at both end edges, centered locally at(0,0,0.000) and(0,0,6.300). It is a solid cylinder, not the stepped and bored E10 on S16. The source R4.5 step has not yet been modeled. E10 geometry was not changed or resized to force acceptance.

Created [CHK - E3 E10 - PROVISIONAL coaxial envelope fit](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/41b4fe5e9d889834b85c7154), containing one linked current-document instance of each existing owner, with no duplicate physical definitions. Fixed E3 and added origin-based connectors and a Fastened mate named `CHECK ONLY - coaxial origins - axial seat PROVISIONAL`. Final connector orientation puts both parts' positive axial extents on the same side of their coincident origins: E3 Z0 to1.6 and E10 Z0 to6.3. This is a deliberate insertion test, not a source-established flange seat or working mechanism placement. The check tab is currently in the E folder.

Independent Measure on the E10 upper circular edge in this check reported diameter12.000 at(0,0,6.300). Both E3 bore edges have X=Y=0, so the circular axes align at the check placement to displayed0.001 mm precision. With both instances selected, native interference detection reports `E10 <1> and E3 <1>` for this engaged orientation. The opposite, non-engaged direction initially gave No interferences because the axial volumes only met at their datum plane; that was not treated as a fit pass and the check was changed to engage through the plate.

**Result:** centered bore diameter/through extent and nominal coaxial alignment pass. Fit with the current E10 envelope fails: diameter12 exceeds diameter9 by3 mm, giving1.5 mm radial overlap where engaged. This cannot determine the clearance or seating of the future detailed E10. Even nominal diameter9/diameter9 interfaces would have zero designed diametral clearance until a fit decision is made. The source's stepped profile, shoulder axial location and internal bore must be implemented and measured before accepting the interface.

E10 was restored visible in the check assembly; check connector graphics hidden. Existing working assemblies were not given a second E10 occurrence or modified mates. No accepted named version, manufacturing fit or motion acceptance, or Git commit was created. Next: source-review and detail the existing E10 owner while preserving its datum, then repeat axial-seat and interference checks with the actual stepped hub. Off-axis E3 hole remains deferred.


## E10 axial profile detailed and E3 seat rechecked 2026-11-29

Updated the existing E10 owner, preserving its axis and original flange-underside datum at local Z0. Reviewed the complete S16 PNG and enlarged axial dimension leaders. The1.1 dimension spans flange thickness,4.7 spans flange underside to the upper shoulder,3.6 spans flange top to that shoulder, and6.3 is overall height. Thus4.7 =1.1 +3.6 and the upper section height is6.3 -4.7 =1.6 mm. The0.4 marks with surface-texture symbols are not chamfer dimensions and were not modeled as such.

| Axial region | Nominal outside diameter mm | Local Z range mm | Basis |
| --- | --- | --- | --- |
| Flange | 12 | 0 to1.1 | S16 explicit diameter12 and thickness1.1 |
| Main body / E3 nominal interface | 9 | 1.1 to4.7 | S16 R4.5,3.6 section height and4.7 shoulder height |
| Upper section | 7.5 | 4.7 to6.3 | S16 R3.75; height derived6.3 -4.7 |
| Through bore | 6 | 0 to6.3 | S16 explicit diameter6 and through opening in plan/isometric |

Native implementation retains the existing envelope feature as the D12x1.1 flange; Sketch1/Extrude1 add D9x3.6, Sketch2/Extrude2 add D7.5x1.6, and Sketch3/Extrude3 remove the D6 through-bore. Explicit concentric constraints relate all three sketch circles to the flange/main-body axis. Initial independent measurements caught a0.121 mm X/Y sketch offset; this was corrected before final acceptance. One solid remains. No transformations were baked into the owning geometry, and no replacement owner was created.

Final independent owner-edge measurements:

| Edge | Diameter mm | Center X/Y mm | Center Z mm |
| --- | --- | --- | --- |
| Flange underside outer | 12.000 | 0.000 /0.000 | 0.000 |
| Flange top outer | 12.000 | 0.000 /0.000 | 1.100 |
| Main body upper outer | 9.000 | 0.000 /0.000 | 4.700 |
| Upper section top outer | 7.500 | 0.000 /0.000 | 6.300 |
| Bore top inner | 6.000 | 0.000 /0.000 | 6.300 |

### Seated interface check

Reused the existing two-owner check assembly. The old origin-coincident insertion is unsuitable for the new shoulder because it puts the flange inside E3. Updated only its check-only Fastened mate: local Z offset+1.1 mm with existing connector orientation moves E10's origin to assembly Z-1.1. Verified the direction by geometry measurements; the opposite sign had moved E10 upward and was corrected. The original production/working assemblies and their mates were not edited.

With E3 fixed at Z0 to1.6, the final E10 flange shoulder is at Z0 and the D9 body spans Z0 to3.6. Independent Measure in the seated check returned:

- D12 flange top edge center(0.000,0.000,0.000), coincident with E3's previously measured underside plane at Z0.
- D9 main body upper edge center(0.000,0.000,3.600).
- D7.5 upper top edge center(0.000,0.000,5.200).

E3's bore was previously independently measured D9.000 at XY0, with upper/lower edges Z1.600/Z0.000; E3 geometry and its fixed placement were unchanged. The nominal mating axes therefore coincide, the flange shoulder seats against the plate underside, and the D9 section fully spans the1.6 mm bore. Native Check interference with exactly E3 and E10 selected now reports `No interferences`. Both parts were restored visible. This supersedes the solid-envelope interference result for this seated axial-profile check.

**Acceptance limit:** the nominal axisymmetric stepped-profile fit and shoulder seating pass. D9/D9 has zero designed diametral clearance; the result does not establish a running or manufactured fit. S16's small R0.5/R0.75 keyed lobes and the0.8 axial detail have not been reconstructed in this stepped-profile increment. Their positions, mating keyed features and clearances still need a separate interface review before full E10 detail acceptance. E3's bore dimension remains a provisional S12 transfer. No full mechanism, motion, manufacturing or accepted-version gate was claimed. No Git commit was created.


## E10 keyed-lobe review before modeling 2026-11-29

Review only: no native features or mates changed. Re-inspected complete original S16 and enlarged E10 top, side, underside and isometric views, plus S11 E5's mating opening. Dimensions below distinguish explicit callouts from the editable reconstruction needed to locate arcs.

| Item | Evidence | Confidence / implementation conclusion |
| --- | --- | --- |
| Upper lobe radius | S16 R0.50 leader points to the small left-hand protrusion on the R3.75 outline | Explicit radius for the indicated lobe. Two opposed protrusions are visible; applying equal R0.5 to the opposite one is an inferred repetition |
| Upper pair topology | Left/right protrusions shown on the upper outline; side view has their upper-section edges; isometric shows an outward projection | Additive keyed protrusions, not bore cuts. Two opposed lobes are supported |
| Upper lobe centers | Arc junctions lie near the R3.75 circle at horizontal centerline, without a separate center-radius dimension | Centers at(+/-3.75,0) are a reasonable nominal reconstruction, not independently dimensioned coordinates. Keep radial placement editable and flagged |
| Upper axial extent | Side-view lobe edges follow the upper section; overall6.3 and shoulder4.7 already reconciled | Z4.7 to6.3 is the supported upper-section interpretation, height1.6 derived. No separate key-length callout; flag the transferred extent |
| Lower lobe radius | S16 R0.75 leader points to the bottom protrusion beside the R4.5 body; opposed top protrusion also visible | Explicit radius for indicated lobe; equal opposed repetition inferred |
| Lower axial extent | Side view shows a short protruding rectangle above flange top with0.8 axial callout | Height0.8 above the flange is well supported; with current datum this gives Z1.1 to1.9. Associating this rectangle with the R0.75 pair is the multi-view interpretation |
| Lower lobe centers and phase | Top/bottom arcs at the body outline, paired across vertical centerline; upper pair is left/right | Centers at(0,+/-4.5),180-degree pair spacing and90-degree relative phase are plausible reconstruction constraints. No explicit locating radius or angular dimensions establish them numerically |
| E5 mating opening | S11 E5 bore R3.8 with two opposite R0.5 relief lobes; S16 says friction fit E5 to E10 | Supports the upper R0.5 keyed interface. Nominal round-bore diametral difference is7.6-7.5 =0.1 mm, but this does not establish keyed-lobe clearance, axial seating or a tolerance class. E5 relief centers and actual native geometry still need review/measurement |
| Extra finishing details | No lobe-specific chamfer, edge fillet or tolerance callout identified | Do not invent blending fillets, key clearance or manufacturing compensation;0.4 texture symbols are not chamfer sizes |

### The lower pair conflicts with the current E3 bore

Under the nominal reconstruction of R0.75 lobe centers on R4.5, the radial extreme is5.25 mm, beyond E3's4.5 mm bore radius by0.75 mm. In the current shoulder-seated check assembly, E10 local Z1.1-1.9 maps to assembly Z0-0.8; E3 occupies Z0-1.6. Thus these lower protrusions would overlap E3 material in the lower0.8 mm of its bore. This is a geometric prediction from proposed lobe placement, not an executed native interference test.

S12 depicts a simple circular E3 center opening and does not supply matching keyed relief dimensions. Therefore do not silently enlarge E3's D9 bore, cut matching reliefs, move the working stack or omit the lower pair while claiming complete E10. The earlier native No interferences result remains valid for the explicitly limited axisymmetric model; it does not validate the proposed keyed body.

### Recommended next increment

The upper R0.5 pair can be modeled as a separately suppressible, explicitly provisional native addition after choosing editable radial-center and phase parameters: nominal centers(+/-3.75,0), Z4.7-6.3. Union circles with the existing upper section so overlapping inner portions do not create separate solids. Treat this as reconstruction, then compare with a similarly sourced E5 keyed opening. Preserve E10's axis and flange-bottom datum.

Prepare the lower pair as a separate provisional feature specification (R0.75, nominal centers(0,+/-4.5), local Z1.1-1.9), but defer activating it in the accepted fit configuration until the E3 relief/seating conflict is resolved. Revisit S12/S15 and assembly evidence to determine whether E3 needs a keyed opening, the lower pair has a different function/location, or the provisional seat must change. No source in this review resolves that choice. Neither pair's center placement, phase nor manufactured fit is promoted to source-verified status.


## E10 upper lobes implemented; E5 prerequisites reviewed 2026-11-30

Completed the previously started Sketch4 in the existing E10 owner. Two circles have a driving diameter1 mm / equal-radius constraint, horizontal centerline constraints and center-to-upper-circle coincidence constraints. This defines nominal centers at(+/-3.75,0). Added one native Solid Add / Blind1.6 mm feature in the reverse direction from the upper face Z6.3, named `E10 - upper 2x R0.5 lobes - PROVISIONAL centers and extent`. The saved model remains one solid. The original axis, flange-bottom datum, stepped profile and bore are retained; the lower R0.75 pair was not added.

Independent Measure on saved lobe arcs returned:

| Arc | Radius mm | Center X mm | Center Y mm | Center Z mm |
| --- | --- | --- | --- | --- |
| Left upper | 0.500 | -3.750 | 0.000 | 6.300 |
| Right upper | 0.500 | 3.750 | 0.000 | 6.300 |
| Right lower | 0.500 | 3.750 | 0.000 | 4.700 |

Both lobes share the same sketch plane and1.6 mm extrusion. Upper/lower measured centers confirm the intended Z4.7-6.3 extent. Suppressed the new feature: lobes disappeared while the underlying stepped/bored hub and one part remained. Unsuppressed and visually verified both lobes restored. Returned to E10 after inspecting E5; the named feature and one-part tree remained present. Feature left active. No full keyed-fit pass, accepted version or Git commit was created.

### What E5 needs before a keyed fit check

Live-inspected the existing E5 owner on2026-11-30: it still has only the original envelope feature and is visibly a solid disc. No center bore or keyed relief cuts exist. E5 geometry was not changed in this task.

Re-inspected original S11: E5 has an R3.8 center opening (nominal diameter7.6), two opposed R0.5 reliefs, and dimensioned1.6 mm gear thickness. S16 associates E5 with E10 by the friction-fit note. These support the following next increment in the existing E5 owner:

1. Add an origin-centered D7.6 through-opening, preserving the current part identity and datum.
2. Add two R0.5 through-reliefs as a separately suppressible provisional feature. Keep relief-center radius independent of bore radius and explicitly document the chosen center positions and phase. S11 shows them on its vertical centerline but gives no separate center-spacing or angular dimension. Centers(0,+/-3.8) are an interpretation, not an explicit coordinate callout; do not silently use the E10 centers to force a pass.
3. Independently verify E5 thickness, bore diameter/axis, both relief radii and their center coordinates before assembly comparison.
4. In a check-only placement, align the bore axes and the two reliefs with E10's X-directed lobe pair. If E5 is modeled along source-view Y, a90-degree review/test phase is needed relative to E10's current X convention. Confirm that phase from actual geometry rather than assuming orientation from tab names.
5. Test E5 over the upper E10 section: E10-local candidate seat Z4.7 with E5's1.6 mm thickness extending to Z6.3, while preserving any production placement as separate. Verify shoulder contact and compare both keyed flanks, then run native interference and clearance checks. The existing E2/E5 working stack's provisional axial offsets are not proof of this seat.

The nominal round-bore difference7.6-7.5 gives0.1 mm diametral /0.05 mm radial clearance only on the circular portion. Equal R0.5 key/relief radii do not guarantee flank clearance when center radii differ. No tolerance class or added clearance is specified here. A successful collision check must use the actual keyed E5 opening and recorded phase/seat; the current solid E5 envelope cannot supply that result. The earlier E3/E10 axial-profile pass is not an E5 keyed-fit acceptance.


## E5 provisional keyed opening and E10 fit check 2026-11-30

Added in the existing E5 owner, preserving the original axis, bottom datum and one physical solid:

- Sketch1 and native Through all Remove `E5 - D7.6 through - PROVISIONAL keyed interface`.
- Sketch2 and separate native Through all Remove `E5 - 2x R0.5 reliefs - PROVISIONAL centers and phase`.

S11 R3.8 supports the D7.6 bore; R0.5 supports the relief radius, with opposed repetition inferred. Relief centers were constrained to the bore boundary and vertical axis, nominal (0,+/-3.8). Center radius and phase are reconstruction assumptions, not explicit locating dimensions. This implementation follows the bore radius through references; it does not expose a separate center-radius parameter. No clearance was added to force a fit.

Independent native Measure on saved geometry returned bore D7.600, center(0.000,0.000,1.600); relief radii0.500, centers(0.000,3.800,1.600) and(0.000,-3.800,1.600). Original envelope settings retain D28 and thickness1.6. Cuts extend through all in the positive direction from Top Z0. Both cuts have individual Suppress controls. Suppressed reliefs, then bore, and restored bore then reliefs. Sketch2 references the bore and temporarily fails when the bore is suppressed; restoring the bore resolves it. Final tree has nine features, one part, no error indicator, both cuts active. Suppress the dependent sketch as well if a clean bore-suppressed configuration is required.

Created isolated [CHK - E5 E10 - PROVISIONAL keyed fit](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/75bbddc125c033d305982fde), currently in Source Reviews. Inserted the existing E10 and E5 owners, fixed E10, and added instance-origin connectors with a check-only Fastened mate. Saved settings X0,Y0,Z-4.7, rotate about Z90 degrees. With this connector convention E5 occupies E10-local Z4.7-6.3; the90-degree phase aligns E5's Y relief pair to E10's X key pair. No production/working stack mates were changed.

Independent assembly Measure returned E10 D6 top center(0.000,0.000,6.300) and, with E10 hidden, E5 bore R3.800 top center(0.000,0.000,6.300). E5 thickness1.6 therefore puts its lower face at Z4.7, on E10's previously measured shoulder. Axes and candidate axial seat agree. Restored E10 visible before testing.

Native interference detection with exactly E10 and E5 selected reports **four interference regions**. Selecting a result highlights small regions around the keyed opening. The provisional keyed fit fails despite circular-portion nominal clearance0.1 diametral /0.05 radial. Equal R0.5 key and relief circles at center radii3.75 and3.8 do not clear at both flanks. This result is consistent with the0.05 center-radius mismatch; no quantitative penetration depth or volume was measured. No tolerance, friction fit, motion or manufacturing acceptance is claimed.

Next resolve the source interpretation of the key/relief centers and intended friction-fit allowance before changing either owner. Preserve the current failure as evidence; do not silently enlarge reliefs or move centers. Lower E10 R0.75 pair/E3 conflict remains separate and unresolved. No accepted Onshape version or Git commit created.


## E5/E10 four-flank interference source review 2026-11-30

Review only. Re-opened original local S11 and S16 page PNGs and compared their plan, side and isometric views against the independently measured geometry and saved four-region native interference result above. No Onshape geometry, mate, suppression state or accepted version changed; native interference was not rerun in this review.

### Source-supported geometry and limits

| Item | Source evidence | Decision |
| --- | --- | --- |
| E5 circular opening | S11 R3.8 leader to central opening | Retain D7.6; no supported correction |
| E10 upper round section | S16 R3.75 leader | Retain D7.5; no supported correction |
| Key/relief arcs | S11 R.5 at E5 opening; S16 R.50 at E10 upper protrusion | Retain nominal R0.5 on both; opposed repetition remains inferred from visible pair |
| Arc center positions | Profiles appear centered on their respective main-circle outlines, without center-radius/spacing callouts | Current radii3.8 and3.75 are reconstructions. Neither a shared center radius nor the0.05 difference is explicitly dimensioned |
| Relative phase | Both show opposed keys; S11 source-view pair is vertical, S16 upper pair horizontal | Align pairs in test assembly. Existing90-degree test phase does this; independent view orientations are not an operating90-degree offset |
| Axial seat | E5 S11 thickness1.6; E10 S16 upper section spans4.7 to6.3 | Keep current candidate shoulder seat. Moving axially to avoid flanks would reduce engagement and is not a supported correction |
| Fit requirement | S16 explicitly says friction fit e5 to e10 | Qualitative fit intent only. No tolerance, interference amount, material-dependent allowance or finishing operation is specified by these sheets |
| Surface marks |0.4 surface-texture symbols | Do not turn into chamfers or relief clearance |

### Why four regions occur without an incorrect bore diameter

Use the already measured nominal 2D profiles after pair alignment: E5 bore radius R=3.8, E10 body radius a=3.75, key/relief radius r=0.5, E10 key center radius a and E5 relief center radius b=3.8. One key intersects the E5 circular bore at x=(R^2+a^2-r^2)/(2a)=3.767, y=+/-0.4997109164. Distance from either junction to its E5 relief center is sqrt((3.767-3.8)^2+y^2)=0.5007993610. This exceeds the relief radius by about0.000799 mm (0.8 micrometers). The equal-radius relief is shifted outward, leaving two small flank wedges per key, hence four across the opposed pair.

This is an analytical result for ideal nominal circles, not a newly measured native penetration depth or interference volume. It supports the observed four-region topology and shows why the round-section0.05 radial gap does not guarantee keyed clearance. The raster drawing cannot resolve or prescribe a submicrometer allowance. Conversely, a collision-free nominal model would not establish a physical friction fit.

### What can confidently change next

No numerical geometry correction is established by these two drawings. Keep the recorded failure, dimensions, datum and candidate seat. A justified modeling improvement is to replace E5's implicit bore-boundary center constraint with an explicit editable provisional center-radius dimension, initially3.8, preserving current geometry. This separates a source-dimensioned bore from an inferred key location and permits transparent sensitivity checks; it is not yet implemented.

If a subsequent user-authorized trial is desired, the least disruptive first hypothesis is E5 relief centers at radius3.75, aligned to the existing E10 key centers, retaining D7.6 and both R0.5 values. Nominal keyed arcs would then coincide while the circular bore remains larger. This should remove the modeled flank wedges but leaves zero nominal clearance at the matching arcs. It is a provisional mating-center hypothesis, not a source-verified correction or accepted friction fit. E10 center radius3.8 could also make equal arcs coincide; the drawings do not uniquely choose between these alternatives. Preserve E10 as the first trial baseline because its present keys are tied to its R3.75 upper body and its stepped profile is already checked with E3.

Do not increase relief radii, shrink E10 keys, enlarge E5's bore, move the seat, add chamfers or assign a manufacturing allowance merely to obtain No interferences. Resolve center intent through a higher-authority dimensioned model/drawing or further construction evidence; resolve any physical fit allowance separately. Lower E10 R0.75/E3 compatibility remains outside this upper-interface review.


## E5 explicit center dimensions and reversible3.75 trial 2026-11-30

User authorized an editable center radius and reversible3.75 trial. Edited existing E5 Sketch2 in its original owner; removed the center-to-bore coincidence constraints, retained vertical center alignment and D1 relief dimensions, and added explicit origin-to-center vertical dimensions. These equal the radial offsets because both centers lie on the vertical axis. The lower offset initially became a driven reference due to an additional coincidence; removed that remaining coincidence and explicitly changed the offset to a driving dimension. Final sketch shows two black driving3.75 dimensions and D1 circles, without error indication. There are two separately editable center-offset dimensions, not a shared Variable feature. Both must be changed together to retain the opposed symmetric pair.

Baseline center radius3.80 mm is retained in the historical evidence above. Trial radius3.75 is a user-authorized reconstruction, not a new source dimension. To revert geometry: edit Sketch2 and set BOTH origin-to-center offsets from3.75 to3.80 mm, leaving the vertical alignments and D1 dimensions intact; save. No changes to the D7.6 bore, original envelope/datum, R0.5 values, relief through-cut, E10 or any assembly mate were needed. The trial is active in the owning E5, so linked workspace instances also receive it; it is not isolated to the check assembly. No accepted Onshape version or Git commit was created.

Independent native Part Studio Measure on the saved upper relief returned radius0.500, center(0.000,3.750,1.600). In the existing [two-owner check assembly](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/75bbddc125c033d305982fde), with E10 temporarily hidden, independent saved E5 geometry measurements returned:

| Entity | Radius mm | Center X mm | Center Y mm | Center Z mm |
| --- | --- | --- | --- | --- |
| First E5 relief upper arc |0.500 |-3.750 |0.000 |6.300 |
| Opposed E5 relief upper arc |0.500 |3.750 |0.000 |6.300 |
| E5 circular bore upper arc |3.800 |0.000 |0.000 |6.300 |
| E5 circular bore lower arc |3.800 |0.000 |0.000 |4.700 |

Before hiding E10, its D6 upper bore edge measured center(0.000,0.000,6.300). E10 geometry and the original90-degree test phase/axial mate were unchanged. E5 axes remain coaxial with E10, its relief centers now match the previously measured E10 key centers X+/-3.75,Y0, and its lower face remains at the candidate E10 shoulder Z4.7. Measured E5 top-to-bottom spacing remains1.6. This confirms alignment and the existing candidate shoulder seat without moving the assembly to avoid interference.

Restored E10 visible, selected exactly E10 and E5, and reran native Check interference. Result: **No interferences**. This supersedes the four-flank failure only for the active3.75 center-radius trial; the3.80 baseline failure remains valid historical evidence. Both owners remain present and visible. Equal R0.5 arcs now coincide nominally, giving zero designed keyed-flank clearance; the round portion retains0.05 mm radial clearance. The provisional nominal geometry/seat check passes, while source center placement, friction-fit allowance, material behavior, motion and manufacturing remain unaccepted. Lower E10 R0.75/E3 compatibility remains unresolved separately.


## E10 lower R0.75 pair and E3 interface review 2026-11-30

Review only: no native CAD geometry, mates or suppression states changed. Re-inspected original DRW-004 S12, S14, S15 and S16 page PNGs. Also extracted the relevant internal-plate manual section and visually inspected its complete printed pp193-195 (section PDF pages12-14). This review uses previously recorded native measurements/placements; it is not a new native interference test.

### Modeling evidence

| Detail | Evidence | Confidence and proposed treatment |
| --- | --- | --- |
| Lower protrusion radius | S16 R.75 leader to bottom protrusion adjacent to R4.5 body outline | Explicit R0.75 for the indicated arc. Retain this nominal size |
| Opposed pair/topology | Opposite protrusion in plan; underside view shows the corresponding pair; side view shows short projection above flange | Supports two additive lower protrusions. Equal opposed repetition is inferred, not a second radius callout |
| Radial centers | Protrusions appear centered on the R4.5 body boundary, without locating dimensions | Nominal(0,+/-4.5) is an editable reconstruction, not a source coordinate. Use explicit center-radius parameter/dimensions from the outset; do not infer an exact center from raster pixels |
| Angular phase | Lower pair is vertical and upper R0.5 pair horizontal in S16 plan |180-degree opposed pair and90-degree phase relative to the upper pair are supported visual interpretations, not explicit angular dimensions |
| Short axial detail | S16 side view has0.8 at the short projection above the flange |0.8 is explicit; associating it with the R0.75 pair is a multi-view interpretation. Candidate local Z1.1-1.9 follows flange top1.1 plus height0.8; flag the association and starting plane |
| Existing datum/profile | E10 flange-bottomZ0, flange top1.1, D9 body, shoulder4.7 and overall6.3 already reconciled/measured | Preserve these and the existing upper-key/E5 trial baseline |
| E3 mating opening | S12 finished and cut-pattern views show a circular center opening; disputed pattern carries D9. S14 shows a plain circular central opening | Supports current circular topology; no R0.75 keyways, counterbore, recess or clearance pocket is specified. D9 transfer itself remains provisional |
| Assembly evidence | S15 section/assembly depicts the stack but does not independently dimension lower-lobe center, E10/E3 key contact or a recess | Insufficient to promote the candidate flange-to-E3 seat to final acceptance |
| Fit/function | S16 explicitly associates upper E5/E10 with friction fit, but does not identify lower pair's mating part or fit | Do not transfer the upper friction-fit intent to E3 or infer that the lower pair locks E3 |

### The current conflict is substantial and conditional

For proposed center radius4.5 and lobe radius0.75, radial maximum is5.25 mm,0.75 beyond E3's4.5 bore radius. Current check E10 origin is assemblyZ-1.1 with flange top at E3 undersideZ0. Proposed local lobe range1.1-1.9 maps to assemblyZ0-0.8. E3 occupies Z0-1.6, so both lower protrusions would overlap E3 material through0.8 mm axial depth. This is an analytical prediction from the proposed feature, not a performed native interference result. It is distinct from the tiny upper-key flank wedges resolved by the E5 center-radius trial.

Rotating the opposed pair cannot clear a circular bore. Changing the centers to3.75 would merely bury the R0.75 circles within the D9 outline (maximum radius4.5), erasing the depicted external protrusion. A plain bore large enough to clear the proposed lobes needs at leastD10.5 nominal, sacrificing the current D9 guidance; no source supports that alteration. Moving the proposed pair below E3 by shifting E10 downward0.8 would leave a0.8 gap between its flange top and E3 underside, changing the candidate seat and stack. These are not justified corrections.

### Manual evidence constrains possible fixes

The internal mounting plate manual section, printed p195, instructs holding E1 and E6 while spinning E3 for a free-running check. Complete page/photo review supports relative movement of the carrier versus these gear paths; it does not locate the lower lobes or identify a relief geometry. Because E5 is friction-fitted to E10 in S16, keying E3 to E10 must not be assumed compatible with this functional evidence. Matching E3 keyways would create a coupling hypothesis that needs independent justification. The manual does not resolve whether the provisional seat, lobe reconstruction or missing surrounding stack detail explains the drawing/model conflict.

Source: ref/manual/pdfs/manual_sec81117 Internal Mounting Plate_p182-195.pdf, section8.11.17.8, printed pp194-195. Photos are topology/functional evidence, not a basis for precise lobe centers or clearances.

### Confident next modeling scope, before adding anything

The supported next increment is a separately suppressible **provisional E10 additive pair**, not an accepted E3 fit: R0.75, opposed topology, original axis/datum retained. Candidate editable inputs are center radius4.5, source-view Y phase (90 degrees to current upper pair), startZ1.1, height0.8. Radius is explicit; equal repetition, center location, phase and axial-detail association remain visibly flagged. Keep the pair distinct from the upper R0.5 feature so the checked E5 interface can be preserved and the lower pair suppressed independently.

If subsequently authorized, add in the original E10 owner as one merged solid, independently measure both radii/centers and Z limits, and compare active/suppressed states in the existing check-only E3/E10 assembly. Expect a conflict in the proposed active state. Leave it suppressed in the checked configuration until seating/function evidence resolves the interface. Do not automatically enlarge E3, cut keyways, shrink/bury the lobes or move the stack to obtain a collision-free result. Recheck E5/E10 when downstream configurations change; E11/E12 plain D9 openings also need placement review before assigning the lower pair a mating function.

No numeric correction to E3 or replacement seat is established here. The outstanding decision is the lower pair's actual mating/contact role and axial placement within the carrier stack. No modeled dimensions, measured values, full mechanism pass, accepted version or Git commit were added by this review.


## E10 lower pair implemented; active/suppressed E3 comparison completed 2026-12-01

Added Sketch5 on the original flange-top face and native Solid Add / Blind0.8 feature `E10 - lower 2x R0.75 lobes - PROVISIONAL centers phase extent` in the existing E10 owner. Sketch has driving D1.5, equal-circle radius constraint, vertical center alignment and explicit4.5 origin-to-center offsets. Preserves the axis/flange-bottom datum and upper R0.5 feature. Fifteen-feature tree and one E10 part remain. Center radius, opposed phase and axial-detail association remain provisional as reviewed above. Construction began before the sign-in interruption and completed comparison after sign-in on2026-12-01.

Independent native Measure of the saved active lower arcs returned:

| Arc | Radius mm | Center X mm | Center Y mm | Center Z mm |
| --- | --- | --- | --- | --- |
| Positive-Y top arc |0.750 |0.000 |4.500 |1.900 |
| Negative-Y top arc |0.750 |0.000 |-4.500 |1.900 |

The selected flange-top sketch face is localZ1.1 and saved Add depth0.8 gives intended local extent1.1-1.9, with upper height independently measured as above. The lower edge was not independently measured in this increment. No E3 geometry, axial mate or placement changed to clear the lobes.

Compared exactly the existing two owning instances E3 and E10 in [CHK - E3 E10 - PROVISIONAL coaxial envelope fit](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/41b4fe5e9d889834b85c7154):

| Lower feature state | Native Check interference result |
| --- | --- |
| Active | Two separate `E10 <1> and E3 <1>` interference entries |
| Suppressed | `No interferences` |

Active result confirms the predicted two-lobe conflict at the unchanged candidate seat; no native penetration depth or overlap volume was measured. Suppressed only the named lower additive feature in the owner, then reopened its context menu and verified `Unsuppress` was available. Returned to the check assembly and reran exactly the two-part analysis with the No interferences result. Final lower feature is suppressed, both part instances remain present, and the upper keyed feature remains unchanged. This is owner-level suppression in the active workspace, so linked workspace instances receive the suppressed lower profile; no new configurable state was created.

The conditional suppressed-profile pass does not validate the lower pair's intended mate, E3 source-bore transfer, zero nominal D9 clearance, motion or manufacturing. E5's3.75 provisional upper fit trial remains unchanged; it was not rerun during this lower/E3 comparison. No accepted Onshape version or Git commit created. Next resolve the lower pair's functional contact and stack seating from source evidence before accepting an active configuration or editing E3.


## E10 lower lobes with E11/E12 axial-stack review 2026-12-01

Review only. Re-inspected complete original S02 BOM/exploded view, S15 assembled sections, and S16 component/assembled views. Consulted manual internal-plate section printed pp188-191 for functional context. No native edits, seat changes, suppression changes or new native fit tests. Lower E10 feature remains suppressed as last verified.

### Roles and dimensions supported by source

| Component | Source evidence | Supported conclusion |
| --- | --- | --- |
| E10 | S02 calls it E2/E5 outer bush bearing; S16 D6 bore, D9 main body, D12 flange, upper keyed section | Carries the E2/E5 gear path around the inner axle; upper E5 friction fit explicitly noted. Lower R0.75 pair's precise mating/retaining role is not named |
| E11 | S02 one E2 gear B3 guard; S16 OD22, ID9, thickness0.4; S16 shows guard adjacent to E2 | One thin annular guard, not an E3/E4 joining pin or documented keyed washer |
| E12 | S02 one E5 gear washer; S16 OD20, ID9, thickness0.5 | One plain annular washer associated with E5. S14's E12 x4 rivet note remains a known identity error; it does not allocate four E12 washers |
| E3 | S02 carrier gear lies between lower E2-side components and upper E5-side components; S12/S14 opening circular | E3 is a separate carrier, not established as locked to E10's lower keys |

S02 exploded view places the E10/E11/E2 group below E3 and E12 immediately on E5's side of E3. Combined with S16's E11 guard depiction, the best-supported axial **order**, reading from E2 toward E5, is E2-side hub/guard region -> E11 -> E3 -> E12 -> E5. This does not fix the exact E2/flange overlap, E11 contact face, gaps or E10-to-E3 origin transform. S16 omits E12 from its labeled E2/E5 assembled illustration; omission is not evidence that E12 belongs under E11. Current rough stack offsets and absent E12 cannot resolve this.

Both E11 and E12 are drawn with plain D9 holes, without R0.75 reliefs. They can nominally surround the D9 shaft where no lower protrusions are present, with zero nominal diametral clearance. If their thickness overlaps localZ1.1-1.9, their circular holes would also conflict with the proposed R0.75 pair. Their existence therefore does not by itself cure the E3 conflict, and it does not identify a keyed mating function.

### Axial budget clarifies what the existing check omits

E10 main D9 section is localZ1.1-4.7, length3.6. Using the current provisional E3 thickness1.6, the three intervening annular/plate thicknesses sum to E11(0.4)+E3(1.6)+E12(0.5)=2.5 mm. This leaves1.1 mm of axial budget across unresolved seats, spaces and contact details. It is arithmetic compatibility, not an assembly dimension or permission to assign a1.1 gap.

The present two-part check seats E3 directly on E10's flange top at localZ1.1 and omits both E11 and E12. It is consequently a limited interface hypothesis, not the established complete source stack. Simply inserting E11 flush above the flange puts E11 at1.1-1.5 and E3 at1.5-3.1: E11 still intersects the proposed keys throughout0.4 thickness and E3 intersects them over1.5-1.9. Adding E12 above E3 does not change that. Putting both washers below E3 would total0.9 and avoid E3/key overlap, but contradicts the best-supported split placement and leaves the washers themselves intersecting the lobes.

A useful **unaccepted diagnostic hypothesis** is that the lower protrusion tops serve as axial supports/stops for the E11-side stack, rather than keying E3. If E11 starts at key-topZ1.9, its range is1.9-2.3; packed E3 then2.3-3.9; E12 then3.9-4.4; E5 underside remains4.7. That leaves0.3 mm total unresolved axial space. The same thickness budget with E12 flush to E5 would instead put E12 at4.2-4.7, E3 at2.6-4.2 and E11 at2.2-2.6, leaving0.3 above the key tops. Neither split is specified by a dimensioned source leader. They demonstrate room for a stack above the keys; they do not prove E11 rests on them, identify a load path, or establish a0.3 clearance. No such placements were applied.

S15 has small clearance callouts in assembled sections, but the unlabeled contact chain does not uniquely assign these to the E11/E3/E12 faces or establish the proposed key-top seat. Do not transplant a nearby0.05 callout as this interface's tolerance. Need an annotated cross-section/contact map tied to owning IDs before choosing absolute positions.

### Function and next action

Manual printedp188 describes E1/E6 axle inside E2/E5 axle, consistent with concentric separate gear paths. Printedp189 specifies a bush-bearing clearance between these paths. Printedp195 previously reviewed calls for E3 to spin while E1/E6 are held. These support keeping E3 free relative to the surrounding gear paths and reviewing the carrier stack; they do not establish a lower-key/guard coupling. Printedp190's instruction to rivet E2 to E1 axle is itself inconsistent with the separate-path reading and must not override the source without reconciliation.

Confident next geometry preparation is E11 OD22/ID9/t0.4 and E12 OD20/ID9/t0.5 as the existing owning annuli, independently measured before any placement acceptance. Keep one of each. Then build a separate check-only E11/E3/E12/E10 contact study with explicit axial-gap variables and compare candidate support at the lower-key tops versus the source sections. Do not change E3's bore or production/check seat until one chain is supported. Lower lobes remain separately suppressible and suppressed; E5's3.75 trial remains unchanged. No accepted fit, named version or Git commit was added by this review.


## E11/E12 verified and isolated stack study built 2026-12-01

Measured existing owners without editing either annulus:

| Owner | OD mm | ID mm | Upper bore center | Lower bore center | Thickness from edge-center difference |
| --- | --- | --- | --- | --- | --- |
| E11 |22.000 |9.000 |(0,0,0.400) |(0,0,0.000) |0.400 mm |
| E12 |20.000 |9.000 |(0,0,0.500) |(0,0,0.000) |0.500 mm |

OD upper-edge centers also measured XY0, Z0.400 / Z0.500 respectively. All six annular dimensions agree with S16. These are independent native geometry measurements; owner identity and datums retained.

Created [CHK - E10 E11 E3 E12 - PROVISIONAL stack study](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/fe582a318514ddec00eac220) by duplicating the existing two-part check, then inserted one E11 and one E12 from their existing owners. No duplicate physical definitions. New study is in the E tab folder. E3 is fixed within this copy; all candidate placement edits are confined to its copied/new mates. Existing E3 geometry and original check assembly were not changed.

### Final study controls and placement convention

- `Mate connector 1`: E3 instance origin; `Mate connector 2`: E10 instance origin; `Mate connector 3`: E11 instance origin; `Mate connector 4`: E12 instance origin.
- Copied `CHECK ONLY - coaxial origins - axial seat PROVISIONAL`: X0,Y0, angle0, local mate Z controls E10 origin at negative assemblyZ. Candidate A=1.5; candidate B=2.3. Final value2.3.
- `Fastened 1`: E3 connector1 to E11 connector3. Final local offset0, with the actual reversed guard orientation retained. E11 spans assemblyZ-0.4 to0. The first0.4-offset attempt instead put it at-0.8 to-0.4; audited both bore edges, corrected it, and reran both candidate comparisons. Results from that initial placement are superseded.
- `Fastened 2`: E3 connector1 to E12 connector4, local Z-1.6. Independent assembly bore-edge measurements confirm E12 lowerZ1.600 and upperZ2.100, XY0.
- E3 remains at its unchanged geometry range assemblyZ0-1.6. The annuli straddle it: E11 -> E3 -> E12. These Fastened constraints are temporary static study constraints, not mechanical couplings or motion validation.

Independent E10 D6 upper-edge measurements verified assemblyZ4.800 for mate1.5 andZ4.000 for mate2.3, both XY0. This confirms E10 origin-1.5 / -2.3 rather than relying only on mate-field signs.

### Candidate comparisons with the lower lobes active

Temporarily unsuppressed the existing lower provisional feature in its owner for diagnostic checks. No owner geometry, source sizes, E3 reliefs or manufacturing clearance was edited.

| Candidate | Ranges in E10-local Z, mm | Native interference across exactly all four selected instances |
| --- | --- | --- |
| A: E11 on flange top | E11 1.1-1.5; E3 1.5-3.1; E12 3.1-3.6 | Four regions: two E10/E11 and two E10/E3 |
| B: E11 at nominal lower-lobe tops | E11 1.9-2.3; E3 2.3-3.9; E12 3.9-4.4 | No interferences |

Candidate B leaves a calculated0.3 mm between E12 upper face4.4 and E5's candidate underside4.7, if the separate E5 seat is preserved. E5/E2 and the full guard path are not included in this four-part study, so this is axial arithmetic rather than a new E5/full-stack fit test. Nominal E11 contact with the lower key tops is a hypothesis, not a source-accepted support/load path. Plain D9 rings still have zero designed diametral clearance on E10's D9 body.

During the orientation audit, a temporary2.31 hub offset was tried while E11 was still incorrectly at-0.8 to-0.4; it did not clear the reported guard collisions. That sensitivity run was not accepted, and2.31 was discarded. The final corrected candidate B uses exact2.3 with no added0.01 separation. This avoids misattributing a placement error to tolerance or coincident-face numerics.

### Final state and limits

Restored the named lower E10 feature to suppressed in its owner and verified the context menu offered `Unsuppress`. Returned to the four-part study, all four instances visible, and reran native Check interference: **No interferences** in the final suppressed B state. No new Onshape configuration table was created; suppression is owner/workspace-wide and updates linked workspace instances. Upper E5 center-radius3.75 trial unchanged.

Reopened the ORIGINAL check assembly41b4fe5e9d889834b85c7154 mate read-only: local Z remains1.1, X/Y0, rotation0. Canceled its dialog without changes and returned to the new study. No production/working assembly mate was edited. Original seat is not replaced by this candidate.

The study rules out the simple flange/E11 packed candidate under the modeled active lower lobes, and demonstrates geometric compatibility of a stack above their tops. It does not establish the lower pair's intended mating role, axial retention, bearing behavior, running clearance or source-correct seat. Next reconcile candidate B contact faces with S15 sections/E2 placement and the E5/E12 remaining gap before promoting any seat. No accepted Onshape version or Git commit created.


## Lobe-top candidate versus S15 and E2/E5 reviewed 2026-12-01

Review only. Reopened complete original S11/S15/S16 PNGs and rendered enlarged original PDF crops of S11 E2, S15 F-F central section and S16 E10 profile. No native geometry, mate, suppression or seat changes. Lower E10 feature remains suppressed; original check seat remains the previously verified1.1 mate offset; isolated study remains candidate B. No new native fit test.

### New interface evidence: lower lobes most likely engage E2

**This refines the earlier lower-pair role review.** S11 E2 explicitly shows an R4.5 opening with two opposed R0.8 reliefs, and a concentric D12 circular feature in the opposite-face view. The isometric view supports a recessed/stepped face rather than a plain uniform bore. S16 E10 provides matching nominal D9 main body, D12 flange and opposed lower R0.75 protrusions. S02 names E10 the E2/E5 outer bush bearing. Taken together, E2's keyed opening is the strongest identified candidate mate for the lower pair. E11's plain D9 opening is not a matching keyed interface.

This supports a working interpretation of E2/E10 torque coupling, but does not yet establish its exact axial engagement or manufacturing fit. If E2 relief centers and E10 lower-key centers coincide at radius4.5, their radius difference0.80-0.75 gives nominal0.05 clearance around the key circles. E2 arc-center locations are not explicitly dimensioned, so this is conditional arithmetic, not an independently checked native keyed fit. The D9 circular portion still has zero nominal diametral clearance. E2 recess depth and the D12 feature's exact axial role require reconciliation before modeling a finished stepped bore.

### What candidate B establishes and what it omits

The four-part study places, in E10-local Z, lower keys1.1-1.9; E11 1.9-2.3; E3 2.3-3.9; E12 3.9-4.4. E5's separate tested seat is4.7-6.3. The active four-part collision-free result remains valid for its stated geometry. However, **E11 starting at the key-top plane does not prove it bears directly on the keys**. With E2 inserted, that plane may instead be an E2 gear face with the keys ending flush or below it. The prior simplified support interpretation must remain provisional.

One diagnostic E2 reconstruction illustrates the missing dependency: E2 thickness1.6 with its upper face at1.9 would span0.3-1.9. If its D12 face recess extends to E10 flange top1.1, this implies recess depth0.8 and a keyed D9 portion1.1-1.9, matching the proposed key height. That is geometrically plausible and leaves the flange underside0.3 below E2's lower face. **Neither E2 start0.3 nor recess depth0.8 is an accepted source dimension.** The E10 key-height0.8 callout cannot be silently transferred into an E2 counterbore depth. This example specifies a hypothesis to test, not a modeled or accepted placement.

### The remaining0.3 is an unclosed axial chain

With E5 fully on the current upper section4.7-6.3 and the candidate lower-key end at1.9, available length is4.7-1.9=2.8 mm. Verified intervening thicknesses total0.4+1.6+0.5=2.5 mm. Residual0.3 is therefore an axial budget, not a sourced E12/E5 clearance.

| Possible allocation | Consequence | Review decision |
| --- | --- | --- |
| All0.3 between E12 and E5, current packed B | E11/E3/E12 contact below; E12 does not contact E5 | Diagnostic only; no source leader establishes that gap |
| E12 flush with E5 underside | E12 4.2-4.7; residual0.3 moves below E12 if E3 stays2.3-3.9, or moves lower stack if packed together | A different contact chain; not automatically the same seat |
| Divide residual among running gaps | Could permit carrier end play and washer separation | Need identified face pairs and sourced clearance values; do not distribute arbitrarily |
| Move E5 down0.3 to close packed B | E5 would extend into E10 D9 shoulder region4.4-4.7 despite D7.6 bore | Conflicts with current plain bore/profile; not an acceptable adjustment |
| Change E3/washer thickness or key height | Alters source/model assumptions to close arithmetic | No justification from this review |

The free-running intent for E3 also means the packed, zero-gap static chain is not a verified bearing/end-play arrangement. Collision-free geometry alone does not establish sustained contact, axial retention or a correct load path.

### S15 section evidence and acceptance decision

Enlarged F-F shows an assembled stepped hub/gear/guard/carrier arrangement and explicit small separations including0.05,0.15 and a2.95 dimension. H-H includes0.07/0.1/0.03 callouts in the off-axis mechanism context. These are real source callouts, but the sections lack component-ID leaders at each relevant face. The enlarged views do not establish that the current0.3 remainder belongs wholly between E12 and E5, nor that an E11 face is supported directly by a lower lobe. Do not add unrelated callouts to obtain0.3 or reinterpret off-axis clearances as the central bearing stack.

S11 C-C overall14.85 and6.00 separation concern the E1/E6 assembly and must not be used as direct E2/E5 hub seat dimensions. S16 explicitly states friction fit E5/E10, while the E2/E9 press-fit annotation conflicts with S02 E9/E11 guard allocation already recorded. That conflict remains; it is not evidence to place two E9 owners or omit E11.

**Decision: do not accept a new seat yet.** Candidate B is a viable central-clearance hypothesis, now with a stronger potential explanation through E2 keyed engagement. Next increment should source-review and independently inspect E2's current opening/recess geometry, explicitly separate D9 keyed opening from D12 face recess and keep any unknown recess depth editable/provisional. Then extend the isolated study with E2 and E5 at their source-linked keyed interfaces, map every S15 axial leader to a named pair of faces, and compare plausible gap allocations. No E3 bore edit, current-seat move, shim addition, new tolerance or accepted version is justified by this review. No Git commit created.


## E2 native/source verification and six-part study scope 2026-12-01

Review/measurement only. Re-inspected S11 E2 plan/opposite-face/isometric views and prior enlarged original PDF rendering. Live opened E2 owner e5dcbc32511b651de47cf6a1. Feature tree has only original `C1 - envelope` beyond default geometry and one solid part; visually no opening, reliefs or face recess. Independent native outer-edge Measure returned D17.200, XY0, upperZ1.600 and lowerZ0.000. Current thickness is1.600 from edge-center difference. No native feature, mate or suppression state changed.

### Source-to-model decisions

| Item | Source | Existing model | Supported next increment |
| --- | --- | --- | --- |
| Central keyed opening | S11 R4.5 points to the main opening | Absent | Centered nominal D9 through-bore; preserve original axis and bottom datum |
| Opposed relief radius | S11 R0.8 leader and visible opposed reliefs | Absent | Two R0.8 cut profiles, with equal opposed repetition inferred. Through-cuts in the keyed land are supported topology; extent after any face enlargement follows recess depth |
| Relief centers/phase | Visible source-view vertical pair near bore boundary; no center-spacing/angular dimensions | Absent | Editable provisional centers(0,+/-4.5), opposed pair, nominal Y phase to match E10's lower pair. Do not constrain center radius implicitly to bore boundary |
| Face enlargement | D12 callout plus concentric opposite-face circle; dashed circle in other view and stepped/recessed isometric | Absent | Strong support for one-sided coaxial face enlargement/recess. A D12 counterbore is the working interpretation; its depth and exact face datum remain provisional |
| Recess depth | No depth leader in S11 detail; thin edge view does not establish it numerically | Absent | Do not claim0.8 or1.1 as sourced depth. Specify a separately suppressible provisional cut only after explicit trial choice |
| Gear thickness | S11 1.6 | Measured1.600 | Retain |
| Envelope diameter | S11 R8.60 implies17.2, while edge view labels16.9 | Measured17.200 | Matches radius callout but not edge-view dimension. Record source conflict; do not change OD as part of interface work |
| Texture/teeth |0.4 surface-texture mark, R7.48 tooth-root reference | Simplified disc | No invented chamfer or manufacturing allowance; fine teeth deferred |

The safe next native detail sequence would be separate centered D9 through Remove, separate opposed R0.8 relief Remove with explicit provisional center offsets, then separate provisional D12 face-recess Remove. Keep existing one-owner E2 identity/datum. A drawing-linked D12 sketch can be prepared confidently, but a volumetric recess cannot be fully source-dimensioned without choosing its depth and side. Keep radius/diameter source values distinct from those choices.

### Fit hypothesis, not measured fit

E2 R0.8 reliefs are the strongest identified mate for E10 lower R0.75 keys. At coincident center radius4.5, nominal key-circle radial clearance would be0.05; the D9 bore/body portion would still have zero nominal diametral clearance. This is arithmetic under assumed centers, not a native E2/E10 fit result, since the owning E2 remains solid.

For the earlier lobe-top candidate, E2 upper face at E10-local1.9 would put its1.6 thickness over0.3-1.9. A recess from that lower face to flange top1.1 would require depth0.8; its keyed land1.1-1.9 would then span the lower lobes. This is a coherent diagnostic reconstruction, not independently dimensioned E2 geometry. An alternative flush E2 lower face at E10 datum0 would require depth1.1 for the flange, placing upperE2 face1.6; the proposed keys would protrude0.3 beyond it and conflict with a plain guard packed immediately at1.6. Those alternatives explain why depth and axial placement must be studied together; neither is accepted here.

### Review of adding E2/E5 to the isolated study

Do not replace the four-part study's candidate seat or the original check. Once E2 interface geometry is explicitly prepared, insert exactly one existing E2 owner and one existing E5 owner into the isolated study (or its documented extension), using named check-only origin mates. Avoid inserting the old E2/E9 rough linked subassembly: its guard allocation conflicts with S02 and would import unrelated offsets/possible duplicate E9.

Provisional test inputs, in E10-local coordinates:

- E2: candidate0.3-1.9 with D12 recess on its lower/flange-facing side, candidate depth0.8; align source-view Y relief pair with E10 lowerY keys. Verify actual phase from measured arcs, not view names.
- E5: preserve existing independently tested upper seat4.7-6.3, with current editable3.75 relief centers and90-degree test phase aligning its source-viewY pair to E10 upperX keys.
- E11/E3/E12: retain isolated candidateB1.9-2.3 /2.3-3.9 /3.9-4.4 for initial comparison. Keep0.3 to E5 as an unallocated axial budget; do not close it by moving E5 onto the D9 shoulder or changing source thicknesses.

Required evidence before any seat acceptance: independently measure E2 D9/R0.8/D12 and recess depth/remaining land; verify the E2/E10 keyed engagement and flange clearance; check E2/E11 contact, E11/E3 and E3/E12 clearances, E12/E5 gap, and full six-part interference with lower lobes active/suppressed. These are future checks, not results of this review. Source mapping of S15 faces and the numerical gap allocation still gates mechanical seating acceptance.

E2/E5 were NOT inserted in this review. Original E3/check seat untouched; lower E10 feature remains suppressed. No accepted version, manufactured-fit claim or Git commit created.


### E2 cuts completed; six-owner stack extended 2026-12-02

Completed native E2 cuts as three separately suppressible features: `E2 - D9 through bore - S11`, `E2 - 2x R0.8 reliefs - PROVISIONAL centers +/-4.5`, and `E2 - D12 x0.8 recess Z0 - PROVISIONAL depth and side`. All active. Native measurements: bore R4.500 at XY0/Z1.600; relief arcs R0.800 centered (0,+/-4.500,1.600); recess D12.000 mouth Z0 and floor Z0.800 at XY0. Original D17.2 x1.6 envelope/datum retained; S11 OD16.9 conflict unresolved. Relief centers/phase and recess depth/side remain provisional. Individual native cut features provide suppression controls; suppression cycles were not tested.

Extended isolated study fe582a318514ddec00eac220 with owning E2/E5, now six instances and eleven mate features. Existing four-part candidate-B mates preserved. Added origin connectors5/6 and Fastened3/4: E2 relative E10 offsetZ-0.3, rotation0; E5 offsetZ-4.7, rotation90 aboutZ, with alignment flipped after initial interference exposed reversed axial orientation. E2 measured outer-edge centers studyZ-2.000/-0.400; E5 origin studyZ2.400 and final bore upper arc R3.800 centered(0,0,4.000). Final E5 spans2.4..4.0; E12 top2.1 leaves calculated0.3 unallocated axial budget. E2 recess floor at studyZ-1.2 matches candidate flange top nominally.

Native interference detection explicitly analyzed E3/E10/E11/E12/E2/E5 and returned `No interferences` after E5 orientation correction. E10 lower lobe feature remained suppressed throughout this extension and remains suppressed; this result does not establish active lower-key engagement with E2. All six instances restored visible. Original E3/E10 seat and isolated candidate-B hub seat unchanged; no new seat accepted, no version or commit created. Next diagnostic: compare the full six-part study with lower lobes active, then restore suppressed, and resolve source seating/gap assignments before acceptance.


### Six-part lower-lobe comparison 2026-12-02

Toggled only owning E10 `E10 - lower 2x R0.75 lobes - PROVISIONAL centers phase extent`; no mate/seat edits. Active native interference detection explicitly analyzed all six instances E3/E10/E11/E12/E2/E5: No interferences. Isolated E2/E10 visually for keyed-interface measurement. Native active E10 lower arc R0.750 center(0,-4.500,-0.400); E2 matching relief R0.800 center(0,-4.500,-0.400), and opposed E2 relief R0.800 center(0,+4.500,-0.400), in study coordinates. These confirm measured near-side phase/center and upper-plane agreement; existing symmetric owner construction supplies opposite lobe. Nominal concentric relief-minus-key radius is0.050 mm (calculated, not an independently measured minimum flank distance). With established local axial spans E2 keyed land1.1..1.9 and lower keys1.1..1.9 relative to E10, nominal keyed engagement is0.8 mm; this is derived from provisional side/depth/seat assumptions, not acceptance of source intent. D9 circular portions and D12 flange/recess remain nominal zero-clearance boundaries.

Restored lower feature suppressed and verified context menu Unsuppress. Returned to six-part study and reran all-six native interference detection: No interferences. All six visible. Both original seat and candidate-B study seat preserved; no other geometry or mates changed. Remaining0.3 mm axial budget unchanged and unresolved. This supports provisional E2 keyed compatibility at the existing study placement, not manufacturing fit, motion validation, or acceptance of a revised seat. No version or commit created.


## Remaining axial budget and seating-face acceptance review 2026-12-02

Review only after successful six-part active/suppressed comparison. Reopened original S11, S15 and S16 PNGs and inspected a crop of S15 F-F central section. No Onshape geometry, suppression, mates or seats changed; lower lobes retain their last verified suppressed state. This review uses previously measured native geometry; no new native face-distance measurement is claimed.

### Named face chain

All coordinates below are E10-local Z; subtract2.3 for isolated-study global Z. Face coordinates follow saved geometry and measured placement evidence.

| Face or interval | Candidate coordinate | What it establishes |
| --- | --- | --- |
| E10 flange top / E2 provisional recess floor |1.1 /1.1| Nominal flange seating coincidence under the authorized0.8 recess hypothesis; depth/side remain unsourced |
| E2 keyed land and E10 lower keys |1.1..1.9 each| Nominal0.8 axial engagement with compatible phase; source intent and full-depth tolerance unaccepted |
| E2 upper annular face / E11 lower face |1.9 /1.9| Candidate face-to-face contact; E11 need not be interpreted as supported only by lobe tips |
| E11 upper face / E3 lower face |2.3 /2.3| Packed diagnostic contact |
| E3 upper face / E12 lower face |3.9 /3.9| Packed diagnostic contact |
| E12 upper face / E5 lower annular face |4.4 /4.7| Calculated0.3 separation in current study |
| E10 upper shoulder / E5 lower annular face |4.7 /4.7| Nominal shoulder seating; E5 D7.6 opening cannot descend onto D9 body |

The shoulder provides an axial stop over the annular region outside E5's D7.6 bore and within E10's D9 body. S16 explicitly identifies friction fit E5 to E10, supporting the keyed upper mating role, but does not independently specify all running gaps or prove the current press depth. S11 E2 D12 face feature supports a flange-facing recess hypothesis, without dimensioning its depth. Do not promote that depth to source-confirmed because it closes the model's engagement chain.

### S15 leader review

F-F visibly contains two0.05 callouts and a2.95 dimension near the central stack; the remote0.15 leader is on the larger plate/rim region. H-H0.07/0.1/0.03 concern a separate section through the off-axis mechanism. No0.3 central gap dimension is shown. These leaders refer to different projected boundaries, and the section does not label each boundary by owner ID. Their endpoint-to-owner mapping is still insufficient to assign an E12/E5 gap, sum them to0.3, or identify2.95 as the current E2-to-E5 seating-face separation. S15 can support the presence of deliberate small separations, not the current numerical allocation.

The current E2 upper to E5 lower separation is4.7-1.9=2.8. E11/E3/E12 consume0.4+1.6+0.5=2.5. Thus the total free budget across this candidate chain is0.3. More generally g(E2,E11)+g(E11,E3)+g(E3,E12)+g(E12,E5)=0.3 while those end faces and thicknesses are fixed and gaps are nonnegative. Current packed study assigns(0,0,0,0.3); that is one allocation, not a source dimension or validated end play. Moving E12 upward alone would relocate the same budget below E12; translating the packed middle stack upward would relocate it above E2. Neither operation proves the intended bearing/contact chain.

### Acceptance decision

Accept the measured owner dimensions and the six-part study's nominal collision-free compatibility in both lower-lobe states at unchanged placement. Accept0.3 as the residual calculated budget of this stated candidate, and the named nominal face coincidences as model facts. E2 keyed compatibility strengthens its mating-role hypothesis; E5 upper keyed/friction-fit role has explicit S16 support. Keep E5 on its current shoulder for this diagnostic configuration.

Do not accept0.3 as a specified E12/E5 clearance, zero-gap contacts as a running-bearing arrangement, E2 recess depth0.8 as source-confirmed, or candidate-B as the final source-correct seat. No shim, thickness change, E3 bore edit or E5 downward move is justified. The next acceptance gate is a source-backed endpoint map of F-F0.05/2.95 leaders to named owners, reconciling E2 recess depth/gear face position and intended guard/washer contact. Until that is resolved, retain the current check-only seat and suppressed lower lobes. No version or commit created.


## S15 leader endpoint audit and E2 depth reconciliation 2026-12-02

Review only. Re-rendered original ip.pdf page15 central F-F section at600 dpi (temporary crop /tmp/s15-vector.png), rather than relying only on the150 dpi catalog PNG. No native edits or suppression/seat changes.

The enlarged section separates the two0.05 leader groups and the2.95 leader, but their heavy extension strokes overlap thin projected component boundaries. No component IDs are attached to those boundaries. The following is an endpoint audit, not a completed source-qualified owner map:

| Callout | Visible endpoint context | Named-owner mapping status |
| --- | --- | --- |
| Left0.05 in F-F | Closely spaced boundaries adjacent to the large central plate on the E5 side, above the neighboring gear outline | E3-side running separation is plausible; cannot uniquely choose E3/E12 versus E12/E5 from this section alone. Do not assign it to either mate |
| Right0.05 in F-F | Closely spaced projected boundaries on the small-gear/guard side of the central plate; heavy extension lines cross several stepped outlines | E2/E11-side separation is plausible; exact E2 face, E11 face and hub-step association remain unresolved |
|2.95 in F-F | Longer dimension spanning projected boundaries in the central stepped-stack region, sharing/crossing the crowded extension geometry | Cannot confidently identify its endpoints as E2/E5 seating faces, E3 face, or bush shoulder. Do not use it as a replacement for the independently established2.8 candidate face separation |

These mappings deliberately stop at the strongest visible evidence. A nearby projected boundary is not a proven named seating face. Higher-resolution inspection does not supply the missing owner association, and no dimension was inferred by measuring pixels.

E2 depth relation, if the flange seats on the recess floor, is: E2 upper face = E10 flange top1.1 + E2 thickness1.6 - recess depth d =2.7-d. With E5 underside4.7 and middle stack thickness2.5, total candidate running-gap budget is4.7-(2.7-d)-2.5=d-0.5. Thus d0.8 gives upper face1.9 and residual0.3, exactly the current study. This is an algebraic consequence of the assumptions, not an independent depth determination. Lower-key top1.9 would protrude beyond the E2 face for d>0.8; d<0.8 puts that face above the key tops and changes engagement/guard positioning. Nonnegative total budget under these fixed endpoints requires d>=0.5; requiring keys not proud of E2 gives d<=0.8. The conditional range0.5..0.8 is only a diagnostic bound, not a source tolerance or authorized geometry change.

Confident acceptance remains limited to the measured native geometry, current nominal keyed compatibility, and the conditional stack arithmetic. S15 does not independently prove d0.8, a0.3 E12/E5 gap, a particular distribution of the0.05 clearances, or a new seat. Do not solve for depth from an unverified2.95 endpoint assignment or force the model to close that number. Exact leader-to-owner mapping remains an explicit open source question; resolving it needs a labeled section/contact chain or corroborating assembly evidence identifying those boundaries. Retain current seat and lower lobes suppressed. No accepted version or commit.


## Manual and exploded seating-role review 2026-12-02

Review only; no Onshape edits. Inspected DRW-004 S02 exploded view/BOM and S16 assembly evidence together with manual section8.11.17 printedpp187-195, especially189-190 and195, and section6.2 printedpp54-56. Original manual PDFs: `ref/manual/pdfs/manual_sec81117 Internal Mounting Plate_p182-195.pdf` and `ref/manual/pdfs/manual_sec62_back_internal_plate_subassembly_p54-58.pdf`.

### What can now be named

S02 BOM explicitly identifies E10 as the E2/E5 outer bush bearing, E11 as E2's b3 guard, E12 as E5's washer, and E9 as E1's b3 guard. The exploded leaders place the E2/E11/E10 group on one side of E3 and E12/E5 on the other. Together with S16, this supports the topological chain E2 -> E11 -> E3 -> E12 -> E5, with E10 passing concentrically through it. It does not establish face contact at every adjacency. The candidate facing pairs can therefore be named: E2's E3-facing annular face versus E11's gear-facing face; E11's E3-facing face versus the E2-side E3 face; opposite E3 face versus E12's E3-facing face; E12's gear-facing face versus E5's E3-facing annular face. E2 recess floor/E10 flange top and E5 inner annular face/E10 upper shoulder remain plausible seating pairs from profile compatibility; exact seating depths are not independently established by the exploded separation distances.

Manual189 step3 describes a bush-bearing clearance between the e2 axle ID and e1 axle OD, corroborating nested rotating axle roles. Manual190 step5 says to rivet e2 gear to e1 axle; that wording conflicts with the distinct concentric axle identities and must not be silently converted into an E2/E10 depth specification. Photos show an assembled collar/recess and retaining/key details but contain no axial depth dimension or reliable flushness datum. The existing S16 `Press fit e2 to e9` annotation also conflicts with S02's E9/E11 allocation. These sources strengthen mechanical-role interpretation while retaining naming/retention conflicts; they do not authorize merging E9/E11 or assuming a particular riveted deformation.

Manual195 step15 and note, repeated in manual54 step18, require non-jamming operation and E3 rotation relative to held E1/E6. Thus the E3-facing guard/washer boundaries are running-interface candidates, not evidence that all middle faces should be clamped together. Manual55 step20 positions E2 meshed with D2 and D2 between E3/E1, reinforcing which side E2 occupies without setting its recess depth. Manual188's quarter-mm gear-error discussion concerns tooth alignment/manufacturing accumulation, not a central0.25 or0.3 axial clearance prescription.

### Limits of the face identification

The source roles allow side-specific names for the stack's facing surfaces, but do not uniquely attach S15's crossing0.05/2.95 extension endpoints to those surfaces. In particular, the exploded view's offsets are illustrative, not assembly distances; the photographs cannot resolve0.05 mm separations or whether the flange is flush/subflush in E2. No0.8 recess depth callout was found in the reviewed instructions/views. Keep the prior conditional depth equation and0.3 budget as model arithmetic. Recess side has stronger qualitative flange/collar support than its numerical depth, but remains a reconstruction because the available views do not dimension a section through E2's recess.

Accept the side/order/part-role map and E3's free-running functional requirement. Do not accept the current packed contact allocation, a unique S15 numerical leader mapping, finished E2 depth0.8, or candidate-B seat as source-correct. Current seat and suppressed lower lobes unchanged; no new native tests, version or commit. Next source evidence needed is an owner-labeled axial section or original assembly/part definition that identifies E2 recess floor and the0.05/2.95 dimension endpoints. Repeating the same unlabeled views will not establish those missing dimensions.


## Separate provisional gap allocation study 2026-12-02

Duplicated the existing six-part study into `CHK - six-part axial gap allocations - PROVISIONAL`, element e5d7310a7ac670d0390cb3cf: https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/e5d7310a7ac670d0390cb3cf . Six linked owner instances and eleven mate features retained. No owner geometry edits; E2 recess remains0.8. Original two-part seat and previous six-part study untouched. Only copied Fastened2 (E3 to E12) offset changed during these comparisons; E3 fixed, E2/E5 and hub placements retained. Lower E10 lobes remained suppressed throughout; confirmed owner context menu Unsuppress before finish.

| Allocation | Fastened2 Z offset | E12 study-global range | Gap E3/E12 | Gap E12/E5 | Native all-six interference |
| --- | --- | --- | --- | --- | --- |
| Prior packed baseline, retained in previous study | -1.6 |1.6..2.1|0|0.3| Prior recorded No interferences; not rerun in copy |
| Washer against E5 | -1.9 |1.9..2.4|0.3|0|No interferences |
| Split around washer, final copy state | -1.75 |1.75..2.25|0.15|0.15|No interferences |

Native Measure independently verified final E12 D9 edges centered(0,0,1.750) and(0,0,2.250). Gap values calculated against previously measured E3 top1.6 and E5 underside2.4. E11/E3 and E2/E11 remain nominal zero gaps in both alternatives. All six instances explicitly included in each new interference detection result, all six restored visible. No active-lobe comparison in this new copy; prior baseline active-lobe compatibility remains scoped to its recorded placement.

Both reallocations are geometrically feasible for suppressed-lobe static geometry. Neither proves source seating, running clearance, axial retention or correct load path. In particular the split moves only E12 and does not supply clearance on both sides of E3. The0.15 split is an arbitrary diagnostic division of0.3, not a transfer of S15's remote0.15 leader. Leave original study as baseline and this separate study at split allocation for review; no accepted seat/version/commit.


## Two-sided E3 running-gap candidates 2026-12-02

In separate study e5d7310a7ac670d0390cb3cf only, compared positive axial separations on both sides of E3. Previous six-part baseline fe582a318514ddec00eac220 and original two-part seat untouched; no owning geometry changes and E2 recess remains0.8. Copied hub mate changed2.3->2.4 (E10/E2/E5 group moves study-global-0.1 relative fixed E3), copied Fastened1 changed0->+0.1 (E11 reversed annulus moves down0.1), copied Fastened2 varied below. E2/E10 and E5/E10 seating mates unchanged. These copied-mate changes are diagnostic placements, not acceptance of a replacement seat.

| Candidate | Hub offset | Fastened1 | Fastened2 | E11/E3 gap | E3/E12 gap | E12/E5 gap | All-six native interference |
| --- | --- | --- | --- | --- | --- | --- | --- |
| A |2.4|+0.1|-1.7|0.10|0.10|0.10|No interferences |
| B final |2.4|+0.1|-1.65|0.10|0.05|0.15|No interferences |

E2/E11 nominal gap remains0 in both. Candidate global bounds: E10 origin-2.4, E2-2.1..-0.5, E11-0.5..-0.1, E3 0..1.6, E5 2.3..3.9. E12 A1.7..2.2; B1.65..2.15. Final native measurements independently verify E11 D9 upper edge centered(0,0,-0.100) and E12 D9 lower edge centered(0,0,1.650). Other gaps calculated from saved placements and previously measured thicknesses; not independent face-distance measurements. Both native interference analyses explicitly included E3/E10/E11/E12/E2/E5.

E10 lower feature remained suppressed throughout; final owner context menu Unsuppress verified. All six instances restored visible; final separate study B. Both candidates supply positive nominal axial clearance on both E3 faces, but no rotational/motion test or manufactured running-fit acceptance is claimed. D9 radial fit remains nominal zero clearance. Values are arbitrary diagnostic allocations of the residual0.3, not sourced S15 leader assignments. No named version or commit; retain baseline seat as before.


## Two-sided clearance allocations with lower lobes active/suppressed 2026-12-07

Resumed authenticated native Onshape UI in separate study e5d7310a7ac670d0390cb3cf. Four new native interference analyses each explicitly included E3/E10/E11/E12/E2/E5:

| Allocation (E11/E3; E3/E12; E12/E5), mm | Lower lobes active | Lower lobes suppressed |
| --- | --- | --- |
| A0.10;0.10;0.10 (Fastened2-1.7) |No interferences|No interferences|
| B0.10;0.05;0.15 (Fastened2-1.65) |No interferences|No interferences|

Sequence: B suppressed, B active, A active, A suppressed. Switched only copied Fastened2 between-1.65/-1.7; owning lower feature Unsuppress/Suppress toggled for tests. Restored B-1.65 after comparisons. Owner lower-feature context menu Unsuppress verified after suppression; left suppressed. No baseline-seat or E2 geometry/recess edits. Existing copied hub2.4 and E11 offset0.1 retained.

Keyed-fit check: both active full-stack checks include E2 and return no collision. Independently inspected shared Fastened3 read-only: E10 connector2 to E2 connector5, X/Y0, Z-0.3, rotation0. Neither allocation changes that mate or E2/E10 relative geometry. Prior measured R0.75/R0.8 centers and phase therefore retain nominal0.05 radius difference, and provisional keyed land/lobe overlap remains0.8 by existing geometry. These are retained geometric/placement deductions, not new arc measurements or independently measured minimum flank clearances. The native results establish compatibility of active keys with E2 and the full static stack in both allocations; no physical running fit, motion or source-correct seat accepted. E2 recess remains the authorized provisional0.8. All six instances left visible; baseline studies untouched. No version or commit.


## E3/E10 radial running-clearance source review 2026-12-07

Review only. Reopened original S12 E3/pattern and S16 E10 detail, manual section8.11.17 printedp189 and195. Compared stored independent native measurements in dimensions.csv: E3 bore9.000 and E10 journal9.000. No new native measurements, geometry, mate, seat or suppression changes.

| Evidence | Supported conclusion | Limit |
| --- | --- | --- |
| S12 center opening; D9 on disputed right pattern | Centered plain E3 bore; nominal9 reconstruction corroborated by hub | Numerical transfer remains provisional; no bore tolerance/fit class |
| S16 E10 R4.5 body | Nominal D9 journal | No journal tolerance or specified E3 radial allowance |
| Manual195 free rotation of E3 while E1/E6 held | Low-friction relative rotation is required | Spin criterion is assembled functional behavior, not a bore-size tolerance |
| Manual189 step3 bush-bearing clearance | Concentric axle bearing needs clearance | Concerns e2 axle ID/e1 axle OD, not E3 bore/E10 journal |
| Manual189 additional0.5 at e1 axle/bp2 | A separate fit/assembly allowance exists | Not transferable to this bearing; radial versus other allowance must not be assumed |
| S15 axial0.05 leaders; E2 lower-key R0.8/R0.75 | Different axial/keyed interfaces | Neither establishes E3 journal radial clearance |

Current nominal diametral clearance C_d = D_bore-D_journal =9-9=0; concentric radial clearance c_r=C_d/2=0. No-interference results do not establish a physical running fit. Zero-clearance ideal CAD surfaces may rotate mathematically, but the source/model has no designed allowance for real size error, roundness, finish or alignment. Positive axial gaps do not resolve this radial issue.

Confidently modelable structure is an explicitly provisional editable radial allowance referenced to nominal journal: D_E3_bore=9+2*c_r. Preserve nominal D9 as the source baseline. No nonzero numerical c_r can be promoted to source-confirmed from reviewed evidence. If a sensitivity study is authorized, use a separate suppressible E3-only concentric clearance cut (or isolated owning-geometry variant) rather than shrinking E10's shared D9 body: shrinking it also changes E2 keyed land/body fit and E11/E12 plain bores. Changing E3 owner geometry affects linked assemblies and must be recorded; merely using a check-only assembly does not isolate owner edits.

Illustrative diagnostic choices, not recommendations or source tolerances: c_r0.025 -> E3D9.05 (diametral0.05); c_r0.050 -> E3D9.10 (diametral0.10). These illustrate radius/diameter conversion only; neither was modeled or tested, and neither is accepted as manufactured running clearance. Numerical selection needs a separate declared trial or applicable bearing/manufacturing requirement; do not invent a standard-fit class from this source review.

Retain current seat, E2 recess0.8, current gap-study placement and lower E10 suppression. Accept nominal source reference and free-running functional intent; defer numerical radial-fit acceptance. No CAD changes, accepted version or commit. Next useful increment is an explicitly estimated radial-clearance sensitivity study with independent bore measurements and downstream checks, while retaining baseline journal/key geometry and all axial seats.


## E3 separately suppressible radial-clearance trial 2026-12-07

Added Top-plane Sketch3 with driving circle diameter and separate native Through all Remove feature `E3 - radial clearance bore - PROVISIONAL D9.05 D9.10 trial`. Original D9 center-bore feature and four joining holes retained. Cut direction intersects positive-Z E3; one owning E3 part retained. Native feature context menu exposes Suppress; a suppression cycle was not run. Suppressing this added cut restores the nominal D9 geometry. Owner changes propagate to linked workspace assemblies; no assembly mates or E2/E10 geometry edited.

| Trial bore | Independent native Measure in separate study | Nominal radial clearance to existing D9 journal | All-six interference |
| --- | --- | --- | --- |
|9.05|D9.050; center(0,0,0.000)|0.025 calculated|No interferences|
|9.10 final active|D9.100; center(0,0,1.600)|0.050 calculated|No interferences|

Each native analysis explicitly included E3/E10/E11/E12/E2/E5 in separate gap study e5d7310a7ac670d0390cb3cf, unchanged allocation B. Clearances calculated from measured bore and previously measured E10 journal9.000; no new minimum surface-distance measurement or rotational test. Larger clearance doubles nominal radial allowance, but neither test selects a source-correct/manufactured running fit.

Sketch3 was reported not fully defined during diameter edit. Saved bore centers independently measured on the datum axis to displayed0.001 precision, but full constraint robustness has not been established. Treat as a provisional editable trial; explicit center constraint audit remains follow-up before promoting detailed geometry. Diameter editing preserved measured axis in both tested states.

Final E3 trial active at9.10. All six visible; assembly origin display hidden temporarily for unobstructed bore selection. E10 lower feature remained suppressed throughout and final Unsuppress context menu verified. Baseline/current axial seats, E2 recess0.8, E10 journal/keys and annular owners unchanged. No accepted version or commit. To compare again edit Sketch3 driving diameter9.05/9.10; suppress added Remove to return nominal9.0.


## Radial trial sketch fully defined; D9.10 rechecked 2026-12-07

Audited Sketch3 in native UI. The source of its underdefined status was an extra unused inner circle; the dimensioned D9.10 circle already had its center coincident with the original sketch origin. Removed only the extra undimensioned circle. Remaining circle black, center coincidence glyph visible with Show constraints enabled; Sketch3 underdefined warning/icon cleared. Diameter9.10 retained and editable. This supersedes the earlier center-constraint uncertainty: no new seat or datum reference was introduced.

Saved regenerated clearance cut and rechecked separate study allocation B. Native Measure reports E3 boreD9.100 centered(0,0,1.600). Exact all-six interference detection explicitly included E3/E10/E11/E12/E2/E5 and returned No interferences. Against previously measured unchanged E10 journalD9.000, nominal radial allowance remains0.050 and diametral0.100 (calculated, not new minimum-distance measurement). No physical running-fit or motion acceptance.

Trial cut remains active/suppressible; baseline D9 feature retained. No assembly mates, current seats, E2 recess0.8 or E10 geometry changed. Lower feature verified suppressed via Unsuppress context menu; all six instances restored visible. No version or commit.


## Constrained D9.10 bore: both allocations and lobe states rechecked 2026-12-07

After Sketch3 cleanup/full-definition verification, performed four fresh native all-six interference analyses in separate study e5d7310a7ac670d0390cb3cf. A (E11/E3,E3/E12,E12/E5=0.10/0.10/0.10; Fastened2-1.7) and B(0.10/0.05/0.15;-1.65) each returned No interferences with E10 lower lobes active and suppressed. Every analysis explicitly listed E3/E10/E11/E12/E2/E5. Sequence B suppressed -> B active -> A active -> A suppressed; then restored B-1.65. Lower feature final suppressed, independently confirmed Unsuppress context menu. E3 constrained9.10 trial retained active; no bore/owner changes during this increment. Baseline seat, copied hub/E11 placements, E2 recess0.8 and E2/E5 keyed mates untouched. No new dimensions measured; prior constrained bore measurement and nominal0.050 radial allowance remain applicable. Results establish nominal static compatibility only; source-correct seat, physical running fit and motion remain unverified. No version or commit.


## Acceptance boundary after constrained radial and axial studies 2026-12-07

Review of recorded measurements and four-state native checks only; no CAD/seat/suppression changes. Accept as a provisional static geometry checkpoint: Sketch3 fully defined at original axis; saved E3D9.100 atXY0; nominal radial0.050/diametral0.100 relative measured E10D9.000; positive modeled gaps on both E3 faces in A/B; all six owners collision-free in both lower-lobe states. These results accept the tested reconstruction's compatibility, not numerical source provenance or a final running seat. Neither collision result ranks A over B.

A gaps(E11/E3,E3/E12,E12/E5)=0.10/0.10/0.10; B=0.10/0.05/0.15. A has larger minimum local E3 face separation than B, while B leaves more separation toward E5. This is a geometric comparison only. The apparent E3-side totals0.20(A)/0.15(B) are not measured end play: E11/E12 contacts, retention and freedom to shift are unresolved, and Fastened study mates artificially hold positions. Total unallocated chain budget remains0.30 under E2 recess0.8 and retained E2/E5-to-hub seats. E3 radial enlargement does not create radial clearance in E11/E12 D9 openings or validate other bearing/key interfaces.

Before accepting a replacement static seat:
1. Establish the intended axial stop/retention/contact chain, including whether E11 is attached to E2 and how E12 is located; distinguish running faces from fixed faces.
2. Resolve E2 recess depth/side and S15 leader endpoints with stronger source evidence OR explicitly approve their continued use as engineering assumptions. Current0.8 is a trial, not a confirmed source value. Do not repeatedly treat unlabeled photographs as numerical proof.
3. Select and justify A/B (or another allocation) using that chain, then independently measure all selected face-pair gaps and E2 flange/recess/key engagement in the chosen state. Existing edge-coordinate and mate arithmetic is useful but not a complete independent contact map.
4. Verify reversibility of E3 clearance cut by a suppression/regeneration cycle and restore the intended trial state before a named provisional checkpoint; the control exists but this cycle is not yet recorded.
5. Record exact chosen owner features, suppression states, mate offsets and assumption status, then rerun affected static checks. Only then promote a clearly named provisional virtual-seat checkpoint if assumptions are accepted. No source-correct or physical-fit label is justified by collision clearance alone.

Functional rotation/end-play behavior and manufactured tolerances remain later independent validation. Detailed motion is deferred under the project workflow and is not being claimed or silently added as an immediate gate to a labeled provisional static study. Radial tolerance, finish, runout and manufacturing process are not determined by these tests. Baseline seat remains untouched; final current study B, E3D9.10 trial active, E10 lower lobes suppressed. No version or commit.


## E11/E12 axial-stop and retention review 2026-12-07

Review only; no native changes, seat moves, suppression changes or new tests. Reopened original DRW-004 S02 BOM/exploded and S16 E11/E12/E10 component/assembly views, and manual8.11.17 printed189-190; retained printed195 free-running requirement from prior review.

| Part | Confident source/geometry acceptance | Candidate axial boundaries | Retention acceptance limit |
| --- | --- | --- | --- |
| E11 | One E2 b3 guard per S02; S16 plain OD22/ID9/t0.4 annulus; same measured owner | E2's E3-facing annular face can geometrically support its gear-facing face; opposite E11 face faces E3 | No E11-specific rivet/thread/groove/key/press-fit tolerance or attachment operation identified. Contact with E2 is not a proven attachment |
| E12 | One E5 washer per S02; S16 plain OD20/ID9/t0.5 annulus | E3 face on one side, E5 inner annular face on other are potential axial bounds | No independent retaining geometry or explicit fastening instruction shown. Intermediate position held by study mate is not self-retention |

Important geometric distinction: E10 upper shoulder transitions D9 to D7.5. E12 ID9 provides no positive annular bearing overlap on the D9 shoulder: the washer's inner radius equals the shoulder's outer radius. Therefore do not identify that shoulder as an E12 axial seat merely because E5 seats there. E5 has a smaller D7.6 opening and can seat on that shoulder; its broad underside can geometrically bound E12. This is nominal profile reasoning, not an independently measured contact/load test.

E11 plain D9 bore is not a keyed mate to lower protrusions. Active keys must remain outside its axial material span; resting on key tips is not a documented guard-retention method. E10 D12 flange could block a D9 ring from passing in one direction, but modeled lower keys prevent simply packing E11 directly on that flange; current E2 keyed/flange seating separates that role. Neither a blocking diameter nor one face contact supplies two-direction retention.

S16 explicitly says friction fit E5 to E10. That supports a possible retaining gear at the upper end, but no axial holding capacity, press depth or assembly end play is specified. The `Press fit e2 to e9` annotation conflicts with S02's E9/E11 allocation and cannot be silently treated as proof of E11-to-E2 attachment. Manual190's e2-to-e1 riveting wording does not name E11/E12 and conflicts with concentric axle identities; photos show assembled collar/key/retention detail, without a uniquely labeled E11 fastening operation or quantitative seating depth. S14's E12x4 rivet note is the already recorded E7 joining-pin identity issue, not evidence of four E12 retainers.

The current A/B states intentionally leave positive gaps on both sides of E12 (A0.10/0.10, B0.05/0.15 to E3/E5). A plain free washer has no demonstrated reason to remain at the mate-held intermediate position; its position can shift until a face contacts. Likewise the fixed E11/E3 study mate must not be mistaken for physical bonding to freely rotating E3. Hence those static gaps are compatible snapshots, not guaranteed sustained individual gaps or measured operating end play. E11-to-E2 zero gap is a plausible stop/contact hypothesis, not proven retention.

Accept identities, dimensions, side order E2/E11/E3/E12/E5, plausible face bounds and the explicit E5/E10 friction-fit intent. Do not accept fixed E11/E12-to-E3 mechanical couplings, a floating washer's exact axial location, E12 shoulder seating, E11 key-tip support, or a source-correct retained stack. Do not add clips, grooves, rivets, adhesives or press-fit allowances without evidence or a separately declared design decision.

Next useful evidence is an owner-labeled section or assembly operation identifying E11 attachment and E12 capture, plus E2 recess/seat depth. If unavailable, a separate explicitly assumed loose-washer/contact-envelope study can compare limiting contact positions while preserving the baseline; it must not be called source-confirmed retention. Current baseline unchanged; separate study B retained, E3 constrainedD9.10 active, E10 lower keys suppressed. No version/commit.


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
