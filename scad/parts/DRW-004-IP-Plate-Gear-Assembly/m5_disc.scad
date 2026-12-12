// part_id: m5
// name: M5 disc
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part M5: m group thin disc.
// Envelope only: solid thin disc; bore not transcribed.
//
// Local origin convention:
// - XY origin is the rotation axis.
// - Z origin is the part midplane.
//
// Source: DRW-004 S20 detail and S02 BOM.

module part_m5(outer_d = 16.0, bore_d = 0.0, thickness = 0.5) {
    difference() {
        cylinder(d = outer_d, h = thickness, center = true, $fn = 120);
        if (bore_d > 0) {
            cylinder(d = bore_d, h = thickness + 0.2, center = true, $fn = 64);
        }
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_m5();
}
