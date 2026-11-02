FeatureScript 1890;
import(path : "onshape/std/common.fs", version : "1890.0");
// SPDX-License-Identifier: MIT
// Review-only identification: split planar face; add no volume or BOM bodies.
annotation { "Feature Type Name" : "AK flush part ID", "Feature Name Template" : "ID - #label" }
export const akFlushPartId = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Envelope face", "Filter" : EntityType.FACE && GeometryType.PLANE, "MaxNumberOfPicks" : 1 }
        definition.face is Query;
        annotation { "Name" : "Source part ID", "Default" : "B1" }
        definition.label is string;
        annotation { "Name" : "Text height" }
        isLength(definition.height, { (millimeter) : [0.01, 8, 100] } as LengthBoundSpec);
        annotation { "Name" : "Label center X" }
        isLength(definition.x, { (millimeter) : [-1000, 0, 1000] } as LengthBoundSpec);
        annotation { "Name" : "Label center Y" }
        isLength(definition.y, { (millimeter) : [-1000, 20, 1000] } as LengthBoundSpec);
    }
    {
        const body = qOwnerBody(definition.face);
        const before = evBox3d(context, { "topology" : body, "tight" : true });
        const countBefore = size(evaluateQuery(context, qBodyType(qEverything(EntityType.BODY), BodyType.SOLID)));
        const facePlane = evPlane(context, { "face" : definition.face });
        const textSketch = newSketchOnPlane(context, id + "text", { "sketchPlane" : facePlane });
        const halfWidth = definition.height * 0.40 * length(definition.label);
        skText(textSketch, "identifier", {
                    "text" : definition.label,
                    "fontName" : "OpenSans-Bold.ttf",
                    "firstCorner" : vector(definition.x - halfWidth, definition.y - definition.height / 2),
                    "secondCorner" : vector(definition.x + halfWidth, definition.y + definition.height / 2)
                });
        skSolve(textSketch);
        const letters = qSketchRegion(id + "text", true);
        opSplitFace(context, id + "split", {
                    "faceTargets" : definition.face,
                    "edgeTools" : qAdjacent(letters, AdjacencyType.EDGE, EntityType.EDGE)
                });
        var colored = 0;
        for (var face in evaluateQuery(context, qOwnedByBody(body, EntityType.FACE))) {
            var isLetter = false;
            for (var u in [0.15, 0.35, 0.5, 0.65, 0.85]) {
                if (isLetter) break;
                for (var v in [0.15, 0.35, 0.5, 0.65, 0.85]) {
                    const point = evFaceTangentPlane(context, { "face" : face, "parameter" : vector(u, v) }).origin;
                    if (evDistance(context, { "side0" : face, "side1" : point }).distance < 0.00001 * millimeter &&
                        evDistance(context, { "side0" : letters, "side1" : point }).distance < 0.00001 * millimeter) {
                        isLetter = true;
                        break;
                    }
                }
            }
            if (isLetter) {
                setProperty(context, { "entities" : face, "propertyType" : PropertyType.APPEARANCE,
                            "value" : color(0.04, 0.04, 0.04) });
                colored += 1;
            }
        }
        if (colored == 0)
            throw regenError("No ID faces were colored. Check label placement and size.");
        opDeleteBodies(context, id + "cleanup", { "entities" : qCreatedBy(id + "text", EntityType.BODY) });
        const after = evBox3d(context, { "topology" : body, "tight" : true });
        if (norm(before.minCorner - after.minCorner) > 0.00001 * millimeter ||
            norm(before.maxCorner - after.maxCorner) > 0.00001 * millimeter ||
            size(evaluateQuery(context, qBodyType(qEverything(EntityType.BODY), BodyType.SOLID))) != countBefore)
            throw regenError("ID must not change envelope bounds or solid count.");
    });
