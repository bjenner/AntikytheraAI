FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");
import(path : "onshape/std/instantiator.fs", version : "3112.0");
AImage::import(path : "9b8433a698f339c95fd4e934", version : "31157d6d4a66abb8e1cf8f0c");
BImage::import(path : "4832164834a6a21654a1cf90", version : "4cdaa47f494304ef5ef63405");
A1::import(path : "18a6631fc3737158724d366f", version : "dc9a5a6d623a3777b0dd9d96");
A2::import(path : "c970a2bea404b9b84bc2d517", version : "f7a0bb43279f5aa02a1ed431");
B0::import(path : "452d8cad5c07686a80fee32c", version : "9f10e25616cfd32f53f2c8d5");
B1::import(path : "e6f4ab56550e02b97e1e292e", version : "f9315791355b026f036d5c23");
B2::import(path : "c72eb443a428c5094cf21ca7", version : "2d9393022e38a8958ebb3b42");
B3::import(path : "21d3960198f401fb220f52c1", version : "42b25178532620fc2fcb98a6");
A3::import(path : "e83d42673422f0f2738daa18", version : "91b2595938edf647c63f5887");
A4::import(path : "ffff220bbf40b148dded6d7c", version : "ddcc6018f5b94f962f386f8b");
A5::import(path : "c5174e67066c7748393183e9", version : "bcaaec29b8bd2431dc26f0cb");
A6::import(path : "1a2b9182ddb9bacc79f8991b", version : "3e06a0b2817ba42d6e75b18c");
A12::import(path : "8ffc695f6fb85a6da27d0ceb", version : "15b42ac9a763bd154951802c");
A6Image::import(path : "75488a21cdd33ace777571ba", version : "f2cd31b0810c3ac555cfb7dd");
A7::import(path : "8448f2dd1e22c65724e9804e", version : "a948e657b2aac62583e2c655");
A8::import(path : "f3fed23212964e797b6b988b", version : "39338b4f5e6c964bb4f42600");
A9::import(path : "0654e402a9e256854cf80873", version : "2c1a6c36b300a60ee4798dcf");
A10::import(path : "769df258780c086c8856adec", version : "a7a72e413ba6dcdd8e7773d3");
B4::import(path : "9340fa127657e58beacc8c7c", version : "7b38dfa32fe5d2d19c125e56");
// SPDX-License-Identifier: MIT
// Review-only linked instances. No owner scaling or assembly placements.
// Source raster 2482 x 1755. Page calibration is nominal; verify each view visually.
annotation { "Feature Type Name" : "AK source envelope review" }
export const akSixPartSourceReview = defineFeature(function(context is Context, id is Id, definition is map)
    precondition {
        annotation { "Name" : "Review: 1=A1-A6/A12; 2=B1; 3=B0/B2/B3/B4; 4=A7/A8/A9/A10" }
        isInteger(definition.review, { (unitless) : [1, 1, 4] } as IntegerBoundSpec);
        annotation { "Name" : "Hover above page" }
        isLength(definition.hover, { (millimeter) : [0, 5, 100] } as LengthBoundSpec);
    }
    {
        const width = ((definition.review == 2 || definition.review == 4) ? 420 : 210) * millimeter;
        const pixel = width / 2482;
        const sketch = newSketchOnPlane(context, id + "sourcePage", {
                    "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1)) });
        skImage(sketch, "originalPage", {
                    "blobInfo" : definition.review == 1 ? AImage::BLOB_DATA : (definition.review == 4 ? A6Image::BLOB_DATA : BImage::BLOB_DATA),
                    "firstCorner" : vector(0, 0) * millimeter,
                    "secondCorner" : vector(width, pixel * 1755) });
        skSolve(sketch);
        const inst = newInstantiator(id + "linkedOwners");
        if (definition.review == 1) {
            placeReview(inst, A1::build, "A1", 320, 867, pixel, definition.hover);
            placeReview(inst, A2::build, "A2", 849, 792, pixel, definition.hover);
            placeReview(inst, A3::build, "A3", 1300, 418, pixel, definition.hover);
            placeReview(inst, A4::build, "A4", 2164, 301, pixel, definition.hover);
            placeReview(inst, A5::build, "A5", 741, 1579, pixel, definition.hover);
            placeReview(inst, A6::build, "A6", 1858, 1031, pixel, definition.hover);
            placeReview(inst, A12::build, "A12", 1198, 1483, pixel, definition.hover);
        } else if (definition.review == 2) {
            placeReview(inst, B1::build, "B1", 562, 463, pixel, definition.hover);
        } else if (definition.review == 4) {
            placeReview(inst, A7::build, "A7", 340, 854, pixel, definition.hover);
            placeReview(inst, A8::build, "A8", 766, 680, pixel, definition.hover);
            placeReview(inst, A9::build, "A9", 1166, 290, pixel, definition.hover);
            placeReview(inst, A10::build, "A10", 1989, 950, pixel, definition.hover);
        } else {
            placeReview(inst, B0::build, "B0", 1558, 243, pixel, definition.hover);
            placeReview(inst, B2::build, "B2", 2056, 865, pixel, definition.hover);
            placeReview(inst, B3::build, "B3", 1957, 283, pixel, definition.hover);
            placeReview(inst, B4::build, "B4", 1921, 1437, pixel, definition.hover);
        }
        instantiate(context, inst);
        const parts = qBodyType(qEverything(EntityType.BODY), BodyType.SOLID);
        setProperty(context, { "entities" : parts, "propertyType" : PropertyType.APPEARANCE,
                    "value" : color(0.15, 0.55, 0.9, 0.35) });
    });

function placeReview(inst is Instantiator, build is function, name is string, x is number, y is number, pixel is ValueWithUnits, hover is ValueWithUnits) {
    addInstance(inst, build, { "name" : name,
                "partQuery" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID),
                "transform" : transform(vector(x * pixel, (1755 - y) * pixel, hover)) });
}
