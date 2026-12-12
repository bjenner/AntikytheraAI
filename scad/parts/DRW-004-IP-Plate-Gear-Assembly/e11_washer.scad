// part_id: e11
// name: E11 guard
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part E11: e2 gear b3 guard disc.
// Envelope only: thin flat disc; lobes and cut-outs are not modeled.
//
// Local origin convention:
// - XY origin is the rotation axis.
// - Z origin is the part midplane.
//
// Source: DRW-004 S16 detail and S02 BOM.

module part_e11(outer_d = 22.0, bore_d = 9.0, thickness = 0.4) {
    difference() {
        cylinder(d = outer_d, h = thickness, center = true, $fn = 120);
        if (bore_d > 0) {
            cylinder(d = bore_d, h = thickness + 0.2, center = true, $fn = 64);
        }
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_e11();
}
