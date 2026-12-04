# Lane controls-small (haiku), 2026-12-04

- Owner: dispatched worker `task_5d8aee170591`. Branch `mirror/controls-small-haiku-20261203`, from main `457daf50c`.
- Projects: Quire.Controls.EquationControl, Quire.Controls.Text, Quire.Controls.Core, Quire.Controls.CollapsibleArea, Quire.Controls.SolveBlock, Quire.Controls.ExcelComponent, Quire.Controls.

## Baseline (main, Release)

`release_il.py --base main` for the seven projects: PASS, 12268 checked. Skipped: 79 generated stubs, 19 product-only members (D21), 32 Mathcad members with no Quire pair, 28 existing bodies that never matched (unchanged, not blocking).

## Batch 1: CollapsibleArea, SolveBlock, ExcelComponent open stubs (not landed)

Implemented in hand-written partials, then reverted: nothing from this batch landed. Each member below failed the candidate Release IL check (`--project` run of the three projects, 1851 checked, FAIL on these seven rows only).

- `CollapsibleAreaControl.set_PrintViewport`: Mathcad materializes the `HasValue != HasValue` test as a value (`beq.s; ldc.i4.0; br.s`) before the `||` chain; Roslyn short-circuits to `bne.un.s`. Two source forms tried (`!=` on `Rect?`, named locals); the first also calls `op_Inequality` where Mathcad calls `op_Equality`.
- `CollapsibleAreaControl.set_HideFromCalculationContext`: Mathcad materializes the bool comparison (`ceq; ldc.i4.0; ceq; brtrue`) before the early return. A `bool` local gives `brfalse` instead. Not closed.
- `CollapsibleAreaViewModel.OnToggleProtectState` closure `b__0`: Mathcad's `return str.IsNullOrEmpty();` ends with `ldc.i4.0; cgt.un`, which the idiomatic return does not emit. Not closed. The outer method was not verified past this closure.
- `ChartContainerModel.SetTrace`: 374 entries on both sides; first difference at #21, not diagnosed.
- `ChartContainerModel.ClearTracesAndLimits`: Mathcad puts the `ChartMinMax` local last (slot 7) and its call at #13 targets a different member than `CreateEmptyChartMinMax`. Not closed.
- `SolveBlockModel.TheSolverMoved`: the display-class lambda that Mathcad calls at #20 is `b__1`, Quire's is `b__0`; the lambda bodies also differ. Closure ordinal and member order not resolved.
- `SolveBlockModel.CreateCalculatableWrapper` and its `b__64_0`: local slot order (`stloc.0` vs `stloc.1` at #11; 110 vs 109 entries), and the lambda's slot differs.

## Remaining open (not attempted this lane)

- `Quire.Controls` `EngineeringDocument.SaveFileAndUpdateCWDState` (generated stub; the original is known; the earlier note records a `dup` vs `stloc` shape issue in `lane-controls-20261109.md`).
- `Quire.Controls` `DimensionSelectorButton` ctor and `IDimensionSelectorView.CommandParameter`: parked earlier on the base-type decision (`ButtonDropDown` lacks `CommandParameter`). Not re-verified.
- `Quire.Controls.Text`: 18 open stubs: `RichTextBase.SyncTextChangedCommand` fields, ctor, `Undo`, `Redo` (generated); `RichTextBase` `HandleToggleSubSuperScriptCommand` and `HandleSetCurrentProofingLanguage` (placeholders); `RichTextWithEmbeddedItem` four placeholders.
- `Quire.Controls.Text` 28 existing bodies that never matched (e.g. `RichTextWithEmbeddedItem` `CopyingHandler`, `PastingHandler`, `CaretOffset`) and the `RichTextBase` `OnMouseMove`/`Dispose` bodies.
- Recorded parks in `Quire.Controls.EquationControl` (37 `MirrorBlocked`), `Quire.Controls.Text` (13), `Quire.Controls.ExcelComponent` (4) and `Quire.Controls` (`EngNoteContextData`): not re-verified in this lane.

## Next step

Work from the open list above in a fresh worktree, starting with `EngineeringDocument.SaveFileAndUpdateCWDState` and the Text placeholders. Use `ildiff.py` after a single-project `dotnet build -c Release` (about 3 minutes) rather than a full `release_il.py` run (about 9 minutes) for iteration.

## Update 2026-12-04 (continued task)

- Landed on main: `7d4fe132f` CollapsibleAreaControl.HideFromCalculationContext setter (bool `changed` form verified in a scratch probe); OnToggleProtectState parked (closure `ldc.i4.0; cgt.un`).
- Landed on main: `dc7b95ecd` Text `SyncTextChangedCommand` nested class (fields, ctor, Undo, Redo: exact, 806 checked for Text); EngineeringDocument.SaveFileAndUpdateCWDState parked (Mathcad keeps the SaveFile result in a local across the wasRenamed store; Roslyn keeps it on the stack with dup).
- Branch `mirror/controls-small-haiku-20261203` (this batch): Text `HandleSetCurrentProofingLanguage` exact; `HandleToggleSubSuperScriptCommand` parked (the isEmpty arm is 8 bytes shorter in Roslyn: Mathcad keeps the insertion-state copy in its own local and materializes the Item1 != scriptState test as ceq/ldc.i4.0/ceq).
- PrintViewport setter (CollapsibleAreaControl): unmarked placeholder; Mathcad lowers `a != b ? false : X` without the && folding Roslyn applies, so no source form tried matched (the `||`, `&&` and ternary forms were probed). Setter-level parks cannot carry the MirrorBlocked attribute, so it stays open.
- Still open: Text `RichTextWithEmbeddedItem` placeholders (ReproduceRemovedHyperlinkColors, OpenHyperlinkUrl, GetPotentialLinkEndPosition, GetWhiteboardItemsInRange); SolveBlock TheSolverMoved and CreateCalculatableWrapper (closure ordinal and local slot order); ExcelComponent SetTrace and ClearTracesAndLimits (generated stubs; local slot order and CreateEmptyChartMinMax call target); recorded parks in EquationControl (37), Text (13), ExcelComponent (4), Quire.Controls (DimensionSelectorButton, EngNoteContextData), none re-verified this session.
- Probe method: a scratch `dotnet build` project under the scratchpad (not the repo) compiles variants of a method in seconds; `ilspycmd -il` then shows the IL. This resolved the HideFromCalculationContext shape that the gate-based loop had missed.
