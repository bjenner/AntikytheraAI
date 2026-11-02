# Input disc generation check

2026-11-01. Native simplified geometry observed in public AK-10, after explicit user approval of
public creation. The newly created untitled document was reused and renamed; no duplicate document.

## Tabs

- [A1](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/18a6631fc3737158724d366f)
- [B1](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/e6f4ab56550e02b97e1e292e)
- [B2](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/c72eb443a428c5094cf21ca7)
- [B3](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/21d3960198f401fb220f52c1)
- [B0](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/452d8cad5c07686a80fee32c)
- [Feature Studio 1](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/2e4820980658a1335992b68d)

All links are Main workspaces, not named versions. FeatureScript/common version 1890.0.
The feature compiled, appeared in tool search and generated one named part per Part Studio.
Both the solid-disc and bored-disc branches generated geometry without observed errors.
Counts/radii/thicknesses/bores were inspected or entered in the native feature dialogs.
This is not a captured complete compiler log. No assembly or motion check occurred.

## Native measured results

| Quantity | Measured | Expected | Evidence |
| --- | --- | --- | --- |
| B1 outside diameter | 132.000 mm | 132 mm | [capture](evidence/input_b1_diameter132.png) |
| B1 bore diameter | 11.000 mm | 11 mm | [capture](evidence/input_b1_bore11.png) |
| B0 outside diameter | 11.500 mm | 11.5 mm | [capture](evidence/input_b0_diameter11_5.png) |

No independent native thickness measurement or complete per-part dimensional inspection is claimed.
The feature rejects a bore at least as large as the outside diameter, but the invalid-input branch
was not exercised in the live session. Source tooth forms and physical meshing were not evaluated.
The two bore values are source circular openings; omitted keyed forms are not modeled as circular fits.

See `docs/onshape/INPUT_ENVELOPES.md` for omissions and the unapplied assembly recipe.
No commit was requested. Existing OpenSCAD changes and A1 sandbox review evidence were retained.
