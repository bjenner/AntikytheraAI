// part_id: k3
// name: K3 pin
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part K3: k1 drive pin.
// Envelope only: plain cylinder.
//
// Local origin convention:
// - XY origin is the pin axis.
// - Z origin is the base face at z=0, growing in +Z.
//
// Source: DRW-004 S18 detail and S02 BOM; D 1.5, L 4.0.

module part_k3(diameter = 1.5, length = 4.0) {
    // Plain cylinder envelope; the source lists only this single diameter.
    cylinder(d = diameter, h = length, $fn = 96);
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_k3();
}
