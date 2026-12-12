// part_id: k11
// name: K11 washer
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part K11: k2 axle washer.
// Envelope only: plain spool; the groove and 2.0 slot are not modeled.
// Estimated envelope values (not source dimensions): the 1.0 mm flange and 1.6 mm body splits are estimated; the source gives overall 2.6 only.
//
// Local origin convention:
// - XY origin is the washer axis.
// - Z origin is the base face at z=0, growing in +Z.
//
// Source: DRW-004 S18 detail and S02 BOM; overall 2.6.

module part_k11(
    flange_d = 8.0,
    flange_h = 1.0,
    body_d = 8.0,
    body_h = 1.6,
    bore_d = 4.9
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
    part_k11();
}
