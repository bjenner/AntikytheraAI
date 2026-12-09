FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
S4::import(path : "1b8b9c2eaf5d3a29ce8c8045", version : "d33a3a41ec6c1ba8b2362496");
S6::import(path : "a0428f08aacf2efc38073de0", version : "d7f7cbd2dad80066bb518e1c");
BP1::import(path : "dfc60c26bf729dd1c4a082b5", version : "c8c48eb30158a5da4d4df9cc");
BP2::import(path : "b186139b95e24611b0fdb706", version : "dff1639b46cf32e9b465964c");
annotation { "Feature Type Name" : "DRW-006 S04 BP1 review" }
export const bp1review = defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const pixel = 420 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S4::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"part");
 addInstance(inst,BP1::build,{"name":"BP1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1393*pixel,(1755-769)*pixel,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "DRW-006 S06 BP2 review" }
export const bp2review = defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
 const pixel = 420 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S6::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"part");
 addInstance(inst,BP2::build,{"name":"BP2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1432*pixel,(1755-702)*pixel,4*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
