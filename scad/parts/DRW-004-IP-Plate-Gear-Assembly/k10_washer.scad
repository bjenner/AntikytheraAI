// part_id: k10
// name: K10 washer
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part K10: k2 gear bottom washer.
// Envelope only: thin shim washer.
//
// Local origin convention:
// - XY origin is the rotation axis.
// - Z origin is the part midplane.
//
// Source: DRW-004 S18 detail and S02 BOM; thickness printed .1.

module part_k10(outer_d = 8.0, bore_d = 5.0, thickness = 0.1) {
    difference() {
        cylinder(d = outer_d, h = thickness, center = true, $fn = 120);
        if (bore_d > 0) {
            cylinder(d = bore_d, h = thickness + 0.2, center = true, $fn = 64);
        }
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_k10();
}
