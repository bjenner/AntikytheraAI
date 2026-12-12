// part_id: e7
// name: E7 pin
// source_drawing_ids: DRW-004
// units: mm
// SPDX-License-Identifier: MIT
//
// Part E7: shouldered pin from the e group.
// Envelope only: two stacked cylinders; top round is not modeled.
//
// Local origin convention:
// - XY origin is the pin axis.
// - Z origin is the head face at z=0, stem growing in +Z.
//
// Source: DRW-004 S14 detail and S02 BOM.

module part_e7(head_d = 5.0, head_h = 1.6, stem_d = 3.0, stem_l = 3.2) {
    union() {
        cylinder(d = head_d, h = head_h, $fn = 96);
        translate([0, 0, head_h])
            cylinder(d = stem_d, h = stem_l, $fn = 96);
    }
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    part_e7();
}
