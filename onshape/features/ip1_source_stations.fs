FeatureScript 1890;
import(path : "onshape/std/common.fs", version : "1890.0");
// SPDX-License-Identifier: MIT
// DRW-004 S08 Rev8.1 source stations. Provisional identities and conflicting chains.
// Reference circles only: no physical plate, shafts, gear meshes or accepted placement.
annotation { "Feature Type Name" : "IP1 source stations - provisional" }
export const ip1SourceStations = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "P00 reference diameter" }
        isLength(definition.P00d, { (millimeter) : [0.001, 12, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P01 X" }
        isLength(definition.P01x, { (millimeter) : [-1000, -35.7, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P01 Y" }
        isLength(definition.P01y, { (millimeter) : [-1000, 19.3, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P01 reference diameter" }
        isLength(definition.P01d, { (millimeter) : [0.001, 7, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P02 X" }
        isLength(definition.P02x, { (millimeter) : [-1000, -22.5, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P02 Y" }
        isLength(definition.P02y, { (millimeter) : [-1000, 9.9, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P02 reference diameter" }
        isLength(definition.P02d, { (millimeter) : [0.001, 6, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P03 X" }
        isLength(definition.P03x, { (millimeter) : [-1000, 0, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P03 Y" }
        isLength(definition.P03y, { (millimeter) : [-1000, 16.27, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P03 reference diameter" }
        isLength(definition.P03d, { (millimeter) : [0.001, 4, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P04 X" }
        isLength(definition.P04x, { (millimeter) : [-1000, 21.2, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P04 Y" }
        isLength(definition.P04y, { (millimeter) : [-1000, 12.44, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P04 reference diameter" }
        isLength(definition.P04d, { (millimeter) : [0.001, 4.5, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P05 X" }
        isLength(definition.P05x, { (millimeter) : [-1000, -72.7, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P05 Y" }
        isLength(definition.P05y, { (millimeter) : [-1000, 25.6, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P05 reference diameter" }
        isLength(definition.P05d, { (millimeter) : [0.001, 3, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P06 X" }
        isLength(definition.P06x, { (millimeter) : [-1000, -72.7, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P06 Y" }
        isLength(definition.P06y, { (millimeter) : [-1000, 0, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P06 reference diameter" }
        isLength(definition.P06d, { (millimeter) : [0.001, 5, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P07 X" }
        isLength(definition.P07x, { (millimeter) : [-1000, -56.5, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P07 Y" }
        isLength(definition.P07y, { (millimeter) : [-1000, -13.8, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P07 reference diameter" }
        isLength(definition.P07d, { (millimeter) : [0.001, 3, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P08 X" }
        isLength(definition.P08x, { (millimeter) : [-1000, -84.23, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P08 Y" }
        isLength(definition.P08y, { (millimeter) : [-1000, 14.05, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P08 reference diameter" }
        isLength(definition.P08d, { (millimeter) : [0.001, 3, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P09 X" }
        isLength(definition.P09x, { (millimeter) : [-1000, 55.9, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P09 Y" }
        isLength(definition.P09y, { (millimeter) : [-1000, -1.33, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P09 reference diameter" }
        isLength(definition.P09d, { (millimeter) : [0.001, 4, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P10 X" }
        isLength(definition.P10x, { (millimeter) : [-1000, 72.8, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P10 Y" }
        isLength(definition.P10y, { (millimeter) : [-1000, 25.62, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P10 reference diameter" }
        isLength(definition.P10d, { (millimeter) : [0.001, 4, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P11 X" }
        isLength(definition.P11x, { (millimeter) : [-1000, 72.8, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P11 Y" }
        isLength(definition.P11y, { (millimeter) : [-1000, 0, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P11 reference diameter" }
        isLength(definition.P11d, { (millimeter) : [0.001, 3, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P12 X" }
        isLength(definition.P12x, { (millimeter) : [-1000, 72.8, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P12 Y" }
        isLength(definition.P12y, { (millimeter) : [-1000, -25.62, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P12 reference diameter" }
        isLength(definition.P12d, { (millimeter) : [0.001, 4, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P13 X" }
        isLength(definition.P13x, { (millimeter) : [-1000, 82.1, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P13 Y" }
        isLength(definition.P13y, { (millimeter) : [-1000, -13.2, 1000] } as LengthBoundSpec);
        annotation { "Name" : "P13 reference diameter" }
        isLength(definition.P13d, { (millimeter) : [0.001, 3, 1000] } as LengthBoundSpec);
    }
    {
        const sketch = newSketchOnPlane(context, id + "stations", {
                    "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1))
                });
        skCircle(sketch, "P00", { "center" : vector(0, 0) * millimeter,
                    "radius" : definition.P00d / 2, "construction" : true });
        skCircle(sketch, "P01", { "center" : vector(definition.P01x, definition.P01y),
                    "radius" : definition.P01d / 2, "construction" : true });
        skCircle(sketch, "P02", { "center" : vector(definition.P02x, definition.P02y),
                    "radius" : definition.P02d / 2, "construction" : true });
        skCircle(sketch, "P03", { "center" : vector(definition.P03x, definition.P03y),
                    "radius" : definition.P03d / 2, "construction" : true });
        skCircle(sketch, "P04", { "center" : vector(definition.P04x, definition.P04y),
                    "radius" : definition.P04d / 2, "construction" : true });
        skCircle(sketch, "P05", { "center" : vector(definition.P05x, definition.P05y),
                    "radius" : definition.P05d / 2, "construction" : true });
        skCircle(sketch, "P06", { "center" : vector(definition.P06x, definition.P06y),
                    "radius" : definition.P06d / 2, "construction" : true });
        skCircle(sketch, "P07", { "center" : vector(definition.P07x, definition.P07y),
                    "radius" : definition.P07d / 2, "construction" : true });
        skCircle(sketch, "P08", { "center" : vector(definition.P08x, definition.P08y),
                    "radius" : definition.P08d / 2, "construction" : true });
        skCircle(sketch, "P09", { "center" : vector(definition.P09x, definition.P09y),
                    "radius" : definition.P09d / 2, "construction" : true });
        skCircle(sketch, "P10", { "center" : vector(definition.P10x, definition.P10y),
                    "radius" : definition.P10d / 2, "construction" : true });
        skCircle(sketch, "P11", { "center" : vector(definition.P11x, definition.P11y),
                    "radius" : definition.P11d / 2, "construction" : true });
        skCircle(sketch, "P12", { "center" : vector(definition.P12x, definition.P12y),
                    "radius" : definition.P12d / 2, "construction" : true });
        skCircle(sketch, "P13", { "center" : vector(definition.P13x, definition.P13y),
                    "radius" : definition.P13d / 2, "construction" : true });
        skSolve(sketch);
        // Candidate shaft roles only. Z=0 is the layout plane, not a bearing face datum.
        opMateConnector(context, id + "axisB", {
                    "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)),
                    "owner" : qNothing()
                });
        setProperty(context, { "entities" : qCreatedBy(id + "axisB", EntityType.BODY),
                    "propertyType" : PropertyType.NAME, "value" : "CANDIDATE - B - P00" });
        opMateConnector(context, id + "axisC", {
                    "coordSystem" : coordSystem(vector(definition.P02x, definition.P02y, 0 * millimeter), vector(1, 0, 0), vector(0, 0, 1)),
                    "owner" : qNothing()
                });
        setProperty(context, { "entities" : qCreatedBy(id + "axisC", EntityType.BODY),
                    "propertyType" : PropertyType.NAME, "value" : "CANDIDATE - C - P02" });
        opMateConnector(context, id + "axisD", {
                    "coordSystem" : coordSystem(vector(definition.P01x, definition.P01y, 0 * millimeter), vector(1, 0, 0), vector(0, 0, 1)),
                    "owner" : qNothing()
                });
        setProperty(context, { "entities" : qCreatedBy(id + "axisD", EntityType.BODY),
                    "propertyType" : PropertyType.NAME, "value" : "CANDIDATE - D - P01" });
        opMateConnector(context, id + "axisE", {
                    "coordSystem" : coordSystem(vector(definition.P03x, definition.P03y, 0 * millimeter), vector(1, 0, 0), vector(0, 0, 1)),
                    "owner" : qNothing()
                });
        setProperty(context, { "entities" : qCreatedBy(id + "axisE", EntityType.BODY),
                    "propertyType" : PropertyType.NAME, "value" : "CANDIDATE - E - P03" });
        opMateConnector(context, id + "axisL", {
                    "coordSystem" : coordSystem(vector(definition.P04x, definition.P04y, 0 * millimeter), vector(1, 0, 0), vector(0, 0, 1)),
                    "owner" : qNothing()
                });
        setProperty(context, { "entities" : qCreatedBy(id + "axisL", EntityType.BODY),
                    "propertyType" : PropertyType.NAME, "value" : "CANDIDATE - L - P04" });
        opMateConnector(context, id + "axisM", {
                    "coordSystem" : coordSystem(vector(definition.P09x, definition.P09y, 0 * millimeter), vector(1, 0, 0), vector(0, 0, 1)),
                    "owner" : qNothing()
                });
        setProperty(context, { "entities" : qCreatedBy(id + "axisM", EntityType.BODY),
                    "propertyType" : PropertyType.NAME, "value" : "CANDIDATE - M - P09" });

    });
