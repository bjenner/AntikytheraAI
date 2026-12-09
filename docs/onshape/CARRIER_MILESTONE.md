# Carrier pin slot milestone plan and progress

Milestone: `KIN-CARRIER-01`, owned by AK-40 Moon and Node. Updated 2026-11-28.

The goal is a source-supported carrier assembly whose K1/K3 pin and K2 slot produce variable output at E6/E1, with the B3 output interface checked. The work includes detailed functional geometry of the parts below before motion validation. Rough outlines and temporary fixed mates are the starting point, not completion evidence.

The overall project remains in the [static envelope milestone](ENVELOPE_WORKFLOW.md). This tracker makes the later carrier work explicit; it does not bring motion ahead of that gate. The work queue retains dependency `ENV-DRW-004`; detailed geometry and functional constraints are additional gates within this milestone. Fine gear teeth, tooth contact, manufacturing tolerances and print compensation remain later work.

## Progress and next action

| Stage | Status | Completion evidence |
| --- | --- | --- |
| Rough owning parts and static subassemblies | In progress | Existing links below; source identity conflicts and omissions remain |
| Source reconciliation and assembly scope | Open | Every callout assigned to an owner or documented unresolved item; quantities checked |
| Detailed functional part geometry | Pending | Bores, steps, slot, pin, eccentric axes, seats and retainers checked against source dimensions |
| Native dimensioned drawings and source comparisons | Pending for this package | Owning geometry dimensioned and independently measured; calibrated reviews updated |
| Functional assembly and constraint audit | Pending | Correct rigid groups and independent rotations; explicit pin-slot constraint |
| Motion validation and named version | Pending | Recorded input/output checkpoints, independent comparison and accepted version URL |

**Next action:** review DRW-004 Sheets 2, 12, 13, 14, 16 and 18 together to settle E4, E7/E12, E9, K4/K5 and retainer identities before changing owning geometry. Then detail the E3/E4 carrier and its hardware, followed by the K and E shaft stacks.

Statuses summarize repository evidence, not a new live Onshape inspection. The continuation notes record E7 as created although the component catalog still says not created. Reconcile that catalog entry against the live owner before creating anything new. K7-K11 and CP-F3 are already inserted provisionally in the E3/K2 stack; they should be refined, not inserted again.

E3/E4 review started: [source reconciliation and required changes](E3_E4_SOURCE_REVIEW.md). E4 annular bounds are resolved from S13; E3 dimensions, pattern identity and pin details remain open. Manual pp191-192 corroborate full-disc E3 and annular E4; 1.6 mm remains an inferred working thickness for each, and the disputed S12 pattern label remains open. 2026-11-28: E4 owner corrected to OD100.38 / ID85 mm with provisional1.6 mm thickness; ring observed in S14 assembly. Independent measurements, holes and fit checks remain pending. E3 is unchanged.

## Parts to detail and verify

Each linked owner starts at envelope status. For every row, track source resolution, detailed geometry, independent measurement, native drawing and assembly fit separately. No detailed part acceptance is claimed here.

| Parts | Source sheets | Required work |
| --- | --- | --- |
| E3, E4 | DRW-004 S12-S14; S02 BOM | Resolve disc versus annular gear/template identity; establish carrier axes, hole pattern, thicknesses and seats. E3 diameter and thickness remain provisional. Templates are not automatically physical occurrences. |
| E7, four provisional occurrences | DRW-004 S14; S02 | Resolve E7 versus E12 rivet labels; detail stem/head, reconcile axial callouts and verify hole pattern and seating. |
| E1, E2, E5, E6 | DRW-004 S11; S16 | Detail bores/hubs and mating geometry; preserve separate inner output and outer input rotation. |
| E8-E13 | DRW-004 S16; S02 | Detail shafts, guards, washers and shoulders; resolve E9 allocation and E12/E13 quantities and seats. Do not count E9 twice. |
| K1, K2, K3 | DRW-004 S18; S02 | Detail pin, hole and working slot; establish eccentric axes, slot travel, pin engagement and phase. K3 radial offset 6.7 mm is recorded from S18; axial placement remains provisional. |
| K4, K5 callouts | DRW-004 S18; S02 | Resolve identities and riveted attachment before creating or substituting parts; currently omitted. |
| K7-K11 | DRW-004 S18; S02 | Detail axle, steps, openings, washer seats and axial clearances; replace provisional seating offsets with supported placement. |
| CP-F3 shared retainer | DRW-005; DRW-004 S02/S18 | Reuse AK-01 owner; verify groove engagement and clocking. S18 CP16 is a local callout, not a global alias. |
| B3 output interface | DRW-002 S02/S06; DRW-004 S03/S05/S06 | Verify output mesh/axis relationship and required B3 functional geometry; keep B3 independent of B1/B2. Reuse AK-10 owner. |
| Stationary support and boundary hardware | DRW-004 S03/S05/S06 and plate datums | Identify actual supports and all required occurrences during source reconciliation. A test fixture may be used only if explicitly marked as a test reference. |

### Existing owning part links

| Part | Owner | CAD |
| --- | --- | --- |
| DRW-002:b3 | AK-10 | [Open owner](https://cad.onshape.com/documents/d26c3ecb69a31116db2b7e98/w/9955a40e0544864fc4e15b3f/e/21d3960198f401fb220f52c1) |
| DRW-004:e1 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/c06785f6d7782b30789bbe98) |
| DRW-004:e10 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/ea16c4643ee4ee76eff65a00) |
| DRW-004:e11 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/815a6628fa3ff17c68dbe60c) |
| DRW-004:e12 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/13ee5fc0d4983398f0c13a8f) |
| DRW-004:e13 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/202437b8b88845db38f3d8f2) |
| DRW-004:e2 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/e5dcbc32511b651de47cf6a1) |
| DRW-004:e3 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/53105066fcc354dba33b5105) |
| DRW-004:e4 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/9273d2e7f3a7d2bf2f1de58a) |
| DRW-004:e5 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/dcba3d4d43ad0993ffd92c39) |
| DRW-004:e6 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/4987cf311ec3d0ed5f597938) |
| DRW-004:e7 | AK-40 | Catalog link pending; see continuation notes |
| DRW-004:e8 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/8ace80ebed90350cb642efe0) |
| DRW-004:e9 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/2432e72bbb037812ee4608e9) |
| DRW-004:k1 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/8851366ed99314378124982e) |
| DRW-004:k10 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/0a2c3f08630ca0f80dd47305) |
| DRW-004:k11 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/b2a6096921a6fd4dfd0bf71c) |
| DRW-004:k2 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/82d0ccef44c09b7c3ab7daea) |
| DRW-004:k3 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/2a72ea6c4e6f8362ac181cce) |
| DRW-004:k7 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/ee765b0e788a2d9bdb19095d) |
| DRW-004:k8 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/c73a460bbe3865e79df80695) |
| DRW-004:k9 | AK-40 | [Open owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/effff293b43a84c3c10dbce2) |
| DRW-005:cp-f3 | AK-01 | [Open owner](https://cad.onshape.com/documents/03ea55f86c49b28793056507/w/125e7b0a3df42e185d133a63/e/8388736eff20466b5b414dc4) |

[E7 created owner](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/4bb43be0ae6f1181605e98cc) is recorded in the continuation notes; its catalog row needs reconciliation.

## Assemblies and drawings

Reuse these working assemblies and their linked source reviews. All listed assemblies remain provisional. Update internal placements in working assemblies once, then let the linked reviews follow. Keep review-only placement mates separate from functional mates.

| Assembly | Working CAD | Source review | Remaining work |
| --- | --- | --- | --- |
| DRW-004-S14:E3-E4 | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/55defd1412e1763fdc450c56) | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/d35e364831032223e7342bc7) | Detail and verify interfaces; replace provisional placements where required |
| DRW-004-S16:E1 | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/cc33673383f26f9378e0f39c) | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/574f673d27f013df25bcaccf) | Detail and verify interfaces; replace provisional placements where required |
| DRW-004-S16:E2 | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/a9142f01ae6a353de278dfbd) | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/574f673d27f013df25bcaccf) | Detail and verify interfaces; replace provisional placements where required |
| DRW-004-S16:E1-E6 | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/4e0841ba09c6847597c7effc) | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/574f673d27f013df25bcaccf) | Detail and verify interfaces; replace provisional placements where required |
| DRW-004-S16:E2-E5 | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/362c0d23cc9c14e0024b50e4) | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/574f673d27f013df25bcaccf) | Detail and verify interfaces; replace provisional placements where required |
| DRW-004-S18:K1 | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/af4f3992c9c27c1c7d160540) | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/50576b7491afa1df78816013) | Detail and verify interfaces; replace provisional placements where required |
| DRW-004-S18:K2 | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/737e13356d3223f790e7c320) | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/50576b7491afa1df78816013) | Detail and verify interfaces; replace provisional placements where required |
| DRW-004-S18:E3-K2 | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/7805cc6f9ac03e3285394da2) | [Open](https://cad.onshape.com/documents/ca26c335b4baa5aad2c2220c/w/9e1b7c08a6513d826132da76/e/50576b7491afa1df78816013) | Detail and verify interfaces; replace provisional placements where required |

Add a combined carrier test assembly in AK-40 after the child stacks pass dimensional review. It must include the E3/E4 carrier, K1/K3 and K2 stacks, E2/E5 input and E1/E6 output with resolved supporting hardware. Check B3 through a versioned linked interface; complete upstream C/D and L/M drives are outside this isolated test. Direct E3 drive replaces the upstream carrier drive for the test only.

Prepare grouped native dimensioned drawings from the same owning geometry:

- E3/E4/E7 carrier and connection details.
- E1/E2/E5/E6 gears and E8-E13 shaft and hardware details.
- K1/K2/K3 pin-slot and K7-K11 axle and washer details, plus resolved K4/K5.
- Shared retainer and B3 interface references, reusing existing owner drawings when suitable.
- Assembly section views showing eccentric axes, axial stack, pin engagement and retainer seats.

These drawing packages are planned; no completed native drawing links for this milestone are claimed. Record created tabs in the existing catalogs. Give every required dimension its source, model value and independently measured value in the dimension ledger; estimates stay flagged until resolved or explicitly accepted as test limitations.

## Source sheets to follow

| Drawing and sheets | Purpose | Review deliverable |
| --- | --- | --- |
| DRW-004 S02 | BOM, quantities, exploded identities and retainer allocations | Reconciled occurrence list and conflicts |
| DRW-004 S03, S05, S06 | Overall carrier and gear relationships, input/output context | Confirmed topology, axes and grounding references |
| DRW-004 S11 | E1/E2/E5/E6 details | Dimensional review and native drawing |
| DRW-004 S12, S13 | E3/E4 outlines, annular detail and cut templates | Resolved physical owner geometry and calibrated comparisons |
| DRW-004 S14 | E3/E4 and pin assembly | Updated existing review and verified carrier stack |
| DRW-004 S16 | E shafts/hardware and input/output stacks | Updated existing review, sections and verified independent rotations |
| DRW-004 S18 | K pin-slot parts and E3/K2 stack | Updated existing review and complete detailed pin-slot stack |
| DRW-002 S02, S06 | B3 owner and output interface | Interface dimensions and versioned owner reference |
| DRW-005 applicable hardware sheet | Shared CP-F3 retainer | Confirm exact detail page and owning drawing during reconciliation |

Keep one source review Assembly per original sheet, with a separate 1 mm decal board. Reuse existing reviews. Calibrate against explicit dimensions; an approximate isometric overlay does not establish dimensions or fit.

## Completion checklist

- [ ] Resolve all identity conflicts above and confirm the final parts, quantities and stationary supports.
- [ ] Detail every required physical part and functional interface; preserve source-qualified IDs and existing owners.
- [ ] Independently measure critical geometry and complete native drawings and source comparisons.
- [ ] Verify child assemblies, axial ordering, eccentricity, seating and structural clearance; list any accepted simplifications.
- [ ] Establish the test boundary: define the E2/E5 condition, stationary reference, input convention, initial phase and expected degrees of freedom before driving E3. Driving E3 alone is insufficient if another unconstrained input remains.
- [ ] Implement explicit K1/K3 pin motion in K2's slot; use carrier-relative gear relationships and independent E input/output shafts. Do not substitute a fixed ratio for the variable output.
- [ ] Drive E3 over a full repeat interval established from the resolved mechanism. Record quarter-turn checkpoints and slot extrema, extending beyond one carrier turn if needed for repetition.
- [ ] Compare unwrapped output angles at E6/E1 and the B3 interface with an independent calculation using the same source geometry and boundary conditions. Set numerical agreement criteria before running the acceptance test.
- [ ] Confirm constraint closure, pin engagement, continuous variable output and no unintended structural interference throughout the interval. Fine tooth contact remains deferred.
- [ ] Record observed positions, screenshots, limits and an accepted named Onshape version; update queue status only after the evidence is recorded.

## Keeping progress current

After each part or child assembly, update its component/dimension records and the [assembly register](../../onshape/assemblies/register.csv), then update the stage table and checklist here. Add actual native drawing and review URLs to the page catalogs. Record unresolved findings rather than marking a whole sheet complete from an outline overlay. Run local checks after catalog changes and rebuild the navigator. Local checks do not validate Onshape geometry or motion.

References: [work queue](../../ref/meta/onshape_work_queue.csv), [core mechanism map](CORE_MAP.md), [continuation evidence](RESUME_ENVELOPES.md#drw-004-sheet-14-e3e4-assembly-started), [source interpretation register](SOURCE_REGISTER.md), [component catalog](../../ref/meta/onshape_components.csv), [dimension ledger](../../onshape/inventory/dimensions.csv).

### E4 measurement and holes update 2026-11-28

Onshape Measure verified OD100.380 mm, ID85.000 mm and thickness1.600 mm. Thickness remains provisional as source evidence. S13 supports four joining holes, a diameter3 mm leader and65.1 mm right-hand vertical center spacing. Equal repeated diameters, square width and centered symmetry require flagged inference. No holes cut yet; see the [hole review](E3_E4_SOURCE_REVIEW.md#e4-dimensional-verification-and-joining-hole-review-2026-11-28).

### E4 joining holes and alignment

Four diameter3 mm through-holes added to existing E4 owner on a centered65.1x65.1 mm square. Native cut name flags width and centered symmetry PROVISIONAL. Lower centers explicitly constrained to construction vertices after measured offsets were corrected. All four E7/hole circular center distances now measure0.000 mm in the S14 working assembly. E7 remains a diameter5 envelope; detailed stem/head fit, axial seating and E3 joining holes remain pending. See [reconciliation evidence](E3_E4_SOURCE_REVIEW.md#four-joining-holes-added-and-aligned).

### E7 axial detail review

S14 endpoints resolve the nominal profile: diameter3 stem length3.20 mm, diameter5 head total height1.60 mm, outer top round R0.5 leaving1.10 mm straight wall, total height4.80 mm. The former axial conflict is resolved; E7 geometry is still an envelope. Preserve the existing datum before detailing and then verify linked pin seating. See [reconciliation](E3_E4_SOURCE_REVIEW.md#e7-axial-dimensions-reconciled).


### E7 detailed profile and seating check 2026-11-28

E7 owner detailed to D3x3.20 stem, D5x1.60 head and R0.5 top round, retaining axis and stem-end datum. Independent diameters and axial coordinates match the nominal profile. All four linked head undersides measure assembly Z1.600 while E4 outer face is Z3.200: seating fails. Next: correct pins +1.600 mm in assembly Z, resolve E3 matching holes, then recheck both plates. Existing mates retained; no fit acceptance. See [evidence](E3_E4_SOURCE_REVIEW.md#e7-detailed-model-and-seating-check-2026-11-28).


### Four E7 heads seated 2026-11-28

Applied requested +1.60 mm axial movement to all four existing E7 mates (local Z offset1.6 ->0 with existing connector orientation). Each head underside independently measures assembly Z3.200, matching E4 outer plane; XY retained. Nominal head seating passes. E3 still lacks joining holes. Next: separately suppressible four D3 through-holes on provisional65.1x65.1 square transferred from E4; keep S12 identity/40.0 diagonal, E3 center/off-axis holes and finished dimensions unresolved. E3 was reviewed but not modified. See [evidence and implementation plan](E3_E4_SOURCE_REVIEW.md#e7-mates-corrected-and-e3-joining-hole-plan-2026-11-28).
