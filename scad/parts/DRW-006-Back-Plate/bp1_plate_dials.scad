// part_id: bp1
// name: Back Plate Dials
// source_drawing_ids: DRW-006
// units: mm
// SPDX-License-Identifier: MIT
//
// Part bp1: the outer back-plate dial plate, 1 off on DRW-006 S02 and detailed
// on DRW-006 S03/S04, with the engraved dial faces shown on S04/S05.
// Envelope only: a plain rectangular plate with the six D5.0 mounting holes.
//
// Read from DRW-006 S04 (ref/drawings/DRW-006-Back-Plate/Back_Plate_page04.png):
//   plate 318.3 x 184.0 x 1.60 thick; D5.0 mounting holes inset 7.5 from the
//   plate edges, at the four corners and on the top/bottom long edges.
// Common hole alignment from S03: 318.31 x 184.0.
//
// Not modelled, recorded instead of guessed:
// - The two engraved dial faces and their text rings.
// - The spiral grooves recorded on S05 (depth 1.0, width 3.6, R40.2 to R73.8,
//   centres +/-72.8).
// - All axle and bearing holes and the R1.3 details: S03 plots them as a
//   common-alignment study, but they are not individually transcribed here.
//
// Local origin convention:
// - XY origin is the plate centre.
// - Z origin is the bottom face at z=0, growing in +Z.
//
// Source: DRW-006 S02 BOM (BOM-0092), S03 common hole alignment, S04 bp1 detail.

module part_bp1(
    plate_w = 318.3,
    plate_d = 184.0,
    plate_th = 1.60,
    hole_d = 5.0,
    hole_inset = 7.5,
    $fn = 96
) {
    hole_x = plate_w / 2 - hole_inset;
    hole_y = plate_d / 2 - hole_inset;

    difference() {
        translate([-plate_w / 2, -plate_d / 2, 0])
            cube([plate_w, plate_d, plate_th]);

        // Four corner holes plus the top/bottom mid-edge holes.
        for (hx = [-hole_x, 0, hole_x]) {
            for (hy = [-hole_y, hole_y]) {
                translate([hx, hy, -0.1])
                    cylinder(d = hole_d, h = plate_th + 0.2, $fn = 48);
            }
        }
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_bp1();
}
