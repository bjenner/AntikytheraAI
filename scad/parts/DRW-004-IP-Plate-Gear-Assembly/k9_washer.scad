// part_id: k9
// name: K9 washer
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part K9: k1 gear top washer.
// Envelope only: top-hat washer.
//
// Local origin convention:
// - XY origin is the washer axis.
// - Z origin is the flange face at z=0, growing in +Z.
//
// Source: DRW-004 S18 detail and S02 BOM; overall 3.05 = 1.25 + 1.8.

module part_k9(
    flange_d = 11.0,
    flange_h = 1.25,
    body_d = 7.48,
    body_h = 1.8,
    bore_d = 6.0
) {
    difference() {
        union() {
            cylinder(d = flange_d, h = flange_h, $fn = 120);
            translate([0, 0, flange_h])
                cylinder(d = body_d, h = body_h, $fn = 96);
        }
        translate([0, 0, -0.1])
            cylinder(d = bore_d, h = flange_h + body_h + 0.2, $fn = 64);
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_k9();
}
