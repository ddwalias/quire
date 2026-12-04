# Lane Quire.Controls.Worksheet: seven-member closure retry (2026-12-05)

- Owner: Claude worker (dispatch ctx_ffdff59d6079)
- Branch: `feature/haiku-calc-20261203`, worktree `C:/Users/DuyDang/orca/workspaces/Quire/haiku-calc-20261203`
- Base: `main` 9282a1f10

## Landed

- `WorksheetViewModel.GetTabNavigatableItems`: exact. The active-item predicate is written first in source so Mathcad's `<GetTabNavigatableItems>b__561_0`/`_1` closure ordinals line up; the ternary form is the shape that matches.
- Release IL: `python tools/validation/release_il.py --base main --project Quire.Controls.Worksheet`: PASS; 3141 checked; 0 failures. GetTabNavigatableItems and both lambdas report exact.

## Parked (three distinct shapes each, with first difference)

- `PageBreakCommand(IWorksheetViewModel, Point)` ctor. Shapes: (A) ternary sequence with `Any()`, (B) if-form with `Count() > 0`, (C) natural `new Point(insertionPoint.X, GetItemRect(...).Bottom)`. First difference: Mathcad merges the unfiltered sequence through a shared `br.s` tail (`ldloc.s 4` after the Where branch), while Roslyn assigns before the null test; named-argument `this` loads also differ.
- `Controls.Worksheet.WorksheetVisualHelper.IsItemInView`. Shapes: prior layout shape (per stub note), (A) `newobj` Rect/Point with `is DependencyObject` ternary, (B) if/else top-item selection. First difference: Mathcad builds the Rect/Point temporaries in place (`ldloca` + `.ctor`), Roslyn emits `newobj`; local slot order differs (308 vs 304 lines).
- `XmlSpreadsheetPasteHandler.ProcessXmlSpreadsheet`. Shapes: (A) `string dataType` local, (B) inline `ss:Type` compare with `InnerText` read per branch, (C) `innerText` read before the type compare. First difference: Mathcad keeps the `ss:Type` value on the evaluation stack across the `InnerText` read; C reads `InnerText` first (same 257 lines, reordered), A adds a string local, B repeats the call.
- `WorksheetViewModel.HandleHeaderFooterNavigation`. Shapes: prior goto-shaped tail (per stub note), (A) dead footer tail dropped, (C) ternary location form. First difference: Mathcad keeps an unreachable footer tail after `return` with live branch targets (about 46 IL lines); Roslyn drops it (169 vs 215 lines).

## Open (not parked; the three-shape rule is not met)

- `SmartDescendantsSatisfyingCondition` (`WorksheetItemManager`): one shape tried; does not compile. The Mathcad iterator tests `isinst Ptc.Controls.ExcelComponent.View.IOleBaseComponentControl`, and `Quire.Controls.Worksheet` has no project reference to `Quire.Controls.ExcelComponent`. Any shape that uses the type needs that project-graph change (maintainer's call).
- `CreateZombies` (`ZombieCreator`): zero shapes. The Mathcad decompile is unusable as source: lines ~60-85 read `count`, `num` and `keys` before any assignment, so a candidate needs IL-level reconstruction.

## State

- Worktree after the gate: GetTabNavigatableItems exact; the six other members reverted to their stubs (no edits left in the tree).
- Remaining stubs in the seven-member set: six (four parked, two open).
