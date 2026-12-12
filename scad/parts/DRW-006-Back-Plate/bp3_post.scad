// part_id: bp3
// name: Back Plate Post
// source_drawing_ids: DRW-006
// units: mm
// SPDX-License-Identifier: MIT
//
// Part bp3: back plate post, 5 off on DRW-006 S02 and detailed on DRW-006 S07.
// Envelope only: a stepped rotational body of revolution.
//
// Read from DRW-006 S07 (ref/drawings/DRW-006-Back-Plate/Back_Plate_page07.png):
//   overall 29.0; D10.0 x 2.4 foot, D4.8 x 23.6 shaft, D4.0 x 3.0 neck.
//   The top plan view also calls out D4.5, D4.8 and a 2.0 slot.
//
// Not modelled, recorded instead of guessed:
// - The 2.0 slot in the neck end and the D4.5 circle around it.
// - The 1.0 groove/relief between neck and shaft.
// - The "min tool tip radius" note on the foot edge.
//
// Local origin convention:
// - The Z axis is the rotation axis.
// - Z origin is the foot face at z=0, growing in +Z: foot, then shaft, then neck.
//
// Source: DRW-006 S02 BOM (BOM-0094); dimensions from DRW-006 S07.

module part_bp3(
    foot_d = 10.0,
    foot_h = 2.4,
    shaft_d = 4.8,
    shaft_h = 23.6,
    neck_d = 4.0,
    neck_h = 3.0,
    $fn = 96
) {
    cylinder(d = foot_d, h = foot_h, $fn = $fn);
    translate([0, 0, foot_h])
        cylinder(d = shaft_d, h = shaft_h, $fn = $fn);
    translate([0, 0, foot_h + shaft_h])
        cylinder(d = neck_d, h = neck_h, $fn = $fn);
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_bp3();
}
