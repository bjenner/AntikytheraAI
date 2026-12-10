#!/usr/bin/env python3
"""Reconcile A/B SCAD archive parts against the envelope dimension ledger.

The ledger in ``onshape/inventory/dimensions.csv`` records the entered envelope
model value for each dimension. This check compares that value with the value
actually produced by each SCAD part module's default parameters, including
small derived expressions such as gear diameters and stacked lengths.

It does not modify any files and does not measure Onshape. Clear SCAD errors
are fixed in the part files; source conflicts that cannot be resolved from the
drawing are listed in ``KNOWN_CONFLICTS`` so they stay visible instead of being
silently tolerated.
"""

from __future__ import annotations

import ast
import csv
import math
import re
import sys
from pathlib import Path
from typing import Dict, Iterable, NamedTuple, Sequence, Tuple

ROOT = Path(__file__).resolve().parents[1]
LEDGER = 'onshape/inventory/dimensions.csv'
FAMILIES = ('DRW-001:', 'DRW-002:')
TOLERANCE = 0.001

ALLOWED_FUNCTIONS = {
    'max': max,
    'min': min,
    'abs': abs,
    'sqrt': math.sqrt,
    'PI': math.pi,
}


class Spec(NamedTuple):
    path: str
    scopes: Sequence[str]
    expressions: Dict[str, str]


class Result(NamedTuple):
    dimension_id: str
    component_key: str
    dimension: str
    actual: float
    ledger: float
    path: str
    expression: str
    status: str
    note: str = ''


# Explicit mapping from ledger dimensions to SCAD defaults. Scopes are module
# names whose parameter defaults are merged in order; this covers values that
# live in a profile helper rather than the top-level part module.
SPECS: Dict[str, Spec] = {
    'DRW-001:a1': Spec('scad/parts/DRW-001-A-Assembly/a1.scad', ['part_a1'], {
        'diameter': 'body_d',
        'thickness': 'thickness',
    }),
    'DRW-001:a2': Spec('scad/parts/DRW-001-A-Assembly/a2_ring.scad', ['part_a2'], {
        'outside_diameter': 'od',
        'inside_diameter': 'id',
        'axial_length': 'th',
    }),
    'DRW-001:a3': Spec('scad/parts/DRW-001-A-Assembly/a3_pin.scad', ['part_a3'], {
        'outside_diameter': 'd',
        'axial_length': 'h',
    }),
    'DRW-001:a4': Spec('scad/parts/DRW-001-A-Assembly/a4_block.scad', ['part_a4'], {
        'width': 'w',
        'depth': 'd',
        'height': 'body_h + top_pin_h',
    }),
    'DRW-001:a5': Spec('scad/parts/DRW-001-A-Assembly/a5_ring.scad', ['part_a5'], {
        'outside_diameter': 'od',
        'inside_diameter': 'id',
        'axial_length': 'th',
    }),
    'DRW-001:a6': Spec('scad/parts/DRW-001-A-Assembly/a6_bush.scad', ['part_a6'], {
        'outside_diameter': 'od',
        'inside_diameter': 'id',
        'axial_length': 'h',
    }),
    'DRW-001:a7': Spec('scad/parts/DRW-001-A-Assembly/a7_block.scad', ['part_a7'], {
        'width': 'w',
        'depth': 'd',
        'height': 'body_h + top_post_h',
    }),
    'DRW-001:a8': Spec('scad/parts/DRW-001-A-Assembly/a8_rivet_pin.scad', ['part_a8'], {
        'outside_diameter': 'pin_d',
        'axial_length': 'pin_h',
    }),
    'DRW-001:a9': Spec('scad/parts/DRW-001-A-Assembly/a9_axle.scad', ['part_a9'], {
        'outside_diameter': 'body_d',
        'axial_length': 'bottom_pin_h + body_h + upper_h',
    }),
    'DRW-001:a10': Spec('scad/parts/DRW-001-A-Assembly/a10_disc.scad', ['part_a10'], {
        'outside_diameter': 'od',
        'thickness': 'th',
    }),
    'DRW-001:a12': Spec('scad/parts/DRW-001-A-Assembly/a12_link.scad',
                        ['part_a12', 'a12_profile_2d'], {
        'length': 'c2c + r_right + tongue_len',
        'width': '2 * r_left',
        'thickness': 'th',
        'left_extent': 'tongue_len',
    }),
    'DRW-002:b0': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b0_gear.scad',
                       ['part_b0', 'b0_gear_2d'], {
        'diameter': 'outer_d',
        'thickness': 'thickness',
    }),
    'DRW-002:b1': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b1_main_wheel.scad',
                       ['part_b1', 'b1_wheel_2d'], {
        'diameter': '2 * core_r',
        'thickness': 'thickness',
        'bore_diameter': 'center_hole_d',
    }),
    'DRW-002:b2': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b2_gear_ring.scad',
                       ['part_b2', 'b2_gear_2d', 'b2_teeth_2d'], {
        'diameter': '2 * max(root_d / 2, clip_r)',
        'thickness': 'thickness',
        'bore_diameter': 'center_d',
    }),
    'DRW-002:b3': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b3_gear.scad',
                       ['part_b3', 'b3_gear_2d'], {
        'diameter': 'outer_d',
        'thickness': 'thickness',
    }),
    'DRW-002:b4': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b4_rivet_pin.scad',
                       ['part_b4'], {
        'outside_diameter': 'pin_d',
        'axial_length': 'pin_h',
    }),
    'DRW-002:b5': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b5_post.scad',
                       ['part_b5'], {
        'width': 'body_w',
        'depth': 'body_d',
        'length': 'bottom_stub_h + body_h + top_stub_h',
    }),
    'DRW-002:b6': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b6_clip.scad',
                       ['part_b6'], {
        'width': 'w',
        'depth': 'd',
        'height': 'pin_h + h',
    }),
    'DRW-002:b7': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b7_hub.scad',
                       ['part_b7'], {
        'outside_diameter': 'flange_d',
        'axial_length': 'core_h',
    }),
    'DRW-002:b8': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b8_rivet_pin.scad',
                       ['part_b8'], {
        'outside_diameter': 'pin_d',
        'axial_length': 'pin_h',
    }),
    'DRW-002:b9': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b9_pin.scad',
                       ['part_b9'], {
        'outside_diameter': 'pin_d',
        'axial_length': 'pin_h',
    }),
    'DRW-002:b10': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b10_disc.scad',
                        ['part_b10'], {
        'outside_diameter': 'od',
        'axial_length': 'thickness',
    }),
    'DRW-002:b11': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b11_carrier_block.scad',
                        ['part_b11'], {
        'width': 'w',
        'length': 'h',
        'thickness': 't',
    }),
    'DRW-002:b12': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b12_pin.scad',
                        ['part_b12'], {
        'diameter': 'd',
        'length': 'h',
    }),
    'DRW-002:b13': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b13_roller.scad',
                        ['part_b13'], {
        'diameter': 'roller_d',
        'length': 'roller_len',
    }),
    'DRW-002:b14': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b14_pin.scad',
                        ['part_b14'], {
        'diameter': 'outer_d',
        'length': 'h',
    }),
    'DRW-002:b15': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b15_wire_link.scad',
                        ['part_b15'], {
        'diameter': 'wire_d',
        'inside_span': 'run - wire_d',
        'return_length': 'hook_len',
        'overall_span': 'run + wire_d',
    }),
    'DRW-002:b16': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b16_rivet.scad',
                        ['part_b16'], {
        'diameter': 'body_d',
        'length': 'body_h',
    }),
    'DRW-002:b17': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b17_standoff_pin.scad',
                        ['part_b17'], {
        'width': 'body_w',
        'depth': 'body_d',
        'length': 'body_h + top_pin_h + lower_neck_h + lower_pin_h + lower_end_h',
    }),
    'DRW-002:b18': Spec('scad/parts/DRW-002-B-Wheel-Frame-Assembly/b18_link_plate.scad',
                        ['part_b18'], {
        'length': 'length',
        'width': 'height',
        'thickness': 'thickness',
    }),
}

# Dimensions where the drawing itself disagrees with the sum of its explicit
# sub-dimensions. The SCAD geometry keeps the explicit sub-dimensions, and the
# expected delta (actual - ledger) is recorded so a real regression still fails.
KNOWN_CONFLICTS: Dict[str, Tuple[float, str]] = {
    'DRW-002:b5:length_mm': (
        0.1,
        'SCAD sums explicit 4.2 + 23.6 + 2.0 = 29.8; drawing states 29.7 overall.',
    ),
    'DRW-002:b17:length_mm': (
        -0.2,
        'SCAD sums explicit 13.3 + 1.8 + 1.6 + 1.0 + 1.0 = 18.7; '
        'drawing states 18.9 cut length including clearance.',
    ),
}


def module_parameters(path: Path, module_name: str) -> Dict[str, str]:
    """Return raw default expressions for a module signature."""
    text = re.sub(r'//[^\n]*', '', path.read_text())
    match = re.search(r'module\s+' + re.escape(module_name) + r'\s*\(', text)
    if not match:
        raise ValueError('Missing module {} in {}'.format(module_name, path))
    start = match.end()
    depth = 1
    index = start
    while index < len(text) and depth:
        if text[index] == '(':
            depth += 1
        elif text[index] == ')':
            depth -= 1
        index += 1
    if depth:
        raise ValueError('Unbalanced signature for {} in {}'.format(module_name, path))

    parameters = {}
    for part in re.split(r',(?![^()\[\]]*[\)\]])', text[start:index - 1]):
        if '=' not in part:
            continue
        name, expression = part.split('=', 1)
        parameters[name.strip()] = expression.strip()
    return parameters


def evaluate(expression: str, environment: Dict[str, float]) -> float:
    """Evaluate a small SCAD numeric expression with resolved parameters."""
    tree = ast.parse(expression, mode='eval')
    for node in ast.walk(tree):
        if isinstance(node, ast.Call):
            if not isinstance(node.func, ast.Name) or node.func.id not in ALLOWED_FUNCTIONS:
                raise ValueError('Unsupported function in: ' + expression)
        if isinstance(node, ast.Name):
            if node.id not in environment and node.id not in ALLOWED_FUNCTIONS:
                raise ValueError('Unknown name {} in: {}'.format(node.id, expression))
    return eval(compile(tree, '<expression>', 'eval'),
                {'__builtins__': {}}, {**ALLOWED_FUNCTIONS, **environment})


def resolve_parameters(raw: Dict[str, str]) -> Dict[str, float]:
    """Resolve numeric defaults, retrying references to other parameters."""
    resolved: Dict[str, float] = {}
    pending = dict(raw)
    for _ in range(len(pending) + 1):
        changed = False
        for name, expression in list(pending.items()):
            try:
                value = evaluate(expression, resolved)
            except (SyntaxError, ValueError, TypeError, ZeroDivisionError):
                continue
            if type(value) in (int, float):
                resolved[name] = float(value)
                del pending[name]
                changed = True
        if not changed:
            break
    return resolved


def load_environment(root: Path, spec: Spec) -> Dict[str, float]:
    environment: Dict[str, float] = {}
    for scope in spec.scopes:
        raw = module_parameters(root / spec.path, scope)
        environment.update(resolve_parameters(raw))
    return environment


def reconcile(root: Path = ROOT, tolerance: float = TOLERANCE) -> Tuple[list[Result], list[str]]:
    """Return reconciled rows and a list of structural errors."""
    with (root / LEDGER).open(newline='') as stream:
        rows = list(csv.DictReader(stream))

    results: list[Result] = []
    errors: list[str] = []
    seen: set[Tuple[str, str]] = set()

    for row in rows:
        key = row['component_key']
        if not key.startswith(FAMILIES):
            continue
        spec = SPECS.get(key)
        if spec is None:
            errors.append('No SCAD spec for {}'.format(key))
            continue
        expression = spec.expressions.get(row['dimension'])
        if expression is None:
            errors.append('No SCAD expression for {} {}'.format(key, row['dimension']))
            continue
        seen.add((key, row['dimension']))
        if not row['model_value']:
            errors.append('Ledger row has no model value: ' + row['dimension_id'])
            continue

        environment = load_environment(root, spec)
        actual = evaluate(expression, environment)
        ledger = float(row['model_value'])
        delta = actual - ledger
        note = ''
        if abs(delta) <= tolerance:
            status = 'match'
        elif row['dimension_id'] in KNOWN_CONFLICTS:
            expected_delta, reason = KNOWN_CONFLICTS[row['dimension_id']]
            if abs(delta - expected_delta) <= tolerance:
                status = 'known_conflict'
                note = reason
            else:
                status = 'conflict_changed'
                note = 'Known conflict delta changed to {:+.4g}; expected {:+.4g}. {}'.format(
                    delta, expected_delta, reason)
        else:
            status = 'mismatch'
        results.append(Result(row['dimension_id'], key, row['dimension'],
                              actual, ledger, spec.path, expression, status, note))

    for key, spec in SPECS.items():
        for dimension in spec.expressions:
            if (key, dimension) not in seen:
                errors.append('SCAD spec has no ledger row: {} {}'.format(key, dimension))

    for dimension_id in KNOWN_CONFLICTS:
        if dimension_id not in {result.dimension_id for result in results}:
            errors.append('Known conflict has no ledger row: ' + dimension_id)

    observed_conflicts = {result.dimension_id for result in results
                          if result.status in ('known_conflict', 'conflict_changed')}
    for conflict_id in KNOWN_CONFLICTS:
        if conflict_id not in observed_conflicts:
            errors.append('Stale known conflict now matches; remove it: ' + conflict_id)

    return results, errors


def format_results(results: Iterable[Result]) -> str:
    lines = []
    for result in results:
        if result.status == 'match':
            continue
        lines.append(
            '{:14} {:12} {:17} actual={:<8g} ledger={:<8g} expr={}'.format(
                result.status.upper(), result.component_key, result.dimension,
                result.actual, result.ledger, result.expression))
        if result.note:
            lines.append('    ' + result.note)
    return '\n'.join(lines)


def main() -> int:
    results, errors = reconcile()
    counts = {status: sum(1 for result in results if result.status == status)
              for status in ('match', 'known_conflict', 'conflict_changed', 'mismatch')}
    failures = counts['mismatch'] + counts['conflict_changed'] + len(errors)

    print('A/B SCAD dimension reconciliation')
    print('  rows checked:          {}'.format(len(results)))
    print('  match:                 {}'.format(counts['match']))
    print('  known source conflicts: {}'.format(counts['known_conflict']))
    print('  mismatches:            {}'.format(counts['mismatch']))
    details = format_results(results)
    if details:
        print()
        print(details)
    for error in errors:
        print('ERROR: ' + error)
    if failures:
        print('\nFAIL: {} issue(s)'.format(failures))
        return 1
    print('\nOK: A/B SCAD dimensions agree with the ledger outside documented conflicts.')
    return 0


if __name__ == '__main__':
    sys.exit(main())
