#!/usr/bin/env python3
"""Build the local, searchable project directory from editable CSV catalogs."""
import csv
import html
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUTPUT = ROOT / 'onshape/navigation/index.html'


def read_csv(path):
    with (ROOT / path).open(newline='') as stream:
        return list(csv.DictReader(stream))


def text(value):
    return html.escape(str(value), quote=True)


def cell(key, value):
    if not value:
        return '<td class="empty">—</td>'
    if key.endswith('_url') and value.startswith('https://'):
        return '<td><a href="' + text(value) + '" target="_blank" rel="noopener">Open</a></td>'
    if key in ('pdf_path', 'png_path'):
        return '<td><a href="../../' + text(value) + '">' + text(value) + '</a></td>'
    return '<td>' + text(value) + '</td>'


def section(title, path, columns, opened=False):
    rows = read_csv(path)
    headers = ''.join('<th>' + text(label) + '</th>' for key, label in columns)
    body = ''.join('<tr>' + ''.join(cell(key, row.get(key, '')) for key, label in columns) + '</tr>' for row in rows)
    return ('<details' + (' open' if opened else '') + '><summary>' + text(title) +
            ' (' + str(len(rows)) + ')</summary><p>Source: <a href="../../' + text(path) + '">' +
            text(path) + '</a></p><div class="scroll"><table><thead><tr>' + headers +
            '</tr></thead><tbody>' + body + '</tbody></table></div></details>')


def render():
    sections = [
        section('Static assembly register', 'onshape/assemblies/register.csv', [
            ('assembly_key','Assembly'),('source_page_key','Source page'),('owner_document_key','Owner'),
            ('source_callout','Callout'),('child_occurrences','Occurrences'),('assembly_url','Assembly'),
            ('review_url','Hover review'),('status','State'),('notes','Open findings')], True),
        section('Full envelope inventory - source-qualified candidates, not unique counts', 'ref/meta/onshape_components.csv', [
            ('component_key','Source-qualified identity'),('owner_document_key','Owner'),('description','Description'),
            ('identity_status','Identity state'),('canonical_definition_key','Established definition'),
            ('envelope_kind','Envelope'),('envelope_status','Geometry state'),('label_status','Label state'),
            ('source_page_keys','Sources'),('onshape_element_url','Owning CAD'),('notes','Limits')], True),
        section('Source BOM quantity claims - do not sum into mechanism totals', 'onshape/inventory/bom_claims.csv', [
            ('claim_id','Claim'),('source_page_key','BOM page'),('source_part_id','Printed ID'),
            ('quantity','Source quantity'),('description','Source description'),('component_key','Qualified candidate'),('status','Review state')]),
        section('Envelope dimensions and actual measurements', 'onshape/inventory/dimensions.csv', [
            ('component_key','Part'),('dimension','Dimension'),('source_value','Source'),('model_value','Entered model'),
            ('measured_value','Actual measurement'),('units','Units'),('basis','Basis'),('source_page_key','Source page'),
            ('source_callout','Callout'),('comparison_status','Comparison'),('estimate_reason','Estimate reason')]),
        section('Complete source-page review coverage', 'onshape/inventory/sheet_reviews.csv', [
            ('page_key','Page'),('page_kind','Classification'),('coverage_status','Coverage'),
            ('calibration_status','Calibration'),('hover_review_url','Hover'),('native_drawing_url','Native drawing'),('static_assembly_url','Static assembly')]),
        section('Planned and created tabs', 'onshape/inventory/tabs.csv', [
            ('document_key','Document'),('folder','Folder'),('title','Tab'),('tab_type','Type'),('status','State'),('element_url','Actual tab')]),
        section('Work queue', 'ref/meta/onshape_work_queue.csv', [
            ('task_id','Task'),('title','Work'),('document_key','Owner'),('status','State'),
            ('source_page_keys','Source pages'),('next_action','Next action')], True),
        section('Document directory', 'ref/meta/onshape_documents.csv', [
            ('document_key','Key'),('document_name','Document'),('purpose','Contents'),
            ('milestone','Milestone'),('status','State'),('document_url','Onshape'),
            ('integrated_version_url','Integrated version')], True),
        section('Existing sandbox', 'ref/meta/onshape_sandboxes.csv', [
            ('sandbox_name','Document'),('element_url','Open experiment'),('related_part_ids','Parts'),('evidence','Evidence')],True),
        section('Core component candidates - not a unique part count', 'ref/meta/onshape_core_components.csv', [
            ('component_key','Qualified source ID'),('legacy_part_id','Existing named ID'),
            ('owner_document_key','Proposed functional owner'),('function','Function'),
            ('source_page_keys','PDF page keys'),('identity_status','Identity state'),('notes','Review notes')]),
        section('Core motion connections - candidates', 'onshape/mechanism_connections.csv', [
            ('connection_id','Connection'),('input_component_key','Input'),('output_component_key','Output'),
            ('relationship','Relationship'),('carrier_component_key','Carrier'),
            ('input_teeth','Input teeth'),('output_teeth','Output teeth'),
            ('source_page_keys','Source pages'),('manual_evidence','Manual'),('notes','Limits')]),
        section('Core source conflicts', 'onshape/core_source_issues.csv', [
            ('issue_id','Issue'),('source_page_keys','Source pages'),('finding','Finding'),
            ('resolution_next','Next check'),('status','State')],True),
        section('Separate tooth-count claims', 'onshape/core_tooth_claims.csv', [
            ('component_key','Qualified ID'),('teeth','Claimed teeth'),('source_evidence','Evidence'),
            ('decision','State')]),
        section('Source drawing pages', 'ref/meta/onshape_drawing_pages.csv', [
            ('page_key','Page key'),('drawing_title','Drawing'),('sheet_subtitle','Sheet subtitle'),
            ('source_revision','Revision'),
            ('pdf_path','Local original PDF'),('pdf_page','PDF page'),('printed_sheet','Printed sheet'),
            ('printed_sheet_status','Sheet numbering evidence'),('png_path','Local page image'),
            ('review_owner_document_key','Review owner'),('depicted_part_ids','Indexed callouts'),
            ('source_page_onshape_url','Onshape source page'),
            ('source_pdf_onshape_url','Onshape PDF'),('hover_review_url','Hover scene'),
            ('native_drawing_url','Native drawing'),('assembly_url','Assembly'),('review_status','State')]),
        section('Part and observation catalog', 'ref/meta/onshape_parts.csv', [
            ('part_id','ID'),('record_class','Record type'),('owner_document_key','Proposed owner'),
            ('owner_assignment_status','Owner state'),('alias_candidates','Candidate aliases (not merged)'),
            ('source_drawing_ids','Sources'),('source_sheets','Known sheets'),
            ('geometry_representation','Representation'),('source_review_status','Source review'),
            ('motion_status','Motion'),('onshape_element_url','CAD'),('hover_review_url','Hover'),
            ('native_drawing_url','Drawing')])]
    return '''<!doctype html><html lang="en"><meta charset="utf-8">
<title>AntikytheraAI project navigator</title><meta name="viewport" content="width=device-width, initial-scale=1">
<style>body{font:16px system-ui;margin:2rem;color:#182e3b;background:#f7fafb}h1{margin-bottom:.5rem}
a{color:#075d9d}input{font:inherit;padding:.7rem;width:min(40rem,85%);margin:1rem 0}details{background:white;padding:1rem;margin:1rem 0;border:1px solid #ccd7df;border-radius:6px}summary{font-weight:650;cursor:pointer}.scroll{overflow:auto;max-height:65vh}table{border-collapse:collapse;font-size:14px;min-width:100%}th,td{padding:.6rem;text-align:left;border-bottom:1px solid #dde5eb;vertical-align:top}th{position:sticky;top:0;background:#eaf1f5;white-space:nowrap}td{min-width:7rem;max-width:25rem;overflow-wrap:anywhere}.empty{color:#83919a}[hidden]{display:none!important}</style>
<h1>AntikytheraAI project navigator</h1>
<p>First milestone: ALL parts as labeled simple envelopes, source-sheet comparisons and rough STATIC assemblies. Detailed geometry, animation and tooth contact come later.</p>
<p><a href="../../docs/onshape/ENVELOPE_WORKFLOW.md">Active envelope/static workflow</a> · <a href="../../docs/onshape/CORE_MAP.md">Core review map and modeling order</a> · <a href="../../docs/onshape/PLATE_LAYOUT.md">Plate layout and live checks</a> · <a href="../../docs/onshape/START_HERE.md">First session</a> · <a href="../../docs/onshape/README.md">Organization</a> · <a href="../../docs/onshape/SOURCE_REGISTER.md">Source interpretations</a></p>
<p>Local catalog, not a live Onshape connection. Document status distinguishes existing workspaces from planned ones. The legacy catalog and separate core candidates are not additive unique-part counts. Blank links mean pending. Local PDF links require the source assets on this computer.</p>
<label for="search">Find a part, drawing, page or subsystem:</label><br><input id="search" type="search" placeholder="Try a1, DRW-001-S05, Moon or AK-50">
''' + ''.join(sections) + '''
<script>const search=document.querySelector('#search');search.addEventListener('input',()=>{const term=search.value.toLowerCase().trim();document.querySelectorAll('details').forEach(section=>{let found=false;section.querySelectorAll('tbody tr').forEach(row=>{const match=row.textContent.toLowerCase().includes(term);row.hidden=!match;found=found||match;});section.hidden=!found;if(term&&found)section.open=true;});});</script></html>'''


if __name__ == '__main__':
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    OUTPUT.write_text(render())
    print('Built', OUTPUT)
