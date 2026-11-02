# Guided Onshape pilot

## 1. Create and compile the experimental feature

Create a document named `AntikytheraAI - Input mesh pilot`. Add a Feature Studio named `Source profile blank v0.1` and paste the entire `onshape/features/source_profile_blank.fs` file, including its pinned header/import. Compile and record diagnostics. If the pinned library is unavailable, update both version declarations together using the new Feature Studio template; record that change in Git. No local Python check proves this compilation succeeded.

Add the custom feature to a Part Studio named `A1 - experimental blank`. Enter the A1 JSON parameters; root/middle/shoulder/tip correspond to the four radius and half-width controls. The phase is an angle; half-width compensation is a numeric number of degrees. Nominal radial and width compensation are zero. The body extends from Z=0 to thickness along +Z; no bores or hubs are included. The profile uses mathematical circular repetition of line segments, not an involute or an Onshape body-pattern feature. Root intervals are straight chords.

Create `B0 - experimental blank` and enter its JSON parameters. B0 is a generator stress case, not A1's mating partner. Expect 56 and 20 repeated teeth respectively for these experimental inputs. Compare bounding radius, thickness, and a section to the JSON, then separately compare against the source register. Mark compilation success separately from source verification.

Exercise invalid inputs: root radius above tip, negative compensated radius, and compensated tooth width at or above half pitch must fail with an actionable error. Change tooth count and phase to verify regeneration and repetition. Keep each gear as one solid.

## 2. Resolve the actual source geometry

A1-B1 is a perpendicular-axis input mesh. Independently confirm both tooth counts, axial tooth sections, and gear placement before proceeding. The four A1 radii and 78-degree detail cannot be accepted as a generic tapered disc. B0's two face profiles also require independent reconstruction. Add native axial shaping features or extend the generator only after these sections are defined. Leave holes and keys as native sketch/extrude-remove features with drawing evidence.

Record resolved station angles, face sections, axle references, and source sheets in the source register, then update the experimental presets and remove their unresolved status only with evidence. Until then, do not export the blank as a manufacturing-ready source part.

## 3. Assemble the A1-B1 pilot

After source reconciliation, create native B1 rim geometry and a minimal non-production test fixture. Fixture dimensions derive from the resolved perpendicular axes and source engagement; fixture hardware is a test aid, not an invented historical part. Keep the two metal shafts supported against radial play and axial movement. Add an origin/axis mate connector and explicit axial datum to each gear.

Fix the fixture, add Revolute mates for each gear, then a Gear Relation with tooth counts from the resolved schedule. Verify direction visually at the contact point; do not assume parallel-axis rotation conventions. Hand-mark a tooth for phase alignment. A Gear Relation constrains movement but does not calculate tooth contact or prove the mesh is possible.

Inspect interference and clearance through the complete repeat cycle. For a fixed tooth-count ratio N1:N2, rotate input through N2/gcd(N1,N2) full turns to repeat the marked-tooth configuration. Sample both tooth engagement and intermediate phases, inspect axial sections, and record minimum observed clearance and limitations of sampling. Inspect contact on the correct faces. Record output direction, turns, clearance, and any interference. Do not mark the CAD gate passed solely because animation runs.

## 4. Calibrate and print

Create configurations `Nominal` and `Print`; explicitly configure compensation fields. Nominal remains zero. Print starts at zero and changes only from measured tests. Radial compensation offsets every station; width compensation adjusts each half-angle. Neither represents true normal flank offset or a universal backlash specification. Bore compensation is a separate native dimension.

Before gears, print fit coupons around the measured metal-shaft diameter using bore diametral allowances 0.00, +0.05, +0.10, +0.15 and +0.20 mm. These are trial values, not specified final fits. Record actual dimensions and select a free-running fit without unacceptable radial play. Record printer, nozzle, material, layer height, orientation, slicer version, and settings. Choose orientation using the resolved axial geometry; do not presume the perpendicular mesh prints like a flat spur gear.

Export accepted CAD as STEP and printing parts as STL in millimeters. Verify exported mesh size, closedness, and visible small teeth in the slicer. Print one pair and fixture, not the entire mechanism. Assemble on metal shafts and test slowly in both directions across a full repeat cycle. Record turns and inspect wear, shaft slip, binding, skipped teeth, and backlash. Pass requires repeatable free motion in both directions and the expected ratio without binding or skipping; record measured play rather than inventing a universal tolerance.

If source-size FDM fails, record the exact failure and measured evidence. Discuss a finer nozzle, different process, or uniform enlargement before changing the accepted nominal design. No later assembly migration until both CAD and physical gates pass.

## 5. Record the checkpoint

Fill `onshape/qa/pilot_results.csv`, replace pending links in `ref/meta/onshape_parts.csv` for modeled parts, create a named Onshape version, and save version-specific exports. Retain failed test records. Never mark physical tests passed based on screenshots. Ask for a Git commit only if one is wanted; current instructions authorize no automatic commit.
