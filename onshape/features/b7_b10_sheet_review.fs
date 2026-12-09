FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
B7::import(path : "3f6438b07efcd8fa29ccd784", version : "921cac25eaf0847811979831");
B8::import(path : "38160da2f0d4682aabb4e494", version : "325b8e70948a0943c4e1e85c");
B9::import(path : "3973607065dfa84ef7107474", version : "bda84e794a4f5fa5c9978e35");
B10::import(path : "4e8c9147022dfbe64ce985ab", version : "94d7fb90d6f9513bf208eda7");
Sheet::import(path : "37ba3884f25cd1f4ad3dfd78", version : "3c293e0cfa5cc1052a822092");
annotation { "Feature Type Name" : "DRW-002 S08 envelope review" }
export const sheet8review = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {}
    {
        const pixel = 210 * millimeter / 2482;
        const sketch = newSketchOnPlane(context, id + "page", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skImage(sketch, "sheet", {"blobInfo" : Sheet::BLOB_DATA, "firstCorner" : vector(0, 0) * millimeter, "secondCorner" : vector(210 * millimeter, 1755 * pixel)});
        skSolve(sketch);
        const inst = newInstantiator(id + "parts");
        place(inst, B7::build, "B7", 397, 654, pixel);
        place(inst, B8::build, "B8", 939, 594, pixel);
        place(inst, B9::build, "B9", 1331, 575, pixel);
        place(inst, B10::build, "B10", 1862, 1027, pixel);
        instantiate(context, inst);
        setProperty(context, {"entities" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.55, 0.9, 0.35)});
    });
function place(inst is Instantiator, build is function, name is string, x is number, y is number, pixel is ValueWithUnits) {
    addInstance(inst, build, {"name" : name, "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(x * pixel, (1755 - y) * pixel, 8 * millimeter))});
}
