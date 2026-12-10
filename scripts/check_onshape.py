#!/usr/bin/env python3
"""Check restart traceability and experimental profile geometry; not an FS compiler."""
import csv
import json
import math
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def profile_points(p):
    """Mirror the FeatureScript section and circular repetition in millimeters."""
    n = p['teeth']
    if not isinstance(n, int) or isinstance(n, bool) or not 3 <= n <= 1000:
        raise ValueError('Invalid tooth count')
    radii, widths = p['radii_mm'], p['half_width_pitch']
    if len(radii) != 4 or len(widths) != 4:
        raise ValueError('Four radius/width stations required')
    numbers = radii + widths + [p[k] for k in (
        'thickness_mm', 'phase_deg', 'radial_compensation_mm',
        'half_width_compensation_deg')]
    if not all(math.isfinite(x) for x in numbers):
        raise ValueError('Nonfinite profile parameter')
    if p['thickness_mm'] <= 0 or any(a >= b for a, b in zip(radii, radii[1:])):
        raise ValueError('Invalid thickness or unordered radii')
    pitch = 360 / n
    effective = [w * pitch + p['half_width_compensation_deg'] for w in widths]
    if min(radii) + p['radial_compensation_mm'] <= 0:
        raise ValueError('Nonpositive compensated radius')
    if any(not 0 < w < pitch / 2 for w in effective):
        raise ValueError('Compensated width outside tooth sector')
    points = []
    for i in range(n):
        for j in range(8):
            station = j if j < 4 else 7 - j
            side = -1 if j < 4 else 1
            a = math.radians(p['phase_deg'] + i * pitch + side * effective[station])
            r = radii[station] + p['radial_compensation_mm']
            points.append((r * math.cos(a), r * math.sin(a)))
    return points


def intersects(a, b, c, d):
    def cross(a, b, c):
        return (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])
    return cross(a,b,c)*cross(a,b,d) < 0 and cross(c,d,a)*cross(c,d,b) < 0



def catalog_tables():
    paths = {
        'parts': 'ref/meta/onshape_parts.csv',
        'documents': 'ref/meta/onshape_documents.csv',
        'pages': 'ref/meta/onshape_drawing_pages.csv',
        'queue': 'ref/meta/onshape_work_queue.csv',
        'drawings': 'ref/meta/drawing_index.csv',
        'connections': 'onshape/mechanism_connections.csv',
        'core_components': 'ref/meta/onshape_core_components.csv',
        'tooth_claims': 'onshape/core_tooth_claims.csv',
        'core_issues': 'onshape/core_source_issues.csv',
        'components': 'ref/meta/onshape_components.csv',
        'bom_claims': 'onshape/inventory/bom_claims.csv',
        'occurrences': 'onshape/inventory/occurrence_groups.csv',
        'dimensions': 'onshape/inventory/dimensions.csv',
        'sheet_reviews': 'onshape/inventory/sheet_reviews.csv',
        'tabs': 'onshape/inventory/tabs.csv',
        'assemblies': 'onshape/assemblies/register.csv',
    }
    tables = {}
    for name, path in paths.items():
        with (ROOT/path).open(newline='') as stream:
            tables[name] = list(csv.DictReader(stream))
    return tables


def acyclic(graph, label):
    visiting, done = set(), set()

    def visit(node):
        if node in visiting:
            raise ValueError('Cycle in '+label)
        if node in done:
            return
        visiting.add(node)
        for dep in graph[node]:
            if dep not in graph:
                raise ValueError('Unknown dependency in '+label)
            visit(dep)
        visiting.remove(node)
        done.add(node)

    for node in graph:
        visit(node)


def validate_assembly_register(tables, docs, pages):
    """Check assembly rows resolve to known parts, pages and CAD links."""
    def require(ok, message):
        if not ok:
            raise ValueError(message)

    rows = tables['assemblies']
    keys = [r['assembly_key'] for r in rows]
    require(all(keys) and len(keys) == len(set(keys)), 'Duplicate assembly key')
    components = {r['component_key'] for r in tables['components']}
    allowed = {'in_progress', 'provisional_ready_for_review',
               'waiting_for_subassemblies', 'complete'}
    part_ref = re.compile(r'(DRW-\d+:[A-Za-z0-9_-]+)')
    assembly_ref = re.compile(r'(DRW-\d+-S\d+:[A-Za-z0-9_-]+)')
    dependencies = {}
    for row in rows:
        require(row['owner_document_key'] in docs, 'Unknown assembly owner')
        require(row['source_page_key'] in pages, 'Unknown assembly source page')
        require(row['assembly_key'].startswith(row['source_page_key']+':'),
                'Assembly key does not match source page')
        require(row['status'] in allowed, 'Unknown assembly status')
        if row['status'] != 'waiting_for_subassemblies':
            require(bool(row['assembly_url']) and bool(row['review_url']),
                    'Assembly review lacks CAD link')
        children = row['child_occurrences']
        part_refs = set(part_ref.findall(children))
        asm_refs = set(assembly_ref.findall(children))
        require(part_refs <= components, 'Unknown assembly child component')
        require(asm_refs <= set(keys), 'Unknown assembly child subassembly')
        dependencies[row['assembly_key']] = asm_refs
    acyclic(dependencies, 'assembly')


def validate_catalogs(tables):
    def require(condition, message):
        if not condition:
            raise ValueError(message)

    def unique(rows, key):
        values = [r[key] for r in rows]
        require(all(values) and len(values) == len(set(values)), 'Duplicate or empty '+key)
        return set(values)

    docs = unique(tables['documents'], 'document_key')
    parts = unique(tables['parts'], 'part_id')
    page_ids = unique(tables['pages'], 'page_key')
    tasks = unique(tables['queue'], 'task_id')
    unique(tables['connections'], 'connection_id')
    core_keys = unique(tables['core_components'], 'component_key')
    unique(tables['tooth_claims'], 'claim_id')
    unique(tables['core_issues'], 'issue_id')
    expected_docs = {'AK-00','AK-01','AK-02','AK-10','AK-20','AK-30',
                     'AK-40','AK-50','AK-60','AK-70','AK-80','AK-90'}
    require(docs == expected_docs, 'Document directory does not match approved structure')
    counts = {r['drawing_id']: int(r['png_pages']) for r in tables['drawings']
              if 1 <= int(r['drawing_id'][-3:]) <= 23}
    expected_pages = {d+'-S'+str(i).zfill(2) for d,n in counts.items() for i in range(1,n+1)}
    require(page_ids == expected_pages, 'Drawing/page coverage mismatch')
    for r in tables['pages']:
        require(r['review_owner_document_key'] in docs, 'Unknown page owner')
        require(1 <= int(r['pdf_page']) <= counts[r['drawing_id']], 'Invalid PDF page')
        require(r['page_key'] == r['drawing_id']+'-S'+str(int(r['pdf_page'])).zfill(2),
                'Page key does not match PDF page')
        for pid in filter(None, r['depicted_part_ids'].split(';')):
            require(pid in parts, 'Unknown depicted part '+pid)
        for field in ('pdf_path', 'png_path'):
            if r[field]:
                require((ROOT/r[field]).is_file(), 'Missing source asset '+r[field])
    for r in tables['parts']:
        owner = r['owner_document_key']
        require(not owner or owner in docs, 'Unknown component owner '+owner)
        require(r['record_class'] in {'named_component_candidate','legacy_observation'},
                'Invalid record class')
        if r['record_class'] == 'legacy_observation':
            require(not r['canonical_part_id'], 'Observation silently promoted to physical part')
        else:
            require(bool(owner), 'Named candidate missing proposed owner')
        if r['canonical_part_id']:
            require(r['canonical_part_id'] in parts, 'Unknown canonical part')
    for r in tables['queue']:
        require(r['document_key'] in docs, 'Unknown queue document')
        for key, valid in [('depends_on',tasks),('part_ids',parts),('source_page_keys',page_ids)]:
            require(set(filter(None,r[key].split(';'))) <= valid, 'Unknown queue reference '+key)
    for r in tables['connections']:
        for key in ('input_part_id','output_part_id','carrier_part_id'):
            require(not r[key] or r[key] in parts, 'Unknown connection part')
        require(set(filter(None,r['source_page_keys'].split(';'))) <= page_ids,
                'Unknown connection evidence page')
        for key in ('input_component_key', 'output_component_key', 'carrier_component_key'):
            require(not r[key] or r[key] in core_keys, 'Unknown core connection component')
        if r['relationship'] in {'pin_slot', 'carrier_relative_gear_mesh', 'differential_mesh'}:
            require(bool(r['carrier_component_key']), 'Moving relationship missing carrier')
    for r in tables['core_components']:
        require(r['owner_document_key'] in docs, 'Unknown core owner')
        require(r['component_key'].endswith(':'+r['source_part_id']), 'Invalid qualified core ID')
        require(set(filter(None, r['source_page_keys'].split(';'))) <= page_ids,
                'Unknown core source page')
        if r['legacy_part_id']:
            require(r['legacy_part_id'] in parts, 'Unknown core legacy ID')
            legacy = next(p for p in tables['parts'] if p['part_id'] == r['legacy_part_id'])
            require(legacy['record_class'] == 'named_component_candidate',
                    'Core candidate silently promotes observation')
    claims_by_component = {}
    for r in tables['tooth_claims']:
        require(r['component_key'] in core_keys, 'Unknown tooth claim component')
        require(int(r['teeth']) >= 3 and bool(r['source_evidence']), 'Invalid tooth claim')
        claims_by_component.setdefault(r['component_key'], []).append(r)
    for claims in claims_by_component.values():
        if len({r['teeth'] for r in claims}) > 1:
            require(all(r['decision'] == 'unresolved_conflict' for r in claims),
                    'Conflicting tooth claims silently resolved')
    for r in tables['core_issues']:
        require(set(filter(None, r['source_page_keys'].split(';'))) <= page_ids,
                'Unknown core issue source page')

    acyclic({r['document_key']: list(filter(None,r['definition_dependencies'].split(';')))
             for r in tables['documents']}, 'document definitions')
    acyclic({r['task_id']: list(filter(None,r['depends_on'].split(';')))
             for r in tables['queue']}, 'work queue')
    validate_envelope_catalogs(tables, docs, page_ids)
    validate_assembly_register(tables, docs, page_ids)
    return len(page_ids), len(docs)

def validate_envelope_catalogs(tables, docs, pages):
    """Check references/evidence; pending entries do not imply milestone completion."""
    def require(ok, message):
        if not ok:
            raise ValueError(message)
    def indexed(name, key):
        rows = tables[name]
        ids = [r[key] for r in rows]
        require(all(ids) and len(ids) == len(set(ids)), 'Duplicate envelope '+key)
        return {r[key]: r for r in rows}
    components = indexed('components', 'component_key')
    claims = indexed('bom_claims', 'claim_id')
    indexed('occurrences', 'occurrence_group_id')
    indexed('dimensions', 'dimension_id')
    indexed('tabs', 'tab_key')
    reviews = indexed('sheet_reviews', 'page_key')
    require(set(reviews) == pages, 'Envelope review coverage mismatch')
    for row in components.values():
        require(row['owner_document_key'] in docs, 'Unknown envelope owner')
        require(set(filter(None, row['source_page_keys'].split(';'))) <= pages,
                'Unknown envelope source page')
        canonical = row['canonical_definition_key']
        require(not canonical or canonical in components, 'Unknown canonical envelope definition')
        if row['identity_status'] == 'owning_definition_established':
            require(canonical == row['component_key'] and bool(row['onshape_element_url']),
                    'Established envelope definition lacks owning evidence')
        if row['label_status'] == 'flush_label_verified':
            require(bool(row['onshape_element_url']), 'Verified envelope label lacks CAD link')
    for row in claims.values():
        require(row['component_key'] in components, 'Unknown BOM component')
        require(row['source_page_key'] in pages, 'Unknown BOM page')
        if row['quantity']:
            require(row['quantity'].isdigit() and int(row['quantity']) > 0, 'Invalid BOM quantity')
    for row in tables['occurrences']:
        require(row['component_key'] in components, 'Unknown occurrence component')
        require(row['occurrence_group_id'] in claims, 'Occurrence lacks BOM claim')
        claim = claims[row['occurrence_group_id']]
        require(row['quantity'] == claim['quantity'] and row['component_key'] == claim['component_key'],
                'Occurrence differs from source quantity claim')
        require(row['quantity_basis'] == 'source_bom_claim', 'BOM quantity promoted to global count')
    for row in tables['dimensions']:
        require(row['component_key'] in components, 'Unknown dimension component')
        require(row['basis'] in {'explicit_dimension','derived','estimated'}, 'Invalid dimension basis')
        require(row['units'] in {'mm','deg'}, 'Unknown dimension units')
        require(not row['source_page_key'] or row['source_page_key'] in pages,
                'Unknown dimension source page')
        for key in ('source_value','model_value','measured_value'):
            if row[key]:
                require(math.isfinite(float(row[key])), 'Nonfinite envelope dimension')
        if row['basis'] == 'estimated':
            require(bool(row['estimate_reason']) and not row['source_value'],
                    'Estimate presented as source dimension')
        else:
            require(bool(row['source_page_key']) and bool(row['source_callout']) and bool(row['source_value']),
                    'Envelope dimension missing provenance')
        if row['basis'] == 'derived':
            require(bool(row['derivation']), 'Derived envelope dimension lacks formula')
        if row['comparison_status'] == 'measured_match':
            require(row['basis'] != 'estimated' and bool(row['measured_value']) and bool(row['evidence_path']),
                    'Measured envelope comparison lacks evidence')
            require((ROOT/row['evidence_path']).is_file(), 'Missing envelope measurement evidence')
            require(abs(float(row['measured_value'])-float(row['source_value'])) <= 0.001,
                    'Measured envelope match disagrees with source')
    for row in reviews.values():
        require(row['owner_document_key'] in docs, 'Unknown envelope review owner')
        if row['coverage_status'] == 'complete':
            require(bool(row['hover_review_url']) and bool(row['native_drawing_url']) and
                    row['calibration_status'] == 'calibrated', 'Complete envelope review lacks coverage evidence')
    for row in tables['tabs']:
        require(row['document_key'] in docs, 'Unknown envelope tab owner')
        require(not row['component_key'] or row['component_key'] in components, 'Unknown tab component')
        require(not row['page_key'] or row['page_key'] in pages, 'Unknown tab source page')
        require(row['tab_type'] in {'part_studio','source_review','native_drawing','static_assembly'},
                'Unknown envelope tab type')
        if row['status'] == 'created':
            require(bool(row['element_url']), 'Created envelope tab missing actual link')


def main():
    tables = catalog_tables()
    page_count, document_count = validate_catalogs(tables)
    print(f'Virtual catalogs OK: {document_count} planned documents; {page_count} source sheets; acyclic dependencies.')
    rows = tables['parts']
    with (ROOT/'ref/meta/parts_list.csv').open(newline='') as stream:
        original = list(csv.DictReader(stream))
    ids = [r['part_id'] for r in rows]
    assert len(ids) == len(set(ids)), 'Duplicate Onshape part IDs'
    assert set(ids) == {r['part_id'] for r in original}, 'Migration coverage mismatch'
    for r in rows:
        for f in filter(None, r['legacy_scad_files'].split(';')):
            assert (ROOT/f).is_file(), f'Missing legacy file: {f}'
        if r['verification_status'] == 'accepted':
            assert all(r[k] for k in ('source_sheets','onshape_document_url',
                       'onshape_element_url','checkpoint_version_url')), r['part_id']
    profiles = json.loads((ROOT/'onshape/gear_profiles.json').read_text())
    for pid, p in profiles.items():
        assert pid in ids
        points = profile_points(p)
        edges = list(zip(points, points[1:] + points[:1]))
        for i, (a,b) in enumerate(edges):
            for j in range(i+2, len(edges)):
                if i == 0 and j == len(edges)-1:
                    continue
                assert not intersects(a,b,*edges[j]), f'{pid}: crossing boundary'
        area = sum(a[0]*b[1]-b[0]*a[1] for a,b in edges)/2
        assert area > 0, f'{pid}: nonpositive area'
        print(f'{pid}: {p["teeth"]} teeth; simple polygon; area={area:.4f} mm^2; {p["status"]}')
    print(f'Traceability OK: {len(rows)} stable IDs. Local checks only; screenshot evidence of A1 generation is recorded separately. Motion and manufacturing remain unverified.')


if __name__ == '__main__':
    main()
