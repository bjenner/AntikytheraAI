FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
B11::import(path : "af6b3d0f38c6a7c1fa2c7de8", version : "6f3860347e1374a83f67558c");
B12::import(path : "fd084003860a4de28c1939d2", version : "b27fee1446b26c5207f63a49");
B13::import(path : "de6d8699aa65bf3ffeb3f866", version : "7fa6df42e74a0ce4436e0999");
B14::import(path : "82120b7bbfa4806012605c98", version : "7aaab58e49182c7cf1204181");
B15::import(path : "ff84b2109ab8bb68fcbb187b", version : "5be7fb3a323bedb3c41c9f41");
B16::import(path : "433bbde1a28849504dd7dc24", version : "24a52618be42229ba6663be2");
Sheet::import(path : "a742edfe72751aefbcfef63c", version : "daeb33032f48fe17b26415a9");
B17::import(path : "c107fe54c44d51a40e3858b8", version : "e374c3e72c90996c820972e3");
Sheet10::import(path : "c8f2c6f263bfffafb48f9227", version : "35216be4fac2ec4ebaf7e900");
B18::import(path : "2d36efa58e81d8e792e072ad", version : "c79a83db3ce978ec152794bf");
annotation { "Feature Type Name" : "DRW-002 S09 B11 review" }
export const b11review = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {}
    {
        const pixel = 210 * millimeter / 2482;
        const sketch = newSketchOnPlane(context, id + "page", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skImage(sketch, "sheet", {"blobInfo" : Sheet::BLOB_DATA, "firstCorner" : vector(0, 0) * millimeter, "secondCorner" : vector(210 * millimeter, 1755 * pixel)});
        skSolve(sketch);
        const inst = newInstantiator(id + "parts");
        addInstance(inst, B11::build, {"name" : "B11", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(519 * pixel, (1755 - 714) * pixel, 8 * millimeter))});
        addInstance(inst, B12::build, {"name" : "B12", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(978 * pixel, (1755 - 581) * pixel, 8 * millimeter))});
        addInstance(inst, B13::build, {"name" : "B13", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1332 * pixel, (1755 - 657) * pixel, 8 * millimeter))});
        addInstance(inst, B14::build, {"name" : "B14", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1661 * pixel, (1755 - 486) * pixel, 8 * millimeter))});
        addInstance(inst, B15::build, {"name" : "B15", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(2012 * pixel, (1755 - 379) * pixel, 8 * millimeter)) * rotationAround(line(vector(0, 0, 0) * millimeter, vector(1, 0, 0)), 90 * degree)});
        addInstance(inst, B16::build, {"name" : "B16", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1993 * pixel, (1755 - 994) * pixel, 8 * millimeter))});
        instantiate(context, inst);
        setProperty(context, {"entities" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.55, 0.9, 0.35)});
    });

annotation { "Feature Type Name" : "DRW-002 S10 B17 review" }
export const b17review = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {}
    {
        const pixel = 210 * millimeter / 2482;
        const sketch = newSketchOnPlane(context, id + "page10", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skImage(sketch, "sheet10", {"blobInfo" : Sheet10::BLOB_DATA, "firstCorner" : vector(0, 0) * millimeter, "secondCorner" : vector(210 * millimeter, 1755 * pixel)});
        skSolve(sketch);
        const inst = newInstantiator(id + "parts10");
        addInstance(inst, B17::build, {"name" : "B17", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1997 * pixel, (1755 - 1429) * pixel, 8 * millimeter))});
        addInstance(inst, B18::build, {"name" : "B18", "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "transform" : transform(vector(1162 * pixel, (1755 - 441) * pixel, 8 * millimeter))});
        instantiate(context, inst);
        setProperty(context, {"entities" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.55, 0.9, 0.35)});
    });
