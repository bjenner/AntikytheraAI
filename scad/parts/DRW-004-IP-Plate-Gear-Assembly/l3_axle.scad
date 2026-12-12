// part_id: l3
// name: L3 axle
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part L3: l1/l2 axle.
// Envelope only: plain cylinder; no internal feature is modeled.
//
// Local origin convention:
// - XY origin is the axle axis.
// - Z origin is the base face at z=0, growing in +Z.
//
// Source: DRW-004 S19 detail and S02 BOM; D 4.4, L 9.3.

module part_l3(diameter = 4.4, length = 9.3) {
    // Plain cylinder envelope; the source lists only this single diameter.
    cylinder(d = diameter, h = length, $fn = 96);
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_l3();
}
