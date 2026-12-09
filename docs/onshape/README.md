# AntikytheraAI: virtual mechanism workspace

Active first milestone: the complete labeled static envelope model of ALL mechanism parts. Establish the inventory, full document tree, source-sheet comparisons and rough static assemblies before detailed parts, motion or tooth meshing. Use simple envelopes with flush contrasting source IDs. Mark estimates explicitly. The earlier core-motion priority is superseded; its research remains useful evidence.

**Active workflow:** [Envelope/static implementation](ENVELOPE_WORKFLOW.md).

**Next:** [Start here](START_HERE.md). **Browse:** [Local project navigator](../../onshape/navigation/index.html).
**Current queue:** `ref/meta/onshape_work_queue.csv`. **Interpretations:** [Source register](SOURCE_REGISTER.md).

## Document directory

Create these in the Onshape folder `AntikytheraAI` as needed. Directory and actual URLs live in
`ref/meta/onshape_documents.csv`; planned rows are not claims that documents exist.

| Key | Document | Principal references |
| --- | --- | --- |
| AK-00 | Reference Library | All PDFs, page catalog and source attribution |
| AK-01 | Layout and Shared Library | Master datums, reusable scripts, common hardware / DRW-005 |
| AK-02 | Complete Mechanism | Core and full integration assemblies |
| AK-10 | Input Drive and B Wheel | DRW-001 to 003 |
| AK-20 | Structure and Housing | DRW-004, 006, 010, 011 |
| AK-30 | Sun and Date | DRW-008, 021 |
| AK-40 | Moon and Node | DRW-016, 017 |
| AK-50 | Metonic Calendar | DRW-015 |
| AK-60 | Rear Cycles | DRW-007, 009, 018, 019 |
| AK-70 | Superior Planets | DRW-012, 013, 020, 022 |
| AK-80 | Mercury | DRW-014 |
| AK-90 | Venus | DRW-023 |

Principal references suggest ownership; they do not mean all parts depicted there belong to that document.
Keep the existing input-mesh document as a sandbox; its actual URL is in `onshape_sandboxes.csv`.
Do not rename or move it until its review workflow has been demonstrated.

## Parts, assemblies, and dependencies

Each physical part has one owning definition and stable source ID. Geometry is native Onshape;
other assemblies insert linked instances rather than rebuilding or copying it.
Use one owning Part Studio per unique physical part. Reuse shared hardware definitions.
Use `PS - A1 input components`, `ASM - Input drive`, `REV - DRW-001 S05 - Hover comparison`,
and `DWG - A1 - Virtual reference` naming. File working assemblies in Assemblies and file
source boards and review assemblies in Source Reviews.
Keep native drawings in Native Drawings; they need not match original sheet layouts.

Dependency direction is Layout/shared -> Subsystems -> Integration. AK-01 never depends on AK-02.
Subsystems own internal mates and motion; AK-02 owns subsystem placement and interconnections.
Use named mounting, input, output, and carrier mate connectors. Do not insert the same physical
shaft twice at a subsystem boundary. Insert linked parts and subassemblies in working and review
assemblies. Use Derived for construction Part Studios with one-way geometry references.

References across documents use named source versions. Record consumer/source versions in
`onshape/checkpoints.csv`; update dependencies outward from shared definitions and rerun affected checks.
Do not automatically update every link. Demonstrate moving-subassembly behavior across documents
before relying on it for the mechanism. Source: https://cad.onshape.com/help/Content/Document/linking_documents.htm

## Catalogs and status

- `ref/meta/onshape_parts.csv`: 342 historical entries, classified as named candidates or observations;
  proposed ownership; canonical IDs only for named candidates; alias candidates are NOT automatic merges.
  Source, assembly, motion, and manufacturing verification have separate columns.
- `ref/meta/onshape_drawing_pages.csv`: every engineering PDF page; explicit printed-sheet verification;
  source assets, depicted IDs, CAD/review/drawing links, and open review state.
  Record a supplied source-sheet tab link in `source_page_onshape_url`; reserve
  `source_pdf_onshape_url` for a known original PDF tab.
- `ref/meta/onshape_documents.csv`: owning documents, intended dependencies, and integrated versions.
- `ref/meta/onshape_sandboxes.csv`: current experiment URLs with evidence limits.
- `ref/meta/onshape_work_queue.csv`: tasks, prerequisites, acceptance, and next action.
- `onshape/mechanism_connections.csv`: sourced driving/driven IDs, tooth counts, axes, carriers, rigid groups.
- `onshape/qa/virtual_reviews.csv`: source, CAD, and motion review evidence; no fabrication acceptance implied.
- `ref/meta/onshape_coverage_audit.csv`: legacy file-versus-metadata findings, retained as historical evidence.

There is no verified unique physical-part count yet. 137 named candidates plus 205 observations
must be reconciled; inferred groups and assembly observations are not additional physical parts.
Verify depicted IDs sheet by sheet. Blank URLs mean not created/registered; blank ratios mean unknown.
Use relative source paths for local review; Onshape source PDF links are filled only after import.

## Three review views

1. One [source-sheet review assembly](ENVELOPE_WORKFLOW.md#source-sheet-review-assemblies) per
   original page. Apply the page PNG as a Decal to a 1 mm solid board in a separate Part Studio.
   Insert the board into the review and add individual parts and linked subassemblies as they are
   ready. The original PDFs remain available as readable reference tabs.
2. Native Onshape drawing of the SAME owning geometry, with useful model-derived dimensions and sections.
3. Working assembly for part placement and later single-input motion. Establish relative placements
   there once and reuse them by inserting that assembly as a linked subassembly in each review.

Apply hover offsets and alignment in the review assembly. Calibrate the board and decal to the
relevant view using an explicit source dimension. A sheet can contain views at different scales.
A native drawing reports modeled dimensions, not proof of source correctness. Add a note listing
simplifications and provisional dimensions. Use reference geometry for gear diameters as needed.
Do not add manufacturing tolerances or make print-ready claims.

## Validation and checkpoints

Run `python3 scripts/check_onshape.py` and `python3 -m unittest discover -s tests -p 'test_onshape.py'`.
Regenerate the local navigator with `python3 scripts/build_onshape_navigation.py`.
These commands check local data and experimental profile mathematics, not Onshape execution or motion.
Legacy commands remain `bash scripts/check_agents_policy.sh` and `bash scripts/check_all.sh` when needed.
No SCAD geometry/router changes are required by this organization update.

Validate source interpretation, degrees of freedom, carrier/slot relationships, independent expected
ratios/directions/phase/checkpoints, and structural interference before accepting virtual milestones.
Gear-envelope overlaps may be intentional; tooth contact, friction, strength, and printability are deferred.
Create named versions after accepted packages; commit on main only when requested.

Earlier physical-pilot instructions and user-modified OpenSCAD plans are preserved under `archive/`.
The old A1-B1 physical gate is superseded. Keep its source findings and experimental scripts, but do not
block virtual assembly work on tooth-profile refinement or physical tests. Local source PDFs/PNGs are
ignored by existing Git rules; keep backups and attribution (THIRD_PARTY_NOTICES.md).

## Core mapping draft

See [Core review map](CORE_MAP.md): drawing-qualified component candidates, source tooth claims, candidate connections, open issues and dependency-based modeling batches. CAT-01/KIN-01 are ready for source review, not accepted motion. No legacy IDs were promoted or merged.

## First layout construction package

[Internal plate station layout](PLATE_LAYOUT.md) records the dimensioned Sheet 8 locations, alternate dimension chains, and the remaining frame/shaft-identity checks. The 14 native construction circles are installed in AK-01; [live checks and tab links](../../onshape/qa/ip1_station_layout.md) record two measured dimensions. Frame and shaft identities remain provisional.

## Input parts now available

[AK-10 input envelopes](INPUT_ENVELOPES.md): native A1/B1/B2/B3/B0 definitions, source parameter table, direct tab links and dimensional evidence. The next stage is remaining labeled envelopes, source comparisons and static assembly placement; no named accepted mechanism version yet.

## Carrier milestone tracker

[Carrier pin slot plan and progress](CARRIER_MILESTONE.md) collects the KIN-CARRIER-01 parts, working assemblies, source sheets, drawing packages and completion gates. Detailed functional geometry precedes this later motion test; the static envelope milestone remains the current project priority.
