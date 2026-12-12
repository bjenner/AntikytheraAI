// DRW-004 assembly router.
// SPDX-License-Identifier: MIT

use <../assemblies/DRW-004-IP-Plate-Gear-Assembly/drw004_c1_c2_subassembly.scad>
use <../assemblies/DRW-004-IP-Plate-Gear-Assembly/drw004_d1_subassembly.scad>
use <../assemblies/DRW-004-IP-Plate-Gear-Assembly/drw004_d2_subassembly.scad>
use <../assemblies/DRW-004-IP-Plate-Gear-Assembly/drw004_d1_d2_subassembly.scad>
use <../assemblies/DRW-004-IP-Plate-Gear-Assembly/drw004_e4_compare.scad>
use <../assemblies/DRW-004-IP-Plate-Gear-Assembly/drw004_sheet9.scad>
use <../assemblies/DRW-004-IP-Plate-Gear-Assembly/drw004_sheet10.scad>
use <../assemblies/DRW-004-IP-Plate-Gear-Assembly/drw004_envelope_inventory.scad>

ASSEMBLY_MODES_DRW004 = ["drw004_sheet9", "drw004_sheet10", "drw004_c1_c2_subassembly", "drw004_d1_subassembly", "drw004_d2_subassembly", "drw004_d1_d2_subassembly", "drw004_e4_compare", "drw004_envelope_inventory"];

module route_assemblies_drw004(mode) {
    if (mode == "drw004_sheet9") {
        drw004_sheet9();
    } else if (mode == "drw004_sheet10") {
        drw004_sheet10();
    } else if (mode == "drw004_c1_c2_subassembly") {
        drw004_c1_c2_subassembly();
    } else if (mode == "drw004_d1_subassembly") {
        drw004_d1_subassembly();
    } else if (mode == "drw004_d2_subassembly") {
        drw004_d2_subassembly();
    } else if (mode == "drw004_d1_d2_subassembly") {
        drw004_d1_d2_subassembly();
    } else if (mode == "drw004_e4_compare") {
        drw004_e4_compare();
    } else if (mode == "drw004_envelope_inventory") {
        drw004_envelope_inventory();
    }
}
