// part_id: bp2
// name: Back Plate Inner
// source_drawing_ids: DRW-006
// units: mm
// SPDX-License-Identifier: MIT
//
// Part bp2: the inner back plate, 1 off on DRW-006 S02 and detailed on
// DRW-006 S06. It shares the S03 hole alignment with bp1 and carries the dense
// axle/bearing hole pattern.
// Envelope only: a plain rectangular plate with the six D5.0 mounting holes.
//
// Read from DRW-006 S06 (ref/drawings/DRW-006-Back-Plate/Back_Plate_page06.png):
//   plate 318.3 x 184.0 x 2.0 thick; D5.0 mounting holes inset 7.5 from the
//   plate edges, at the four corners and on the top/bottom long edges.
// Common hole alignment from S03: 318.31 x 184.0.
//
// Not modelled, recorded instead of guessed:
// - The dense axle/bearing hole pattern (D1.0 to D5.0 callouts scattered across
//   the plate) and the "press fit 6 x 1 mm cp-8 pin and crush to 1.5 mm
//   diameter" note. Only the six mounting holes are cut in this envelope.
//
// Local origin convention:
// - XY origin is the plate centre.
// - Z origin is the bottom face at z=0, growing in +Z.
//
// Source: DRW-006 S02 BOM (BOM-0093), S03 common hole alignment, S06 bp2 detail.

module part_bp2(
    plate_w = 318.3,
    plate_d = 184.0,
    plate_th = 2.0,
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
    part_bp2();
}
