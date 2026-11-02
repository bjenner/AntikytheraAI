# LINK-01: cross-document moving-subassembly proof

Completed through the live Onshape GUI on 2026-10-31. Result: workflow proof passed.

## Workspaces and immutable checkpoints

- [AK-01 source assembly](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/83ba43a1a3d775aa0942d9a3): `TEST - LINK-01 - Source motion`.
- [AK-01 native Part Studio](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/faeda5ff761efc645fcc5389): `TEST - LINK-01 - Disposable rotors`.
- [Source V1: disposable motion proof](https://cad.onshape.com/documents/03ea55f86c49b28793056507/v/2ae082148ec89e159b010947/e/83ba43a1a3d775aa0942d9a3).
- [Source V2: rotor index holes](https://cad.onshape.com/documents/03ea55f86c49b28793056507/v/2f7e0a9aeb248fa3279f80ab/e/83ba43a1a3d775aa0942d9a3).
- [AK-02 linked assembly](https://cad.onshape.com/documents/6431b48cde70f1012cff9b4b/w/0ef1ee28e1ce731a87cb7d5d/e/4d35df4269942eaa1b8449a7): `TEST - LINK-01 - Linked motion proof`.
- [Accepted workflow checkpoint](https://cad.onshape.com/documents/6431b48cde70f1012cff9b4b/v/e166679b8c0d05bb1bba82c1/e/4d35df4269942eaa1b8449a7): `LINK-01 - cross-document proof passed`.

AK-02 was created publicly after the user's explicit approval. AK-01 is also public under the account's Free plan.

## Test construction

Three arbitrary native cylindrical solids: `TEST - Rotor A`, `TEST - Rotor B`, and `TEST - Support`.
Their sizes and placement in the Part Studio are disposable examples, not source dimensions.
All were extruded 2 mm. Two revolute mates form a concentric stack: Rotor A/support and Rotor A/Rotor B,
with 3 mm mate offsets. A Gear relation connects the two revolute degrees of freedom with ratio 2
and Reverse direction off. The second joint describes relative rotation between A and B, not
B's rotation relative to the fixed frame. This is not a physical gear mesh or an Antikythera ratio.

The support was fixed in the source assembly and explicitly fixed again in the integration assembly.
The inserted subassembly was left unlocked so its internal motion remained available.

## Observed checks

1. Created immutable source V1 and inserted its complete assembly into AK-02 from Other documents.
   Both revolute mates and the Gear relation were visible under the inserted assembly.
2. Ran the inherited Revolute 1 animation in AK-02.
3. Added an off-axis through-hole to each rotor in the owning Part Studio and renamed test tabs.
   Created source V2 without editing the parent geometry. Both holes were visibly present in the source.
4. Returned to AK-02: V1 geometry still had no holes. The reference manager offered exactly one
   document update, V1 to V2. Deliberately applied that sole update. The success message named V2;
   both holes appeared and the inherited mates remained intact.
5. Ran updated inherited Revolute 1 through 0-360 degrees. At input 90 degrees, A's marker had moved
   from left to bottom and B's from left to top. At 360 degrees, both returned to the left. These
   visual endpoint observations demonstrate retained relative motion; they are not precision angular
   measurements of the second joint or an independent mechanism schedule validation.
6. Saved the named immutable AK-02 checkpoint above.

![90 degree input endpoint](evidence/link01_parent_90.png)

![360 degree input return](evidence/link01_parent_360.png)

## Replaying the proof

Open the AK-02 linked assembly. Expand `TEST - LINK-01 - Source motion <1>`, then its
`Mate features (3)`. Right-click `Revolute 1` and choose **Animate**. Use 0 to 360 degrees,
300 steps, and Reciprocate for continuous back-and-forth playback; stop and close when done.
The existing support is fixed. Keep the subassembly unlocked.

For production documents, define native mounting/input/output mate connectors, use sourced
relationships, and validate against independent output schedules. This disposable test uses implicit
face/edge connectors only; its construction should not become the mechanism's datum scheme.

## Scope limits and next work

No source drawings describe these test parts; they are deliberately absent from the physical-part
catalog and mechanism_connections.csv. No original A1 or legacy SCAD geometry was changed.
No tooth contact, interference, physical simulation, manufacturing, or mechanism ratio acceptance
is claimed. Next: CAT-01 (canonical core components) and KIN-01 (source-based connection/output map).

References: [Onshape assembly mates](https://cad.onshape.com/help/Content/Assembly/mates.htm)
and [Gear relation](https://cad.onshape.com/help/Content/Assembly/gear_relation.htm).
