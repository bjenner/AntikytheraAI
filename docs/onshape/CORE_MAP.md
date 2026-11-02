# Core mechanism: source-linked review map

Prepared 2026-10-31. This is the reviewable CAT-01/KIN-01 draft, not accepted CAD or motion.
The starting mechanism milestone remains input, structure, Sun/date, Moon position/phase, and Metonic.

## Find your way around

| Review item | Where to find it |
| --- | --- |
| Searchable parts, connections and source issues | [Project navigator](../../onshape/navigation/index.html) |
| 154 drawing-qualified component candidates | [Core register](../../ref/meta/onshape_core_components.csv) |
| 28 candidate mechanical connections | [Connection register](../../onshape/mechanism_connections.csv) |
| 55 separate source tooth-count claims | [Tooth claims](../../onshape/core_tooth_claims.csv) |
| 14 interpretation/revision issues | [Source issues](../../onshape/core_source_issues.csv) |
| Complete source PDF/page directory | [Page catalog](../../ref/meta/onshape_drawing_pages.csv) |

These counts describe this draft's records, not confirmed unique physical parts. The existing 342 legacy
records remain intact. Many core parts were absent as named candidates there: blank `legacy_part_id`
means reconciliation is still required. No historical observation was silently promoted to a part.
Drawing-qualified keys such as `DRW-004:ip1` preserve identity while conflicting tokens are reviewed.

## Functional map

Solid arrows below show candidate motion paths; dotted arrows identify unresolved assembly interfaces.
This is a functional overview. The CSV gives edge-specific evidence, confidence and carrier context.
An arrow is not an instruction to apply a fixed Gear relation.

```mermaid
flowchart LR
    A["Crank / A1\nDRW-001"] --> B["B1 / B2 annual group\nDRW-002"]
    B --> DATE["Date display\nDRW-008"]
    B --> C["C1/C2 -> D1/D2 -> E2/E5\nDRW-004"]
    B --> L["L1/L2 -> M1/M2/M3\nDRW-004 + DRW-015"]
    L --> N["N1/N2/N3 -> Metonic pointer\nDRW-015; counts disputed"]
    L --> E["E3/E4 moving carrier\nvia M3"]
    C --> K["K1 pin / K2 slot\ncarried by E3; variable motion"]
    E --> K
    K --> OUT["E6/E1 -> B3\nlunar longitude output"]
    OUT --> MOON["Moon pointer / phase carrier\nDRW-016"]
    B -.-> SUN["Shared front interfaces\nSP / Saturn-Sun + Sun pin-slot\nDRW-021 + DRW-022"]
    SUN -.-> B0["True-Sun axle / B0"]
    B0 --> PHASE["B0 / MA1 differential\nMoon-relative phase orb"]
    MOON --> PHASE
```

The internal plate is stationary support, not the owner of every moving gear depicted on it.
The M group is shared by the calendar and lunar carrier: create it once. The Moon assembly must
retain the moving E3 carrier and the offset K1/K2 pin-slot. Lunar phase compares Sun and Moon
motion in a moving frame. Neither behavior can be replaced by a fixed global ratio.

## Ownership and document boundaries

These are proposed functional owners for reconciliation, not changes to every legacy owner field.
The core register is authoritative for this proposal; the existing part catalog retains its old
source-family assignments until identities are accepted.

| Owner | Proposed native definitions | Main drawing evidence |
| --- | --- | --- |
| AK-01 Layout/shared | Master datums and common hardware; no downstream geometry dependencies | DRW-005; source axle references |
| AK-20 Structure | Internal plate, rear support, front support interfaces | DRW-004 S07-S08; DRW-006; DRW-010 |
| AK-10 Input/B wheel | A family, B family, including one owning B0 and B3 definition | DRW-001 S02-S07; DRW-002 S02-S10; DRW-003 S01 |
| AK-40 Moon | C/D/E/K train, explicit lunar carrier and pin-slot, Moon/MA1 display | DRW-004 S03-S06/S09-S18; DRW-016 |
| AK-50 Metonic | L/M shared drive, N group and Metonic pointer | DRW-004 S19-S20; DRW-015 |
| AK-30 Sun/date | Date display, Sun pin-slot, true-Sun shaft interfaces | DRW-008; DRW-021 |
| AK-70 Shared front components | Minimum SP and Saturn/Sun interfaces needed for the core | DRW-022; DRW-020; manual pp46/60-63 |
| AK-02 Integration | Placement, grounding, cross-boundary mates and single input | General assembly manual pp45-58; all above |

Model Parts/Part Studios in their owning document. Build internal subassemblies there where possible.
Insert each versioned subassembly into AK-02 and connect shared shafts there. In particular, connect
AK-50 M3 to AK-40 E3 at integration; do not make Moon and Metonic documents depend on each other.
B0 and B3 occur in Sun/Moon views but should be inserted as the same physical definitions from AK-10.
Do not insert an entire subsystem twice merely to expose a shaft. Leave moving subassemblies unlocked.
Create mounting/input/output/carrier mate connectors, with axial datums, before assembly placement.

## Drawing review route

| Stop | Open source pages | What to compare |
| --- | --- | --- |
| 1. Input and B wheel | DRW-001 S02/S03/S05/S06/S07; DRW-002 S02/S03/S06; DRW-003 S01 | A1/B1 perpendicular axes; input shaft stack; B0/B3 are independent interfaces; annual-group attachment |
| 2. Fixed structure | DRW-004 S07/S08; general assembly pp45-58 | Plate coordinate datums and coaxial shafts; use axle-hole positions, not sums of tip radii |
| 3. Two rear drive branches | DRW-002 S04/S05; DRW-004 S04/S09/S10/S19/S20 | B2-C1-C2-D1-D2-E2 versus B2-L1-L2-M1; shared M2/M3 shaft |
| 4. Lunar variable motion | DRW-004 S03/S05/S06/S11/S14/S16/S18 | Separate inner/outer E shafts, E3 carrier, eccentric K axes, pin and slot; B3 output |
| 5. Front outputs | DRW-008 S02/S03; DRW-021 S03/S04/S06/S08; DRW-016 S02/S03/S04/S08 | Date follows annual group; true Sun needs slot geometry; B0/MA1 phase needs moving carrier |
| 6. Metonic output | DRW-015 S02/S03/S04/S05/S06 | N gear identities/counts and pointer/slider coupling |

Source page keys always mean **PDF page**, not necessarily the printed sheet. Moon PDF page 8,
for example, prints Sheet 5. Use the page catalog's local PDF/PNG links; no uncreated Onshape links
have been supplied. Whole-source sheet hover scenes can follow each batch using its owning geometry.

## Motion schedule: what can be used now

Normalize the first review to one B1 revolution. The date coupling and manual's annual descriptions
make B1 a useful provisional year datum. Pick front-facing positive rotation and explicitly map the
perpendicular A axis sign; screenshots alone do not establish signs.

| Output / intermediate | Candidate expectation | Evidence and limits |
| --- | --- | --- |
| B1 vs A1 | Magnitude 48/223 turn per input turn; one B1 turn needs 223/48 crank turns | Manual p22 explicitly gives both counts and coupling; p77 agrees; A1 image count agrees. Placement/sign not yet accepted |
| Date | One turn per B1 turn | Manual p22; DRW-002 S03/DRW-008 S03. Pointer/shaft mate still to trace |
| E2 drive | Magnitude `(64/38)*(48/24)*(127/32) = 254/19` turns per B1 turn | Drawing BOM and detailed mesh path; manual p77 E2 ratio 13.3684 corroborates. This is an intermediate, not the final variable-motion Moon |
| E3 carrier | Magnitude `(64/38)*(53/96)*(27/223) = 477/4237` turns per B1 turn | Candidate rigid M group and M3/E3 mesh; must resolve shaft interfaces |
| Moon longitude | Candidate mean 254/19 turns/year with periodic modulation | Must test complete carrier/pin-slot train; do not animate Moon using this fixed ratio |
| Moon phase | Candidate mean Moon-minus-Sun 235/19 cycles/year | Conditional on lunar mean 254/19 and annual mean Sun; orb convention and offset still to verify |
| True Sun | Annual mean plus source pin-slot modulation | No accepted absolute equation/phase yet; sun1's table entry is not automatically the pointer rate |
| Metonic | Drawing-based candidate `(64/38)*(53/96)*(15/53) = 5/19` turns/year | Provisional n1=53 claim; manual table conflicts. Candidate five turns in 19 years; confirm pointer/dial coupling before acceptance |

These are algebraic/source review targets. They are not independent observed CAD results. Keep the
actual output checkpoint `observed_position` and `version_url` empty until measured in accepted CAD.
A matching algebraic period does not justify choosing a conflicting tooth count without review.

## Source issues to resolve before accepting motion

The issue CSV holds all findings. The first review should concentrate on:

- Mixed drawing revisions: B is Rev7.0, internal plate Rev8.1, several related drawings Rev8.0.
- N1/N2/N3 count claims differ: manual p77 **52/15/63**, Metonic S02 **53/57/15**.
- L/M and common spacer/fork hardware suffixes shift between parts lists and detail pages. Do not equate axles by ID alone.
- `ip1` means a stationary plate in DRW-004, but a 51-tooth gear in the manual table.
- E1/E6 and E2/E5 need independent concentric motion; the manual's e2-to-e1-axle rivet sentence conflicts.
- Detailed drawings say B2/C1 and M3/E3 while some prose says B1/C1 or M2/E3.
- B17/B18 plate/post wording, A11/A12 and Moon ma0/ma1/mb2 callouts need qualified identities.
- Clearance formulas contain inconsistent radius/diameter labels. Preserve the source numbers without
  converting them into authoritative axle coordinates.

## Modeling batches and checkpoints

1. **Layout:** establish internal-plate plane, B axis, A axis, named shaft axes and axial envelopes.
   Review DRW-001 S03, DRW-004 S07/S08 and DRW-003 S01 together. Record unresolved coordinates explicitly.
2. **Input skeleton:** owning A/B discs and shafts, simplified supports, one input and B1/date relationship.
   Resolve the B1/B2 rigid group and independent B3/B0 interfaces. Gate: perpendicular placement and DOF review.
3. **Shared rear drive:** C/D, L/M, E inner/outer groups, carrier disc. Gate: shaft identities and relative motion;
   defer N counts and fine gear teeth. Connect M3/E3 once at AK-02.
4. **Lunar mechanism:** E3 carrier, eccentric K axes, pin-slot and B3 output. Gate: constraint closure over
   a repeating cycle and numerical intermediate/output checks, including variable speed.
5. **Minimum front core:** necessary SP/Saturn-Sun interfaces, date display, Sun slot/true-Sun shaft.
   Gate: annual mean and variable Sun motion; full planet trains remain deferred.
6. **Moon phase:** lunar pointer, Sun-mounted B0 and MA1/orb mechanism. Gate: relative phase against
   independent Sun/Moon angles at new/full/quarter conventions, with phase offsets documented.
7. **Metonic:** reconcile N counts, complete pointer and slider, verify the source dial sweep.
   Gate: independent period/turn/direction checks; unresolved conflicts cannot receive a pass.
8. **Core integration:** single input drives all core outputs; check DOFs and structural interference.
   Save named owning versions and an integration version with source/hover/native drawing links.

This order deliberately moves between drawings. Each accepted batch records its source pages and
updates the same owning geometry. Decorative engraving, full sheet recreation, full planets,
fine tooth contact and manufacturing compensation follow functional core validation.

## Source files reviewed

- DRW-001 a.pdf, DRW-002 b.pdf, DRW-003 b1 gear assembly.pdf, DRW-004 ip.pdf.
- DRW-005 Common Parts.pdf (selected hardware), DRW-008 Date.pdf, DRW-010 Front Plate.pdf (BOM), DRW-015 Metonic.pdf, DRW-016 Moon.pdf, DRW-021 Sun.pdf.
- Operating manual Rev1.1: printed pp14-22, sections 6.1/6.2/6.5, p77 table, pp157-161 and pp182-196.
- Full-page visual checks included B S03, B1 assembly S01, IP S02/S18/S20 and Metonic S01/S02; p77 table was
  rendered at higher resolution. Other entries are text/BOM-derived candidates and are marked accordingly.

No mechanism CAD was modeled or accepted in this mapping step. Existing A1 and disposable LINK-01
proof remain separate. No Git commit created.

## Layout continuation - 2026-11-01

The first [plate station package](PLATE_LAYOUT.md) transcribes 14 locations from DRW-004 S08 and preserves three conflicting dimension chains. Temporary station IDs avoid prematurely assigning gear shafts. Plate vertical offset, frame orientation and A/B placement remain unresolved. After sign-in, fourteen native parametric reference circles were created in AK-01. Two native measurements match the data; see [construction evidence](../../onshape/qa/ip1_station_layout.md). No mechanism parts or motion have been accepted.

Six candidate shaft connectors and their source-distance comparisons are now recorded in [SHAFT_LAYOUT.md](SHAFT_LAYOUT.md). The source-view orientation remains unresolved; no moving subsystem has been accepted.

## Input owning geometry - 2026-11-01

Five simplified native input-family parts now exist in AK-10. See [INPUT_ENVELOPES.md](INPUT_ENVELOPES.md) for direct links, measured envelope checks and the still-unapplied assembly recipe. Fine teeth are omitted. B0/B3 are separate owning definitions. No assembly or motion pass is claimed.
