# Candidate shaft map - virtual layout

Prepared 2026-11-01. This is a candidate mapping, not accepted assembly placement.
The [live AK-01 layout](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/5ea384c29500c02df497502d)
now contains six mate connectors in addition to fourteen construction circles.

| Generated connector | Candidate role | Station | X / Y, mm |
| --- | --- | --- | --- |
| Mate connector 1 | B main coaxial group | P00 | 0 / 0 |
| Mate connector 2 | C1/C2 compound | P02 | -22.5 / 9.9 |
| Mate connector 3 | D1/D2 compound | P01 | -35.7 / 19.3 |
| Mate connector 4 | E coaxial groups and carrier | P03 | 0 / 16.27 |
| Mate connector 5 | L1/L2 compound | P04 | 21.2 / 12.44 |
| Mate connector 6 | M1/M2/M3 group | P09 | 55.9 / -1.33 |

All connectors use Z=0 with +Z normal to Sheet 8. This is a layout convention; it is not the
bearing face or gear mounting height. Their body Name properties contain `CANDIDATE - <role> - <station>`;
the generated feature-tree labels remain generic `Mate connector 1` through `6`.
They are unowned reference connectors, not interfaces attached to physical parts. Do not insert
this layout as if it were an assembled support or assume it carries actual moving bodies.
A candidate E connector represents an axis location, not a rigid union of E1/E2/E3 groups.

## Why these assignments are candidates

The B-C-D-E sequence gives distances matching several dimension labels in DRW-004 S03/S04.
The 7 mm station and D detail distinguish D from the 6 mm station. The L opening is consistent
with the 4.4 mm l3 body on S19; the L-M spacing is consistent with the L2/M1 gear envelope schedule.
These are combined geometric/functional inferences, not explicit shaft labels on Sheet 8.
Source orientation still requires reconciliation. The mapping must remain reversible.

| Pair | Calculated from Sheet 8 coordinates | Independent drawing label |
| --- | --- | --- |
| B-C | 24.581701 mm | 24.58, S04 |
| C-D | 16.204938 mm | 16.19, S04; formula also says 16.29 |
| D-E | 35.828353 mm | 35.83, S04; formula also says 39.28 |
| B-E | 16.270000 mm | 16.27, S03; formula also says 16.28 |

The 39.28 formula is not equivalent to the 35.83 dimension. Keep both source claims.
Source clearances are not sufficient to infer correct pitch radii. Virtual motion will use
sourced tooth counts and explicit carriers; these envelope discrepancies do not warrant
fine tooth work or fabrication tuning now.

Machine-readable evidence: [axis candidates](../../onshape/layout/ip1_axis_candidates.csv) and
[distance comparisons](../../onshape/layout/ip1_axis_distance_checks.csv).

## Orientation correction

The earlier suggestion that all of Sheet 7 can simply be rotated 180 degrees to match Sheet 8
was too broad. The central cluster changes sides about the central opening, while outer calendar
features retain asymmetric left/right associations. For example, the Metonic opening remains
on the left in both views. A global 180-degree transform would move it right.

Retain the explicitly dimensioned Sheet 8 frame for construction. Compare the central and outer
patterns separately against S03/S04 and source plate assembly views. Do not apply one whole-sheet
rotation or reflection to assign every hole. A complete source-consistent front/back convention
has not yet been accepted.

## Live validation and limits

The updated saved FeatureScript compiled and regenerated in Onshape without an observed error.
Six reference connectors are visible. Selecting the B and E reference locations produced
**Min dist: 16.270 mm** in Onshape, matching the parameter data.
[Captured evidence](../../onshape/qa/evidence/ip1_candidate_axes16_27.png).
This validates construction only; it does not validate the proposed shaft roles or gearing.

A1/B1 axes are explicitly perpendicular on DRW-001 S03. That page's 1.90/.49/.05/.01/.00
callouts are local clearances, not a complete plate-to-input placement. No A-axis connector or
accepted A/B axial offset has been invented. The next assembly step can carry explicitly provisional
offsets, but must label those separately from source dimensions and retain editable placement.
No named version, downstream dependency, moving assembly or manufacturing result is accepted here.

Technical implementation: native coordinate-system connectors generated with
[Onshape opMateConnector](https://cad.onshape.com/FsDoc/library.html#opMateConnector-Context-Id-map).
