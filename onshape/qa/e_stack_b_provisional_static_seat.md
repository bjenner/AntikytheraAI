# Allocation B provisional static-seat checkpoint

Date: 2026-12-08
Checkpoint ID: E-STACK-B-PROVISIONAL-2026-12-08
Status: Accepted by user instruction as a provisional static geometry checkpoint with explicit assumptions.
Onshape version name: `E-stack B - PROVISIONAL static seat - assumed retention`

[Immutable six-part study](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/v/d1488879a78dab0a1114b2f1/e/e5d7310a7ac670d0390cb3cf)

The Onshape version snapshots the complete AK-40 document; this acceptance applies only to allocation B in the separate six-part study. It does not accept unrelated document geometry or replace the original baseline seats. No geometry dimensions or assembly mate offsets were changed while recording this checkpoint. Version creation was verified in Versions and history, and the immutable version URL was opened.

## Explicit assumptions

| Item | Assumption adopted for this checkpoint | Unresolved evidence |
| --- | --- | --- |
| E11 | Held against E2 for the static pose | Physical attachment is unresolved. Supporting face coincidence is not a bond. Loose E11 may move toward E3; its endpoint checks are separate evidence. No attachment hardware is invented. |
| E2 | Existing provisional lower-face diameter12 x0.8 mm recess floor seated on E10 flange; E2 assumed retained at that stop | Recess depth/side and pull-off retention are not source-confirmed. The diameter9 keyed land measures0.800 mm. |
| E5 | Assumed retained at E10 upper shoulder | Source supports friction-fit intent, but not quantitative axial holding capacity or installation tolerance. |
| E12 | Loose washer sampled at B's intermediate position | No self-retention at that position. Individual gaps can redistribute; study Fastened mates locate snapshots rather than establish physical attachment. |

## Saved state

| Item | Checkpoint value |
| --- | --- |
| E3 | Constrained diameter9.10 clearance trial ACTIVE; nominal diameter9 feature retained |
| E2 | Existing provisional diameter12 x0.8 recess unchanged |
| E10 | Upper R0.5 lobe pair active; lower R0.75 lobe pair SUPPRESSED |
| Separate-study hub offset |2.4 mm |
| Separate-study Fastened1 |+0.1 mm |
| Separate-study Fastened2 |-1.65 mm |
| Original E3/E10 baseline mate |1.1 mm, preserved |
| Original stack-study hub |2.3 mm, preserved |

Native pre-version inspection reconfirmed Fastened1+0.1, Fastened2-1.65 and the lower-lobe Unsuppress menu. Existing direct bore and interface measurements below were retained as evidence; they were not all repeated during version creation.

## Validation evidence

- E3 suppression cycle: diameter9.000 suppressed, diameter9.100 reactivated; regenerated successfully and left active.
- Measured axial plane gaps mm: E2/E11=0.000; E11/E3=0.100; E3/E12=0.050; E12/E5=0.150. Circular boundary-center measurements, with zero XY delta, establish the axial gaps; unequal-radius shortest edge distances are not substituted for face gaps.
- E10 flange/E2 recess floor and E5/E10 shoulder: nominal contact0.000.
- E2 keyed land0.800 mm; no active lower-key engagement while the lower lobes are suppressed.
- Sampled negative-X upper key and E5 relief: R0.500 with coincident centers and1.600 mm axial overlap, aligned at study Z2.300 and3.900. No added nominal flank clearance. Opposite upper lobe was not independently remeasured in that increment; symmetric construction and all-six collision checks remain its evidence.
- After clearance regeneration, native interference detection explicitly included E3/E10/E11/E12/E2/E5: No interferences.
- Prior loose-E11 endpoint checks at both E12 limits reported No interferences with lower lobes active and suppressed. These establish endpoint compatibility, not a swept-motion result.
- The total0.30 mm axial budget remains conditional on the assumed end stops. The loose-E11 and E12 travel intervals with fixed E3 are coupled if E3 moves; neither is measured operating end play.

Detailed measurement and source history: [E3/E4 source review](../../docs/onshape/E3_E4_SOURCE_REVIEW.md).

## Acceptance boundary

Accept a reproducible provisional static pose and its measured nominal geometry. E11 attachment, E2 recess/source interpretation and retention, E5 holding, sustained running gaps, complete-stack end play, physical fit and motion remain unverified. B is not demonstrated superior to A. The numerical radial allowance is a trial, not a source tolerance. Lower-lobe suppression remains part of the accepted configuration.

No baseline promotion, manufacturing release, motion acceptance or Git commit is included. Future changes to these assumptions require a deliberate successor checkpoint and affected static rechecks.


## Subsequent source audit 2026-12-08

Re-inspection of S02/S11/S16 and manual189-190,192-193,195,54-55 reconfirmed E11 guard identity and explicit E5/E10 friction-fit intent. Manual190 establishes that an E2 gear riveting operation was described, but names E1 axle despite manual189 describing nested E2/E1 bearing axles; the correct retained interface is unresolved. E11 fastening, E2 recess depth/side and pull-off retention, and quantitative E5 holding remain open. No checkpoint assumptions, CAD state or immutable version changed. See the post-checkpoint retention source audit in the E3/E4 review for details.


## Riveting target interpretation 2026-12-08

A subsequent high-resolution comparison of manual189-190 photos with S02/S11/S16 strongly identifies the short hollow flanged E10 bush as the intended E2 riveting target, rather than E8 (E1/E6 axle). This is an inferred correction of the manual's E1 wording, not an author-confirmed erratum. It supports qualitative E2/E10 fixed attachment intent, while rivet/peened geometry, E2 recess depth and exact retained seat, E11 attachment and holding performance remain unresolved. No CAD or immutable checkpoint changes. Full reasoning is recorded in the E3/E4 review.
