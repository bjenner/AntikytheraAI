FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
F1::import(path : "8569551fe094ade1d90279b0", version : "85b6ad4fa7289dbd3324e0f5");
F2::import(path : "e94d2a3c9ee8190ab6a1c044", version : "a6a9dbff9d2f2c7ec292fb4b");
F3::import(path : "843a9aebd2fe081c8cf78bd6", version : "d2e48bb3dc8e3d629510dec9");
F4::import(path : "83f23176a90b81697c1023c6", version : "d37d5c2281f0441ddbd3ef67");
F5::import(path : "572eb1626ac7890a522a45e7", version : "bbdde74145ae289379abee50");
F6::import(path : "ceb9832f9e70cd254967215b", version : "e692df706ebd927cb3880f05");
F7::import(path : "f8af5163c3a6d82b225d5c01", version : "77e631c8dd1b04e34ef9338e");
F8::import(path : "00d675ad902229522a4f876d", version : "ce80193e53499e7d67ab572f");
F9::import(path : "d1c983f3b8f02f78e209f6ad", version : "c8c4e74dcb219232d063d027");
F10::import(path : "0aecb9c0a2afd67d5c46a8f1", version : "c340df5a40f2d656380f30e2");
H1::import(path : "ea5c8cd377156b6b3b4f7155", version : "90f948bba54547ed33124493");
S4::import(path : "19267c00e90d6b2a3bebf4ef", version : "6c0809d87bc82c22cc65cdd9");
S5::import(path : "9517569c196e3d8d2930fe9d", version : "8a07f41a5b99ba1567453f21");
S6::import(path : "1235cd6398ea17fe385fb7db", version : "065a0f45e0d36f8f2b7bcd10");
S7::import(path : "de1da1ecdee28f38d9209370", version : "194c99e712ab3a5b5cdaa2e3");
S8::import(path : "ab7f38362d313582e4a2a6b3", version : "7bb01912eafc7d39370d189a");
S9::import(path : "eb4df9b35e0da2aaf9cf7b02", version : "1d8753adb154ee07856f6198");
S3::import(path : "cbd9fb71a7e2b546c052bf5d", version : "a4ba87ac52cc654dbdbaa51b");
annotation { "Feature Type Name" : "FP S04 review" }
export const revFPS04=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=420*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S4::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,F1::build,{"name":"FP1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1240*px,(1755-877)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "FP S05 review" }
export const revFPS05=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=420*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,F2::build,{"name":"FP2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1612*px,(1755-893)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "FP S06 review" }
export const revFPS06=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=420*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S6::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,F3::build,{"name":"FP3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(591*px,(1755-1055)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "FP S07 review" }
export const revFPS07=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=420*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S7::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,F4::build,{"name":"FP4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(608*px,(1755-996)*px,4*millimeter))});
 addInstance(inst,F5::build,{"name":"FP5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2218*px,(1755-641)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "FP S08 review" }
export const revFPS08=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=420*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S8::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,F6::build,{"name":"FP6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(594*px,(1755-755)*px,4*millimeter))});
 addInstance(inst,F7::build,{"name":"FP7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1202*px,(1755-726)*px,4*millimeter))});
 addInstance(inst,F8::build,{"name":"FP8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1843*px,(1755-725)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "FP S09 FP9 review" }
export const revFPS09FP9=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=210*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S9::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,F9::build,{"name":"FP9","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(279*px,(1755-832)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "FP S09 FP10 review" }
export const revFPS09FP10=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=420*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S9::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,F10::build,{"name":"FP10","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1117*px,(1755-611)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "HOU S03 review" }
export const revHOUS03=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=420*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S3::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,H1::build,{"name":"HOU1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1436*px,(1755-721)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
