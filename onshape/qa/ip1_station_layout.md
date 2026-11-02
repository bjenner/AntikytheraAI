# IP1 station layout - live construction check

Date: 2026-11-01. Owner: AK-01 layout/shared. Status: native reference geometry generated;
source frame, shaft identities and assembly placement remain provisional.

## Live tabs

- [LAY - IP1 - Source stations](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/5ea384c29500c02df497502d)
- [FS - IP1 source stations - provisional](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/dfcb14511d2f8dbeea776291)

These are Main workspace links, not accepted version links. Existing LINK-01 tabs were retained.
No new document or physical plate definition was created.

## Construction and diagnostics

Local source: `onshape/features/ip1_source_stations.fs`, FeatureScript/common 1890.0.
The Feature Studio committed successfully, exposed `ip1SourceStations` in the module outline and
appeared in the Part Studio's tool search. Inserting the feature generated fourteen construction
circles on XY, accepted with the green check. No compile or regeneration error was observed.
This is a functional generation check, not a captured compiler log or source-fidelity acceptance.

The feature exposes 40 length controls: P00 reference diameter and X/Y/diameter for P01-P13.
P00 is fixed at the origin. The construction circles do not create solid parts; Parts (0) is expected.
The central 12 mm circle omits the source R1 lobe. All coordinates use the provisional Sheet 8 frame.
Fine tooth geometry, physical mates, plate envelope and animation were not created in this initial station check. Six candidate reference connectors were added in the subsequent shaft-map step; see docs/onshape/SHAFT_LAYOUT.md.

## Native measurements observed

| Selection | Onshape measurement | Expected from data | Result |
| --- | --- | --- | --- |
| P00 circular edge | Diameter 12.000 mm | 12 mm | Match |
| P05 and P06 center points | Min dist 25.600 mm | 25.6 mm | Match |

The second result is a center-point separation, not edge-to-edge hole clearance.
Other positions were checked through the feature parameter fields and visual pattern; they were
not independently measured one by one. These two measurements do not resolve drawing-chain conflicts.

Evidence:
- [12 mm reference diameter](evidence/ip1_station_diameter12.png)
- [25.6 mm point separation](evidence/ip1_station_spacing25_6.png)

## Replay and next gate

Open the layout tab. Double-click `IP1 source stations - provisional 1` to inspect/edit the values.
The circles are construction geometry, so they appear dashed. Expand the feature if its generated
sketch needs inspection. Top view is shown and default planes are hidden for readability.

Use `docs/onshape/PLATE_LAYOUT.md` and the station map to compare DRW-004 S07/S08. Resolve the
working view orientation, hole-to-shaft identities, vertical plate offset and A/B axial datums before
naming functional mate connectors or inserting simplified gears. No downstream link or named source
version has been created for this provisional layout. No motion or manufacturing result is claimed.
