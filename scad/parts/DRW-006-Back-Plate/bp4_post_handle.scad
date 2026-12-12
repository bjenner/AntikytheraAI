// part_id: bp4
// name: Back Plate Post Handle
// source_drawing_ids: DRW-006
// units: mm
// SPDX-License-Identifier: MIT
//
// Part bp4: back plate post handle, 1 off on DRW-006 S02 and detailed on
// DRW-006 S07. Envelope only: a stepped rotational body of revolution.
//
// Read from DRW-006 S07 (ref/drawings/DRW-006-Back-Plate/Back_Plate_page07.png):
//   overall 36.3; D10.0 x 2.1 head, D4.8 shaft, D3.7 x 2.0 bottom spigot.
//   The top plan view calls out D10, D4.8 and a 3.0 slot.
//
// Not modelled, recorded instead of guessed:
// - The 3.0 slot in the head and the rounded head profile.
// - The 1.0 groove above the bottom spigot and its R5 fillet.
//
// Local origin convention:
// - The Z axis is the rotation axis.
// - Z origin is the bottom spigot face at z=0, growing in +Z: spigot, shaft,
//   head. The shaft length is the remainder after the head and spigot.
//
// Source: DRW-006 S02 BOM (BOM-0095); dimensions from DRW-006 S07.

module part_bp4(
    spigot_d = 3.7,
    spigot_h = 2.0,
    shaft_d = 4.8,
    shaft_h = 32.2,
    head_d = 10.0,
    head_h = 2.1,
    $fn = 96
) {
    cylinder(d = spigot_d, h = spigot_h, $fn = $fn);
    translate([0, 0, spigot_h])
        cylinder(d = shaft_d, h = shaft_h, $fn = $fn);
    translate([0, 0, spigot_h + shaft_h])
        cylinder(d = head_d, h = head_h, $fn = $fn);
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_bp4();
}
