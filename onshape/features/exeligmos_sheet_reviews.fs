FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
E::import(path : "d6fbbd82636867ea712dfe7b", version : "1301bf9c9dd2628c0f2779ff");
H1::import(path : "7d5f1873d76d0f86eef9f7ed", version : "e7af736e8a8fff509e166e66");
H2::import(path : "5c6a3734266135152e9730d0", version : "caa9f84a48fdfce25f4645eb");
H3::import(path : "510d49f265ec0c7087959dd2", version : "f9c74c810582c49503e4db3f");
I1::import(path : "7619f48774a59a30774aab7d", version : "beae6014910a7cee4ebdf745");
I2::import(path : "1526de586e31023ae10b4b43", version : "431250ca45b08468087d4e0f");
S4::import(path : "7efc079159e098847a4b3268", version : "f0233432dffc410bf74e85d6");
S5::import(path : "59734ba8fdfb188eec1bd191", version : "d0300ed0550af0243e9f2529");
S6::import(path : "6ecde990344bfc7eb73df9db", version : "44c30204c5444daee4469a66");
annotation { "Feature Type Name" : "DRW-009 S04 Exeligmos review" }
export const review4=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=105*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S4::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(105*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,E::build,{"name":"EXE1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(409*px,(1755-1043)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "DRW-009 S05 Exeligmos review" }
export const review5=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=210*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,H1::build,{"name":"H1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(535*px,(1755-964)*px,4*millimeter))});
 addInstance(inst,H2::build,{"name":"H2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1133*px,(1755-963)*px,4*millimeter))});
 addInstance(inst,H3::build,{"name":"H3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1566*px,(1755-1260)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "DRW-009 S06 Exeligmos review" }
export const review6=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const px=210*millimeter/2482;
 const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(s,"image",{"blobInfo":S6::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(s);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,I2::build,{"name":"I1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(604*px,(1755-1060)*px,4*millimeter))});
 addInstance(inst,I1::build,{"name":"I2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1200*px,(1755-1168)*px,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
