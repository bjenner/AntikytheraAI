// DRW-006 envelope inventory sheet (bp1 to bp8).
// Synthetic QA sheet: it is not a source drawing page.
// Source: ref/drawings/DRW-006-Back-Plate/Back_Plate_page03..07.png
// SPDX-License-Identifier: MIT

use <../DRW-004-IP-Plate-Gear-Assembly/drw004_sheet_common.scad>

use <../../parts/DRW-006-Back-Plate/bp1_plate_dials.scad>
use <../../parts/DRW-006-Back-Plate/bp2_plate_inner.scad>
use <../../parts/DRW-006-Back-Plate/bp3_post.scad>
use <../../parts/DRW-006-Back-Plate/bp4_post_handle.scad>
use <../../parts/DRW-006-Back-Plate/bp5_post_cap.scad>
use <../../parts/DRW-006-Back-Plate/bp6_spacer.scad>
use <../../parts/DRW-006-Back-Plate/bp7_support.scad>
use <../../parts/DRW-006-Back-Plate/bp8_support_short.scad>

BRONZE = [0.62, 0.42, 0.24];

module part_id_label(cx, cy, pid, sz = 3.0) {
    color("black") translate([cx - len(pid) * sz * 0.5, cy, 0.2])
        linear_extrude(height = 0.12) label(pid, sz = sz, bold = true);
}

module note(s, sz = 2.7) {
    color("black") linear_extrude(height = 0.12) label(s, sz = sz);
}

module iso_part(cx, cy, pid, label_dy = -26) {
    color(BRONZE) translate([cx, cy, 4]) rotate([64, 0, 20]) children();
    part_id_label(cx, cy + label_dy, pid);
}

module flat_part(cx, cy, s, pid, label_dy = -14) {
    color(BRONZE) translate([cx, cy, 0]) scale([s, s, s]) children();
    part_id_label(cx, cy + label_dy, pid);
}

module drw006_envelope_inventory() {
    W = 420;
    H = 297;
    th = 0.12;

    sheet_border(W, H, 8, th);
    sheet_title_block("DRW-006", "back plate envelope parts", "QA", 1,
                      "8.0", scale_txt = "1:1 / 1:10", th = th);

    translate([12, 287, 0.2])
        note("Envelope only: plain plates and stepped bodies. Dial graphics, axle holes, comb teeth, slots and grooves are deferred.");
    translate([12, 281, 0.2])
        note("bp1/bp2 at 1:10, all other parts at 1:1. Inferred values are flagged in each part header and in dimensions.csv.");
    translate([12, 266, 0.2]) note("bp1 and bp2 at 1:10");

    flat_part(110, 250, 0.1, "bp1", -14) part_bp1();
    flat_part(300, 250, 0.1, "bp2", -14) part_bp2();

    translate([12, 196, 0.2]) note("bp3 to bp8 at 1:1");

    iso_part(50, 165, "bp3", -26) part_bp3();
    iso_part(120, 160, "bp4", -30) part_bp4();
    iso_part(190, 172, "bp5", -20) part_bp5();
    iso_part(255, 168, "bp6", -24) part_bp6();

    iso_part(100, 80, "bp7", -24) part_bp7();
    iso_part(230, 80, "bp8", -24) part_bp8();

    translate([300, 66, 0.2]) note("bp5 pin hole D1.5 at +3.5/+2.5", 2.5);
    translate([300, 60, 0.2]) note("is inferred (see header)", 2.5);
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    drw006_envelope_inventory();
}
