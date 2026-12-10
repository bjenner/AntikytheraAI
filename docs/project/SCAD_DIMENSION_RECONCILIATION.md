# SCAD dimension reconciliation: A and B families

Checked 2026-12-09 against `onshape/inventory/dimensions.csv`.

## Scope

The A family (DRW-001) and B family (DRW-002) have full SCAD part coverage and
are the only families with a complete envelope dimension ledger. This pass
compares the dimensions the SCAD part modules actually produce against the
ledger's entered model values.

- 30 components
- 76 ledger dimensions
- A family: 29 dimensions
- B family: 47 dimensions

## Method

`python3 scripts/check_scad_dimensions.py` parses module parameter defaults,
resolves simple numeric expressions, and evaluates an explicit mapping to the
ledger. Derived values use the same expressions as the part geometry, for
example:

| Component | Ledger dimension | SCAD expression |
| --- | --- | --- |
| `a4` | height | `body_h + top_pin_h` |
| `a7` | height | `body_h + top_post_h` |
| `a9` | axial length | `bottom_pin_h + body_h + upper_h` |
| `a12` | length | `c2c + r_right + tongue_len` |
| `b0` | diameter | `outer_d` from `b0_gear_2d()` |
| `b1` | diameter | `2 * core_r` |
| `b2` | diameter | `2 * max(root_d / 2, clip_r)` |
| `b5` | length | `bottom_stub_h + body_h + top_stub_h` |
| `b15` | inside span | `run - wire_d` |
| `b15` | overall span | `run + wire_d` |
| `b17` | length | `body_h + top_pin_h + lower_neck_h + lower_pin_h + lower_end_h` |

The script exits nonzero for any unexplained mismatch, any missing mapping, or
any stale documented conflict.

## Result

- **74 of 76** dimensions match the ledger exactly.
- **2** dimensions are documented source conflicts, not SCAD regressions.
- **0** unexplained mismatches.

## Fixes applied

| Part | Change | Reason |
| --- | --- | --- |
| `a5` ring | `th = .1` → `th = 1` | Ledger and DRW-001 sheet 5 call out a 1 mm axial length. The 0.1 value was a clear typo. |
| `b15` wire link | `run = 17` → `run = 17.4`; `hook_len = 0.9` → `hook_len = 2.0` | The ledger's 17 mm is the inside span, so the wire centerline span is `17 + 0.4 = 17.4`. This also makes the overall span `17.8` and the return length `2.0`, matching the ledger. |

The `b15` module now documents that `run` is the centerline span.

## Documented source conflicts

| Dimension | SCAD | Ledger | Explanation |
| --- | --- | --- | --- |
| `DRW-002:b5:length_mm` | 29.8 | 29.7 | The drawing's explicit sub-dimensions are 4.2 + 23.6 + 2.0 = 29.8, but the same drawing states 29.7 overall. The 0.1 mm difference is inside the drawing's own dimensions. SCAD keeps the explicit sub-dimensions. |
| `DRW-002:b17:length_mm` | 18.7 | 18.9 | The explicit body and lower stack sum to 13.3 + 1.8 + 1.6 + 1.0 + 1.0 = 18.7. The drawing's 18.9 is a cut length and notes clearance between dat1 and ven13. SCAD keeps the summed geometry. |

Both conflicts are recorded in `KNOWN_CONFLICTS` in the checker with their
expected deltas. If either geometry or the ledger changes, the check fails and
the entry must be revisited.

## Boundaries

- This pass checks module defaults only. It does not verify assembly placement,
  tooth contact, animation, or manufacturing compensation.
- It compares against the ledger's entered model value, not an independent
  Onshape measurement. `measured_value` remains the measurement field.
- C/D and the remaining families are not covered yet because their SCAD part
  coverage or ledger coverage is incomplete.

## Command

```bash
python3 scripts/check_scad_dimensions.py
```

Related checks:

```bash
bash scripts/check_all.sh
python3 -m unittest tests.test_scad_dimensions
```
