FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
annotation { "Feature Type Name" : "C1 gear envelope", "Feature Name Template" : "C1 - envelope" }
export const c1Envelope = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Outside diameter" }
        isLength(definition.diameter, { (millimeter) : [0.001, 19.64, 2000] } as LengthBoundSpec);
        annotation { "Name" : "Thickness" }
        isLength(definition.thickness, { (millimeter) : [0.001, 2, 2000] } as LengthBoundSpec);
    }
    {
        const sketch = newSketchOnPlane(context, id + "section", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skCircle(sketch, "disc", {"center" : vector(0, 0) * millimeter, "radius" : definition.diameter / 2});
        skSolve(sketch);
        opExtrude(context, id + "solid", {"entities" : qSketchRegion(id + "section"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : definition.thickness});
        setProperty(context, {"entities" : qCreatedBy(id + "solid", EntityType.BODY), "propertyType" : PropertyType.NAME, "value" : "C1 - static envelope"});
        opDeleteBodies(context, id + "cleanup", {"entities" : qCreatedBy(id + "section", EntityType.BODY)});
    });
