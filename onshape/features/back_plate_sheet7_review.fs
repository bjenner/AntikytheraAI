FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
S::import(path : "2354dd535ba4a1fdaef24197", version : "3c3a7d666e8e829f67278d8f");
P3::import(path : "a51d366f853befa33b80dcc2", version : "a9f7cb79a1ae8d8156bd875d");
P4::import(path : "cfe479a7f984ec181b7d6c26", version : "d61f48c3915a2460221bb2ba");
P5::import(path : "a3de371f37b20393d82558f6", version : "41da0e66fee4d0e2b71522d5");
P6::import(path : "7b48cda0b662c8d8cce60915", version : "c9f0997ced921b059f77b910");
P7::import(path : "ec368b0f1733d55039946872", version : "c958147e6cef54ab1040769a");
P8::import(path : "5f7fa0efff442fbedecae1c1", version : "f00d28c2ad1ff89f676c7c52");
annotation { "Feature Type Name" : "DRW-006 S07 back plate parts review" }
export const review = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 210 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 addInstance(inst,P3::build,{"name":"BP3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(267*pixel,(1755-652)*pixel,4*millimeter))});
 addInstance(inst,P4::build,{"name":"BP4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(743*pixel,(1755-620)*pixel,4*millimeter))});
 addInstance(inst,P5::build,{"name":"BP5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1071*pixel,(1755-500)*pixel,4*millimeter))});
 addInstance(inst,P6::build,{"name":"BP6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1411*pixel,(1755-566)*pixel,4*millimeter))});
 addInstance(inst,P7::build,{"name":"BP7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2033*pixel,(1755-1104)*pixel,4*millimeter))});
 addInstance(inst,P8::build,{"name":"BP8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1347*pixel,(1755-1380)*pixel,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
