"""Geometry failure cases for the experimental blank interface."""
import copy
import importlib.util
import json
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location('check_onshape', ROOT/'scripts/check_onshape.py')
check = importlib.util.module_from_spec(spec)
spec.loader.exec_module(check)


class ProfileTests(unittest.TestCase):
    def setUp(self):
        self.p = json.loads((ROOT/'onshape/gear_profiles.json').read_text())['a1']

    def test_phase_rotates_without_scaling(self):
        original = check.profile_points(self.p)
        p = copy.deepcopy(self.p)
        p['phase_deg'] = 90
        rotated = check.profile_points(p)
        for (x,y), (u,v) in zip(original, rotated):
            self.assertAlmostEqual(-y, u)
            self.assertAlmostEqual(x, v)

    def test_rejects_invalid_profiles(self):
        for field, value in [('teeth',2), ('teeth',3.5), ('thickness_mm',0),
                             ('radial_compensation_mm',-20),
                             ('half_width_compensation_deg',180),
                             ('half_width_compensation_deg',-180),
                             ('phase_deg',float('nan')),
                             ('radii_mm',[14,13,12,11])]:
            p = copy.deepcopy(self.p)
            p[field] = value
            with self.subTest(field=field, value=value), self.assertRaises(ValueError):
                check.profile_points(p)

    def test_tooth_repetition(self):
        points = check.profile_points(self.p)
        self.assertEqual(len(points), 8*self.p['teeth'])
        import math
        a = math.radians(360/self.p['teeth'])
        x,y = points[0]
        self.assertAlmostEqual(points[8][0], x*math.cos(a)-y*math.sin(a))
        self.assertAlmostEqual(points[8][1], x*math.sin(a)+y*math.cos(a))


class CatalogTests(unittest.TestCase):
    def setUp(self):
        self.tables = check.catalog_tables()

    def test_approved_directory_and_all_source_pages(self):
        self.assertEqual(check.validate_catalogs(self.tables), (171, 12))

    def test_missing_page_rejected(self):
        self.tables['pages'].pop()
        with self.assertRaisesRegex(ValueError, 'coverage mismatch'):
            check.validate_catalogs(self.tables)

    def test_unknown_owner_rejected(self):
        self.tables['parts'][0]['owner_document_key'] = 'AK-99'
        with self.assertRaisesRegex(ValueError, 'Unknown component owner'):
            check.validate_catalogs(self.tables)

    def test_observations_not_promoted(self):
        self.tables['parts'][0]['canonical_part_id'] = 'a1'
        with self.assertRaisesRegex(ValueError, 'silently promoted'):
            check.validate_catalogs(self.tables)

    def test_circular_document_dependency_rejected(self):
        byid = {r['document_key']: r for r in self.tables['documents']}
        byid['AK-01']['definition_dependencies'] = 'AK-10'
        with self.assertRaisesRegex(ValueError, 'Cycle in document'):
            check.validate_catalogs(self.tables)

    def test_circular_work_dependency_rejected(self):
        self.tables['queue'][0]['depends_on'] = 'REV-01'
        with self.assertRaisesRegex(ValueError, 'Cycle in work'):
            check.validate_catalogs(self.tables)

    def test_unknown_core_connection_rejected(self):
        self.tables['connections'][0]['input_component_key'] = 'DRW-001:unknown'
        with self.assertRaisesRegex(ValueError, 'Unknown core connection'):
            check.validate_catalogs(self.tables)

    def test_moving_relationship_needs_carrier(self):
        row = next(r for r in self.tables['connections'] if r['relationship'] == 'pin_slot')
        row['carrier_component_key'] = ''
        with self.assertRaisesRegex(ValueError, 'missing carrier'):
            check.validate_catalogs(self.tables)

    def test_conflicting_tooth_claims_cannot_be_silently_accepted(self):
        row = next(r for r in self.tables['tooth_claims'] if r['decision'] == 'unresolved_conflict')
        row['decision'] = 'accepted'
        with self.assertRaisesRegex(ValueError, 'silently resolved'):
            check.validate_catalogs(self.tables)


class EnvelopeCatalogTests(unittest.TestCase):
    def setUp(self):
        self.tables = check.catalog_tables()

    def test_unknown_occurrence_component_rejected(self):
        self.tables['occurrences'][0]['component_key'] = 'DRW-999:missing'
        with self.assertRaisesRegex(ValueError, 'Unknown occurrence'):
            check.validate_catalogs(self.tables)

    def test_bom_occurrence_quantity_must_match(self):
        self.tables['occurrences'][0]['quantity'] = '999'
        with self.assertRaisesRegex(ValueError, 'differs from source'):
            check.validate_catalogs(self.tables)

    def test_estimate_cannot_be_source_dimension(self):
        row = self.tables['dimensions'][0]
        row['basis'] = 'estimated'
        row['estimate_reason'] = 'Placeholder estimate'
        with self.assertRaisesRegex(ValueError, 'Estimate presented'):
            check.validate_catalogs(self.tables)

    def test_estimate_requires_explanation(self):
        row = self.tables['dimensions'][0]
        row.update(basis='estimated', source_value='', estimate_reason='')
        with self.assertRaisesRegex(ValueError, 'Estimate presented'):
            check.validate_catalogs(self.tables)

    def test_measured_match_requires_evidence(self):
        row = next(r for r in self.tables['dimensions'] if r['comparison_status'] == 'measured_match')
        row['evidence_path'] = ''
        with self.assertRaisesRegex(ValueError, 'lacks evidence'):
            check.validate_catalogs(self.tables)

    def test_measurement_mismatch_cannot_pass(self):
        row = next(r for r in self.tables['dimensions'] if r['comparison_status'] == 'measured_match')
        row['measured_value'] = '999'
        with self.assertRaisesRegex(ValueError, 'disagrees with source'):
            check.validate_catalogs(self.tables)

    def test_missing_review_page_rejected(self):
        self.tables['sheet_reviews'].pop()
        with self.assertRaisesRegex(ValueError, 'review coverage mismatch'):
            check.validate_catalogs(self.tables)

    def test_review_cannot_complete_without_links(self):
        self.tables['sheet_reviews'][0]['coverage_status'] = 'complete'
        with self.assertRaisesRegex(ValueError, 'coverage evidence'):
            check.validate_catalogs(self.tables)

    def test_planned_tab_not_reported_created(self):
        row = next(r for r in self.tables['tabs'] if not r['element_url'])
        row['status'] = 'created'
        with self.assertRaisesRegex(ValueError, 'missing actual link'):
            check.validate_catalogs(self.tables)

    def test_unknown_assembly_child_rejected(self):
        self.tables['assemblies'][0]['child_occurrences'] += '; DRW-999:zzz x1'
        with self.assertRaisesRegex(ValueError, 'Unknown assembly child component'):
            check.validate_catalogs(self.tables)

    def test_assembly_cycle_rejected(self):
        row = self.tables['assemblies'][0]
        row['child_occurrences'] += '; ' + row['assembly_key'] + ' x1'
        with self.assertRaisesRegex(ValueError, 'Cycle in assembly'):
            check.validate_catalogs(self.tables)

    def test_duplicate_assembly_key_rejected(self):
        self.tables['assemblies'].append(dict(self.tables['assemblies'][0]))
        with self.assertRaisesRegex(ValueError, 'Duplicate assembly key'):
            check.validate_catalogs(self.tables)


spec_status = importlib.util.spec_from_file_location(
    'generate_parts_status', ROOT/'scripts/generate_parts_status.py')
status_report = importlib.util.module_from_spec(spec_status)
spec_status.loader.exec_module(status_report)


class ReviewedStatusTests(unittest.TestCase):
    def test_not_reviewed_is_not_counted(self):
        self.assertFalse(status_report.is_reviewed_status('not_reviewed'))

    def test_pending_is_not_counted(self):
        self.assertFalse(status_report.is_reviewed_status('pending_visual_classification'))

    def test_explicit_reviewed_statuses(self):
        for value in ('rough_outlines_verified_by_user',
                      'reviewed_no_new_envelopes',
                      'reviewed_link_issue_resolved'):
            with self.subTest(status=value):
                self.assertTrue(status_report.is_reviewed_status(value))
