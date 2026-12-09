FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
C1::import(path : "c621102fe9345f47f3889618", version : "d61c9dc6723dbf0f700e337c");
Sheet::import(path : "24d488210317912ed52c50a3", version : "ec7550dc8b8c7ab493c5aef2");
annotation { "Feature Type Name" : "DRW-004 S09 C1 review" }
export const c1review = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {}
    {
        const pixel = 210 * millimeter / 2482;
        const sketch = newSketchOnPlane(context, id + "page", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skImage(sketch, "sheet", {"blobInfo" : Sheet::BLOB_DATA, "firstCorner" : vector(0, 0) * millimeter, "secondCorner" : vector(210 * millimeter, 1755 * pixel)});
        skSolve(sketch);
        const inst = newInstantiator(id + "parts");
        addInstance(inst, C1::build, {"name" : "C1", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(912 * pixel, (1755 - 414) * pixel, 8 * millimeter))});
        instantiate(context, inst);
        setProperty(context, {"entities" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.55, 0.9, 0.35)});
    });
