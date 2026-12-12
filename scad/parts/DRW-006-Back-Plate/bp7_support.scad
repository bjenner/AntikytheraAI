// part_id: bp7
// name: Back Plate Support
// source_drawing_ids: DRW-006
// units: mm
// SPDX-License-Identifier: MIT
//
// Part bp7: back plate support, 5 off on DRW-006 S02 and detailed on DRW-006 S07.
// Envelope only: the plain bounding plate. The comb teeth are detail geometry
// and are deferred in the same way gear tooth form is deferred on the gears.
//
// Read from DRW-006 S07 (ref/drawings/DRW-006-Back-Plate/Back_Plate_page07.png):
//   overall 40.18 long x 15.0 high x 3.0 thick.
//   Comb pattern on one long edge: tooth 4.2, gap 3.0, pitch 7.2, R2 at the
//   slot ends. 6 x 4.2 + 5 x 3.0 = 40.2 ~ 40.18, i.e. six teeth; a 1.0 step is
//   also called out on the strip view.
//
// Not modelled, recorded instead of guessed:
// - The six comb teeth, their 3.0 gaps, the R2 slot-end fillets and the 1.0
//   step. Tooth count and pitch are captured here and in dimensions.csv.
//
// Local origin convention:
// - XY origin is the plate centre.
// - Z origin is the bottom face at z=0, growing in +Z.
//
// Source: DRW-006 S02 BOM (BOM-0098); dimensions from DRW-006 S07.

module part_bp7(
    length = 40.18,
    width = 15.0,
    thickness = 3.0,
    $fn = 96
) {
    translate([-length / 2, -width / 2, 0])
        cube([length, width, thickness]);
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_bp7();
}
