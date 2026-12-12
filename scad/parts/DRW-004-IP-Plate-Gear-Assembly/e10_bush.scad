// part_id: e10
// name: E10 bush bearing outer
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part E10: stepped bush bearing outer.
// Envelope only: stacked cylinders with a through bore; lobes and recesses are not modeled.
//
// Local origin convention:
// - XY origin is the bush axis.
// - Z origin is the flange face at z=0, growing in +Z.
//
// Source: DRW-004 S16 detail and S02 BOM.

module part_e10(
    flange_d = 12.0,
    flange_h = 1.1,
    body_d = 9.0,
    body_h = 3.6,
    upper_d = 7.5,
    upper_h = 1.6,
    bore_d = 6.0
) {
    difference() {
        union() {
            cylinder(d = flange_d, h = flange_h, $fn = 120);
            translate([0, 0, flange_h])
                cylinder(d = body_d, h = body_h, $fn = 96);
            translate([0, 0, flange_h + body_h])
                cylinder(d = upper_d, h = upper_h, $fn = 96);
        }
        translate([0, 0, -0.1])
            cylinder(d = bore_d, h = flange_h + body_h + upper_h + 0.2, $fn = 64);
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_e10();
}
