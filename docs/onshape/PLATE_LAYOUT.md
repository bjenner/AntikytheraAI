# Internal plate layout - first construction package

Prepared 2026-11-01. Source frame and shaft identities remain provisional. Native construction circles are now installed in AK-01; see [live construction checks](../../onshape/qa/ip1_station_layout.md).

Open the [station map](../../onshape/layout/ip1_station_map.svg),
[dimension table](../../onshape/layout/ip1_stations.csv), and
[editable parameter data](../../onshape/layout/ip1_layout.json).
Compare against [DRW-004 Sheet 8](../../ref/drawings/DRW-004-IP-Plate-Gear-Assembly/ip_page8.png)
and [Sheet 7](../../ref/drawings/DRW-004-IP-Plate-Gear-Assembly/ip_page7.png).

## Frame and evidence

Sheet 8 explicitly dimensions the internal plate to **318 x 184 x 2 mm**.
Choose P00 at the center of its R6 opening, with X right and Y up on Sheet 8.
This is a construction reference, not yet an accepted B shaft axis. Positive Z out of the
page and plate thickness from Z=0 to Z=2 are modeling choices, not an accepted front/back convention.
The left boundary is X=-159.2 and the right boundary X=158.8 using the dimension to P00's
vertical centerline. The drawing does not explicitly dimension P00's height above the bottom edge.
Leave that offset unresolved; do not silently center the plate around P00.

The diagram shows nominal hole/reference circles only. P00's R1 side lobe, perimeter fastening
holes and the lower pair of holes are omitted. A reference circle diameter does not reconstruct
the complete central opening. No gear centers, A-axis position or assembly Z stacks are accepted.

The central cluster changes orientation between Sheets 7 and 8, but the outer asymmetric calendar
features do not all follow a whole-sheet 180-degree rotation. The earlier whole-sheet rotation
suggestion was too broad. See [candidate shaft map and orientation correction](SHAFT_LAYOUT.md).
DRW-003 S01's axial clearance labels do not establish an absolute plate-to-B-wheel Z datum.

## Dimension-chain discrepancies

These are source transcription discrepancies, not CAD measurement results. Direct coordinates
selected for the worksheet remain provisional; the alternate dimensions remain in its notes.

| Locations | Competing dimensions | Difference |
| --- | --- | --- |
| P05/P06/P07 | 72.7 versus 16.30 + 56.5 = 72.8 | 0.10 mm |
| P08 | 84.23 versus 72.7 + 11.48 = 84.18 | 0.05 mm |
| P13 | 82.1 versus 72.8 + 9.37 = 82.17 | 0.07 mm |

These are small enough to carry as explicit provisional choices in a virtual skeleton. They do
not justify inventing a universal gear module or changing source tooth counts. Avoid applying
redundant, contradictory dimensions in the same Onshape sketch.

## Native construction sequence

1. In existing **AK-01 Layout and Shared Library**, return to Main and create a Part Studio named
   `LAY - IP1 - Source stations`. Keep the disposable LINK-01 proof tabs intact.
2. Sketch on Top. Use the origin for P00 and create reference circles at the station table's X/Y
   coordinates. Dimension each center horizontally and vertically from the origin; use the table
   diameters. Label or separate sketches by station ID. Do not name them after shafts yet.
3. Keep these as layout sketches, not physical shafts or an owning plate part. No downstream
   document is linked until the frame review passes. The physical plate will be owned by AK-20.
4. Add a separate plate-envelope sketch only when its vertical offset is established. Its width,
   height and thickness are known, but its placement relative to P00 is not fully dimensioned.
5. Compare Sheet 7, Sheet 8, DRW-004 S04 and the general assembly views to assign B/C/D/E/L/M
   and calendar shaft roles. Do not transfer names from a visually adjacent hole.
6. Establish the perpendicular A-axis and B-wheel axial placement using DRW-001 S03 and DRW-003
   S01 together with source shaft/plate details. Record unresolved distances explicitly.
7. Add named mate connectors only after those roles are reviewed. Then create the simplified
   A/B discs in their owning input document and place them against the accepted layout.

## Checkpoint state

- Fourteen station records transcribed; source dimension chains retained.
- Local organization checks do not compile a sketch or validate CAD placement.
- Onshape sign-in restored. A native parametric feature now creates fourteen construction circles in AK-01; two native measurements match the data. See the live construction check for tab links and evidence.
- No accepted mechanism version, motion result or manufacturing result. No Git commit requested.

## Installed implementation

The live tab uses `IP1 source stations - provisional 1`, generated from [the saved FeatureScript](../../onshape/features/ip1_source_stations.fs). Double-click the feature to edit the station coordinates and diameters. This replaces manual sketch entry in construction steps 1-2; the remaining frame/identity gates still apply.

## Candidate shaft continuation

Six provisional B/C/D/E/L/M reference connectors have been added. Their role evidence, unresolved source formulas and live 16.270 mm measurement are in [SHAFT_LAYOUT.md](SHAFT_LAYOUT.md). These are reference axes, not accepted part placements.
