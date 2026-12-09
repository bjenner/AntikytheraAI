FeatureScript 3112;
// SPDX-License-Identifier: MIT
// Linked source comparison only; dimensions and identities remain under review.
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
SP1::import(path : "44dd05b89a5053c86ac23ddd", version : "ca4dfb8013b200880801c4d1");
SP2::import(path : "f8094c07202d6887d7ad67dc", version : "abc542e6a803df6b27f4b73e");
SP3::import(path : "a49d8bd2e4197c0ae934a969", version : "3f48ca9cf1e2c09f267c5a00");
SP4::import(path : "61856b3829dd37c85d7c1129", version : "e9b227e488a0d4e608a82aa9");
SP5::import(path : "b862ed46c2ae1c34d31c8ef4", version : "95d601fcfc53560e761bb853");
SP6::import(path : "64d8b97165fa43361087a6fc", version : "2c0310e88e4535aa62e963cf");
SP7::import(path : "d19f31a15afd979d6d680719", version : "9e187c38af1fa51a68d4cf05");
SP8::import(path : "be33fcd96fbc0d788db8edbc", version : "b39d8f538292eb82099a6d62");
SP9::import(path : "8c3690fb8524d1a446c536e7", version : "62710d4d8db75f836fc7e2aa");
SP10::import(path : "7960f551aafff86bcc725b78", version : "3209ccc7f9f6f457c7bce7e8");
S5::import(path : "508f2a462512dcd74920019f", version : "07e16ae2808b56ac3a5d4e5d");
S6::import(path : "fe40bb4e2d9d452adaef2a76", version : "3be40041db16f4d0e295919c");
S7::import(path : "68f9cb872e33bb7a9dfc9d7f", version : "e10afa65edc4bb6fb03f7e84");
annotation { "Feature Type Name" : "SP S5Small review" }
export const spS5Small=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SP1::build,{"name":"SP1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(333*px,(1755-802)*px,4*millimeter))});
addInstance(inst,SP6::build,{"name":"SP6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(851*px,(1755-1602)*px,4*millimeter))});
addInstance(inst,SP7::build,{"name":"SP7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(328*px,(1755-1472)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "SP S5Plate review" }
export const spS5Plate=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=420*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SP5::build,{"name":"SP5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1509*px,(1755-677)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "SP S6 review" }
export const spS6=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S6::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SP2::build,{"name":"SP2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(395*px,(1755-965)*px,4*millimeter))});
addInstance(inst,SP8::build,{"name":"SP8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(357*px,(1755-1633)*px,4*millimeter))});
addInstance(inst,SP9::build,{"name":"SP9","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1116*px,(1755-610.5)*px,4*millimeter))});
addInstance(inst,SP10::build,{"name":"SP10","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(830*px,(1755-1035)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "SP S7 review" }
export const spS7=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=420*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S7::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SP3::build,{"name":"SP3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(510*px,(1755-527)*px,4*millimeter))});
addInstance(inst,SP4::build,{"name":"SP4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(427*px,(1755-1554)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
