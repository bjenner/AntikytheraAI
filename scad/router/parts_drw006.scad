// DRW-006 part router.
// SPDX-License-Identifier: MIT

use <../parts/DRW-006-Back-Plate/bp6_spacer.scad>

PART_MODES_DRW006 = ["part_bp6"];

module route_parts_drw006(mode) {
    if (mode == "part_bp6") {
        part_bp6();
    }
}
