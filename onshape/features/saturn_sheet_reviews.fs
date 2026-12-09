FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
SAT1::import(path : "49b3a9df27e9ac563837ac84", version : "28dba714bb2a2a8e5fb01e4b");
SAT2::import(path : "5a46cf66dd17f2d94323141f", version : "a92be89428887ec122cbfea1");
SAT3::import(path : "d02559a4a03efe33ec21f4b8", version : "40c52965a175e34a5cffd3cd");
SAT7::import(path : "a1aa38dd5f313f80b39dd068", version : "57d3400cf6f0c86247905bc8");
SAT8::import(path : "501d2d4463e409502a1a55fd", version : "37c8d166043f502324c5f52d");
SAT9::import(path : "9848bb9ef3de51630cbfcd56", version : "3c9e943520bf6455e5190688");
SAT10::import(path : "bb38922f024ed0406d90f131", version : "6157e950b87b4b0087112a7f");
SAT11::import(path : "3d86a1eff8b16e32a21c1bcf", version : "b7fea300539599211afbb00b");
SAT13_S05::import(path : "e380b0b68d49ff1910e1a2ed", version : "01fe57f76802b8069eaf9a8e");
SAT14_S05::import(path : "1b4a489a032ac44ee8d33483", version : "db60b11f7768fd9c8f4343d0");
SAT4::import(path : "510c6878ea45f16801d7c23f", version : "dfff496421a75719a7fd4e95");
SAT5::import(path : "4d916e1b4c7b821e315c19c0", version : "64a9762146b6eae917e03e48");
SAT13_S06::import(path : "96d98b2fa79ba89644c80b6a", version : "e0e9635fbd14c8fb28402036");
SAT14_S06::import(path : "a46495172b665aaed0123856", version : "8fc7eef3f3246c3d4bad3c8b");
SAT15::import(path : "c82ad01045a76cc97cb5ea8b", version : "7568515f50ee2fd75f2e1d3b");
SAT16::import(path : "bbcbc6323b50c0883d61eba3", version : "06a9f4b01fb75901271d9c29");
SAT18::import(path : "ea5103cf5b273d89f14d4369", version : "b1df60b111970af1baf14f72");
SAT19::import(path : "5c49f56bc92b660c33e0ee4c", version : "5f1e62ffee2182906ec3393e");
SAT20::import(path : "3d3ece8e65d1cab51545ac39", version : "07099acc2591613c42aef3a3");
SAT21::import(path : "163aff70d771acd6efaaf355", version : "ff5c0dea75e2619adc632929");
SAT22::import(path : "31f09be34ea3a7d07a6d762a", version : "c3880dd1d1d9747df5c9e5de");
SAT23::import(path : "a41f7e9b0e1e9965ce6212bb", version : "d75e6ac9018bc9f7b19f4bcc");
SAT24::import(path : "ca7c3eb71fb0b85868c29caf", version : "9c56c64ccf4a1e8f650623a2");
SAT6::import(path : "ca28ac76c0e1317752aaf763", version : "95dce8d55d2a5b2721566722");
SAT17::import(path : "d2fbdd97e733075afeb5a105", version : "479c7923ccc807a92b844a11");
S4::import(path : "a536b940e4b34d51e9b97648", version : "122818f6d979fa8a8812a312");
S5::import(path : "1e199ddd9ee7ac396d21224a", version : "71f2dc930f8ac12754065724");
S6::import(path : "c30ba3cc6ad7edbfa3f8fc5b", version : "3c5b988cf00b75e7da8e904a");
S7::import(path : "39b754131fac3e49c710de47", version : "73c6d2635698b5f638529f76");
S8::import(path : "8d973df51c64fe8bb7409b60", version : "536a3b3bae0e1ab6190e7c5c");
SAT12::import(path : "f966e8113905ed3230ab3dd4", version : "561502bdb0222596bafdd121");
annotation { "Feature Type Name" : "Saturn S4 review" }
export const saturnS4=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S4::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SAT1::build,{"name":"SAT1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(419*px,(1755-903)*px,4*millimeter))});
addInstance(inst,SAT2::build,{"name":"SAT2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1104*px,(1755-906)*px,4*millimeter))});
addInstance(inst,SAT3::build,{"name":"SAT3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2124*px,(1755-772)*px,4*millimeter))});
addInstance(inst,SAT7::build,{"name":"SAT7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(400*px,(1755-1615)*px,4*millimeter))});
addInstance(inst,SAT8::build,{"name":"SAT8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1672*px,(1755-903)*px,4*millimeter))});
addInstance(inst,SAT9::build,{"name":"SAT9","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2176*px,(1755-1397)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Saturn S5 review" }
export const saturnS5=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SAT10::build,{"name":"SAT10","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2107*px,(1755-611)*px,4*millimeter))});
addInstance(inst,SAT11::build,{"name":"SAT11","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(578*px,(1755-1016)*px,4*millimeter))});
addInstance(inst,SAT13_S05::build,{"name":"SAT13_S05","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1528*px,(1755-954)*px,4*millimeter))});
addInstance(inst,SAT14_S05::build,{"name":"SAT14_S05","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1103*px,(1755-1583)*px,4*millimeter))});
addInstance(inst,SAT12::build,{"name":"SAT12","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1136*px,(1755-950)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Saturn S6 review" }
export const saturnS6=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S6::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SAT4::build,{"name":"SAT4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(523*px,(1755-974)*px,4*millimeter))});
addInstance(inst,SAT5::build,{"name":"SAT5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1203*px,(1755-989)*px,4*millimeter))});
addInstance(inst,SAT13_S06::build,{"name":"SAT13_S06","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(320*px,(1755-1388)*px,4*millimeter))});
addInstance(inst,SAT14_S06::build,{"name":"SAT14_S06","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(896*px,(1755-1613)*px,4*millimeter))});
addInstance(inst,SAT15::build,{"name":"SAT15","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1783*px,(1755-688)*px,4*millimeter))});
addInstance(inst,SAT16::build,{"name":"SAT16","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2165*px,(1755-691)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Saturn S7 review" }
export const saturnS7=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S7::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SAT19::build,{"name":"SAT19","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(249*px,(1755-426)*px,4*millimeter))});
addInstance(inst,SAT20::build,{"name":"SAT20","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(469*px,(1755-414)*px,4*millimeter))});
addInstance(inst,SAT21::build,{"name":"SAT21","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(264*px,(1755-959)*px,4*millimeter))});
addInstance(inst,SAT22::build,{"name":"SAT22","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(461*px,(1755-974)*px,4*millimeter))});
addInstance(inst,SAT23::build,{"name":"SAT23","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1006*px,(1755-1352)*px,4*millimeter))});
addInstance(inst,SAT24::build,{"name":"SAT24","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1479*px,(1755-1360)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Saturn S8 review" }
export const saturnS8=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S8::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SAT6::build,{"name":"SAT6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(413*px,(1755-1082)*px,4*millimeter))});
addInstance(inst,SAT17::build,{"name":"SAT17","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1077*px,(1755-1050)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Saturn S7 pointer review" }
export const saturnS7Pointer=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=420*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S7::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,SAT18::build,{"name":"SAT18","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1137*px,(1755-618)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
