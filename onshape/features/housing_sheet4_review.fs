FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
H2::import(path : "5d482f01df0715be8e15ab6d", version : "48a8c440a0d8c8c29f1ec511");
S4::import(path : "8821034e04715f02ed5c5e67", version : "ae97c2a1e06bbc4116e2dee0");
annotation { "Feature Type Name" : "Housing S04 HOU2 review" }
export const housingReview = defineFeature(function(context is Context, id is Id, definition is map) precondition {} {
    const px = 420 * millimeter / 2482;
    const s = newSketchOnPlane(context, id + "page", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
    skImage(s, "image", {"blobInfo" : S4::BLOB_DATA, "firstCorner" : vector(0, 0) * millimeter, "secondCorner" : vector(420 * millimeter, 1755 * px)});
    skSolve(s);
    const inst = newInstantiator(id + "parts");
    addInstance(inst, H2::build, {"name" : "HOU2", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1406 * px, (1755 - 730) * px, 4 * millimeter))});
    instantiate(context, inst);
    setProperty(context, {"entities" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.55, 0.9, 0.35)});
});
