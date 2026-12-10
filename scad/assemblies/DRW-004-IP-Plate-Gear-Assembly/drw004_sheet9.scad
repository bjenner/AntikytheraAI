// DRW-004 Sheet 9 recreation (c1 to c6, cp-f3).
// Source: ref/drawings/DRW-004-IP-Plate-Gear-Assembly/ip_page9.png
// SPDX-License-Identifier: MIT

use <./drw004_sheet_common.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/c1_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/c2_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/c3_pin.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/c4_bush.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/c5_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/c6_washer.scad>
use <./drw004_c1_c2_subassembly.scad>

module drw004_sheet9() {
    W = 420;
    H = 297;
    th = 0.12;

    sheet_border(W, H, 8, th);
    sheet_title_block("Internal mounting plate", "c1 to c6, cp-f3", 9, 20,
                      "8.1", scale_txt = "2:1", th = th);

    // Manufacturing note from the source sheet.
    color("black") translate([112, 282, 0]) linear_extrude(height = th)
        label("NOTE: manufacture 1.5 mm oversize and trim for a snug fit after assembly.", sz = 2.5);

    // ---- c1 plan and side view ----
    color([0.93, 0.93, 0.93]) translate([78, 238, 0]) scale([3.6, 3.6, 1])
        linear_extrude(height = th) c1_gear_profile_2d();
    color("black") translate([78, 238, 0.01]) scale([3.6, 3.6, 1])
        linear_extrude(height = th) outline2d(0.09) c1_gear_profile_2d();
    side_view(30, 238, 2 * 3.6, 19.64 * 3.6, th, 12);

    // ---- c2 plan and side view ----
    color([0.93, 0.93, 0.93]) translate([78, 168, 0]) scale([3.1, 3.1, 1])
        linear_extrude(height = th) c2_gear_profile_2d();
    color("black") translate([78, 168, 0.01]) scale([3.1, 3.1, 1])
        linear_extrude(height = th) outline2d(0.10) c2_gear_profile_2d();
    side_view(30, 168, 2 * 3.1, 22.50 * 3.1, th, 14);

    // ---- c1 and c2 isometric previews ----
    color([0.45, 0.30, 0.18]) translate([245, 242, 12])
        rotate([60, 0, 25]) scale([3.0, 3.0, 3.0]) part_c1();
    color([0.45, 0.30, 0.18]) translate([330, 242, 12])
        rotate([60, 0, -18]) scale([2.8, 2.8, 2.8]) part_c2();

    // ---- c1/c2 sub assembly ----
    translate([330, 178, 12]) rotate([60, 0, 22]) scale([2.5, 2.5, 2.5])
        drw004_c1_c2_subassembly(show_c5 = false);

    // ---- c3 pins ----
    color([0.30, 0.26, 0.20]) translate([36, 100, 12])
        rotate([0, 90, 0]) scale([5.0, 5.0, 5.0]) part_c3();
    color([0.30, 0.26, 0.20]) translate([64, 100, 12])
        rotate([0, 90, 0]) scale([5.0, 5.0, 5.0]) part_c3();

    // ---- c4 bush ----
    color([0.30, 0.26, 0.20]) translate([98, 100, 12])
        rotate([20, -15, 20]) scale([3.0, 3.0, 3.0]) part_c4();

    // ---- c5 and c6 washers ----
    color([0.30, 0.26, 0.20]) translate([150, 100, 12])
        rotate([65, 0, 20]) scale([3.2, 3.2, 3.2]) part_c5();
    color([0.30, 0.26, 0.20]) translate([205, 100, 12])
        rotate([60, 0, -20]) scale([3.2, 3.2, 3.2]) part_c6();

    // ---- full c1/c2 assembly ----
    translate([340, 98, 12]) rotate([60, 0, 18]) scale([3.0, 3.0, 3.0])
        drw004_c1_c2_subassembly(show_c5 = true);

    // ---- labels and callouts ----
    color("black") linear_extrude(height = th) {
        // Part identifiers.
        translate([105, 268]) label("c1", sz = 3.3, bold = true);
        translate([105, 198]) label("c2", sz = 3.3, bold = true);
        translate([30, 76]) label("c3 x 2", sz = 3.0, bold = true);
        translate([88, 76]) label("c4", sz = 3.0, bold = true);
        translate([143, 76]) label("c5", sz = 3.0, bold = true);
        translate([198, 76]) label("c6", sz = 3.0, bold = true);
        translate([250, 172]) label("c1/c2 sub assembly", sz = 3.1, bold = true);
        translate([305, 54]) label("c1/c2 assembly", sz = 3.1, bold = true);

        // c1 callouts, to the right of the gear outline.
        translate([122, 261]) label("R9.82 / R8.88", sz = 2.6);
        translate([122, 254]) label("2 x \u00D81.5 on R6.5", sz = 2.6);
        translate([122, 247]) label("\u00D83.5 + R0.75 bore", sz = 2.6);
        translate([122, 240]) label("37 teeth, 19.64 OD, 2.0 thk", sz = 2.5);

        // c2 callouts.
        translate([122, 190]) label("R11.25 / R10.24", sz = 2.6);
        translate([122, 183]) label("42 teeth, 22.50 OD, 2.0 thk", sz = 2.5);

        // Small-part callouts.
        translate([26, 70]) label("\u00D81.5 x 4.0", sz = 2.5);
        translate([80, 70]) label("\u00D85.9 / \u00D83.5", sz = 2.5);
        translate([80, 64]) label("8.5 overall", sz = 2.5);
        translate([135, 70]) label("\u00D812 / \u00D86", sz = 2.5);
        translate([135, 64]) label("0.1 thk", sz = 2.5);
        translate([190, 70]) label("\u00D88 / \u00D83.5", sz = 2.5);
        translate([190, 64]) label("2.5 thk", sz = 2.5);

        // Sub assembly composition note (fills the open centre of the sheet).
        translate([126, 141]) label("Sub assembly: c1, c2, c3 x 2, c4, c6, cp-f3", sz = 2.5, bold = true);
        translate([126, 134]) label("The full assembly adds c5 on the bushing stack.", sz = 2.5);
        translate([126, 127]) label("cp-f3 fork is defined on DRW-005 S03.", sz = 2.5);
    }

    // ---- leaders ----
    color("black") linear_extrude(height = th) {
        line2d([121, 261], [104, 253], 0.20);
        line2d([121, 190], [104, 182], 0.20);
        line2d([38, 79], [36, 90], 0.20);
        line2d([88, 79], [94, 90], 0.20);
        line2d([143, 79], [148, 88], 0.20);
        line2d([198, 79], [203, 88], 0.20);
        line2d([289, 174], [304, 178], 0.20);
        line2d([330, 57], [338, 74], 0.20);
    }
}

// ---- "main guard" ----
// Default to previewing when opened directly:
if (is_undef(__LIB_MODE__)) {
    drw004_sheet9();
}
