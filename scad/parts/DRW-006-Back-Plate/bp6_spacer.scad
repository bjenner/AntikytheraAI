// part_id: bp6
// name: Back Plate Spacer
// source_drawing_ids: DRW-004, DRW-006, DRW-007
// units: mm
// SPDX-License-Identifier: MIT
//
// Part BP6: back plate spacer, 6 off on DRW-006 S02 and detailed on DRW-006 S07.
// Envelope only: a rectangular block with a centred through bore and one blind
// locating hole in the top face.
//
// Read from DRW-006 S07 (ref/drawings/DRW-006-Back-Plate/Back_Plate_page07.png):
//   plan 10 x 8, height 15.0, through bore D5.0, blind hole D1.5 x 2.0 deep,
//   blind hole offset 3.5 in X and 2.5 in Y from the bore axis.
//
// Not modelled, recorded instead of guessed:
// - R6 is called out at one corner of the plan view, but the drawn profile shows
//   small chamfers at three corners. The envelope keeps sharp corners.
// - The D1.5 hole is drawn with a second, larger concentric outline in the plan
//   view (possible spot face or chamfer). Only the D1.5 hole is modelled.
//
// Local origin convention:
// - XY origin is the through-bore axis, which is also the block centre.
// - Z origin is the bottom face at z=0, growing in +Z; the blind hole is in the
//   top face at z=15.
//
// Source: DRW-004 S02 BOM (BOM-0090), DRW-006 S02 (BOM-0097), DRW-007 S02
// (BOM-0111); dimensions from DRW-006 S07.

module part_bp6(
    width = 10.0,
    depth = 8.0,
    height = 15.0,
    bore_d = 5.0,
    pin_d = 1.5,
    pin_depth = 2.0,
    pin_x = 3.5,
    pin_y = 2.5
) {
    difference() {
        translate([-width / 2, -depth / 2, 0])
            cube([width, depth, height]);
        translate([0, 0, -0.1])
            cylinder(d = bore_d, h = height + 0.2, $fn = 96);
        translate([pin_x, pin_y, height - pin_depth])
            cylinder(d = pin_d, h = pin_depth + 0.1, $fn = 32);
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_bp6();
}
