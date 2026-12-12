// part_id: bp8
// name: Back Plate Support Short
// source_drawing_ids: DRW-006
// units: mm
// SPDX-License-Identifier: MIT
//
// Part bp8: back plate support, short, 3 off on DRW-006 S02 and detailed on
// DRW-006 S07. Envelope only: the plain bounding plate. The comb teeth are
// detail geometry and are deferred in the same way gear tooth form is deferred.
//
// Read from DRW-006 S07 (ref/drawings/DRW-006-Back-Plate/Back_Plate_page07.png):
//   overall 33.0 long x 15.0 high, R2 slot ends.
//   Comb pattern on one long edge: 5 x 4.2 teeth + 4 x 3.0 gaps = 33.0, on the
//   same 7.2 pitch as bp7. The 3.0 thickness is taken from the shared support
//   family (bp7 calls it out explicitly; bp8 does not repeat it).
//
// Not modelled, recorded instead of guessed:
// - The five comb teeth, their 3.0 gaps and the R2 slot-end fillets.
//
// Local origin convention:
// - XY origin is the plate centre.
// - Z origin is the bottom face at z=0, growing in +Z.
//
// Source: DRW-006 S02 BOM (BOM-0099); dimensions from DRW-006 S07.

module part_bp8(
    length = 33.0,
    width = 15.0,
    thickness = 3.0,
    $fn = 96
) {
    translate([-length / 2, -width / 2, 0])
        cube([length, width, thickness]);
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_bp8();
}
