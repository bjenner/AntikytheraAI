// part_id: k8
// name: K8 washer
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part K8: k1 gear bottom washer.
// Envelope only: flat washer.
//
// Local origin convention:
// - XY origin is the rotation axis.
// - Z origin is the part midplane.
//
// Source: DRW-004 S18 detail and S02 BOM.

module part_k8(outer_d = 12.0, bore_d = 6.0, thickness = 1.5) {
    difference() {
        cylinder(d = outer_d, h = thickness, center = true, $fn = 120);
        if (bore_d > 0) {
            cylinder(d = bore_d, h = thickness + 0.2, center = true, $fn = 64);
        }
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_k8();
}
