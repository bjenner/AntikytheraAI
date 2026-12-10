"""Regression tests for the A/B SCAD dimension reconciliation."""
import csv
import importlib.util
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location(
    'check_scad_dimensions', ROOT/'scripts/check_scad_dimensions.py')
check = importlib.util.module_from_spec(spec)
spec.loader.exec_module(check)


class ReconciliationTests(unittest.TestCase):
    def test_ab_ledger_rows_are_covered(self):
        with (ROOT/check.LEDGER).open(newline='') as stream:
            rows = [r for r in csv.DictReader(stream)
                    if r['component_key'].startswith(check.FAMILIES)]
        self.assertEqual(76, len(rows))
        for row in rows:
            spec = check.SPECS.get(row['component_key'])
            self.assertIsNotNone(spec, row['component_key'])
            self.assertIn(row['dimension'], spec.expressions, row['dimension_id'])

    def test_reconcile_reports_only_known_conflicts(self):
        results, errors = check.reconcile(ROOT)
        self.assertEqual([], errors)
        statuses = {}
        for result in results:
            statuses[result.status] = statuses.get(result.status, 0) + 1
        self.assertEqual(74, statuses.get('match', 0))
        self.assertEqual(2, statuses.get('known_conflict', 0))
        self.assertEqual(0, statuses.get('mismatch', 0))
        self.assertEqual(0, statuses.get('conflict_changed', 0))

    def test_expression_evaluation(self):
        environment = {'bottom_stub_h': 4.2, 'body_h': 23.6, 'top_stub_h': 2.0}
        value = check.evaluate('bottom_stub_h + body_h + top_stub_h', environment)
        self.assertAlmostEqual(29.8, value)

    def test_parser_strips_inline_comments(self):
        parameters = check.module_parameters(
            ROOT/'scad/parts/DRW-001-A-Assembly/a1.scad', 'part_a1')
        self.assertEqual('28.2', parameters['body_d'])
        self.assertEqual('2.0', parameters['thickness'])


if __name__ == '__main__':
    unittest.main()
