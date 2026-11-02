FeatureScript 1890;
import(path : "onshape/std/common.fs", version : "1890.0");
// SPDX-License-Identifier: MIT
// A12 static bounding box: larger hole center at XY origin, bottom Z = 0.
// Dimensions are provisional envelope interpretations; see dimension register.
annotation { "Feature Type Name" : "AK A12 provisional envelope" }
export const akA12Envelope = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Length (provisional)" }
        isLength(definition.length, { (millimeter) : [0.001, 29, 1000] } as LengthBoundSpec);
        annotation { "Name" : "Width (estimated)" }
        isLength(definition.width, { (millimeter) : [0.001, 10, 1000] } as LengthBoundSpec);
        annotation { "Name" : "Thickness" }
        isLength(definition.thickness, { (millimeter) : [0.001, 1, 1000] } as LengthBoundSpec);
        annotation { "Name" : "Left extent from pivot (provisional)" }
        isLength(definition.left, { (millimeter) : [0.001, 7, 1000] } as LengthBoundSpec);
    }
    {
        if (definition.left >= definition.length)
            throw regenError("Left extent must be less than total length.", ["left", "length"]);
        const sketch = newSketchOnPlane(context, id + "section", {
                    "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1)) });
        skRectangle(sketch, "bounds", {
                    "firstCorner" : vector(-definition.left, -definition.width / 2),
                    "secondCorner" : vector(definition.length - definition.left, definition.width / 2) });
        skSolve(sketch);
        opExtrude(context, id + "solid", { "entities" : qSketchRegion(id + "section"),
                    "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : definition.thickness });
        const body = qCreatedBy(id + "solid", EntityType.BODY);
        setProperty(context, { "entities" : body, "propertyType" : PropertyType.NAME, "value" : "A12 - provisional static envelope" });
        setProperty(context, { "entities" : body, "propertyType" : PropertyType.DESCRIPTION,
                    "value" : "STATIC ENVELOPE; approximate bounds, dimensions pending verification; holes omitted." });
        opMateConnector(context, id + "pivot", { "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)), "owner" : body });
        opDeleteBodies(context, id + "cleanup", { "entities" : qCreatedBy(id + "section", EntityType.BODY) });
    });
