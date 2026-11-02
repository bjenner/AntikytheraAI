# Input and B-wheel owning parts

Created 2026-11-01 in public [AK-10 - Input Drive and B Wheel](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f).
Five separate Part Studios now own the simplified native A1/B1/B2/B3/B0 definitions. The earlier
A1 tooth experiment remains historical in its sandbox. It is not inserted as a second physical A1.

| Part | Radius | Thickness | Circular bore | Tooth-count metadata |
| --- | --- | --- | --- | --- |
| A1 | 14.1 mm | 2 mm | omitted | 48 |
| B1 | 66 mm | 2 mm | 11 mm | 223 |
| B2 | 15.5 mm | 2 mm | 11 mm | 64 |
| B3 | 8.6 mm | 1.6 mm | omitted | 32 |
| B0 | 5.75 mm | 1.6 mm | omitted | 20 |

Sources: DRW-001 S05 and DRW-002 S06 for sizes; drawing BOMs/manual p22/p77 and retained tooth
claims for counts. Dimensions are transcribed source references; exact source profiles are not accepted.
All parts use local XY centers on their rotation axes, with lower face Z=0 and thickness along +Z.
Each disc has an owned mate connector at its local origin. No assembly placement is baked into parts.

Each Part Studio is named `PS - <ID> - Virtual envelope`. Double-click its `<ID> - virtual disc`
feature to edit ID/count/radius/thickness/bore. The radius is an outside envelope, not a pitch radius.
Count is metadata for future motion relations; the feature creates no teeth.

Machine-readable parameters and direct links: [input_disc_parameters.csv](../../onshape/layout/input_disc_parameters.csv).
Saved feature source: [virtual_gear_disc.fs](../../onshape/features/virtual_gear_disc.fs).
Live generation checks: [input_virtual_envelopes.md](../../onshape/qa/input_virtual_envelopes.md).

## Deliberate simplifications

B1 is a solid annular envelope: no spoke windows, noncentral hole field or shaped tooth rim. B2 omits
rivet holes. A1/B3/B0 omit their noncircular bore/key forms. All omit hubs and tooth geometry.
Do not treat the B1 filled interior as proven structural interference; it substitutes for a spoked wheel.
Fine mesh contact and fabrication are deferred. Existing B-family QA findings remain unresolved.

## Provisional assembly recipe - not yet applied

The new document's default Assembly 1 is still empty. No positional or motion pass is claimed.
Build there with the owning parts, then integrate a versioned subassembly into AK-02 when its gate passes.

- B axis uses +Z. A axis is perpendicular; choose -Y as an explicit initial sign convention.
- A temporary stationary support/datum must be grounded; rotating B1 itself must remain free.
- B1/B2 may be connected as a candidate rigid group after their source attachment review.
- B3 and B0 are independent coaxial interfaces, not fixed to B1/B2.
- Use separately editable mate offsets. If placement cannot yet be resolved from the source, label
  the offsets `PROVISIONAL` and keep their numerical values out of the source-dimension columns.
- A tangent disc-envelope placement is a visualization convention, not source tooth engagement.
  Do not derive an accepted A/B center distance by adding outside radii.
- Add revolute mates and a 48/223-magnitude relation for A1->B1; verify the sign for the chosen axes.
  One B1 turn requires 223/48 A1 turns. Check observed output independently before recording a pass.
- B1 face-to-plate Z, A bearing position and independent B0/B3 axial stacks still need source references.

No named accepted source version or integration link was created for these preliminary parts.
