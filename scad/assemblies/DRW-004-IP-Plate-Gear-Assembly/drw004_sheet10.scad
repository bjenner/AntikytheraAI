// DRW-004 Sheet 10 recreation (d1 to d6, cp16).
// Source: ref/drawings/DRW-004-IP-Plate-Gear-Assembly/ip_page10.png
// SPDX-License-Identifier: MIT

use <./drw004_sheet_common.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/d1_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/d2_gear.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/d3_pin.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/d4_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/d5_washer.scad>
use <../../parts/DRW-004-IP-Plate-Gear-Assembly/d6_disk.scad>
use <./drw004_d1_subassembly.scad>
use <./drw004_d2_subassembly.scad>
use <./drw004_d1_d2_subassembly.scad>

module drw004_sheet10() {
    W = 420;
    H = 297;
    th = 0.12;

    sheet_border(W, H, 8, th);
    sheet_title_block("Internal mounting plate", "d1 to d6, cp16", 10, 20,
                      "8.1", scale_txt = "1:1", th = th);

    // ---- d1 isometric, plan and side view ----
    color([0.45, 0.30, 0.18]) translate([55, 255, 12])
        rotate([60, 0, 25]) scale([4.5, 4.5, 4.5]) part_d1();

    color([0.93, 0.93, 0.93]) translate([45, 205, 0]) scale([4.0, 4.0, 1])
        linear_extrude(height = th) d1_gear_profile_2d();
    color("black") translate([45, 205, 0.01]) scale([4.0, 4.0, 1])
        linear_extrude(height = th) outline2d(0.08) d1_gear_profile_2d();
    side_view(82, 205, 2 * 4.0, 11.70 * 4.0, th, 10);

    // ---- d3 pin and d1 sub assembly ----
    color([0.30, 0.26, 0.20]) translate([55, 160, 12])
        rotate([20, -15, 20]) scale([3.0, 3.0, 3.0]) part_d3();

    translate([55, 108, 12]) rotate([60, 0, 25]) scale([3.2, 3.2, 3.2])
        drw004_d1_subassembly();

    // ---- d2 isometric, plan and side view ----
    color([0.45, 0.30, 0.18]) translate([195, 218, 12])
        rotate([60, 0, 30]) scale([1.8, 1.8, 1.8]) part_d2();

    color([0.93, 0.93, 0.93]) translate([205, 110, 0]) scale([1.7, 1.7, 1])
        linear_extrude(height = th) d2_gear_profile_2d();
    color("black") translate([205, 110, 0.01]) scale([1.7, 1.7, 1])
        linear_extrude(height = th) outline2d(0.19) d2_gear_profile_2d();
    side_view(148, 110, 1.0 * 1.7, 56.20 * 1.7, th, 20);

    // ---- washers and d6 disk, along the top right ----
    color([0.30, 0.26, 0.20]) translate([300, 265, 12])
        rotate([65, 0, 20]) scale([3.0, 3.0, 3.0]) part_d4();
    color([0.30, 0.26, 0.20]) translate([345, 265, 12])
        rotate([65, 0, 20]) scale([3.0, 3.0, 3.0]) part_d5();
    color([0.30, 0.26, 0.20]) translate([390, 262, 12])
        rotate([55, 0, -20]) scale([2.0, 2.0, 2.0]) part_d6();

    // ---- d2 sub assembly and d1/d2 assembly ----
    translate([355, 180, 12]) rotate([60, 0, 20]) scale([1.5, 1.5, 1.5])
        drw004_d2_subassembly();

    translate([350, 90, 12]) rotate([60, 0, 20]) scale([1.45, 1.45, 1.45])
        drw004_d1_d2_subassembly();

    // ---- labels and callouts ----
    color("black") linear_extrude(height = th) {
        // Part identifiers.
        translate([88, 265]) label("d1", sz = 3.3, bold = true);
        translate([82, 165]) label("d3", sz = 3.3, bold = true);
        translate([20, 82]) label("d1 sub assembly", sz = 3.0, bold = true);
        translate([247, 182]) label("d2", sz = 3.3, bold = true);
        translate([258, 104]) label("d2", sz = 3.3, bold = true);
        translate([283, 243]) label("d4", sz = 3.0, bold = true);
        translate([337, 243]) label("d5", sz = 3.0, bold = true);
        translate([377, 241]) label("d6", sz = 3.0, bold = true);
        translate([260, 160]) label("d2 sub assembly", sz = 3.0, bold = true);
        translate([232, 46]) label("d1/d2 assembly (cp16 = CP-F2)", sz = 2.8, bold = true);

        // d1 callouts.
        translate([95, 220]) label("R5.85 / R4.84", sz = 2.5);
        translate([95, 214]) label("\u00D84.0 + R0.75 bore", sz = 2.5);
        translate([95, 208]) label("24 teeth, 11.70 OD, 2.0 thk", sz = 2.4);

        // d2 callouts.
        translate([258, 125]) label("OD 56.20", sz = 2.5);
        translate([258, 118]) label("\u00D817.0 bore", sz = 2.5);
        translate([258, 111]) label("106 teeth, 1.0 thk", sz = 2.4);

        // d3 callouts.
        translate([82, 145]) label("\u00D89 head / \u00D84 core", sz = 2.5);
        translate([82, 139]) label("9.5 overall", sz = 2.5);

        // Small-part callouts.
        translate([268, 237]) label("\u00D812 / \u00D85 x 0.1", sz = 2.3);
        translate([324, 237]) label("\u00D89 / \u00D86 x 0.1", sz = 2.3);
        translate([356, 235]) label("\u00D820 / \u00D817 / \u00D814", sz = 2.3);
    }

    // ---- leaders ----
    color("black") linear_extrude(height = th) {
        line2d([89, 264], [63, 240], 0.20);
        line2d([83, 164], [66, 158], 0.20);
        line2d([46, 84], [53, 94], 0.20);
        line2d([247, 183], [236, 200], 0.20);
        line2d([284, 245], [294, 255], 0.20);
        line2d([338, 245], [343, 255], 0.20);
        line2d([378, 243], [385, 251], 0.20);
        line2d([286, 160], [314, 171], 0.20);
        line2d([280, 49], [340, 72], 0.20);
    }
}

// ---- "main guard" ----
// Default to previewing when opened directly:
if (is_undef(__LIB_MODE__)) {
    drw004_sheet10();
}
