// DRW-006 part router.
// SPDX-License-Identifier: MIT

use <../parts/DRW-006-Back-Plate/bp1_plate_dials.scad>
use <../parts/DRW-006-Back-Plate/bp2_plate_inner.scad>
use <../parts/DRW-006-Back-Plate/bp3_post.scad>
use <../parts/DRW-006-Back-Plate/bp4_post_handle.scad>
use <../parts/DRW-006-Back-Plate/bp5_post_cap.scad>
use <../parts/DRW-006-Back-Plate/bp6_spacer.scad>
use <../parts/DRW-006-Back-Plate/bp7_support.scad>
use <../parts/DRW-006-Back-Plate/bp8_support_short.scad>

PART_MODES_DRW006 = [
    "part_bp1",
    "part_bp2",
    "part_bp3",
    "part_bp4",
    "part_bp5",
    "part_bp6",
    "part_bp7",
    "part_bp8"
];

module route_parts_drw006(mode) {
    if (mode == "part_bp1") {
        part_bp1();
    } else if (mode == "part_bp2") {
        part_bp2();
    } else if (mode == "part_bp3") {
        part_bp3();
    } else if (mode == "part_bp4") {
        part_bp4();
    } else if (mode == "part_bp5") {
        part_bp5();
    } else if (mode == "part_bp6") {
        part_bp6();
    } else if (mode == "part_bp7") {
        part_bp7();
    } else if (mode == "part_bp8") {
        part_bp8();
    }
}
