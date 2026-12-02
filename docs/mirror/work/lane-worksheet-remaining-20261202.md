# Lane Quire.Controls.Worksheet, remaining unowned stubs (20261202)

- Owner: Claude worker (task_9b57a888a07d)
- Branch: `feature/haiku-worksheet-remaining-20261202`, child worktree from `main` (5121a2dda); rebased onto `main` before each gate.
- Release IL (landed batch): `python tools/validation/release_il.py --base main --project Quire.Controls.Worksheet` PASS, 3087 checked, 0 failures (`.mirror-cache/release-il-851b2e3c1472/release-il.json`). Landed with `lane_merge.py` (receipt `gate-il-bb8701af7350`).

## Landed

- `RegionPersistentData.Accept` (base) and the 12 derived `Accept` overrides (ChartContainer, Container, ExcelContainer, ImageRegion, IncludeRegion, MathRegion, OleObject, PlotRegion, RichTextBase, SpecTable, TemplatedTextBox, WorksheetPageBreak). Shape: `IVisitorFuncOfRegionPersistentData visitorFunc = visitor as ...; if (visitorFunc == null) throw ...; return visitorFunc.Visit(this);`.
- `WorksheetModel`: `DocCalculationOptions`, `DocCalculationVariables`, `DefaultUnitSystem` (get/set), `SymbolicEngine` (get), `InputOutputRegionManager` (get/set).
- Declarations moved from generated stubs to hand-written partials (no IL of their own): the 21 `WorksheetControlDebugger` fields, consts and abstract methods (including nested `DebuggedObject`, `WorksheetControlUI`, `VisibleObjects`, `IndicationVisibilityAdorner`); `MultiWorksheetItemCopyVisitor._dataObject`; `SaveAsRtfWorksheetItemsVisitor._fileName`; `TemplatedTextBox.PropertyNames` consts; `HeaderFooterViewModel.PropertyNames.Margin`. Each stub line was removed from the `.g.cs` as regeneration would.

## Accept retry (`RegionPersistentData`), Roslyn Release, same compiler as the repo

- `visitor as I ?? throw ...`: `dup` then `pop` on the null path. Mismatch (the known extra `pop`).
- `visitor is I f` with a conditional or if-return, `switch` expression, `var f = visitor as I; return f != null ? ... : throw`: a local (`stloc.0`/`stloc.1`). Mismatch, `stloc.0` vs `dup`.
- Named local with a null test and throw: `var f = visitor as I; if (f == null) throw ...; return f.Visit(this);` compiles to `isinst; dup; brtrue.s` with no locals. Exact (base and all derived in the landed gate).

## Remaining parks (recorded, stubs kept)

- `WorksheetItemManager.SmartDescendantsSatisfyingCondition` (iterator): the state-machine name `<SmartDescendantsSatisfyingCondition>d__52` already matches. `MoveNext` first differs at call #4: Mathcad calls `IWhiteboardItemContainer.get_ActiveItem` where this shape calls `WpfUtils.GetVisualChildren`. One shape attempt (container-first `is not` with `as DependencyObject?.` on the non-container path) did not resolve it; reverted to the placeholder.
- `WorksheetModel.ContainsSymbolicEvaluation`: Mathcad closure `<get_ContainsSymbolicEvaluation>b__13_0`; Quire numbers the closure by compile order (generated members precede hand-written ones). Needs whole-type layout with placeholder stubs in Mathcad order.
- `WorksheetModel.SetItemWorksheetLocation`: call order differs at entry 16 and the loop branch shape at entry 60 (earlier lane, not re-attempted).
- `WorksheetModel.FirstItemInDirection`: Mathcad block layout (`brfalse` to Left, `bne.un` to a throw at the end) is not reproduced by a switch expression (35 entries vs 31) or a nested `if` (earlier lane).
- `WorksheetModel.ShowError`: Mathcad `foreach` over an `IEnumerator<IWhiteboardItem>` with try/finally; the first difference is after `GetCanActivate` at entry 20, where Quire's jump is one byte longer (earlier lane).
- No open stubs remain for `WorksheetControlDebugger`, `MultiWorksheetItemCopyVisitor`, `SaveAsRtfWorksheetItemsVisitor`, `HeaderFooterViewModel`, `OleObjectPersistentData`, `TemplatedTextBox` or `TemplatedTextBoxPersistentData`. `WorksheetViewModel` was left to its owner.

## Batch 2 — worksheet model and paste members (2026-12-02)

- Owner: Orca task `task_96aab6256b26`; branch `feature/codex-plots-ws`.
- Exact: `WorksheetModel.ContainsSymbolicEvaluation` (the `Any` predicate closure) and `WorksheetModel.ShowError` (the found-error path returns after the optional activation call).
- Parked after Release IL retries: `WorksheetItemManager.SmartDescendantsSatisfyingCondition` (state-machine ordinal `d__52` matches; positive container-first and fallback-local shapes still differ in type/field/branch order), `WorksheetModel.SetItemWorksheetLocation` (entry 16 and branch target 60 remain different), `WorksheetModel.FirstItemInDirection` (switch and positive nested-if forms differ at entry 9), and `XmlSpreadsheetPasteHandler.ProcessXmlSpreadsheet` (type/InnerText load order remains different at entries 37 and 137).
- Release IL: Quire.Controls.Worksheet PASS, 3108 checked, 0 failures (`.mirror-cache/release-il-dbba4f94285e/release-il.json`).
