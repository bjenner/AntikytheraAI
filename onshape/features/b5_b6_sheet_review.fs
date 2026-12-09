FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
B5::import(path : "32b3fd81271146a7e3bfcc03", version : "c99f6f3c972c388e32201a49");
B6::import(path : "150c3f14234a9a064b1e1563", version : "45241f8744c7c49ad007c0bc");
Sheet::import(path : "c224e8a45928c6047d230832", version : "343705ec7e5c7b139e59c39c");
// Review-only: preliminary calibration and placements; owner geometry remains unchanged.
annotation { "Feature Type Name" : "DRW-002 S07 B5 B6 review" }
export const b5b6review = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {}
    {
        const pixel = 210 * millimeter / 2482;
        const sketch = newSketchOnPlane(context, id + "page", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skImage(sketch, "sheet", {"blobInfo" : Sheet::BLOB_DATA, "firstCorner" : vector(0, 0) * millimeter, "secondCorner" : vector(210 * millimeter, 1755 * pixel)});
        skSolve(sketch);
        const inst = newInstantiator(id + "parts");
        const turn = rotationAround(line(vector(0, 0, 0) * millimeter, vector(1, 0, 0)), 90 * degree);
        addInstance(inst, B5::build, {"name" : "B5", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(690 * pixel, (1755 - 914) * pixel, 8 * millimeter)) * turn});
        addInstance(inst, B6::build, {"name" : "B6", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1867 * pixel, (1755 - 1045) * pixel, 8 * millimeter)) * turn});
        instantiate(context, inst);
        setProperty(context, {"entities" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.55, 0.9, 0.35)});
    });
