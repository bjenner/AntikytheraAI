// part_id: k7
// name: K7 axle
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part K7: k1/k2 axle.
// Envelope only: stepped cylinder with an estimated flange split and a simple top slot.
// Estimated envelope values (not source dimensions): the 2.0 mm flange split, and the resulting 6.8 mm body length, are estimated; the source gives overall 8.8 only.
//
// Local origin convention:
// - XY origin is the axle axis.
// - Z origin is the flange face at z=0, growing in +Z.
//
// Source: DRW-004 S18 detail and S02 BOM; overall 8.8.

module part_k7(
    flange_d = 6.0,
    flange_h = 2.0,
    body_d = 4.0,
    body_h = 6.8,
    slot_w = 2.0,
    slot_depth = 3.0
) {
    difference() {
        union() {
            cylinder(d = flange_d, h = flange_h, $fn = 120);
            translate([0, 0, flange_h])
                cylinder(d = body_d, h = body_h, $fn = 96);
        }
        translate([-slot_w / 2, -body_d, flange_h + body_h - slot_depth])
            cube([slot_w, body_d * 2, slot_depth + 0.2]);
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_k7();
}
