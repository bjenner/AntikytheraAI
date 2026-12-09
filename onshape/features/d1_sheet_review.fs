FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
D1::import(path : "6b62cf3d2e4c754a11337ade", version : "635265acf6d0b44b2bf07dcc");
D2::import(path : "6517b6fa227cf7075090bc1c", version : "c0ffeab0cb17f50ec418fbfe");
D3::import(path : "e1d4398bdbeae78b3100b7b5", version : "7599c2494202a35826a71067");
D4::import(path : "4bc9f2c44b977a86c548acac", version : "01f3314372e9e716f060802d");
D5::import(path : "2e957d30a6a9ecf7ef3db4af", version : "f824009573fccc5bf3d40598");
D6::import(path : "65c163da26dbff69c89962d6", version : "abfd56011d7a98478c663a2a");
Sheet::import(path : "228a8a69648bc159221dcc0a", version : "671cb20c9f3af0aeed3d44bd");
annotation { "Feature Type Name" : "DRW-004 S10 D1 review" }
export const d1review = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {}
    {
        const pixel = 210 * millimeter / 2482;
        const sketch = newSketchOnPlane(context, id + "page", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skImage(sketch, "sheet", {"blobInfo" : Sheet::BLOB_DATA, "firstCorner" : vector(0, 0) * millimeter, "secondCorner" : vector(210 * millimeter, 1755 * pixel)});
        skSolve(sketch);
        const inst = newInstantiator(id + "parts");
        addInstance(inst, D1::build, {"name" : "D1", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(295 * pixel, (1755 - 628) * pixel, 8 * millimeter))});
        addInstance(inst, D2::build, {"name" : "D2", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1126 * pixel, (1755 - 1267) * pixel, 8 * millimeter))});
        addInstance(inst, D3::build, {"name" : "D3", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(302 * pixel, (1755 - 1030) * pixel, 8 * millimeter))});
        addInstance(inst, D4::build, {"name" : "D4", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1766 * pixel, (1755 - 502) * pixel, 8 * millimeter))});
        addInstance(inst, D5::build, {"name":"D5", "partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID), "transform":transform(vector(1758*pixel,(1755-942)*pixel,8*millimeter))});
        addInstance(inst, D6::build, {"name":"D6", "partQuery":qBodyType(qEverything(EntityType.BODY),BodyType.SOLID), "transform":transform(vector(2167*pixel,(1755-493)*pixel,8*millimeter))});
        instantiate(context, inst);
        setProperty(context, {"entities" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.55, 0.9, 0.35)});
    });
