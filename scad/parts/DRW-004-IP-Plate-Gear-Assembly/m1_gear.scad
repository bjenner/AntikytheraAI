// part_id: m1
// name: M1 gear
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part M1: 96T gear from the m group.
// Envelope only: plain disc with the source bore; tooth form is not modeled.
//
// Local origin convention:
// - XY origin is the gear rotation axis.
// - Z origin is the gear midplane.
//
// Source: DRW-004 S20 detail and S02 BOM; bore not transcribed, so the disc is solid.

module part_m1(
    outer_d = 49.0,
    bore_d = 0.0,
    thickness = 1.0,
    teeth = 96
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
    part_m1();
}
