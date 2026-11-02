# Flush face ID trial - 2026-11-01

Source: `onshape/features/flush_part_id.fs`, installed in AK-10 Feature Studio 2.
Native source: https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/7ae51bbce1e399418876ef6f

B1: visible contrasting black B1 on the top face; both counters in B remain blue.
Separate ID feature suppresses cleanly, leaving one solid and no visible label;
it was restored. Regeneration passed guards comparing tight body bounds and solid
count before/after. No material is extruded or removed. These guards establish
label invariance, not source dimensional acceptance.

Evidence: `evidence/b1_flush_label.png`, `evidence/b1_label_suppressed.png`.
Inputs: B1, text height 8mm, X=0mm, Y=20mm in selected face plane coordinates.
The feature uses filtered sketch regions and their boundary edges, splits the
selected planar face, colors glyph regions, then deletes temporary sketch bodies.
Only planar faces are supported. Label placement must remain inside the face;
future parts need individual visual verification. No complete-mechanism gate passed.

## Existing envelope batch

A1 (height 5, X0/Y0), B2 (height 2.5, X0/Y9), B3 (height 3, X0/Y0) and B0 (height 2.5, X0/Y0) also regenerated with visible glyphs and one solid each. All values mm. Evidence: a1_flush_label.png, b2_flush_label.png, b3_flush_label.png and b0_flush_label.png under evidence/. Bounds/solid-count guards passed for each. Suppress/restore was exercised on B1 as the reusable feature trial.

A2: new owning ring envelope generated with OD16, ID10, axial length0.7; label height1.2 at X0/Y6.4. The ring generator ran natively and left one solid; flush label visible with open A counter. Evidence: evidence/a2_flush_label.png. Geometry is not yet independently measured or placed in source review.

Reusable static generator source: onshape/features/static_envelopes.fs. Native Feature Studio3 element2877fdd20639d428549cd054 in the same document/workspace. Cylinder/ring path exercised on A2; box path compiled but has not been exercised.
