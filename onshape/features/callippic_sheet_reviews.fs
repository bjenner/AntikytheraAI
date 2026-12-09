FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
S4::import(path : "6ae58ae2d50101d279a7ff01", version : "6752eca6fa5a3447c0bc9cdc");
S5::import(path : "bfc78ef957136426d2ebf030", version : "fe921e9eb929d588788dc2a6");
CAL::import(path : "0694f4ab8c70a10efff512b0", version : "ec2b7a38542fa3982e098f80");
P1::import(path : "04183d797c509d8f3b8ad4c5", version : "292f2fc746b95ec285052dcf");
P2::import(path : "32df95527cd2aae6002ec89d", version : "f8dd4dd4f77c4c505bc1ba5d");
P3::import(path : "6848f96f40f7fde31a1ec268", version : "b7d66dca1c4a0c10545f682e");
Q1::import(path : "1526250aeb6b13562747d28c", version : "ceccce6a6ecf3cb9ad00cb73");
Q2::import(path : "3ac8e75615bb02937775c38e", version : "14ea762b085489e99852a1ee");
annotation { "Feature Type Name" : "DRW-007 S04 CAL1 review" }
export const calreview=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=210*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S4::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,CAL::build,{"name":"CAL1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(392*px,(1755-936)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "DRW-007 S05 P Q parts review" }
export const pqreview=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=(420/3.14)*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector((420/3.14)*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,P1::build,{"name":"P1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(335*px,(1755-755)*px,4*millimeter))});
 addInstance(inst,P2::build,{"name":"P2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(782*px,(1755-677)*px,4*millimeter))});
 addInstance(inst,P3::build,{"name":"P3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(402*px,(1755-1521)*px,4*millimeter))});
 addInstance(inst,Q1::build,{"name":"Q1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1344*px,(1755-1474)*px,4*millimeter))});
 addInstance(inst,Q2::build,{"name":"Q2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1836*px,(1755-1356)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
