// DRW-004 part router.
// SPDX-License-Identifier: MIT

use <../parts/DRW-004-IP-Plate-Gear-Assembly/c1_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/c2_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/c3_pin.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/c4_bush.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/c5_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/c6_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/d1_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/d2_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/d3_pin.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/d4_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/d5_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/d6_disk.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e1_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e2_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e3_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e4_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e4_alt_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e4_cut_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e5_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e6_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e7_pin.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e8_axle.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e9_guard.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e10_bush.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e11_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e12_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/e13_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/f1_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/f2_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/f3_axle.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/k1_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/k2_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/k3_pin.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/k7_axle.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/k8_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/k9_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/k10_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/k11_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/l1_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/l2_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/l3_axle.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/l4_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/l5_washer.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/l6_disc.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/m1_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/m2_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/m3_gear.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/m4_disc.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/m5_disc.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/m6_disc.scad>
use <../parts/DRW-004-IP-Plate-Gear-Assembly/ip1_plate.scad>

PART_MODES_DRW004 = ["part_c1", "part_c2", "part_c3", "part_c4", "part_c5", "part_c6", "part_d1", "part_d2", "part_d3", "part_d4", "part_d5", "part_d6", "part_e1", "part_e2", "part_e3", "part_e4", "part_e4_alt", "part_e4_cut", "part_e5", "part_e6", "part_e7", "part_e8", "part_e9", "part_e10", "part_e11", "part_e12", "part_e13", "part_f1", "part_f2", "part_f3", "part_k1", "part_k2", "part_k3", "part_k7", "part_k8", "part_k9", "part_k10", "part_k11", "part_l1", "part_l2", "part_l3", "part_l4", "part_l5", "part_l6", "part_m1", "part_m2", "part_m3", "part_m4", "part_m5", "part_m6", "part_ip1"];

module route_parts_drw004(mode) {
    if (mode == "part_c1") {
        part_c1();
    } else if (mode == "part_c2") {
        part_c2();
    } else if (mode == "part_c3") {
        part_c3();
    } else if (mode == "part_c4") {
        part_c4();
    } else if (mode == "part_c5") {
        part_c5();
    } else if (mode == "part_c6") {
        part_c6();
    } else if (mode == "part_d1") {
        part_d1();
    } else if (mode == "part_d2") {
        part_d2();
    } else if (mode == "part_d3") {
        part_d3();
    } else if (mode == "part_d4") {
        part_d4();
    } else if (mode == "part_d5") {
        part_d5();
    } else if (mode == "part_d6") {
        part_d6();
    } else if (mode == "part_e1") {
        part_e1();
    } else if (mode == "part_e2") {
        part_e2();
    } else if (mode == "part_e3") {
        part_e3();
    } else if (mode == "part_e4") {
        part_e4();
    } else if (mode == "part_e4_alt") {
        part_e4_alt();
    } else if (mode == "part_e4_cut") {
        part_e4_cut();
    } else if (mode == "part_e5") {
        part_e5();
    } else if (mode == "part_e6") {
        part_e6();
    } else if (mode == "part_e7") {
        part_e7();
    } else if (mode == "part_e8") {
        part_e8();
    } else if (mode == "part_e9") {
        part_e9();
    } else if (mode == "part_e10") {
        part_e10();
    } else if (mode == "part_e11") {
        part_e11();
    } else if (mode == "part_e12") {
        part_e12();
    } else if (mode == "part_e13") {
        part_e13();
    } else if (mode == "part_f1") {
        part_f1();
    } else if (mode == "part_f2") {
        part_f2();
    } else if (mode == "part_f3") {
        part_f3();
    } else if (mode == "part_k1") {
        part_k1();
    } else if (mode == "part_k2") {
        part_k2();
    } else if (mode == "part_k3") {
        part_k3();
    } else if (mode == "part_k7") {
        part_k7();
    } else if (mode == "part_k8") {
        part_k8();
    } else if (mode == "part_k9") {
        part_k9();
    } else if (mode == "part_k10") {
        part_k10();
    } else if (mode == "part_k11") {
        part_k11();
    } else if (mode == "part_l1") {
        part_l1();
    } else if (mode == "part_l2") {
        part_l2();
    } else if (mode == "part_l3") {
        part_l3();
    } else if (mode == "part_l4") {
        part_l4();
    } else if (mode == "part_l5") {
        part_l5();
    } else if (mode == "part_l6") {
        part_l6();
    } else if (mode == "part_m1") {
        part_m1();
    } else if (mode == "part_m2") {
        part_m2();
    } else if (mode == "part_m3") {
        part_m3();
    } else if (mode == "part_m4") {
        part_m4();
    } else if (mode == "part_m5") {
        part_m5();
    } else if (mode == "part_m6") {
        part_m6();
    } else if (mode == "part_ip1") {
        part_ip1();
    }
}
