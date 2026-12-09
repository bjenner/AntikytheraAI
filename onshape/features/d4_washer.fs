FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
annotation { "Feature Type Name" : "D4 washer envelope" }
export const d4washer = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {}
    {
        const s = newSketchOnPlane(context, id + "section", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skCircle(s, "outer", {"center" : vector(0, 0) * millimeter, "radius" : 6 * millimeter});
        skCircle(s, "inner", {"center" : vector(0, 0) * millimeter, "radius" : 2.5 * millimeter});
        skSolve(s);
        opExtrude(context, id + "solid", {"entities" : qSketchRegion(id + "section", true), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : 0.1 * millimeter});
        setProperty(context, {"entities" : qCreatedBy(id + "solid", EntityType.BODY), "propertyType" : PropertyType.NAME, "value" : "D4 - static envelope"});
        opDeleteBodies(context, id + "cleanup", {"entities" : qCreatedBy(id + "section", EntityType.BODY)});
    });
