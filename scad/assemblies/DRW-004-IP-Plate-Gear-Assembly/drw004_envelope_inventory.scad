// DRW-004 envelope inventory sheet (e5 to e13, f1 to f3, k1 to k11,
// l1 to l6, m1 to m6, ip1) plus bp6, the one sheet-2 part detailed elsewhere.
// Synthetic QA sheet: it is not a source drawing page.
// Source: ref/drawings/DRW-004-IP-Plate-Gear-Assembly/ip.pdf sheets 11-20;
// bp6 from ref/drawings/DRW-006-Back-Plate/Back_Plate_page07.png
// SPDX-License-Identifier: MIT

use <./drw004_sheet_common.scad>

use <../../parts/DRW-004-IP-Plate-Gear-Assembly/e5_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/e6_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/e7_pin.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/e8_axle.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/e9_guard.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/e10_bush.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/e11_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/e12_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/e13_washer.scad>

use <../../parts/DRW-004-IP-Plate-Gear-Assembly/f1_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/f2_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/f3_axle.scad>

use <../../parts/DRW-004-IP-Plate-Gear-Assembly/k1_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/k2_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/k3_pin.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/k7_axle.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/k8_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/k9_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/k10_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/k11_washer.scad>

use <../../parts/DRW-004-IP-Plate-Gear-Assembly/l1_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/l2_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/l3_axle.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/l4_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/l5_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/l6_disc.scad>

use <../../parts/DRW-004-IP-Plate-Gear-Assembly/m1_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/m2_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/m3_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/m4_disc.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/m5_disc.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/m6_disc.scad>

use <../../parts/DRW-004-IP-Plate-Gear-Assembly/ip1_plate.scad>
use <../../parts/DRW-006-Back-Plate/bp6_spacer.scad>

BRONZE = [0.62, 0.42, 0.24];

module part_id_label(cx, cy, pid, sz = 3.0) {
    color("black") translate([cx - len(pid) * sz * 0.5, cy, 0.2])
        linear_extrude(height = 0.12) label(pid, sz = sz, bold = true);
}

module envelope_part(cx, cy, pid) {
    color(BRONZE) translate([cx, cy, 3])
        rotate([64, 0, 20]) children();
    part_id_label(cx, cy - 20, pid);
}

module group_heading(s) {
    color("black") linear_extrude(height = 0.12) label(s, sz = 3.2, bold = true);
}

module note(s, sz = 2.7) {
    color("black") linear_extrude(height = 0.12) label(s, sz = sz);
}

module drw004_envelope_inventory() {
    W = 420;
    H = 297;
    th = 0.12;

    sheet_border(W, H, 8, th);
    sheet_title_block("DRW-004", "envelope parts, not a source sheet", "QA", 1,
                      "8.1", scale_txt = "1:1", th = th);

    translate([12, 287, 0.2]) note("Envelope geometry only: no tooth form, slots, keyways, guard lobes, pin holes or unread bores.");
    translate([12, 281, 0.2]) note("Estimated values, flagged in each part header: e8 axial split, f3 axial split, e9 thickness, k7 flange split, k11 axial split.");

    // ---- e group ----
    translate([12, 270, 0.2]) group_heading("e5 to e13");
    envelope_part(30, 250, "e5") part_e5();
    envelope_part(72, 250, "e6") part_e6();
    envelope_part(114, 250, "e7") part_e7();
    envelope_part(156, 250, "e8") part_e8();
    envelope_part(198, 250, "e9") part_e9();
    envelope_part(240, 250, "e10") part_e10();
    envelope_part(282, 250, "e11") part_e11();
    envelope_part(324, 250, "e12") part_e12();
    envelope_part(366, 250, "e13") part_e13();

    // ---- f group ----
    translate([12, 220, 0.2]) group_heading("f1 to f3");
    envelope_part(30, 200, "f1") part_f1();
    envelope_part(90, 200, "f2") part_f2();
    envelope_part(150, 200, "f3") part_f3();

    // ---- k group ----
    translate([12, 172, 0.2]) group_heading("k1 to k11");
    envelope_part(30, 152, "k1") part_k1();
    envelope_part(72, 152, "k2") part_k2();
    envelope_part(114, 152, "k3") part_k3();
    envelope_part(156, 152, "k7") part_k7();
    envelope_part(198, 152, "k8") part_k8();
    envelope_part(240, 152, "k9") part_k9();
    envelope_part(282, 152, "k10") part_k10();
    envelope_part(324, 152, "k11") part_k11();

    // ---- l group ----
    translate([12, 124, 0.2]) group_heading("l1 to l6");
    envelope_part(30, 104, "l1") part_l1();
    envelope_part(72, 104, "l2") part_l2();
    envelope_part(114, 104, "l3") part_l3();
    envelope_part(156, 104, "l4") part_l4();
    envelope_part(198, 104, "l5") part_l5();
    envelope_part(240, 104, "l6") part_l6();

    // ---- m group ----
    translate([12, 78, 0.2]) group_heading("m1 to m6");
    envelope_part(32, 58, "m1") part_m1();
    envelope_part(88, 58, "m2") part_m2();
    envelope_part(126, 58, "m3") part_m3();
    envelope_part(162, 58, "m4") part_m4();
    envelope_part(196, 58, "m5") part_m5();
    envelope_part(230, 58, "m6") part_m6();

    // ---- bp6: sheet-2 spacer, detailed on DRW-006 S07 ----
    translate([252, 52, 0.2]) group_heading("bp6 (1:1)");
    envelope_part(272, 40, "bp6") part_bp6();

    // ---- ip1, drawn at 1:10 so the plate fits the sheet ----
    translate([300, 84, 0.2]) group_heading("ip1 (1:10)");
    color(BRONZE) translate([330, 66, 0]) scale([0.1, 0.1, 0.1])
        part_ip1();
    translate([300, 52, 0.2]) note("ip1 318 x 184 x 2.0 plain plate", sz = 2.6);
}

// ---- "main guard" ----
if (is_undef(__LIB_MODE__)) {
    drw004_envelope_inventory();
}
