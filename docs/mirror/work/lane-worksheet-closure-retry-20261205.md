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

## Parked, final pass (measured with a temporary ExcelComponent project reference, not committed)

- `SmartDescendantsSatisfyingCondition` (`WorksheetItemManager`, iterator `<SmartDescendantsSatisfyingCondition>d__52.MoveNext`). Shapes: (A) `is not` pattern with `(obj as DependencyObject)?`, (B) `as` form, (C) verbatim Mathcad decompile with `object obj2 = obj`. Measured 114 / 114 / 121 lines against Mathcad's 118. First difference: Mathcad keeps the `obj2` copy in its own local (`stloc.s 5`/`ldloc.s 5`) and orders the pattern locals `IOleBaseComponentControl`, `DependencyObject`, `object`; A and B elide the copy, C keeps it in a different slot. Retry on main `1a5a0c053` (maintainer reference landed): three more shapes with the real reference, all keeping the `object obj2 = obj` copy. (D) `obj2 is not` pattern with `(obj2 as DependencyObject)?`: 116 lines; (E) `as` local with ternary cast: 121; (F) `as` local for the `IOleBaseComponentControl` test: 121. First difference, still open in all six: Mathcad declares the pattern locals (`IOleBaseComponentControl`, `DependencyObject`, `object`) in that order and spills `obj2` to slot 5 (`stloc.s 5`/`ldloc.s 5`) around the `DependencyObject` null-conditional; Roslyn declares `object` first and elides or reorders the copy. Not exact; kept as a park.
- `CreateZombies` (`ZombieCreator`). Shapes: (0) the committed body, (1) assignment inside the `DevAssert` expression, (2) ternary `firstItemAboveWorksheet`, (3) if/else item selection. Measured 311 / 311 / 307 / 308 lines against Mathcad's 307. First difference, shared by all four: Mathcad reuses one `Rect` temporary (local 5) for every `ItemBounds` struct read, while Roslyn allocates a fresh temporary per read, so the locals signature and slot numbers differ (for example Quire has an extra `bool` local). Shape 2 is the only one at Mathcad's line count and still differs in those slots.

## State

- Worktree: clean at `854d36c68` plus the checkpoint commit; all temporary measurement edits (candidates, ExcelComponent reference) were reverted.
- Seven-member set: GetTabNavigatableItems exact; PageBreakCommand, IsItemInView, ProcessXmlSpreadsheet, HandleHeaderFooterNavigation, SmartDescendantsSatisfyingCondition and CreateZombies are parked with three or more shapes each and a first-difference reason.
