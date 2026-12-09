# Complete labeled envelope milestone

The active milestone is a complete, navigable static model before detailed CAD.
Animation, motion validation, tooth geometry, contact refinement and manufacturing
are deferred. Existing research and the five A/B owning envelopes are preserved.

## Directory and ownership

All twelve documents in `ref/meta/onshape_documents.csv` now exist. The eight new
public documents were explicitly approved on 2026-11-01. Each document has the
native tab folders Parts, Source Reviews, Native Drawings and Assemblies.
Folder creation is complete; filing tabs and drawing-family subfolders remains.
Default empty tabs are not modeled parts.

Each confirmed physical definition gets one owning Part Studio. Its functional
origin stays fixed. Working assemblies insert the owner once per physical occurrence.
Source reviews insert linked owning parts or assemblies and apply presentation mates.
Cross-document links use named source versions after review gates pass. No envelope acceptance version
has been claimed for the complete model.

## Inventory registers

- `ref/meta/onshape_components.csv`: drawing-qualified candidates and established
  owners, with separate identity, envelope and label status.
- `onshape/inventory/bom_claims.csv`: source quantity claims, including raw text.
- `onshape/inventory/occurrence_groups.csv`: quantity groups tied to those claims.
- `onshape/inventory/dimensions.csv`: explicit, derived or estimated dimensions,
  modeled values, actual measured results and evidence.
- `onshape/inventory/sheet_reviews.csv`: one coverage row per source page.
- `onshape/inventory/tabs.csv`: planned tabs and actual created links.

The initial extraction contains 400 quantity claims, 21 common-part definition
rows and 443 drawing-qualified candidates across 171 pages. These are not 443
confirmed unique parts. Repeated hardware and references in nested BOMs must be
reconciled visually before counting definitions or assembly quantities. Empty
canonical-definition fields mean unresolved identity. The five existing A/B
owners are established; the final mechanism count remains unknown.

PDF text extraction is staging evidence, not visual source acceptance. Preserve
conflicting IDs until resolved. Preserve the established A11-to-A12 reconciliation
and the open B1, B7 and B10/B13-B16 findings.

## Modeling and review sequence

The static assembly pass starts with the A1 subassembly on DRW-001 S05. See
[`onshape/assemblies/register.csv`](../../onshape/assemblies/register.csv) for the native assembly,
assembled source comparison, child occurrences, and open findings. Use the source ID alone for an
owning Part Studio and its part, retaining a drawing or sheet qualifier for conflicts.

Build detail-sheet subassemblies first, then reuse them on assembly-only sheets and in subsystem
assemblies. Integrate those in AK-02 against the structural frame. Define relative part placements
once in the working assembly. Record explicit, derived, or estimated placement inputs there.
Keep provisional attachments editable and document expected overlaps for later clearance and motion checks.

1. Review each drawing family in source order. Match every callout to an inventory
   entry or an explicitly unresolved identity. Record cross-family dependencies.
2. Resolve ownership before creating a new physical definition. Use discs,
   cylinders, rings or bounding boxes. Add only overall dimensions needed for space.
3. Record dimension basis and callout. Estimates require an editable value and a
   visible estimate flag; never describe an estimate as a source dimension.
4. Add a separately suppressible flush contrasting face ID. Verify visibility,
   unchanged bounds and unchanged solid-part count. Small/concealed parts also
   need review callouts. The flush-ID generator passed its B1 trial and has been visually checked on six envelopes; see onshape/qa/flush_part_id.md.
5. Create or extend the page's [source-sheet review assembly](#source-sheet-review-assemblies)
   and prepare a grouped native dimensioned drawing. Use the owning geometry for both. For an
   assembled source view, mate the parts in the working assembly first and insert it into the review.
6. Build static subsystem assemblies, then integration. Name placement references
   and record offsets, estimated locations and envelope overlaps. Temporary static
   constraints make no claim about functional motion.
7. Record evidence, unresolved issues and a named envelope/static review version
   when that batch passes. Update dependencies deliberately.

## Source-sheet review assemblies

Use one Onshape review Assembly tab per original source sheet. Add individual part details and
assembled views to that same tab as their geometry becomes available. The review contains the
source board and linked model instances. Working assemblies hold the internal mates and can be
reused in other sheets and subsystems.

1. **Make the source board.** Use the full original page PNG with its title block and attribution.
   In a dedicated Part Studio such as `PS - DRW-004 S10 - Source board`, extrude a rectangular
   solid **1 mm** thick. Apply the PNG to the top face with Onshape's **Decal** feature and keep
   **Maintain aspect ratio** enabled. Size the board to match the calibrated decal. Check the scale
   against an explicit dimension on the target view. If one sheet needs different scales, place
   additional calibrated boards side by side in its review assembly. Keep model geometry at 1:1.
2. **Open the sheet's review assembly.** Reuse the existing review tab or create one named for
   the whole sheet, such as `REV - DRW-004 S10 - Source comparison`. File the board Part Studio
   and review Assembly in **Source Reviews**. Insert and fix the board. Use its decal face as
   the reference for orientation and hover height.
3. **Insert the model and set the hover placement.** For an assembled view, use **Insert > Assemblies**
   to insert the existing working assembly as one linked subassembly. Set one top-level Fastened
   mate or equivalent placement to orient the whole group over the illustration with a positive
   gap above the decal. Make any corrections to relative part placement in the working assembly.
   For a static snapshot of a movable subassembly, lock the desired pose in the review when needed.
   For individual detail views, insert the owning parts directly and mate each instance above its
   corresponding view. Use named source versions for links across documents.
4. **Verify and record.** Check that the decal and linked geometry are visible together, the review
   pose matches the intended source view, and the assembled group retains its internal placements.
   Record the board link, calibration dimension or provisional basis, and hover offset in the review
   notes. Enter the review Assembly URL in `hover_review_url` in the page and sheet review catalogs.
   Record each working Assembly URL and the shared sheet review URL in their respective columns
   in `onshape/assemblies/register.csv`.

Consolidate older comparisons as their sheets are revisited. Keep the earlier review links
available until the shared review has been checked and the catalog link has been updated.

- [Onshape Decal documentation](https://cad.onshape.com/help/Content/PartStudio/decal.htm)
- [Onshape assembly insertion documentation](https://cad.onshape.com/help/Content/Assembly/insert_parts_and_assemblies.htm)

## Completion gate

Every callout must reconcile; every unique definition must have a labeled envelope
or documented exception; quantities must reconcile; every detail-bearing page must
have both review forms; comparison dimensions need measured results or explicit
unchecked status; all intended occurrences need placements or listed exceptions.
Local catalog checks passing does not establish any of these CAD gates.

Run `python3 scripts/check_onshape.py`, the Onshape unit tests and agent policy
check after catalog changes. Rebuild `onshape/navigation/index.html`. No Git commit
unless requested. Existing OpenSCAD checks apply only when its geometry/routing
is changed.
