#!/usr/bin/env python3
"""Generate onshape/inventory/progress.json from the Onshape catalogs.

Derived counters are recomputed on every run so the summary cannot drift.
The one manual observation (``six_part_overlay_review_tabs``) is carried
over from the existing file.
"""

import csv
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
COMPONENTS = ROOT / "ref/meta/onshape_components.csv"
PAGES = ROOT / "ref/meta/onshape_drawing_pages.csv"
TABS = ROOT / "onshape/inventory/tabs.csv"
BOM = ROOT / "onshape/inventory/bom_claims.csv"
DOCUMENTS = ROOT / "ref/meta/onshape_documents.csv"
REVIEWS = ROOT / "onshape/qa/virtual_reviews.csv"
OUT = ROOT / "onshape/inventory/progress.json"

MANUAL_KEYS = ("six_part_overlay_review_tabs",)


def load_rows(path):
    with path.open(newline="") as stream:
        return list(csv.DictReader(stream))


def main():
    components = load_rows(COMPONENTS)
    pages = load_rows(PAGES)
    tabs = load_rows(TABS)
    bom = load_rows(BOM)
    documents = load_rows(DOCUMENTS)
    reviews = load_rows(REVIEWS)

    created_ids = {
        row["source_part_id"]
        for row in components
        if row["envelope_status"] == "native_envelope_created"
    }
    verified_label_ids = {
        row["source_part_id"]
        for row in components
        if row["label_status"] == "verified_flush_label"
    }

    previous = json.loads(OUT.read_text()) if OUT.exists() else {}

    progress = {
        "generated_by": "scripts/generate_progress.py",
        "bom_quantity_claims": sum(
            1 for row in bom if row["row_kind"] != "definition_catalog"
        ),
        "source_qualified_candidates": len(components),
        "native_envelopes": len(created_ids),
        "source_pages": len(pages),
        "planned_or_existing_tabs": len(tabs),
        "established_owning_definitions": sum(
            1
            for row in components
            if row["identity_status"] == "owning_definition_established"
        ),
        "standard_folder_sets_created": len(documents),
        "verified_flush_labels": len(verified_label_ids),
        "source_overlay_review_tabs": sum(
            1 for row in reviews if row["status"] == "user_reviewed_rough_outlines"
        ),
    }
    for key in MANUAL_KEYS:
        progress[key] = previous.get(key, 0)
    progress["notes"] = (
        "Counts are generated from the Onshape catalogs; see "
        "scripts/generate_progress.py. Candidate counts are drawing-qualified "
        "rows, not unique physical parts. Manual counter(s) carried over: "
        + ", ".join(MANUAL_KEYS)
        + "."
    )

    OUT.write_text(json.dumps(progress, indent=2) + "\n")


if __name__ == "__main__":
    main()
