// part_id: e8
// name: E8 axle
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part E8: e1/e6 axle.
// Envelope only: stepped cylinder on an estimated 1 mm base flange; the 14.85/7.7/5.1 axial substack is unresolved.
// Estimated envelope values (not source dimensions): the 1.0 mm base flange, 16.0 mm column and 1.4 mm top splits are estimated; only overall 18.4 is from the source, and the 14.85/7.7/5.1 axial substack is unresolved.
//
// Local origin convention:
// - XY origin is the axle axis.
// - Z origin is the base face at z=0, growing in +Z.
//
// Source: DRW-004 S16 detail and S02 BOM; overall 18.4, flange D 10, column D 4.9, top D 5.9.

module part_e8(
    base_d = 10.0,
    base_h = 1.0,
    body_d = 4.9,
    body_h = 16.0,
    top_d = 5.9,
    top_h = 1.4
) {
    union() {
        cylinder(d = base_d, h = base_h, $fn = 120);
        translate([0, 0, base_h])
            cylinder(d = body_d, h = body_h, $fn = 96);
        translate([0, 0, base_h + body_h])
            cylinder(d = top_d, h = top_h, $fn = 96);
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_e8();
}
