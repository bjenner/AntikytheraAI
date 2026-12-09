FeatureScript 3112;
// SPDX-License-Identifier: MIT
// Review-only linked envelopes. SUN19 is an unresolved candidate for source SUN17.
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
SUN1::import(path : "16535a5c470fe1c5cc95296a", version : "136d039e550fc0b29328f673");
SUN2::import(path : "c8e7a8838c1cb3f5b25f84a4", version : "5d2d599b8fea269247c99459");
SUN3::import(path : "96af8653b2721d057db15e00", version : "e0ea6c7ebb1e6da9198efa5d");
SUN4::import(path : "883112c8fa8ff8c5bbd0c355", version : "b3053d82e4ed1982de9939bd");
SUN6::import(path : "bdcf6fe0665196898a21890d", version : "d6fb23f869755f83aa50703e");
SUN7::import(path : "d38b8f9b6d89fbbd0080ef59", version : "b48eefc72e9294e40be35ee0");
SUN8::import(path : "862666b8796a2bf838b29bec", version : "b3b4cccf37efcec6a1d58d9e");
SUN9::import(path : "6bad1cfe3afb8d7ef45d6a17", version : "2ef8b608d5154527a5627e51");
SUN10::import(path : "49d898d4ab8a2e97711abbe1", version : "cf6ee2a58ac6846e2759e1d5");
SUN11::import(path : "6fb987a11a94bcd6e4b9e6f3", version : "9e61197e265e9466db52c43f");
SUN12::import(path : "b059732123802c04b7b6f795", version : "a5fd6692715dd007d6026d52");
SUN13::import(path : "e32cfed7d2405bf2c1fc57fb", version : "d95528affca4694ea24c6cd6");
SUN14::import(path : "08a1b3715decc4b9303d9569", version : "77c135106e51ef5754f9248a");
SUN15::import(path : "4c1b24ecf0d2e48049a4e9a0", version : "79d7b16bdf9a6cfea225bd6b");
SUN16::import(path : "4941eac9ac2271e83282f628", version : "073f6094f74ddaff28d0a986");
SUN19::import(path : "fdca2e921de52a19a8b2a75a", version : "9a9f78066cc8c05efa80913f");
S4::import(path : "bbeb918cad1b3264f5dbc8cc", version : "81a90462d85814a5557195bf");
S5::import(path : "7808bc8e0cf4519b86104b2f", version : "13d7f8018c791615ef973970");
S6::import(path : "7e00c85e277d4ea679635e65", version : "bd5adb74b8ea656278379e3d");
S8::import(path : "068a846816f533d0f260b0c3", version : "2f45b816904d7e1c018c34bf");
SUN5::import(path : "e5e699ddf0b7296ba69effb9", version : "fae60b73dbe3cc36a69e7543");
annotation { "Feature Type Name" : "Sun S4 review" }
export const sunS4=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S4::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SUN1::build,{"name":"SUN1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(466*px,(1755-1414)*px,4*millimeter))});
addInstance(inst,SUN2::build,{"name":"SUN2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1025*px,(1755-1360)*px,4*millimeter))});
addInstance(inst,SUN3::build,{"name":"SUN3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1492*px,(1755-1398)*px,4*millimeter))});
addInstance(inst,SUN4::build,{"name":"SUN4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1923*px,(1755-1413)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Sun S5 review" }
export const sunS5=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=420*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SUN6::build,{"name":"SUN6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1216*px,(1755-836)*px,4*millimeter))});
addInstance(inst,SUN7::build,{"name":"SUN7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1741*px,(1755-363)*px,4*millimeter))});
addInstance(inst,SUN8::build,{"name":"SUN8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2081*px,(1755-331)*px,4*millimeter))});
addInstance(inst,SUN9::build,{"name":"SUN9","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1847*px,(1755-936)*px,4*millimeter))});
addInstance(inst,SUN10::build,{"name":"SUN10","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2172*px,(1755-897)*px,4*millimeter))});
addInstance(inst,SUN5::build,{"name":"SUN5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(395*px,(1755-715)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Sun S6 review" }
export const sunS6=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S6::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SUN11::build,{"name":"SUN11","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(323*px,(1755-689)*px,4*millimeter))});
addInstance(inst,SUN12::build,{"name":"SUN12","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(789*px,(1755-649)*px,4*millimeter))});
addInstance(inst,SUN13::build,{"name":"SUN13","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1242*px,(1755-902)*px,4*millimeter))});
addInstance(inst,SUN14::build,{"name":"SUN14","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1707*px,(1755-891)*px,4*millimeter))});
addInstance(inst,SUN15::build,{"name":"SUN15","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2187*px,(1755-470)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Sun S8 review" }
export const sunS8=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S8::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SUN16::build,{"name":"SUN16","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(454*px,(1755-762.5)*px,4*millimeter))});
addInstance(inst,SUN19::build,{"name":"SUN19","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(926*px,(1755-495)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
