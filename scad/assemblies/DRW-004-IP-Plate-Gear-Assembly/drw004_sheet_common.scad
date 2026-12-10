// Shared frame and annotation helpers for DRW-004 sheet scenes.
// SPDX-License-Identifier: MIT

module line2d(a = [0, 0], b = [10, 0], w = 0.3) {
    hull() {
        translate(a) circle(d = w, $fn = 20);
        translate(b) circle(d = w, $fn = 20);
    }
}

module outline2d(w = 0.38) {
    difference() {
        offset(r = w / 2) children();
        offset(delta = -w / 2) children();
    }
}

module label(s, sz = 3.0, bold = false) {
    text(s, size = sz, halign = "left", valign = "center",
         font = bold ? "Liberation Sans:style=Bold" : "Liberation Sans");
}

module sheet_border(W = 420, H = 297, B = 8, th = 0.12) {
    color("black")
        linear_extrude(height = th)
            difference() {
                square([W, H], center = false);
                translate([B, B]) square([W - 2 * B, H - 2 * B], center = false);
            }
}

module sheet_title_block(dwg_no, subtitle, sheet_no, sheet_count,
                         rev = "8.1", project = "Antikithera Mechanism",
                         scale_txt = "", th = 0.12) {
    color("black")
        linear_extrude(height = th) {
            outline2d(0.4) translate([285, 8]) square([127, 34], center = false);
            line2d([285, 20], [412, 20], 0.28);
            line2d([285, 30], [412, 30], 0.28);
            line2d([376, 8], [376, 42], 0.28);
        }

    color("black") translate([289, 37, 0]) linear_extrude(height = th)
        label(str("PROJECT   ", project), sz = 3.1, bold = true);
    color("black") translate([289, 25, 0]) linear_extrude(height = th)
        label(str("DWG NO   ", dwg_no, "   (", subtitle, ")"), sz = 2.6);
    color("black") translate([289, 13, 0]) linear_extrude(height = th)
        label(str("SIZE A3",
                  scale_txt == "" ? "" : str("   SCALE ", scale_txt),
                  "   REV ", rev, "   SHEET ", sheet_no, " OF ", sheet_count),
              sz = 2.6);

    color("black") translate([380, 34, 0]) linear_extrude(height = th)
        label("REV", sz = 2.4, bold = true);
    color("black") translate([382, 24, 0]) linear_extrude(height = th)
        label(rev, sz = 3.2, bold = true);
}

module side_view(cx, cy, w, h, th = 0.12, tick_count = 0) {
    color("black") translate([cx, cy, 0]) linear_extrude(height = th)
        outline2d(0.3) square([w, h], center = true);

    for (i = [0 : tick_count - 1]) {
        y = -h / 2 + (i + 0.5) * h / tick_count;
        color("black") translate([cx - w / 2, cy + y, 0.01])
            linear_extrude(height = th) line2d([0, 0], [w, 0], 0.12);
    }
}
