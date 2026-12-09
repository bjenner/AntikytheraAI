FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
D1::import(path : "350c86963e54b52d2818d645", version : "aa172c10ed9fed41a61b6748");
D2::import(path : "543e94adb6761c237c16211e", version : "11d77afcdf9e69964914bf89");
D3::import(path : "4b75a48e49b881523d7cd67c", version : "ddc5ce0dd1c2ea5d9a94829d");
D4::import(path : "3c94159eb5ffb97617839d46", version : "58849590280adac637cd9f1b");
D5::import(path : "9d243934a81f82cedf747dcf", version : "8fb33b0a4323219738163206");
D6::import(path : "e18b6dbcc270cd9a12eeda92", version : "acc074be923c7638a6d8820c");
D7::import(path : "0b99205b46191bd41984e08a", version : "f32ca3e65a2e4206f9e7190e");
D8::import(path : "6666c38304c2ab7912d2a707", version : "6dcab906fcfe80268e6126e2");
S4::import(path : "9dad0f566c0dc054435ba41c", version : "a10088a79e0893d1312f714c");
S5::import(path : "0b16f7421ed308b194ed1cec", version : "46ce57d3531f820e12144adb");
annotation { "Feature Type Name" : "DRW-008 S04 date parts review" }
export const review4=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=210*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S4::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,D1::build,{"name":"DAT1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(928*px,(1755-358)*px,4*millimeter))});
 addInstance(inst,D2::build,{"name":"DAT2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1956*px,(1755-744)*px,4*millimeter))});
 addInstance(inst,D3::build,{"name":"DAT3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2243*px,(1755-454)*px,4*millimeter))});
 addInstance(inst,D4::build,{"name":"DAT4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1182*px,(1755-1057)*px,4*millimeter))});
 addInstance(inst,D5::build,{"name":"DAT5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1527*px,(1755-1271)*px,4*millimeter))});
 addInstance(inst,D6::build,{"name":"DAT6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1797*px,(1755-1321)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "DRW-008 S05 date parts review" }
export const review5=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=210*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,D7::build,{"name":"DAT7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(350*px,(1755-631)*px,4*millimeter))});
 addInstance(inst,D8::build,{"name":"DAT8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(917*px,(1755-605)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
