# E2-to-E10 inferred fixed-attachment study

Date: 2026-12-08
Status: Separate check-only static interpretation, observed in native UI.

[Open study](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/5f71b93ef3f532548a522003)

Title: `CHK - E2 E10 inferred fixed attachment - B - PROVISIONAL`

## Implementation

Duplicated the existing six-part allocation B assembly tab in Main, retaining its six owning-part instances and11 mate features. No part studio or owner geometry was duplicated or edited. Original allocation study `e5d7310a7ac670d0390cb3cf`, immutable B version `d1488879a78dab0a1114b2f1`, original E3/E10 baseline and original stack study were preserved.

In the new copy, inspected existing Fastened3: it directly connects Mate connector2 of E10 to Mate connector5 of E2, with offsets X0/Y0/Z-0.3 mm, rotation0deg. It already eliminates relative motion between E2 and E10. Renamed only this copied mate to `CHECK ONLY - E2 to E10 fixed - INFERRED riveting intent`. No extra constraint was needed or added. This explicitly assigns the copied fixed relationship the inferred physical attachment intent; the original B mate remains a diagnostic placement with its original name.

Saved a native assembly Description identifying the manual189-190 photo and S02/S11/S16 inference, the unchanged offsets, preservation scope and unresolved retention details. No rivet, hole, head, peened feature or preload was invented.

## Configuration and validation

Read-only inspection in the new copy confirmed:

| Constraint | Saved value |
| --- | --- |
| Hub/E10 seat relative to E3 |2.4 mm, Fastened |
| E11 Fastened1 |X/Y0, Z+0.1 mm, rotation0 |
| E12 Fastened2 |X/Y0, Z-1.65 mm, rotation0 |
| E2/E10 inferred fixed attachment |X/Y0, Z-0.3 mm, rotation0 |

E3 remains fixed as the diagnostic reference; other copied study mates remain static location constraints, not newly accepted physical attachments. Six instances and11 mate features observed after editing, with the inferred mate listed in the tree. Native interference detection explicitly included E3/E10/E11/E12/E2/E5: **No interferences**. This check concerns the copied static pose, not motion or retention strength. No new direct face-distance measurements were made; unchanged geometry and mate values retain B's previously measured pose.

No owner geometry or suppression changes were made. E3's constrained diameter9.10 bore and E2's provisional diameter12 x0.8 recess retained. E10 lower lobe owner feature's Unsuppress menu explicitly verified at finish, confirming suppression. Returned to new study; all six instance visibility states inherited from B, with no visibility mutations in this increment.

## Interpretation limits

The inferred target of the manual E2 riveting instruction is E10, not E8 (E1/E6 axle). This interpretation is strongly supported by the short hollow flanged bush photographs, nested bearing description and matching drawing interfaces, but remains an inferred correction rather than an author-confirmed erratum.

This study represents a qualitative fixed attachment only. Rivet construction and dimensions, E2's source-correct recess depth/side and retained axial seat, E11 attachment, E5 holding capacity, E12's actual location/end play and physical running fit remain unresolved. Lower E10 lobes remain suppressed, so the saved study does not claim their active engagement. No E8 or E1 instance was added, and no E2-to-E8 rigid bond is modeled.

No baseline promotion, new accepted seat, named successor version or Git commit. The existing allocation B checkpoint remains unchanged. Future attachment-detail geometry or retention decisions require separately scoped modeling and affected checks.
