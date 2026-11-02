# Vision

Reconstruct the complete Antikythera mechanism represented by the source drawing set as an
understandable, animated, parametric Onshape model. Use it to resolve assembly interpretation
before investing in detailed manufacturing geometry.

## Milestones

1. Core: input, structural datums, Sun/date front display, Moon position/phase, Metonic calendar.
2. Rear cycles: Callippic, Olympiad, Saros, Exeligmos and required drives.
3. Complete virtual mechanism: Mercury, Venus, Mars, Jupiter, Saturn and all remaining interfaces.
4. Later manufacturing: detailed tooth profiles, fits, materials, printing and physical validation.

## Principles

- One owning definition per physical part; stable source IDs; multiple assembly instances as needed.
- Functional subsystems determine modeling order; source drawing/page indexes determine review navigation.
- Simplified gear discs retain reference sizes, tooth-count evidence, axes, and thicknesses.
- Motion-producing geometry is explicit; appearance details may remain simplified.
- Single-input motion is checked against independent expectations, not accepted because it animates.
- Keep source PDFs and hover review scenes alongside native dimensioned CAD drawings and working assemblies.
- Presentation transforms never modify working part geometry or assembly placement.
- Onshape owns native CAD; Git owns source catalogs, scripts, decisions, and verification records.
- Preserve OpenSCAD as a comparison archive and retain all source attribution.

Historical vision is preserved in `docs/onshape/archive/legacy_vision.md`.
