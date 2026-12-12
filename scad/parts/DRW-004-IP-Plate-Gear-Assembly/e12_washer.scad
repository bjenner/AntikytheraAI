// part_id: e12
// name: E12 washer
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part E12: e5 gear washer.
// Envelope only: thin flat washer.
//
// Local origin convention:
// - XY origin is the rotation axis.
// - Z origin is the part midplane.
//
// Source: DRW-004 S16 detail and S02 BOM.

module part_e12(outer_d = 20.0, bore_d = 9.0, thickness = 0.5) {
    difference() {
        cylinder(d = outer_d, h = thickness, center = true, $fn = 120);
        if (bore_d > 0) {
            cylinder(d = bore_d, h = thickness + 0.2, center = true, $fn = 64);
        }
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_e12();
}
