// part_id: l2
// name: L2 gear
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part L2: 53T gear from the l group.
// Envelope only: plain disc with the source bore; tooth form is not modeled.
//
// Local origin convention:
// - XY origin is the gear rotation axis.
// - Z origin is the gear midplane.
//
// Source: DRW-004 S19 detail and S02 BOM; bore not transcribed, so the disc is solid.

module part_l2(
    outer_d = 27.5,
    bore_d = 0.0,
    thickness = 2.0,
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
    part_l2();
}
