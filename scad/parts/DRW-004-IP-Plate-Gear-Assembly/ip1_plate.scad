// part_id: ip1
// name: IP1 internal mounting plate
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part IP1: internal mounting plate.
// Envelope only: plain plate; the axle holes and outlines are not modeled.
//
// Local origin convention:
// - XY origin is the plate centre.
// - Z origin is the bottom face at z=0.
//
// Source: DRW-004 S08 detail and S02 BOM; W 318, H 184, thickness 2.0.

module part_ip1(width = 318.0, depth = 184.0, thickness = 2.0) {
    translate([-width / 2, -depth / 2, 0])
        cube([width, depth, thickness]);
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_ip1();
}
