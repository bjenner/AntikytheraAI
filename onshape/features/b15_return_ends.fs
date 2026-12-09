FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
// B15 return length is an estimate; this feature is specific to the B15 Part Studio.
annotation { "Feature Type Name" : "B15 return ends" }
export const b15returns = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Wire diameter" }
        isLength(definition.diameter, { (millimeter) : [0.01, 0.4, 10] } as LengthBoundSpec);
        annotation { "Name" : "Overall span" }
        isLength(definition.span, { (millimeter) : [1, 17, 1000] } as LengthBoundSpec);
        annotation { "Name" : "Return length (estimated)" }
        isLength(definition.returnLength, { (millimeter) : [0.1, 0.9, 100] } as LengthBoundSpec);
    }
    {
        if (definition.span <= definition.diameter)
            throw regenError("Span must exceed wire diameter.");
        for (var i = 0; i < 2; i += 1) {
            var z = i == 0 ? definition.diameter / 2 : definition.span - definition.diameter / 2;
            var sketchId = id + ("section" ~ i);
            var s = newSketchOnPlane(context, sketchId, {"sketchPlane" : plane(vector(-definition.diameter / 4, 0 * millimeter, z), vector(1, 0, 0))});
            skCircle(s, "circle", {"center" : vector(0, 0) * millimeter, "radius" : definition.diameter / 2});
            skSolve(s);
            opExtrude(context, id + ("return" ~ i), {"entities" : qSketchRegion(sketchId), "direction" : vector(1, 0, 0), "endBound" : BoundingType.BLIND, "endDepth" : definition.returnLength + definition.diameter / 4});
        }
        opBoolean(context, id + "union", {"tools" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "operationType" : BooleanOperationType.UNION});
        opDeleteBodies(context, id + "cleanup", {"entities" : qUnion([qCreatedBy(id + "section0", EntityType.BODY), qCreatedBy(id + "section1", EntityType.BODY)])});
    });
