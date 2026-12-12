// DRW-006 assembly router.
// SPDX-License-Identifier: MIT

use <../assemblies/DRW-006-Back-Plate/drw006_envelope_inventory.scad>

ASSEMBLY_MODES_DRW006 = ["drw006_envelope_inventory"];

module route_assemblies_drw006(mode) {
    if (mode == "drw006_envelope_inventory") {
        drw006_envelope_inventory();
    }
}
