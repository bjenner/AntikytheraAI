FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
E1::import(path : "c06785f6d7782b30789bbe98", version : "9f45b0f648c7c00af57cdfbb");
E2::import(path : "e5dcbc32511b651de47cf6a1", version : "b9518139c9b408e166816382");
E5::import(path : "dcba3d4d43ad0993ffd92c39", version : "ce767da0143b806f9583bea2");
E6::import(path : "4987cf311ec3d0ed5f597938", version : "169aaa23924a44d48fda1c16");
E3::import(path : "53105066fcc354dba33b5105", version : "d8dfd377270e9ef7ac723d78");
E4::import(path : "9273d2e7f3a7d2bf2f1de58a", version : "1b692ed11496363da272f5c6");
E8::import(path : "8ace80ebed90350cb642efe0", version : "833da22a86d0baef22ae807f");
E9::import(path : "2432e72bbb037812ee4608e9", version : "2e998e3b5853d97922fb12a0");
E10::import(path : "ea16c4643ee4ee76eff65a00", version : "23f8dca238e34d338471c230");
E11::import(path : "815a6628fa3ff17c68dbe60c", version : "045ba18684161de73cc1813e");
E12::import(path : "13ee5fc0d4983398f0c13a8f", version : "44712562520ab81995fa9732");
E13::import(path : "202437b8b88845db38f3d8f2", version : "384798ec1dfa8b165e503c47");
S11::import(path : "455e5713bf8d272d63676bd9", version : "821e86ced59f47a225a7bc9f");
S12::import(path : "bd3391449f1a8e07764093f0", version : "ff489787463b95979133888c");
S13::import(path : "57e2996ba9bbe57b7f787ba6", version : "d3ab744c52c98b29865cd797");
S16::import(path : "bc2562405aadf9ef18e14f29", version : "888100ef694ea4cd28160f69");
annotation { "Feature Type Name" : "DRW-004 S11 envelope review" }
export const review11 = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 210 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S11::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 addInstance(inst,E1::build,{"name":"E1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(508*pixel,(1755-268)*pixel,8*millimeter))});
 addInstance(inst,E2::build,{"name":"E2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1784*pixel,(1755-324)*pixel,8*millimeter))});
 addInstance(inst,E5::build,{"name":"E5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(370*pixel,(1755-724)*pixel,8*millimeter))});
 addInstance(inst,E6::build,{"name":"E6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1568*pixel,(1755-781)*pixel,8*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "DRW-004 S12 envelope review" }
export const review12 = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 420 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S12::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 addInstance(inst,E3::build,{"name":"E3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(615*pixel,(1755-1275)*pixel,8*millimeter))});
 addInstance(inst,E4::build,{"name":"E4S12","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1687*pixel,(1755-1177)*pixel,8*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "DRW-004 S13 envelope review" }
export const review13 = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 420 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S13::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(420*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 // Sheet 13 review-only annular proxies; source E4 and the oversize cutting template are distinct.
 for (var item in [{"id":"part", "x":675, "y":1137, "outer":50.19}, {"id":"cut", "x":2008, "y":1186, "outer":50.69}])
 {
  const sid = id + item.id + "sketch";
  const ring = newSketchOnPlane(context,sid,{"sketchPlane":plane(vector(item.x*pixel,(1755-item.y)*pixel,8*millimeter),vector(0,0,1))});
  skCircle(ring,"outer",{"center":vector(0,0)*millimeter,"radius":item.outer*millimeter});
  skCircle(ring,"inner",{"center":vector(0,0)*millimeter,"radius":42.5*millimeter});
  skSolve(ring);
  opExtrude(context,id+item.id+"solid",{"entities":qSketchRegion(sid,true),"direction":vector(0,0,1),"endBound":BoundingType.BLIND,"endDepth":1.6*millimeter});
  setProperty(context,{"entities":qCreatedBy(id+item.id+"solid",EntityType.BODY),"propertyType":PropertyType.NAME,"value":item.id == "part" ? "E4 - S13 review proxy" : "E4-cut - S13 template proxy"});
  opDeleteBodies(context,id+item.id+"cleanup",{"entities":qCreatedBy(sid,EntityType.BODY)});
 }

 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "DRW-004 S16 envelope review" }
export const review16 = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 210 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S16::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 addInstance(inst,E8::build,{"name":"E8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(265*pixel,(1755-935)*pixel,8*millimeter))});
 addInstance(inst,E9::build,{"name":"E9","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(632*pixel,(1755-851)*pixel,8*millimeter))});
 addInstance(inst,E10::build,{"name":"E10","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(978*pixel,(1755-880)*pixel,8*millimeter))});
 addInstance(inst,E11::build,{"name":"E11","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1372*pixel,(1755-899)*pixel,8*millimeter))});
 addInstance(inst,E12::build,{"name":"E12","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1778*pixel,(1755-899)*pixel,8*millimeter))});
 addInstance(inst,E13::build,{"name":"E13","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2133*pixel,(1755-899)*pixel,8*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
