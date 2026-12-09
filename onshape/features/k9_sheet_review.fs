FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
K9::import(path : "effff293b43a84c3c10dbce2", version : "af7abd6bda45a231f01bedae");
K10::import(path : "0a2c3f08630ca0f80dd47305", version : "27fc5b8c476ff58ddd23daa7");
K11::import(path : "b2a6096921a6fd4dfd0bf71c", version : "2f60b8aa7af3bbbf1320e287");
L1::import(path : "5ad7540b7e83b0925bb706d4", version : "b307e6a0c9c9ab4d94aafec3");
S19::import(path : "59ba284d6632394201fd85d9", version : "4c9c352455431ebbe0c0ca30");
S18::import(path : "07f1e1b78c7afaca7afb8c58", version : "b28ab385c6d9c418c8790682");
K1::import(path : "8851366ed99314378124982e", version : "9808a69d16cf86d03659e671");
K2::import(path : "82d0ccef44c09b7c3ab7daea", version : "0502c44df22fb1b241dab137");
K3::import(path : "2a72ea6c4e6f8362ac181cce", version : "cc77cbe73fdd0e92340a2135");
K7::import(path : "ee765b0e788a2d9bdb19095d", version : "0aaec24b5692dfa853e61a36");
K8::import(path : "c73a460bbe3865e79df80695", version : "59c34ae2a06198fa6cfebaca");
L2::import(path : "1e753a91b198c082c4dff3ac", version : "2a36abb26dd93601421c31ea");
L3::import(path : "6f7f19b0bb09ac7bd3c0f9d5", version : "710cfd032050c399e97cf237");
L4::import(path : "3a18c724635e203b450609e2", version : "26337784da0de8b8b49ecc60");
L5::import(path : "4ab2a2e533f7869dc11920d8", version : "19341f59fcf2e6d261111751");
L6::import(path : "33d323791ae5cb73f933f1ce", version : "0fe1662521d09ea2d2c7ddad");
M1::import(path : "b5085c665855318c84541561", version : "d83e19a3cb7511a8e036cfc6");
M2::import(path : "49c6b362704bd438fd8f56f9", version : "669e0a55f87e41adeb8ac304");
M3::import(path : "6a879114010c7b3ca21d88dc", version : "c2cb196b956db64ea7be4450");
M4::import(path : "0646ed111c00dbf9d7fc7e99", version : "ae055a901572fdb9e0b6ba4b");
M5::import(path : "2c63d4631992c10b3f1193ee", version : "5b1d2bbef881e67dfd2954bb");
M6::import(path : "ace896e5a94fe6dd87238ede", version : "ff4111ca083c686da4c9b978");
M7::import(path : "6446cd9741dfbd2f53760e21", version : "de88899e1e942c9f76c56e26");
M8::import(path : "0ac5d93ca29eecb361a64fca", version : "63a82a99982b9c2eafba2d3a");
S20::import(path : "0c2927487e97270d00a738e0", version : "2bc2b701b50db7382703d30d");
annotation { "Feature Type Name" : "DRW-004 S18 K9 review" }
export const review18 = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 210 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S18::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 addInstance(inst,K9::build,{"name":"K9","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2303*pixel,(1755-697)*pixel,8*millimeter))});
 addInstance(inst,K10::build,{"name":"K10","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1985*pixel,(1755-1360)*pixel,8*millimeter))});
 addInstance(inst,K11::build,{"name":"K11","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2259*pixel,(1755-1135)*pixel,8*millimeter))});
 addInstance(inst,K1::build,{"name":"K1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(393*pixel,(1755-745)*pixel,8*millimeter))});
 addInstance(inst,K2::build,{"name":"K2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(934*pixel,(1755-704)*pixel,8*millimeter))});
 addInstance(inst,K3::build,{"name":"K3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1170*pixel,(1755-467)*pixel,8*millimeter))});
 addInstance(inst,K7::build,{"name":"K7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1735*pixel,(1755-464)*pixel,8*millimeter))});
 addInstance(inst,K8::build,{"name":"K8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2008*pixel,(1755-688)*pixel,8*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});

annotation { "Feature Type Name" : "DRW-004 S19 L1 review" }
export const review19 = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 210 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S19::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 addInstance(inst,L1::build,{"name":"L1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(445*pixel,(1755-327)*pixel,8*millimeter))});
 addInstance(inst,L2::build,{"name":"L2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1700*pixel,(1755-377)*pixel,8*millimeter))});
 addInstance(inst,L3::build,{"name":"L3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(534*pixel,(1755-973)*pixel,8*millimeter))});
 addInstance(inst,L4::build,{"name":"L4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1042*pixel,(1755-1054)*pixel,8*millimeter))});
 addInstance(inst,L5::build,{"name":"L5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1437*pixel,(1755-1044)*pixel,8*millimeter))});
 addInstance(inst,L6::build,{"name":"L6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1806*pixel,(1755-970)*pixel,8*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});

annotation { "Feature Type Name" : "DRW-004 S20 M1 review" }
export const review20 = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
 const pixel = 210 * millimeter / 2482;
 const sketch = newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(sketch,"sheet",{"blobInfo":S20::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*pixel)}); skSolve(sketch);
 const inst = newInstantiator(id+"parts");
 addInstance(inst,M1::build,{"name":"M1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(394*pixel,(1755-404)*pixel,8*millimeter))});
 addInstance(inst,M2::build,{"name":"M2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1367*pixel,(1755-564)*pixel,8*millimeter))});
 addInstance(inst,M3::build,{"name":"M3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1701*pixel,(1755-598)*pixel,8*millimeter))});
 addInstance(inst,M4::build,{"name":"M4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2035*pixel,(1755-465)*pixel,8*millimeter))});
 addInstance(inst,M5::build,{"name":"M5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2302*pixel,(1755-580)*pixel,8*millimeter))});
 addInstance(inst,M6::build,{"name":"M6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(195*pixel,(1755-1555)*pixel,8*millimeter))});
 addInstance(inst,M7::build,{"name":"M7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(431*pixel,(1755-1571)*pixel,8*millimeter))});
 addInstance(inst,M8::build,{"name":"M8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(934*pixel,(1755-985)*pixel,8*millimeter))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
