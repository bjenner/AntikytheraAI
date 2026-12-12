// part_id: f1
// name: F1 gear
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part F1: 53T gear from the f group.
// Envelope only: plain disc with the source bore; tooth form is not modeled.
//
// Local origin convention:
// - XY origin is the gear rotation axis.
// - Z origin is the gear midplane.
//
// Source: DRW-004 S17 detail and S02 BOM; the separate sheet-metal cut template (R14.51) is not modeled as gear geometry.

module part_f1(
    outer_d = 28.02,
    bore_d = 4.0,
    thickness = 1.6,
    teeth = 53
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
    part_f1();
}
