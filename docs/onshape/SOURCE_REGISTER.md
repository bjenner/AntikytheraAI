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

## E3 and E4 source review 2026-11-28

[E3/E4 reconciliation](E3_E4_SOURCE_REVIEW.md) records visual review of DRW-004 S02/S12/S13/S14. S13 finished E4 is annular: OD 100.38 mm, ID 85 mm; the recorded 105.2 mm solid owner needs correction. S12 right pattern identification, finished thicknesses, E3 diameter, horizontal pin spacing and E7 axial profile remain unresolved. This review does not accept detailed geometry or motion.

### E3 and E4 manual corroboration

Manual printed pp191-192 photographs confirm full-disc E3 and annular E4. P191 generally describes meshing gears as 1.6 mm thick; this supports inferred nominal thicknesses but does not specify finished E3/E4 thicknesses individually. P192 oversize E4 blank instruction is consistent with S13 radial allowance. S12 pattern mislabel remains an interpretation. P191 prose diameters E3 100 mm and E4 120 mm conflict with drawing evidence and are not adopted. See the [review follow up](E3_E4_SOURCE_REVIEW.md#assembly-manual-follow-up).

### E7 axial interpretation resolved

Enlarged DRW-004 S14 detail shows1.10 mm from head underside to the R0.5 fillet tangent, not to the top face. Nominal head height is1.60 mm; stem length3.20 mm gives total4.80 mm. Use diameter3 stem, diameter5 head and R0.5 outer top round. Earlier4.3-versus4.8 conflict is superseded. See [E7 reconciliation](E3_E4_SOURCE_REVIEW.md#e7-axial-dimensions-reconciled). Rivet seating and deformation remain unchecked; no CAD edit made in this review.


### E3 center/off-axis interfaces reviewed 2026-11-29

S12 finished E3 clearly shows a coaxial circular through bore and one off-axis hole. Candidate diameter9 center bore is corroborated by S16 E10 R4.5 external step; candidate diameter4 off-axis hole agrees with S18 K7 mounting-end reference. Both numerical transfers remain provisional because S12 right-pattern identity is unresolved. The center bore can proceed as a flagged reconstruction; off-axis mounting position needs K7/K9/K11 axis reconciliation and the S18 K4/K7 leader conflict resolved. S05/S06 explicit27.1/27.10 gear-axis spacing conflicts with27.01 arithmetic and is not automatically the mounting-hole offset. See E3_E4_SOURCE_REVIEW.md#e3-center-and-off-axis-hole-source-review-2026-11-29. No CAD edits or new source acceptance.


### E10 axial stack reconciled 2026-11-29

Enlarged S16 dimension leaders establish D12 flange thickness1.1, main D9 (R4.5) section height3.6 to Z4.7, upper D7.5 (R3.75) section to overallZ6.3, and D6 through-bore. Upper section height1.6 is derived6.3-4.7. Modeled in existing owner, preserving flange-bottom datum; final measured axes and heights match. Check-only assembly seats flange top against E3 underside, with No interferences for the axisymmetric profile. Small keyed lobes and0.8 detail remain; do not extend that result to full keyed fit. Surface-texture0.4 symbols are not chamfer dimensions. See E3_E4_SOURCE_REVIEW.md#e10-axial-profile-detailed-and-e3-seat-rechecked-2026-11-29.


### E5 keyed interface reconstruction tested 2026-11-30

S11 R3.8 bore and two opposed R0.5 reliefs modeled provisionally. Relief centers(0,+/-3.8) on bore boundary and90-degree assembly phase relative to E10 remain inferred. Independent measures match; coaxial candidate shoulder seat agrees. Native two-part check reports four key-flank interference regions. No intended friction-fit allowance or center-placement revision accepted. See E3_E4_SOURCE_REVIEW.md.


### E5 relief-center3.75 trial 2026-11-30

User-authorized reversible trial replaces E5's bore-boundary center constraints with explicit driving offsets3.75 (baseline3.80). This is an estimated mating-center hypothesis, not an S11 dimension. Saved relief radii/centers measured and axes/shoulder seat agree with E10. Native two-owner interference now reports No interferences; coincident R0.5 flanks still have zero nominal clearance. Manufacturing friction fit remains unaccepted. See E3_E4_SOURCE_REVIEW.md for measurements and restoring both offsets to3.80.


### E10 lower protrusions/E3 conflict reviewed 2026-11-30

S16 explicit R0.75 arc and0.8 axial detail support a provisional lower additive pair; center radius4.5, phase and localZ1.1-1.9 interpretation are not fully dimensioned. Current seat predicts0.75 radial excess and0.8 axial overlap with plain E3 D9 bore. S12/S14/S15 do not establish reliefs or revised seat. Manual internal-plate section printedp195 requires E3 free relative to held E1/E6, so matching E3 keyways are not an automatic remedy. No native changes or accepted numerical correction. Proposed separate feature should remain suppressible and provisional pending mating-role/stack resolution. See E3_E4_SOURCE_REVIEW.md.


### E2 opening clarifies lower E10 mate hypothesis 2026-12-01

Enlarged S11 E2 plan/opposite-face/isometric show R4.5 opening, opposed R0.8 reliefs and D12 concentric face feature. Supports E2 as the strongest candidate mate for E10 lower R0.75 keys; exact centers, recess depth and axial engagement remain unresolved. Four-part lobe-top seat cannot be accepted from collision clearance alone. Remaining0.3 is unallocated stack budget; S15 leaders need named-face reconciliation. No native changes. See E3_E4_SOURCE_REVIEW.md.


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


## DRW-004 S02 parts-list reconciliation 2026-12-09

DRW-004 Sheet 2 is titled `Internal mounting plate (parts list)` and is the drawing's own BOM: 53 numbered rows totalling 60 manufactured pieces, with `bp6` (4) and `ip1` (1) printed below the total as supplemental references. The earlier text extraction in `onshape/inventory/bom_claims.csv` (`BOM-0037` to `BOM-0091`) matched a re-read of the page PNG at 3x and 10x zoom, including the rows where the part number and filename disagree (`c3` is `c1 Pin.ipt`, `d3` is `d1 Axle.ipt`, `k3` is `k1 Pin.ipt`, `m5` is `m3 Gear e3 Guard.ipt`).

The catalog gap was one-sided: all 55 claims existed, but 37 of the 55 IDs were absent from `ref/meta/parts_list.csv` and `ref/meta/onshape_parts.csv`. Those are now registered as BOM-identified with no transcribed geometry, and `cp-f2`/`cp-f4` carry `cpf2`/`cpf4` as alias candidates only, pending dimensional comparison with DRW-005. The `e3`/`e4` filenames read `223T`/`188T` in both the BOM and the manual p77 table, so those are consistent source values, not extraction errors.

Tooth counts are now corroborated by two independent sources for `c1` (38T: manual p77 table and S02 filename) and `c2` (48T: same pair). `c1_gear.scad` was corrected from 37T to 38T while keeping the measured 19.64 OD; `c2_gear.scad` was corrected from 42T to 48T while keeping the 22.50 OD.

Sheet 4 is what settled the `c2` question, and it also corrects my earlier reasoning. It is titled `Internal mounting plate (b2/c1, c2/d1, d2/e2, gear clearance)` and carries three explicit statements: `b2 to c1 gear centers 14.55+0.2+9.82=R24.57=D49.14`, `b2 to c2 gear centers 4.84+0.2+11.25=D16.29=D32.58` and `b2 to e2 gear centers 7.48+0.2+31.60=R39.28=D78.56`. The tip radii confirm `c1` 19.64 and `c2` 22.50, and note that each centre distance is built as radius plus 0.2 clearance plus radius rather than as a pitch-radius sum. Crucially, S04 pairs `c1` and `c2` with `b2` separately; it never centres `c1` against `c2` and states no module anywhere. The claim that `c1` and `c2` had to share a module was therefore my inference, not a source requirement, and it should not have blocked the BOM count. `CORE-15` now records the corrected reading. Module and tooth contact still wait on a `b2` tooth count, which S04 does not supply.
