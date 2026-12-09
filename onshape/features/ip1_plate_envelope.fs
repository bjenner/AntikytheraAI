FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
annotation { "Feature Type Name" : "IP1 plate envelope", "Feature Name Template" : "IP1 - envelope" }
export const ip1Envelope = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Width" }
        isLength(definition.width, { (millimeter) : [0.001, 318, 2000] } as LengthBoundSpec);
        annotation { "Name" : "Height" }
        isLength(definition.depth, { (millimeter) : [0.001, 184, 2000] } as LengthBoundSpec);
        annotation { "Name" : "Thickness" }
        isLength(definition.thickness, { (millimeter) : [0.001, 2, 2000] } as LengthBoundSpec);
    }
    {
        const sketch = newSketchOnPlane(context, id + "section", {"sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))});
        skRectangle(sketch, "plate", {"firstCorner" : vector(-definition.width / 2, -definition.depth / 2), "secondCorner" : vector(definition.width / 2, definition.depth / 2)});
        skSolve(sketch);
        opExtrude(context, id + "solid", {"entities" : qSketchRegion(id + "section"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : definition.thickness});
        setProperty(context, {"entities" : qCreatedBy(id + "solid", EntityType.BODY), "propertyType" : PropertyType.NAME, "value" : "IP1 - static envelope"});
        opDeleteBodies(context, id + "cleanup", {"entities" : qCreatedBy(id + "section", EntityType.BODY)});
    });
