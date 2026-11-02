FeatureScript 1890;
import(path : "onshape/std/common.fs", version : "1890.0");
// SPDX-License-Identifier: MIT
// Static envelopes only. Bottom face Z=0; rotational axis / box XY center at origin.
annotation { "Feature Type Name" : "AK cylinder or ring envelope", "Feature Name Template" : "#partId - envelope" }
export const akCylinderEnvelope = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Stable part ID", "Default" : "A2" }
        definition.partId is string;
        annotation { "Name" : "Outside diameter" }
        isLength(definition.diameter, { (millimeter) : [0.001, 16, 2000] } as LengthBoundSpec);
        annotation { "Name" : "Axial length" }
        isLength(definition.height, { (millimeter) : [0.001, 0.7, 2000] } as LengthBoundSpec);
        annotation { "Name" : "Ring inside diameter (0 = solid cylinder)" }
        isLength(definition.inside, { (millimeter) : [0, 10, 2000] } as LengthBoundSpec);
    }
    {
        if (definition.inside >= definition.diameter)
            throw regenError("Inside diameter must be smaller than outside diameter.", ["inside"]);
        const sketch = newSketchOnPlane(context, id + "section", {
                    "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1)) });
        skCircle(sketch, "outside", { "center" : vector(0, 0) * millimeter, "radius" : definition.diameter / 2 });
        if (definition.inside > 0 * millimeter)
            skCircle(sketch, "inside", { "center" : vector(0, 0) * millimeter, "radius" : definition.inside / 2 });
        skSolve(sketch);
        opExtrude(context, id + "solid", { "entities" : qSketchRegion(id + "section", true),
                    "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : definition.height });
        finishEnvelope(context, id, definition.partId);
    });

annotation { "Feature Type Name" : "AK box envelope", "Feature Name Template" : "#partId - envelope" }
export const akBoxEnvelope = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Stable part ID", "Default" : "A4" }
        definition.partId is string;
        annotation { "Name" : "X width" }
        isLength(definition.width, { (millimeter) : [0.001, 16, 2000] } as LengthBoundSpec);
        annotation { "Name" : "Y depth" }
        isLength(definition.depth, { (millimeter) : [0.001, 8, 2000] } as LengthBoundSpec);
        annotation { "Name" : "Z height" }
        isLength(definition.height, { (millimeter) : [0.001, 34.2, 2000] } as LengthBoundSpec);
    }
    {
        const sketch = newSketchOnPlane(context, id + "section", {
                    "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1)) });
        skRectangle(sketch, "box", {
                    "firstCorner" : vector(-definition.width / 2, -definition.depth / 2),
                    "secondCorner" : vector(definition.width / 2, definition.depth / 2) });
        skSolve(sketch);
        opExtrude(context, id + "solid", { "entities" : qSketchRegion(id + "section"),
                    "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : definition.height });
        finishEnvelope(context, id, definition.partId);
    });

function finishEnvelope(context is Context, id is Id, partId is string) {
    const body = qCreatedBy(id + "solid", EntityType.BODY);
    setProperty(context, { "entities" : body, "propertyType" : PropertyType.NAME,
                "value" : partId ~ " - static envelope" });
    setProperty(context, { "entities" : body, "propertyType" : PropertyType.DESCRIPTION,
                "value" : "STATIC ENVELOPE ONLY; dimension provenance in project catalog; fine features omitted; not for manufacture." });
    opMateConnector(context, id + "datum", {
                "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)), "owner" : body });
    opDeleteBodies(context, id + "cleanup", { "entities" : qCreatedBy(id + "section", EntityType.BODY) });
}
