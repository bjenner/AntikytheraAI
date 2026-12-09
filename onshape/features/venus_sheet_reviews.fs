FeatureScript 3112;
// SPDX-License-Identifier: MIT
// Review-only linked envelopes. Positions approximate raster view centers.
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
VEN1::import(path : "f67a751d7c810babbac6ad92", version : "85bbb5d5d6d891ff18e32617");
VEN2::import(path : "6d5f5f6b25de8092ca977379", version : "f795e799aa9de72980e1bbb7");
VEN3::import(path : "7941a8e1161eabd6bd134c7e", version : "eb416470af80dd17b42f8128");
VEN4::import(path : "956d4ee5fb0ff5f0a100be35", version : "308eadf928c24ee5890912eb");
VEN5::import(path : "7bd6531244ef29b1fa9f668e", version : "492f046cc41e61b92f4946e4");
VEN6::import(path : "42c7c5323ff697c7e3b6fe26", version : "d2ec3f9d72592bedcf999444");
VEN7::import(path : "765f753f070ec512fa1beafa", version : "41e76ce12718881b2d379539");
VEN8::import(path : "d5f4587a49ee95a5c5ff3693", version : "4f656b82dc8c436be3564c7e");
VEN9::import(path : "48749c54aae6bd2cc2ef14ce", version : "e8353e2415dac939c8d5b1d8");
VEN10::import(path : "fca19cef9fa84f50cf106cd7", version : "90aa7f106df015850da9dc77");
VEN12::import(path : "72cf0ae7deb7a50d3a2a331a", version : "17e09983a6c5120d8475fec4");
VEN13::import(path : "9a077c6b72cd78b519fb8948", version : "e35a35388ecdda92e7aa85a4");
VEN14::import(path : "1617ffac7f8106199b0e74bc", version : "ac7045249fbfac263aabe685");
VEN15::import(path : "a1dc0aef105856629a2bac86", version : "b27376d35162e2eb98c732ad");
VEN16::import(path : "f9509462d45967d0fc78ceac", version : "d4b73590fc527bfc810b197b");
VEN17::import(path : "f145acee3208e60d46b8448a", version : "6bd09b5adf0ce7f2c29c9d65");
VEN18::import(path : "42f5e62a95a5952646547179", version : "a9ece8a0893e3f0eb9fb486e");
VEN19::import(path : "694f26ff81ce34813e815863", version : "66ce471df8e51a23170e65e5");
VEN20::import(path : "0a8cf1b4e11f2abca4e3d33d", version : "d247adff990ff793d79618fe");
VEN21::import(path : "d37802847e211367e6e16919", version : "ee379bd3bcab421a8e9b9759");
VEN22::import(path : "26a04ec05c7e10a1252c1fcb", version : "b4a064a2513c2aa76258754f");
VEN23::import(path : "31d211a066c7e4e895c85ffb", version : "e11f164fca11cf1c3b718862");
VEN24::import(path : "177e6565f8c1641367587191", version : "6ee0859856217fb6ff2a0de1");
VEN25::import(path : "efa285fe91f28cff8e7b1588", version : "7877d6a203004fb700810c5b");
S4::import(path : "5679e45832626a3e463f89d5", version : "76c994e9616381a67ebba15e");
S5::import(path : "8c480d8131bc174525534924", version : "3aaba52d911347e668fe95c1");
S6::import(path : "566abbf4c98dafee341f21a6", version : "5de26df5f9106a97c7adcc87");
S7::import(path : "5ebe4c6696ea18100bfebc42", version : "6996d9567fcbfdfd9cd1c5d2");
S8::import(path : "84d8140e569cfc623c86545e", version : "00a5e557b6c99bee4500e888");
S9::import(path : "3b5f06cc5480a915f07fe742", version : "9df314f990be2e940a53310d");
annotation { "Feature Type Name" : "Venus S4 review" }
export const venusS4=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S4::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,VEN1::build,{"name":"VEN1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(514*px,(1755-661)*px,4*millimeter))});
addInstance(inst,VEN2::build,{"name":"VEN2","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(969*px,(1755-647)*px,4*millimeter))});
addInstance(inst,VEN5::build,{"name":"VEN5","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1499*px,(1755-762)*px,4*millimeter))});
addInstance(inst,VEN6::build,{"name":"VEN6","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2056*px,(1755-770)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Venus S5 review" }
export const venusS5=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,VEN3::build,{"name":"VEN3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(464*px,(1755-909)*px,4*millimeter))});
addInstance(inst,VEN7::build,{"name":"VEN7","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(824*px,(1755-897)*px,4*millimeter))});
addInstance(inst,VEN8::build,{"name":"VEN8","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1526*px,(1755-894)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Venus S6 review" }
export const venusS6=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S6::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,VEN4::build,{"name":"VEN4","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(487*px,(1755-904)*px,4*millimeter))});
addInstance(inst,VEN9::build,{"name":"VEN9","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(403*px,(1755-1220)*px,4*millimeter))});
addInstance(inst,VEN10::build,{"name":"VEN10","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1144*px,(1755-967.5)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Venus S7 review" }
export const venusS7=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S7::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,VEN15::build,{"name":"VEN15","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(506*px,(1755-1255)*px,4*millimeter))});
addInstance(inst,VEN16::build,{"name":"VEN16","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1100*px,(1755-709)*px,4*millimeter))});
addInstance(inst,VEN17::build,{"name":"VEN17","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1181*px,(1755-1525)*px,4*millimeter))});
addInstance(inst,VEN18::build,{"name":"VEN18","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1549*px,(1755-879)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Venus S8 review" }
export const venusS8=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S8::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,VEN19::build,{"name":"VEN19","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(384*px,(1755-982.5)*px,4*millimeter))});
addInstance(inst,VEN20::build,{"name":"VEN20","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(972*px,(1755-363)*px,4*millimeter))});
addInstance(inst,VEN21::build,{"name":"VEN21","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(984*px,(1755-887)*px,4*millimeter))});
addInstance(inst,VEN22::build,{"name":"VEN22","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1291*px,(1755-382)*px,4*millimeter))});
addInstance(inst,VEN23::build,{"name":"VEN23","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1300*px,(1755-885)*px,4*millimeter))});
addInstance(inst,VEN24::build,{"name":"VEN24","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1778*px,(1755-583)*px,4*millimeter))});
addInstance(inst,VEN25::build,{"name":"VEN25","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(2230*px,(1755-615)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
annotation { "Feature Type Name" : "Venus S9 review" }
export const venusS9=defineFeature(function(context is Context,id is Id,definition is map) precondition {} {
const px=210*millimeter/2482;
const s=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
skImage(s,"image",{"blobInfo":S9::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)});skSolve(s);
const inst=newInstantiator(id+"parts");
addInstance(inst,VEN12::build,{"name":"VEN12","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(312*px,(1755-1224)*px,4*millimeter))});
addInstance(inst,VEN13::build,{"name":"VEN13","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(831*px,(1755-844.5)*px,4*millimeter))});
addInstance(inst,VEN14::build,{"name":"VEN14","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":transform(vector(1965*px,(1755-612)*px,4*millimeter))});
instantiate(context,inst);
setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.35)});
});
