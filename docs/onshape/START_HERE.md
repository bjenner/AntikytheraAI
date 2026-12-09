# Start here

The first milestone is the complete labeled static envelope model. Follow the
[envelope workflow](ENVELOPE_WORKFLOW.md) and use [source-sheet review assemblies](ENVELOPE_WORKFLOW.md#source-sheet-review-assemblies)
for all new source comparisons. Use one review Assembly per original sheet with a 1 mm decal board.
Add owning parts and linked subassemblies to that review as they are ready. Position each linked
subassembly as a unit. Consolidate older reviews as their sheets are revisited.

## Historical sandbox exercise

This is a guided Onshape exercise. The A1 hover and native drawing presentation proof has now been completed in the existing sandbox; see `onshape/qa/a1_presentation_review.md` and the page catalog for live links. Do not recreate those tabs.
Use the existing input experiment before creating more subsystem documents.

### 1. Keep the working A1

Open the user-supplied document:
https://cad.onshape.com/documents/6b9d172ac7d9f5210585ad6b/w/e90c938aa502c6db631ec3d6/e/1ce66380c978cbaadfaed171

If the A1 settings panel is still open, click its green checkmark. Keep the part named
`A1 - experimental blank`. Live GUI inspection confirmed 48 teeth and the user's 4 degree visual alignment phase;
no fine tooth correction is needed for this exercise.

### 2. Create the source library

On the Documents page, create the folder `AntikytheraAI` if it does not exist. In it create
`AK-00 - Reference Library`. Use the plus menu at the bottom of that document -> Import to add:

- `ref/drawings/DRW-001-A-Assembly/a.pdf` (the full original, seven pages).
- `ref/drawings/DRW-001-A-Assembly/a_page05.png` (the image used in the 3D review scene).

These already exist locally; do not re-render or edit the source assets.
Open the PDF tab and verify page 5 is the A1/A2/etc. detail sheet. Keep its title block and attribution.
Record the PDF tab URL and the document URL in the catalogs once known.
For the first exercise, also import a_page05.png directly into the existing sandbox so image
selection is easy; this is a reference image copy, not duplicated part geometry.

### 3. Original A1 Part Studio comparison

In the existing sandbox use plus -> Create Part Studio. Rename it
`REV - DRW-001 S05 - Hover comparison`. This tab is presentation only.

1. Start a sketch on the Top plane. Use Sketch -> Insert image and select a_page05.png.
2. Place the full page preserving aspect ratio. Do not assume the printed overall scale applies to every view.
3. Calibrate against the A1 plan-view outside-tip reference diameter, 28.2 mm (twice labeled R14.1).
   In that sketch place a construction circle over the outside tips of the A1 plan view, then apply
   its first diameter dimension as 28.2 mm. Onshape's first sketch dimension scales the image too.
   This is visual calibration, not new evidence that the experimental tooth shape is correct.
4. Finish the sketch; ensure it remains shown. If image alignment changes unexpectedly, stop and
   capture the scene before adding constraints; we will guide its placement from that screenshot.
5. Use Derived in this review Part Studio, choose Current document, and select the ORIGINAL A1 part.
   Do not duplicate the original Part Studio or redraw the gear.
6. Orient the derived A1 flat above the source plan view. Use native Transform only on the derived
   review body: translate in X/Y to the reference circle's center and in Z by 10 mm above the page.
   Obtain X/Y from the construction circle center's coordinates (dimension it to the origin after
   image calibration is finished). These presentation coordinates are deliberately measured in your
   scene, not guessed from raster pixels. Keep scale 1.0 after image calibration.
7. View normal to Top for outline comparison; orbit to see the 2 mm thickness hovering above the page.
   Hide unrelated planes and the construction circle if distracting; keep the image sketch visible.
8. Name the review body `A1 - review instance - experimental`. Record its tab URL and a screenshot.

Source orientation on the sheet may differ from phase 0. Apply any necessary rotation to the
review body only and record it. Leave the original geometry and working assembly datum unchanged.
If image visibility, Derived placement, or transform controls differ, share a screenshot of that stage.
Do not claim the presentation proof passed until both the source and 3D body are visible together.

### 4. Create the native dimensioned drawing

Return to the ORIGINAL A1 Part Studio, not the transformed review copy.
Right-click `A1 - experimental blank` in Parts -> Create drawing of ... .
Choose an Onshape ISO template with millimeter units and Suggested views. Rename the tab
`DWG - A1 - Virtual reference`. Use the natural suggested layout; no original sheet recreation.

- Keep a face-on view, an edge view, and an isometric view as useful.
- In the edge view, dimension the two parallel planar faces/edges to show the modeled 2 mm thickness.
- For the outside reference diameter, add a centered 28.2 mm construction circle in a separate
  sketch in the ORIGINAL Part Studio; keep it independent of gear construction. Show that sketch
  in the drawing face view if selectable. The completed proof labels nominal tip diameter 28.2 mm in a note; an associative diameter annotation was not obtained. Do not report the note as a measured dimension.
  Do not select a tooth edge and expect Onshape to identify a circular diameter.
- Add `48 teeth - counted from source Sheet 5; ratio schedule pending` as a note.
- Add `VIRTUAL MODEL - simplified straight axial profile; bore/key and source axial detail omitted.
  Dimensions describe modeled geometry; not for manufacture.`
- No manufacturing tolerances or false source-accepted status. Verify dimension values before recording.

Record the native drawing tab URL, source page, and screenshot in the catalogs/review record.
Only document this step as completed after seeing the actual drawing.

### 5. Continue toward the core mechanism

LINK-01 is now complete: see `onshape/qa/link01_cross_document_proof.md` for versioned source/consumer links, replay steps, and evidence. CAT-01 and KIN-01 now have a source-linked draft in CORE_MAP.md. Continue with the first plate station layout in PLATE_LAYOUT.md; shaft identities and assembly placement remain under review. Do not recreate the test documents or resume physical meshing work.

Technical references:
- https://cad.onshape.com/help/Content/Sketch/insert_image.htm
- https://cad.onshape.com/help/Content/PartStudio/derived.htm
- https://cad.onshape.com/help/Content/Drawing/creating_a_drawing.htm
