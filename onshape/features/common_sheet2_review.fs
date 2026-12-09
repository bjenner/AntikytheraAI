FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
R1::import(path : "422621ce19b7e7cf1a1ae4ee", version : "f259093ddb1e1c4f951d254d");
R2::import(path : "03b43d3c8b3060fd9efe75e7", version : "40e998d9143331e000e14c7b");
R3::import(path : "25e3c56cb56d219e541446e8", version : "651e3cc3cd3f18b0f440a9f2");
R4::import(path : "bb3312fb3a98390f5403a5a7", version : "d3efb42e5db3566fc8be2cc5");
R5::import(path : "953ee0bcf0aa58b876ffd72f", version : "83e65f9020d1238ccdb2f216");
R6::import(path : "e39f648354c6ef47cb42cecc", version : "434fe93b272efd5e793bfe9f");
S::import(path : "0f3cbda85251986a69560865", version : "b5cc62874bf03a5215c9444e");
F1::import(path : "4a90d0302db255cfdae24cf1", version : "0e6e1a3fd7f641658e89fa91");
F2::import(path : "adc50e9fb2629bef80f62a48", version : "d37e64d2fec26d87035b58d2");
F3::import(path : "8388736eff20466b5b414dc4", version : "d431fe3baed0d137d02491c9");
F4::import(path : "21baa7094ccad5f65d2758af", version : "bdf244896807cb7d3c2cf7f5");
F5::import(path : "c973a97389986c92ff300340", version : "2f2e05183803947a1b858b12");
F6::import(path : "f45be19b9eb033a85ada2be9", version : "4814726875a0d42968d998cf");
S3::import(path : "446c0acf4101118f6d5db4ed", version : "37dca4e30f684e6ac2cf0b1f");
annotation { "Feature Type Name" : "DRW-005 S02 rivet review" }
export const review = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 105 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(105*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 addInstance(inst,R1::build,{"name":"CP-R1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(355*pixel,(1755-667)*pixel,4*millimeter))});
 addInstance(inst,R2::build,{"name":"CP-R2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(977*pixel,(1755-710)*pixel,4*millimeter))});
 addInstance(inst,R3::build,{"name":"CP-R3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1528*pixel,(1755-710)*pixel,4*millimeter))});
 addInstance(inst,R4::build,{"name":"CP-R4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2038*pixel,(1755-737)*pixel,4*millimeter))});
 addInstance(inst,R5::build,{"name":"CP-R5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(350*pixel,(1755-1550)*pixel,4*millimeter))});
 addInstance(inst,R6::build,{"name":"CP-R6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(962*pixel,(1755-1528)*pixel,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});

annotation { "Feature Type Name" : "DRW-005 S03 fork review" }
export const reviewForks = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 140 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S3::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(140*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 addInstance(inst,F1::build,{"name":"CP-F1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(280*pixel,(1755-533)*pixel,4*millimeter)) * rotationAround(line(vector(0,0,0)*millimeter,vector(0,0,1)),90*degree)});
 addInstance(inst,F2::build,{"name":"CP-F2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(918*pixel,(1755-514)*pixel,4*millimeter)) * rotationAround(line(vector(0,0,0)*millimeter,vector(0,0,1)),90*degree)});
 addInstance(inst,F3::build,{"name":"CP-F3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1534*pixel,(1755-538)*pixel,4*millimeter)) * rotationAround(line(vector(0,0,0)*millimeter,vector(0,0,1)),90*degree)});
 addInstance(inst,F4::build,{"name":"CP-F4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2040*pixel,(1755-529)*pixel,4*millimeter)) * rotationAround(line(vector(0,0,0)*millimeter,vector(0,0,1)),90*degree)});
 addInstance(inst,F5::build,{"name":"CP-F5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(387*pixel,(1755-1217)*pixel,4*millimeter)) * rotationAround(line(vector(0,0,0)*millimeter,vector(0,0,1)),90*degree)});
 addInstance(inst,F6::build,{"name":"CP-F6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1550*pixel,(1755-1098)*pixel,4*millimeter)) * rotationAround(line(vector(0,0,0)*millimeter,vector(0,0,1)),90*degree)});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
