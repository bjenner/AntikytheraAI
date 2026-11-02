FeatureScript 1890;
import(path : "onshape/std/common.fs", version : "1890.0");
// SPDX-License-Identifier: MIT
// Virtual gear envelope. Counts are motion metadata, not generated teeth.
// Nominal source dimensions only. Physical tooth contact and manufacturing deferred.
annotation { "Feature Type Name" : "AK virtual gear disc", "Feature Name Template" : "#partId - virtual disc" }
export const akVirtualGearDisc = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Stable part ID", "Default" : "A1" }
        definition.partId is string;
        annotation { "Name" : "Source tooth count" }
        isInteger(definition.teeth, { (unitless) : [1, 48, 1000] } as IntegerBoundSpec);
        annotation { "Name" : "Envelope radius" }
        isLength(definition.radius, { (millimeter) : [0.001, 14.1, 1000] } as LengthBoundSpec);
        annotation { "Name" : "Thickness" }
        isLength(definition.thickness, { (millimeter) : [0.001, 2, 1000] } as LengthBoundSpec);
        annotation { "Name" : "Simplified circular bore diameter (0 = omitted)" }
        isLength(definition.bore, { (millimeter) : [0, 0, 1000] } as LengthBoundSpec);
    }
    {
        if (definition.bore >= 2 * definition.radius)
            throw regenError("Bore diameter must be smaller than the envelope diameter.", ["bore"]);
        const section = newSketchOnPlane(context, id + "section", {
                    "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))
                });
        skCircle(section, "outer", { "center" : vector(0, 0) * millimeter, "radius" : definition.radius });
        skSolve(section);
        opExtrude(context, id + "disc", {
                    "entities" : qSketchRegion(id + "section"),
                    "direction" : vector(0, 0, 1),
                    "endBound" : BoundingType.BLIND,
                    "endDepth" : definition.thickness
                });
        if (definition.bore > 0 * millimeter) {
            const hole = newSketchOnPlane(context, id + "holeSection", {
                        "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))
                    });
            skCircle(hole, "bore", { "center" : vector(0, 0) * millimeter, "radius" : definition.bore / 2 });
            skSolve(hole);
            opExtrude(context, id + "holeTool", {
                        "entities" : qSketchRegion(id + "holeSection"),
                        "direction" : vector(0, 0, 1),
                        "endBound" : BoundingType.BLIND,
                        "endDepth" : definition.thickness
                    });
            opBoolean(context, id + "cutBore", {
                        "tools" : qCreatedBy(id + "holeTool", EntityType.BODY),
                        "targets" : qCreatedBy(id + "disc", EntityType.BODY),
                        "operationType" : BooleanOperationType.SUBTRACTION
                    });
        }
        const body = qCreatedBy(id + "disc", EntityType.BODY);
        setProperty(context, { "entities" : body, "propertyType" : PropertyType.NAME,
                    "value" : definition.partId ~ " - virtual gear envelope" });
        setProperty(context, { "entities" : body, "propertyType" : PropertyType.DESCRIPTION,
                    "value" : "VIRTUAL ONLY; " ~ definition.teeth ~ " source teeth; no tooth geometry; no hub/key/axial tooth form; assembly offsets separate." });
        opMateConnector(context, id + "axis", {
                    "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)),
                    "owner" : body
                });
        opDeleteBodies(context, id + "cleanup", {
                    "entities" : qUnion([qCreatedBy(id + "section", EntityType.BODY), qCreatedBy(id + "holeSection", EntityType.BODY)])
                });
    });
