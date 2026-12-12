// part_id: e5
// name: E5 gear
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part E5: thin 50T gear from the e group.
// Envelope only: plain disc with the source bore; tooth form is not modeled.
//
// Local origin convention:
// - XY origin is the gear rotation axis.
// - Z origin is the gear midplane.
//
// Source: DRW-004 S11 detail and S02 BOM; OD from R14.00, root D 25.62.

module part_e5(
    outer_d = 28.0,
    bore_d = 7.6,
    thickness = 1.6,
    teeth = 50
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
    part_e5();
}
