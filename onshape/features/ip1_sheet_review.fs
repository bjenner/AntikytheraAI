FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
Plate::import(path : "35bf55b79f206bc41a00e348", version : "6271c163a0ce1c8069379328");
Sheet::import(path : "0e00af26df20fe61d0deb70c", version : "102645a743f1db077a73823b");
annotation { "Feature Type Name" : "DRW-004 S08 IP1 review" }
export const ip1review = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {}
    {
        const pixel = 420 * millimeter / 2482;
        const sketch = newSketchOnPlane(context, id + "page", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skImage(sketch, "sheet", {"blobInfo" : Sheet::BLOB_DATA, "firstCorner" : vector(0, 0) * millimeter, "secondCorner" : vector(420 * millimeter, 1755 * pixel)});
        skSolve(sketch);
        const inst = newInstantiator(id + "parts");
        addInstance(inst, Plate::build, {"name" : "IP1", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1240 * pixel, (1755 - 877) * pixel, 8 * millimeter))});
        instantiate(context, inst);
        setProperty(context, {"entities" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.55, 0.9, 0.35)});
    });
