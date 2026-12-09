FeatureScript 3112;
// SPDX-License-Identifier: MIT
// Review-only placements; owning geometry unchanged.
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");

NOD1::import(path : "6d954c6c108e91510619ef65", version : "d7052e285a8003e2f6bafdbd");
NOD2::import(path : "895c7334aae1cf82380d0bd3", version : "0510212b66bde61675e75fc8");
NOD3::import(path : "270d3e06fb11252e3481894f", version : "d983ef93a9282780b3ff3d57");
NOD4::import(path : "c3e3bbeb92ecbdfb3614067e", version : "6d1c02885aa84f588a343f1f");
NOD5::import(path : "6e1a645a43627be153a7682b", version : "afb36222b38da87d461db637");
NOD6::import(path : "699657fbfb70ec3ae349bc6f", version : "716b8be5d8721aa01d0d98de");
NOD7::import(path : "aabf247ccd7a9e88b6d9645c", version : "403c2500c72a3cf5938c55ea");
NOD9::import(path : "fc9488347c4d551c4b1752c7", version : "64fcc377f4ce39aa274252a4");
NOD10::import(path : "f1b5809f2a8c94e8249d8068", version : "e5d974d599c82edc0e96fc43");
NOD11::import(path : "cba39397665a2bcf27088f99", version : "a95072fdbc5578f7ff780b72");
S4::import(path : "20fdfc0deaafb78b3e47ca7d", version : "17f181d801372af2d42ba6d4");
S5::import(path : "cc05adf0e717a3b4e9eaa7b7", version : "5a4a46486c83172d09543fc0");
S6::import(path : "962070220bc4f4e853fcf6c2", version : "2eaf85402888b5b8ba36622f");

annotation { "Feature Type Name" : "Node S4 review" }
export const nodeS4=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S4::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,NOD1::build,{"name":"NOD1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(402*px,(1755-728)*px,4*millimeter))});
addInstance(inst,NOD2::build,{"name":"NOD2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1417*px,(1755-807)*px,4*millimeter))});
addInstance(inst,NOD3::build,{"name":"NOD3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2083*px,(1755-822)*px,4*millimeter))});
addInstance(inst,NOD6::build,{"name":"NOD6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(490*px,(1755-1185)*px,4*millimeter))});
addInstance(inst,NOD7::build,{"name":"NOD7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(970*px,(1755-1579)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});

annotation { "Feature Type Name" : "Node S5 rings review" }
export const nodeS5_rings=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,NOD10::build,{"name":"NOD10","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1504*px,(1755-961)*px,4*millimeter))});
addInstance(inst,NOD11::build,{"name":"NOD11","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2028*px,(1755-948)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});

annotation { "Feature Type Name" : "Node S5 pointer review" }
export const nodeS5_pointer=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=420*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,NOD9::build,{"name":"NOD9","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(574*px,(1755-671)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});

annotation { "Feature Type Name" : "Node S6 review" }
export const nodeS6=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S6::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,NOD4::build,{"name":"NOD4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(433*px,(1755-1145)*px,4*millimeter))});
addInstance(inst,NOD5::build,{"name":"NOD5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(880*px,(1755-1271)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
