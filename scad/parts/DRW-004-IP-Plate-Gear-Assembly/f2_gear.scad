// part_id: f2
// name: F2 gear
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part F2: 30T gear from the f group.
// Envelope only: plain disc with the source bore; tooth form is not modeled.
//
// Local origin convention:
// - XY origin is the gear rotation axis.
// - Z origin is the gear midplane.
//
// Source: DRW-004 S17 detail and S02 BOM.

module part_f2(
    outer_d = 16.2,
    bore_d = 4.0,
    thickness = 1.6,
    teeth = 30
) {
    // Plain disc; tooth form and pitch geometry are not modeled at envelope stage.
    difference() {
        cylinder(d = outer_d, h = thickness, center = true, $fn = 160);
        if (bore_d > 0) {
            cylinder(d = bore_d, h = thickness + 0.2, center = true, $fn = 64);
        }
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_f2();
}
