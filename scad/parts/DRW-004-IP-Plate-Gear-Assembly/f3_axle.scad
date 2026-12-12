// part_id: f3
// name: F3 axle
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part F3: short axle through f1 and f2.
// Envelope only: stepped cylinder with estimated section splits; the 14.8 datum is unresolved.
// Estimated envelope values (not source dimensions): the 2.0 mm flange and 1.5 mm pilot splits are estimated to reach the 18.3 overall; the 14.8 axial datum is unresolved.
//
// Local origin convention:
// - XY origin is the axle axis.
// - Z origin is the flange face at z=0, growing in +Z.
//
// Source: DRW-004 S17 detail and S02 BOM; flange D 10, body D 4.0, pilot D 2.9, overall 18.3.

module part_f3(
    base_d = 10.0,
    base_h = 2.0,
    body_d = 4.0,
    body_h = 14.8,
    top_d = 2.9,
    top_h = 1.5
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
    part_f3();
}
