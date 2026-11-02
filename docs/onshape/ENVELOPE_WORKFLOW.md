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
origin stays fixed. Reviews derive the owner and apply presentation transforms;
assemblies insert the owner once per physical occurrence. Cross-document links
use named source versions after review gates pass. No envelope acceptance version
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

1. Review each drawing family in source order. Match every callout to an inventory
   entry or an explicitly unresolved identity. Record cross-family dependencies.
2. Resolve ownership before creating a new physical definition. Use discs,
   cylinders, rings or bounding boxes. Add only overall dimensions needed for space.
3. Record dimension basis and callout. Estimates require an editable value and a
   visible estimate flag; never describe an estimate as a source dimension.
4. Add a separately suppressible flush contrasting face ID. Verify visibility,
   unchanged bounds and unchanged solid-part count. Small/concealed parts also
   need review callouts. The flush-ID generator passed its B1 trial and has been visually checked on six envelopes; see onshape/qa/flush_part_id.md.
5. Create the calibrated source-page hover review and grouped native dimensioned
   drawing from owning geometry. Calibrate individual views using dimensions;
   never scale owners to fit a page image.
6. Build static subsystem assemblies, then integration. Name placement references
   and record offsets, estimated locations and envelope overlaps. Temporary static
   constraints make no claim about functional motion.
7. Record evidence, unresolved issues and a named envelope/static review version
   when that batch passes. Update dependencies deliberately.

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
