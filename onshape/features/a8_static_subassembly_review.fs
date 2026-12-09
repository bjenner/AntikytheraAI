FeatureScript 3112;
import(path : "onshape/std/instantiator.fs", version : "3112.0");
import(path : "onshape/std/common.fs", version : "3112.0");

PIN::import(path : "f3fed23212964e797b6b988b", version : "e9de80366b8b4f2f72912a81");
SHAFT::import(path : "0654e402a9e256854cf80873", version : "67871c8ec5e176affb8dd01d");
DISC::import(path : "769df258780c086c8856adec", version : "37b0ec1d36e575276bd1560e");
SHEET::import(path : "75488a21cdd33ace777571ba", version : "f2cd31b0810c3ac555cfb7dd");

// Sheet 2 shows one through-pin. Sheet 6 lists two. Use one provisionally.
annotation { "Feature Type Name" : "A8 static subassembly review" }
export const a8StaticSubassemblyReview = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Show pin separated" }
        definition.separatePin is boolean;
    }
    {
        const px = 420 * millimeter / 2482;
        const page = newSketchOnPlane(context, id + "page", {
            "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))
        });
        skImage(page, "image", { "blobInfo" : SHEET::BLOB_DATA,
            "firstCorner" : vector(0, 0) * millimeter,
            "secondCorner" : vector(420 * millimeter, 1755 * px) });
        skSolve(page);
        const origin = vector(598 * px, (1755 - 1302) * px, 65 * millimeter);
        const zAxis = line(vector(0, 0, 0) * millimeter, vector(0, 0, 1));
        const yAxis = line(vector(0, 0, 0) * millimeter, vector(0, 1, 0));
        const xAxis = line(vector(0, 0, 0) * millimeter, vector(1, 0, 0));
        const presentation = transform(origin) * rotationAround(zAxis, 3 * degree) * rotationAround(yAxis, 77 * degree);
        var pinY = -5.5;
        if (definition.separatePin)
            pinY = 12;
        const pinPlacement = transform(vector(0, pinY, 43.8) * millimeter) * rotationAround(xAxis, -90 * degree);
        const solids = qBodyType(qEverything(EntityType.BODY), BodyType.SOLID);
        const inst = newInstantiator(id + "parts");
        addInstance(inst, DISC::build, { "name" : "A10", "partQuery" : solids, "transform" : presentation });
        addInstance(inst, SHAFT::build, { "name" : "A9", "partQuery" : solids, "transform" : presentation });
        addInstance(inst, PIN::build, { "name" : "A8", "partQuery" : solids, "transform" : presentation * pinPlacement });
        instantiate(context, inst);
        setProperty(context, { "entities" : solids, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.55, 0.9, 0.45) });
    });
