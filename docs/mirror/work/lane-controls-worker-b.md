# Lane Controls worker B: Quire.Controls, Quire.Controls.Plots, Quire.Controls.ExcelComponent, Quire.Calculation

- Owner: Orca task `task_f44408bc258f` (coordinator `orca_session_id:fdd6235e-0c22-404c-a221-3b766724035d`).
- Branch: `feature/haiku-lane2b`; worktree `C:/Users/DuyDang/orca/workspaces/Quire/haiku-lane2b`.
- Not mine: `Quire.Controls.EquationControl` (another worker); `Quire.Ptc.OleInterop` and ExcelComponent members named in `lane-controls-excelcomponent.md`.

## Batch 1 — Quire.Calculation

- Members: `CalculationController.IEngineCallbackHandler.SetResult` (abstract declaration in the hand-written partial; the Generated DIM stub removed), `DispatchedEngineCallbackHandler.ProcessWarningRedefinition`, `ProcessAlgorithms` (method bodies in the hand-written handler file).
- Parked (`[MirrorStub][MirrorBlocked]`, IEngine handle members carry `modopt(IsLong)`): `DispatchedEngineCallbackHandler.SetResult`, `ParentGlobalErrorResultsDictionary`, `EngineBuilder.CreateEngine` (new hand-written file `Mirrored/Calculation.EngineBuilder.cs`).
- Shapes: `if (list == null) return;` early return for `results["%redefs"] as IList`, `foreach (object item ...)` with `AlgoInfo algoInfo = item as AlgoInfo`.
- Release IL: PASS; 244 checked; 0 failures (`.mirror-cache/release-il-557a7071c774/release-il.json`), base `origin/main` `cae3ffec`.

## Batch 1b — Quire.Controls, Quire.Controls.Plots (parks only)

- Parked (`[MirrorStub][MirrorBlocked]` in hand-written files; the Generated stubs removed):
  - `Quire.Controls.Help.EngNoteContextData.KeyValuePairRegex`: `[GeneratedRegex]` was tried and failed the gate (the compiler's nested `<RegexGenerator_g>` class has no Mathcad counterpart), so it is parked.
  - `EvaluativeEquationControl` change handlers `IsUserSetValueChanged`, `RealResultValueChanged`, `IsActiveChanged`, `ErrorChanged`, `FontSizeChanged`: the first Release IL difference is a `dup` before the `as`-local store; not identified.
- Release IL: Quire.Controls.Plots PASS (4767 checked, 0 failures); Quire.Controls PASS (988 checked, 0 failures).

## Baseline (before batch 1, Quire.Calculation)

- 241 checked, 241 exact, 0 failures; 21 unfinished. Open (not parked) before batch 1: `CalculationController..ctor`, `IEngineCallbackHandler.SetResult`, `EngineBuilder.CreateEngine`, the unmarked `ProcessResult`, `ProcessIdBoundLabels`, `ProcessAlgorithms`, `ProcessWarningRedefinition`, `HandleWaitForCalculationIdle`, and the unmarked `SetResult`/`ParentGlobalErrorResultsDictionary` placeholders.

## Remaining mismatches / open (Quire.Calculation)

- `CalculationController..ctor` (IsLong=0, 284 bytes, lambdas `<HandleEngineBusy>` display class): not attempted yet.
- `ProcessResult` (`IAutomationValue`, try/catch, `_ = results["%result"] is string;`): not attempted.
- `ProcessIdBoundLabels`: IL keeps the `Regex.Match` result on the stack across three `Groups` reads (`dup`) and builds `ResolvedId` through a temp local; no source form tried yet.
- `HandleWaitForCalculationIdle`: notes say a store-order mismatch in the `!_evaluatingEnabled` branch.
- Already parked with reasons elsewhere: `Dispose` (closure ordinal), IsLong handle members (`HandleCalculateNow`, `HandleUnitSystemUpdated`, `HandleCalculatable*`, `AddCalculatableChild`, `HandleGetValueOfIdentifierBefore`, `HandleTreatCalculatableAsUpToDate`).
