#!/usr/bin/env python3
"""Generate docs/onshape/PARTS_STATUS.md from Onshape catalogs."""

import csv
from collections import Counter, defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
COMPONENTS = ROOT / "ref/meta/onshape_components.csv"
DRAWING_PAGES = ROOT / "ref/meta/onshape_drawing_pages.csv"
OUT = ROOT / "docs/onshape/PARTS_STATUS.md"

REVIEWED_PAGE_STATUSES = frozenset({
    "rough_outlines_verified_by_user",
    "reviewed_no_new_envelopes",
    "reviewed_link_issue_resolved",
})


def is_reviewed_status(status):
    """Return True only for explicit reviewed states.

    Statuses are matched exactly. A substring check wrongly treats
    ``not_reviewed`` as reviewed.
    """
    return status in REVIEWED_PAGE_STATUSES


def main():
    with COMPONENTS.open(newline="") as f:
        rows = list(csv.DictReader(f))

    created_rows = [r for r in rows if r["envelope_status"] == "native_envelope_created"]
    created_ids = {r["source_part_id"] for r in created_rows}
    created_map = {}
    for r in created_rows:
        pid = r["source_part_id"]
        if pid not in created_map or r["identity_status"] == "owning_definition_established":
            created_map[pid] = r

    all_ids = sorted({r["source_part_id"] for r in rows})
    not_created_ids = [pid for pid in all_ids if pid not in created_ids]

    owner_for = {}
    for r in rows:
        owner_for.setdefault(r["source_part_id"], r["owner_document_key"])
    not_by_owner = defaultdict(list)
    for pid in not_created_ids:
        not_by_owner[owner_for[pid]].append(pid)

    labels = Counter(created_map[p]["label_status"] for p in created_ids)

    # reviewed sheets
    with DRAWING_PAGES.open(newline="") as f:
        pages = list(csv.DictReader(f))
    reviewed = [p for p in pages if is_reviewed_status(p["review_status"])]
    status_counts = Counter(p["review_status"] for p in pages)

    lines = []
    lines.append("# Onshape part envelope status")
    lines.append("")
    lines.append("Generated from `ref/meta/onshape_components.csv` and `ref/meta/onshape_drawing_pages.csv`. Tracks rough static envelope creation and review state; not manufacturing acceptance.")
    lines.append("")
    lines.append("## Summary")
    lines.append("")
    lines.append(f"- Unique source part IDs in component catalog: {len(all_ids)}")
    lines.append(f"- Native envelopes created: {len(created_ids)}")
    lines.append(f"- Not yet created: {len(not_created_ids)}")
    lines.append(f"- Created with verified flush label: {labels.get('verified_flush_label', 0)}")
    lines.append(f"- Created with unverified label: {labels.get('created_unverified', 0)}")
    lines.append(f"- Created with no label recorded: {labels.get('not_created', 0)}")
    lines.append(f"- Source sheets reviewed: {len(reviewed)} of {len(pages)}")
    lines.append(
        "- Review status counts: "
        + ", ".join(f"{key}={value}" for key, value in sorted(status_counts.items()))
    )
    lines.append("")
    lines.append("## Reviewed source sheets")
    lines.append("")
    if reviewed:
        lines.append("| Sheet | Parts | Review status | Notes |")
        lines.append("|---|---|---|---|")
        for p in sorted(reviewed, key=lambda x: x["page_key"]):
            parts = p["depicted_part_ids"] or ""
            status = p["review_status"]
            note = p["notes"].replace("|", "\\|")
            lines.append(f"| {p['page_key']} | {parts} | {status} | {note} |")
    else:
        lines.append("None yet.")
    lines.append("")
    lines.append("## Created envelopes")
    lines.append("")
    lines.append("| Part ID | Owner doc | Kind | Label status | Onshape element | Notes |")
    lines.append("|---|---|---|---|---|---|")
    for pid in sorted(created_ids):
        r = created_map[pid]
        url = r["onshape_element_url"]
        link = f"[link]({url})" if url else ""
        notes = r["notes"].replace("|", "\\|")
        lines.append(f"| {pid} | {r['owner_document_key']} | {r['envelope_kind']} | {r['label_status']} | {link} | {notes} |")
    lines.append("")
    lines.append("## Not yet created (by owner document)")
    lines.append("")
    for owner in sorted(not_by_owner):
        pids = sorted(not_by_owner[owner])
        if not pids:
            continue
        lines.append(f"### {owner} ({len(pids)})")
        lines.append("")
        lines.append(", ".join(pids))
        lines.append("")
    lines.append("## Notes")
    lines.append("")
    lines.append("- Rows in `onshape_components.csv` are drawing-qualified candidates; a single physical part may appear under multiple drawings. Only the owning definition row carries the created envelope link.")
    lines.append("- `verified_flush_label` indicates the flush source-ID label has been checked; `created_unverified` means the label exists but is not yet verified; `not_created` means no label recorded yet.")
    lines.append("- Regenerate with `python3 scripts/generate_parts_status.py` after catalog changes.")
    lines.append("")

    OUT.write_text("\n".join(lines))


if __name__ == "__main__":
    main()