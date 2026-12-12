// part_id: bp5
// name: Back Plate Post Cap
// source_drawing_ids: DRW-006
// units: mm
// SPDX-License-Identifier: MIT
//
// Part bp5: back plate post cap, 6 off on DRW-006 S02 and detailed on
// DRW-006 S07. Envelope only: a round cap flattened to four sides, with a
// central bore and one small pin hole.
//
// Read from DRW-006 S07 (ref/drawings/DRW-006-Back-Plate/Back_Plate_page07.png):
//   D12 circumscribed body flattened to 10 across flats (i.e. a D12 disc with
//   four flats), D5.0 central bore, small pin hole offset 3.5 in X.
//   Section view shows a 3.0 overall thickness and a 2.0 step/counterbore.
//
// Inferred, flagged rather than presented as read:
// - The small pin hole diameter (1.5) and its Y offset (2.5) are not called out
//   on the bp5 view; they are taken from the adjacent bp6/ cp8 D1.5 pin and the
//   neighbouring 2.5 callout. Re-measure before this envelope is treated final.
//
// Not modelled, recorded instead of guessed:
// - The 2.0 deep step/counterbore on the pin hole and the corner chamfers.
//
// Local origin convention:
// - XY origin is the bore axis (also the body centre).
// - Z origin is the bottom face at z=0, growing in +Z.
//
// Source: DRW-006 S02 BOM (BOM-0096); dimensions from DRW-006 S07.

module part_bp5(
    body_d = 12.0,
    across_flats = 10.0,
    thickness = 3.0,
    bore_d = 5.0,
    pin_d = 1.5,
    pin_x = 3.5,
    pin_y = 2.5,
    $fn = 96
) {
    difference() {
        // D12 disc intersected with a 10 x 10 square: four flats, D12 corners.
        intersection() {
            cylinder(d = body_d, h = thickness, $fn = $fn);
            translate([-across_flats / 2, -across_flats / 2, -0.1])
                cube([across_flats, across_flats, thickness + 0.2]);
        }

        translate([0, 0, -0.1])
            cylinder(d = bore_d, h = thickness + 0.2, $fn = $fn);
        translate([pin_x, pin_y, -0.1])
            cylinder(d = pin_d, h = thickness + 0.2, $fn = 32);
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_bp5();
}
