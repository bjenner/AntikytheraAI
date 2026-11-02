FeatureScript 1890;
import(path : "onshape/std/common.fs", version : "1890.0");
// SPDX-License-Identifier: MIT
// Experimental radial-profile blank v0.1. No bore, keying, hub, or axial tooth form.
// Circular repetition of a piecewise-linear section, not an involute generator.
annotation { "Feature Type Name" : "Antikythera profile blank (experimental)" }
export const antikytheraProfileBlank = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Tooth count" }
        isInteger(definition.teeth, { (unitless) : [3, 48, 1000] } as IntegerBoundSpec);
        annotation { "Name" : "Root radius" }
        isLength(definition.rootR, { (millimeter) : [0.001, 12.4, 10000] } as LengthBoundSpec);
        annotation { "Name" : "Middle radius" }
        isLength(definition.midR, { (millimeter) : [0.001, 12.8, 10000] } as LengthBoundSpec);
        annotation { "Name" : "Shoulder radius" }
        isLength(definition.shoulderR, { (millimeter) : [0.001, 13.7, 10000] } as LengthBoundSpec);
        annotation { "Name" : "Tip radius" }
        isLength(definition.tipR, { (millimeter) : [0.001, 14.1, 10000] } as LengthBoundSpec);
        annotation { "Name" : "Thickness" }
        isLength(definition.thickness, { (millimeter) : [0.001, 2.0, 10000] } as LengthBoundSpec);
        annotation { "Name" : "Root half width / pitch" }
        isReal(definition.rootW, { (unitless) : [0.000001, 0.48, 0.499999] } as RealBoundSpec);
        annotation { "Name" : "Middle half width / pitch" }
        isReal(definition.midW, { (unitless) : [0.000001, 0.34, 0.499999] } as RealBoundSpec);
        annotation { "Name" : "Shoulder half width / pitch" }
        isReal(definition.shoulderW, { (unitless) : [0.000001, 0.21, 0.499999] } as RealBoundSpec);
        annotation { "Name" : "Tip half width / pitch" }
        isReal(definition.tipW, { (unitless) : [0.000001, 0.07, 0.499999] } as RealBoundSpec);
        annotation { "Name" : "Tooth phase" }
        isAngle(definition.phase, ANGLE_360_BOUNDS);
        annotation { "Name" : "Radial compensation (all stations)" }
        isLength(definition.radialCompensation, { (millimeter) : [-10, 0, 10] } as LengthBoundSpec);
        annotation { "Name" : "Half-width compensation (degrees)" }
        isReal(definition.widthCompensation, { (unitless) : [-180, 0, 180] } as RealBoundSpec);
    }
    {
        var radii = [definition.rootR, definition.midR, definition.shoulderR, definition.tipR];
        var widths = [definition.rootW, definition.midW, definition.shoulderW, definition.tipW];
        var pitch = 360 * degree / definition.teeth;
        for (var j = 0; j < 4; j += 1) {
            if (radii[j] + definition.radialCompensation <= 0 * millimeter)
                throw regenError("Compensation leaves a nonpositive radius.");
            if (j > 0 && radii[j] <= radii[j - 1])
                throw regenError("Radii must increase from root to tip.");
            var halfWidth = widths[j] * pitch + definition.widthCompensation * degree;
            if (halfWidth <= 0 * degree || halfWidth >= pitch / 2)
                throw regenError("Compensated half widths must lie inside half a tooth pitch.");
        }
        var points = [];
        for (var i = 0; i < definition.teeth; i += 1) {
            for (var j = 0; j < 8; j += 1) {
                var station = j < 4 ? j : 7 - j;
                var side = j < 4 ? -1 : 1;
                var angle = definition.phase + i * pitch + side *
                    (widths[station] * pitch + definition.widthCompensation * degree);
                var radius = radii[station] + definition.radialCompensation;
                points = append(points, vector(radius * cos(angle), radius * sin(angle)));
            }
        }
        points = append(points, points[0]);
        var sketchId = id + "profile";
        var sketch = newSketchOnPlane(context, sketchId, {
            "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))
        });
        skPolyline(sketch, "outline", { "points" : points });
        skSolve(sketch);
        opExtrude(context, id + "blank", {
            "entities" : qSketchRegion(sketchId),
            "direction" : vector(0, 0, 1),
            "endBound" : BoundingType.BLIND,
            "endDepth" : definition.thickness
        });
        opDeleteBodies(context, id + "cleanup", {
            "entities" : qCreatedBy(sketchId, EntityType.BODY)
        });
    });
