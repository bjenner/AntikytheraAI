FeatureScript 3112;
// SPDX-License-Identifier: MIT
// Static assembly review: source callout a4 conflicts with cylindrical A3 detail.
// Keep placements synchronized with onshape/assemblies/a1_subassembly.json.
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");

A1::import(path : "18a6631fc3737158724d366f", version : "12f670b36842696b89ba7883");
A3::import(path : "e83d42673422f0f2738daa18", version : "4a337b55152256843765ee1f");
S5::import(path : "9b8433a698f339c95fd4e934", version : "31157d6d4a66abb8e1cf8f0c");

annotation { "Feature Type Name" : "A1 static subassembly review" }
export const a1StaticSubassemblyReview = defineFeature(function(context is Context,id is Id,definition is map)
precondition {
 annotation { "Name" : "A3 keyed end reference" }
 isLength(definition.hubLength, { (millimeter) : [0.001,16.6,1000] } as LengthBoundSpec);
 annotation { "Name" : "Provisional keyed insertion" }
 isLength(definition.insertion, { (millimeter) : [0,2,1000] } as LengthBoundSpec);
}
{
 if (definition.insertion > definition.hubLength) throw regenError("Insertion exceeds hub envelope length.",["insertion"]);
 const px=210*millimeter/2482;
 const page=newSketchOnPlane(context,id+"page",{"sketchPlane":plane(vector(0,0,0)*millimeter,vector(0,0,1))});
 skImage(page,"image",{"blobInfo":S5::BLOB_DATA,"firstCorner":vector(0,0)*millimeter,"secondCorner":vector(210*millimeter,1755*px)}); skSolve(page);
 const presentation=transform(vector(208*px,(1755-1445)*px,20*millimeter))*rotationAround(line(vector(0,0,0)*millimeter,vector(0,0,1)),-12*degree)*rotationAround(line(vector(0,0,0)*millimeter,vector(0,1,0)),-70*degree);
 const inst=newInstantiator(id+"parts");
 addInstance(inst,A1::build,{"name":"A1","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":presentation});
 addInstance(inst,A3::build,{"name":"A3","partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"transform":presentation*transform(vector(0*millimeter,0*millimeter,definition.insertion-definition.hubLength))});
 instantiate(context,inst);
 setProperty(context,{"entities":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID),"propertyType":PropertyType.APPEARANCE,"value":color(0.15,0.55,0.9,0.45)});
});
