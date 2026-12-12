// part_id: e9
// name: E9 guard
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part E9: e1 gear guard disc.
// Envelope only: flat disc; thickness is an estimate because no callout was read.
// Estimated envelope values (not source dimensions): the 1.5 mm thickness is estimated; no thickness callout was read on the source sheet.
//
// Local origin convention:
// - XY origin is the rotation axis.
// - Z origin is the part midplane.
//
// Source: DRW-004 S16 detail and S02 BOM; OD 22.0 and bore 6.0 explicit.

module part_e9(outer_d = 22.0, bore_d = 6.0, thickness = 1.5) {
    difference() {
        cylinder(d = outer_d, h = thickness, center = true, $fn = 120);
        if (bore_d > 0) {
            cylinder(d = bore_d, h = thickness + 0.2, center = true, $fn = 64);
        }
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_e9();
}
