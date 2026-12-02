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
- `CalculationController..ctor`: parked. Mathcad runs the field initializers and then calls `object::.ctor` at IL 0x7c; Roslyn always emits the base call first.
- Done in batch 4: `ProcessResult`, `ProcessIdBoundLabels`, `HandleWaitForCalculationIdle` (see below).
- Already parked with reasons elsewhere: `Dispose` (closure ordinal), IsLong handle members (`HandleCalculateNow`, `HandleUnitSystemUpdated`, `HandleCalculatable*`, `AddCalculatableChild`, `HandleGetValueOfIdentifierBefore`, `HandleTreatCalculatableAsUpToDate`).

## Batch 2 — Quire.Controls.Plots, PlotControl (exact)

- Exact: `get_ResultOwners` (expression `InternalCalculatables.OfType<ICalculatableResultOwner>()`), `get_HideFromCalculationContext` (`CalcIsDisabled`), `set_EngineResults` (`_engineResults = value`), `HandleLostFocus`, `HandleGotFocusOverride` (trailing `if (flag) { UpdateTargetAxes(); return; }`: Mathcad keeps a second `ret` on the fall-through path).
- Parked (`[MirrorStub][MirrorBlocked]`):
  - `get_TraceModels`: Mathcad keeps the `OrderBy` result in an IEnumerable local before its `ret`; Roslyn elides that local (branch offsets differ by 2 bytes).
  - `GetMarkerEquation`: Roslyn keeps the second and third `as` locals on the stack (`dup`) when they are used only by DevAssert and one member access; Mathcad stores them.
- Release IL: Quire.Controls.Plots PASS (4772 checked, 0 failures) (`.mirror-cache/release-il-b6cad4e26618/release-il.json`).
- Still open in PlotControl: about 75 (iterators `GetElementsForAxis`/`get_InternalCalculatables` need ordinal placement; the rest mostly have closures or IsLong/IValue flags). The classify step is in the scratchpad: `classify.py` over `Ptc.Controls.Plots.PlotControl.il`.

## Batch 3 — Quire.Controls.Plots, PlotControl placeholder/legend handlers (exact)

- Exact: `PlotLegendPropertyChanged` (`if (!(sender is PlotLegendViewModel)) return;` then the property-name test), `UpdatePlotLegendPlaceholderVisibility` (`if (!(PlotLegend != null && PlotLegendPositions != null)) return;`: Mathcad branches the second null test with brtrue and places the return before the body).
- Release IL: Quire.Controls.Plots PASS (4774 checked, 0 failures) (`.mirror-cache/release-il-83284d6eaedd/release-il.json`).

## Batch 4 — Quire.Calculation (exact)

- Exact: `HandleWaitForCalculationIdle` (local declaration order `flag3` before `flag`/`flag2` gives Mathcad's local slots; the `!_evaluatingEnabled` branch is an if/else so Mathcad stores `flag3 = flag = true` inline), `ProcessResult` (`_ = results["%result"] is string ? 1 : 0;` keeps the `isinst; pop` that Roslyn drops for a bare discarded `is`), `ProcessIdBoundLabels` (positive `if (results.Contains("%labels"))` form).
- Parked: `CalculationController..ctor` (see above).
- Release IL: Quire.Calculation PASS (246 checked, 0 failures) (`.mirror-cache/release-il-65f6f7e50c04/release-il.json`).

## Batch 5 — Quire.Controls.Plots, parked retries and iterator blocker

- Retries of the two parks (scratch-project Release builds, IL inspected with ilspycmd; no product code changed):
  - `GetMarkerEquation`: Roslyn keeps the `as`-result on the stack (`dup`) for a local read only by DevAssert and one member access. Declaring the locals first, or routing the value through an `object` temporary, still dups. Still parked.
  - `get_TraceModels`: a named `IEnumerable` local returned directly is elided to a direct `ret` (Mathcad keeps `stloc.0; ldloc.0; ret`). Still parked.
- Blocked, not attempted: iterators `GetElementsForAxis` (ordinal 227) and `get_InternalCalculatables` (ordinal 373). `tools/worker-kit/layout.py --dry` asserts on `Controls.Plots.PlotControl` because unplaced members remain (`NumberOfPointsAction` property, two `EquationList` ctors, three `PlotTitle` ctors, a `Dictionary` member, and the explicit `IComponentConnector.Connect`), and the tool does not place them. The shared tool needs a maintainer fix before ordinal placement can run; no hand edits were made to the member order.

## Batch 6 — Quire.Controls.Plots, PlotControl layout (stubs, gate PASS)

- `tools/worker-kit/layout.py` (fixed on origin/main 496ed5180) rewrote `Mirrored/Controls.Plots.PlotControl.cs` into Mathcad member order; the generated partial has no members. Release IL: PASS (4774 checked, 0 failures) (`.mirror-cache/release-il-d895b932e157/release-il.json`). Both iterators are still placeholder stubs.
- Iterator attempts (bodies written from source, then reverted to stubs before landing):
  - `GetElementsForAxis` compiled as `<GetElementsForAxis>d__228` (Mathcad 227), with `castclass DependencyObject` emitted for the `(DependencyObject)(object)` casts Mathcad does not have.
  - `get_InternalCalculatables` compiled as `<get_InternalCalculatables>d__374` (Mathcad 373).
- Evidence: the method sequence through `get_GetMarkerView` matches Mathcad exactly, and both iterators are +1 from Mathcad. So one non-method member (field, property or event) is counted before row 116 in Quire that Mathcad does not count there. The layout tool calibrates fields by anchor (req 96 before row 116); the cause is not identified. A single-field move experiment would settle it, but every top-of-class field shifts verified closures, so it needs a targeted build.

## Batch 7 — ordinal weights and the PlotControl calibration (no product change)

- Measured with Release builds of a scratch assembly (the iterator `d__N` / lambda `b__N_k` number is the count of declared members before it). Weights: method, ctor, cctor, const field, static readonly field, nested enum, property expression/block (+1 for the property itself, accessors counted as methods), auto-property (+4 total: property, backing field, get, set), field-like or explicit event (+3 total: event, add, remove), each declarator of a multi-declarator field (+1 each). A nested enum counts +1; the layout tool's note that nested types take no ordinal is wrong.
- Against the Mathcad anchors, the layout's field requirement is one above the measured weight at every anchor, and it is not monotone between `get_IsExpressionVisibilityChangeInProgress` (row 3) and `InitializeResizeEventsAfterLoading` (row 23): the four properties there (`DeserializeMathFormat`, `DeserializeLabeledIdFormat`, `IsResizing`, `PlotGraphSize`) would need Mathcad to count only three. A field moved across a verified closure owner shifts that owner too, so the fix needs a controlled build per candidate. Not done in this batch.
- Field-name sets of Quire and Mathcad `PlotControl` are identical (122 each); the difference is position only.

## Batch 8 — PlotControl iterators exact (ordinals fixed)

- After the layout.py fix (cf51b0f27, nested types count one ordinal), `GetElementsForAxis` is `<GetElementsForAxis>d__227` and `get_InternalCalculatables` is `<get_InternalCalculatables>d__373`, matching Mathcad.
- Shape: the `markers == null` early `yield break` is written as a positive `if (markers != null)` around the `foreach`. Mathcad branches to a shared exit; Roslyn emits an inline `yield break` for the early form, which shifts the switch table by 4 bytes.
- Release IL: Quire.Controls.Plots PASS (4796 checked, 0 failures) (`.mirror-cache/release-il-8b28ff4c5e0a/release-il.json`).
- Remaining: about 70 PlotControl stubs.

## Batch 9 — PlotControl placeholder updaters (exact)

- Exact: `UpdateStaticYPlaceholderVisibility`, `UpdateAxisTitlePlaceholderVisibility`, `UpdatePlotTitlePlaceholderVisibility`. Two shapes were needed: the guard is `if (!(A && B && C)) { return; }` (the positive `if (A && B)` block does not match), and the visibility ternary is written `ShowTitle ? Visible : Collapsed` (the negated `(!ShowTitle) ? Collapsed : Visible` compiles to the other branch sense).
- Release IL: Quire.Controls.Plots PASS (4800 checked, 0 failures) (`.mirror-cache/release-il-cc5808f2169e/release-il.json`).
- Remaining PlotControl stubs: 70, including `UpdateStaticXPlaceholdersVisibility` (switch on the title position).


## Batch 10 — PlotControl visibility/extent (2 exact, 1 blocked)

- Exact: `SwitchExpressionsVisibility`, `GetExpressionHorizontalExtent`. The extent helper keeps the element in a local and reads `ActualWidth` through `?.`; the unused local is dropped by Roslyn, so no dead-null shape is needed.
- Blocked: `PreserveGraphHeightAfterShowingBelowLegend` (stays a placeholder stub). Mathcad emits an inline `bgt.s L; ret` for each `if (x <= 0) return;` inside the `MinHeight > 0` block. Roslyn redirects those returns to the shared epilogue (`ble.s`) when they are nested in a positive `if`. A combined `if (!(A && B && C)) return;` and the nested positive form both fail at the same instruction (IL #25). Evidence: `tools/worker-kit/ildiff.py . Ptc.Controls.Plots Ptc.Controls.Plots.PlotControl Quire.Controls.Plots.PlotControl PreserveGraphHeightAfterShowingBelowLegend`. The outer top-level early returns (`IsNaN`, the null/index guard) match.
- Release IL: Quire.Controls.Plots PASS (4803 checked, 0 failures) (`.mirror-cache/release-il-ec4a9fb9dd93/release-il.json`).
- Remaining PlotControl stubs: 68 (including the blocked one).

## Batch 11 — PlotControl density helpers (exact)

- Exact: `AnySelectedTraceIsForcedToDensityPoints`, `AnySelectedTraceIsRestrictedToDensityPointsOrSolidLine`, `AllSelectedTracesSupportDensityPoints`, `IsDensityUsedForAnySelectedTrace`. Each is `SelectedTraces.Any/All(trace => …)`; the lambda closures match the Mathcad `<>c` ordinals (203, 204 and neighbours).
- Release IL: Quire.Controls.Plots PASS (4813 checked, 0 failures) (`.mirror-cache/release-il-b92d2b1d3aba/release-il.json`).
- Remaining PlotControl stubs: 64.

## Batch 12 — PlotControl error, status and point-count members (exact)

- Exact: `ErrorIsNotNull`, `HandleTraceCalculatingStatusChanged`, `CalculateNumberOfPointsInSelectedTraces`, `IsNumberOfPointsAvailable`. The Mathcad `CalculatingStatus.Computing` is Quire's `CalculatingStatus.Calculating`; the Release IL comparison confirms the same constant.
- Release IL: Quire.Controls.Plots PASS (4822 checked, 0 failures) (`.mirror-cache/release-il-cc5815f1fd7e/release-il.json`).
- Remaining PlotControl stubs: 60.

## Batch 13 — PlotControl visual order, trace list and plot equations (exact)

- Exact: `VisualOrder`, `TraceModels`, `GetPlotEquations`. Both trace properties keep the `RangeAxis`/`PrimaryResultAxis` null-check shape; `GetPlotEquations` captures the list in a closure with `Axes.Each`.
- Release IL: Quire.Controls.Plots PASS (4826 checked, 0 failures) (`.mirror-cache/release-il-c0943362680f/release-il.json`).
- Remaining PlotControl stubs: 57.

## Batch 14 — PlotControl trace type and axis-title toggle (2 exact, 2 parked)

- Exact: `TraceCanChangeToType`, `ToggleAxisTitleVisibilityExecuted`.
- Parked (left as placeholder stubs, with evidence):
  - `TogglePlotLegendVisibilityExecuted`: Mathcad loads the captured display-class local (`ldloc.1`) after computing `firstLegendItem`; Roslyn emits the load before the computation for a captured declaration. No source shape found that gives the Mathcad order.
  - `ToggleAxisTitleVisibilityCanExecute`: the body with the Mathcad `(… ) ? true : false` branch and the `(uint)(titleType - 1) <= 1u` range test still differs in instruction count (Quire 51, Mathcad 56). The IL diff tool printed no output for this member.
- Release IL: Quire.Controls.Plots PASS (4833 checked, 0 failures) (`.mirror-cache/release-il-fe9107430f6b/release-il.json`).
- Remaining PlotControl placeholder stubs: 55 lines containing NotImplemented in the hand-written file (includes parked members).

## Batch 15 — PlotControl min-gap handlers and text propagators (3 exact, 1 parked)

- Exact: `XMinGapPropertyChanged`, `YMinGapPropertyChanged`, `PropagateTextStyleChangedHandler`. The last one needed its legend block as a positive `if (_plotLegend != null) { … }`; the early `if (_plotLegend == null) return;` put a branch on the wrong side.
- Parked: `PropagateInitialTextFormat` (`[MirrorStub, MirrorBlocked]`). Three source shapes failed, each with the same first difference: Mathcad calls `PlotTitle.get_Title` (and `RichTextTitle.ApplyInitialTextFormat`) with `call`, Roslyn emits `callvirt`.
  1. `_plotTitle?.Title?.ApplyInitialTextFormat(…)` (null-conditional chain): first diff at #13, the Apply call.
  2. `if (_plotTitle != null && _plotTitle.Title != null) { … }` (explicit checks): first diff at #2, `get_Title`.
  3. `if (_plotTitle is { Title: { } plotTitle }) { plotTitle.ApplyInitialTextFormat(…); }` (pattern binding): first diff at #2, `get_Title`.
- Release IL: Quire.Controls.Plots PASS (4842 checked, 0 failures) (`.mirror-cache/release-il-1b71233ba920/release-il.json`).
- Remaining PlotControl placeholder stubs: 52 lines containing NotImplemented in the hand-written file (includes parked members).

## Batch 16 — legend toggle, trace line/symbol setters (3 exact); park records completed

- Exact: `TogglePlotLegendVisibilityExecuted` (shape: `PlotLegend legend = PlotLegend as PlotLegend;` then `legend?.PlotLegendListEnumerable…`), `SetTraceLineStyle`, `SetTraceSymbol` (command held in a `TraceCommands` local before `Execute()`).
- Failed shapes, kept for the record:
  - `TogglePlotLegendVisibilityExecuted`, first shape (`legend?.` written inline in `firstLegendItem`'s initializer): first diff at #44, Quire `ldloc.1` before the captured store where Mathcad has none.
  - `SetTraceLineStyle` / `SetTraceSymbol`, first shape (`new TraceLineCommand(…).Execute()`): first diff at #7, Quire `call` vs Mathcad `callvirt` on `TraceCommands::Execute`. The local-receiver shape matches.
- Parked, now with MirrorBlocked reasons:
  - `PreserveGraphHeightAfterShowingBelowLegend`, three shapes failed: (1) nested positive `if (!IsNaN) { if (Graph == null …) … else if … }` (first diff at the IsNaN guard, `brtrue` vs `brfalse`); (2) early returns with a combined `if (!(A && B && C)) return;` (first diff #25, `ble.s 17` vs `ble.s 9`); (3) positive MinHeight `if` with nested `if (MaxItem <= 0) return;` and `if (Actual <= 0) return;` (first diff on `MaxItem`: Roslyn `ble.s` to the shared epilogue, Mathcad inline `bgt.s; ret`).
  - `ToggleAxisTitleVisibilityCanExecute`, four shapes failed: (1) early-return guard on `sender is PlotControl` with the `flag` locals (first diff #4, `brtrue` vs `brfalse`); (2) positive `if (sender is PlotControl)` with `||` pattern (first diff at the second branch, 46 vs 48); (3) positive with `hasActiveAxis` and the `var titleType` range test (6 vs 5 conditional branches); (4) the same with the explicit `(… ) ? true : false` (51 vs 56 instructions).
- Release IL: Quire.Controls.Plots PASS (4850 checked, 0 failures) (`.mirror-cache/release-il-46ab357d116a/release-il.json`).
- Remaining PlotControl placeholder stubs: 49 lines containing NotImplemented in the hand-written file (includes parked members).

## Batch 17 — selected-trace accessors (exact)

- Exact: `GetSelectedTracesCommonColor`, `GetSelectedTracesCommonValueForProperty`, `GetSelectedTracesSymbol`, `SelectedTracesLineStyle`.
- Failed shape, kept for the record: `GetSelectedTracesCommonValueForProperty` with `if (obj == null) break;` at the top of the loop body (first diff at #27: Quire `brfalse.s` inside the body, Mathcad has none). Matching shape: the null test is in the loop condition, `for (…; num < SelectedTraces.Count && obj != null; num++)`.
- Release IL: Quire.Controls.Plots PASS (4857 checked, 0 failures) (`.mirror-cache/release-il-dfa886086369/release-il.json`).
- Remaining PlotControl placeholder stubs: 45 lines containing NotImplemented in the hand-written file (includes parked members).

## Batch 18 — point-count updaters (1 exact, 2 parked)

- Exact: `UpdateSelectedTracesNumOfPoints` (command held in a `TraceCommands` local before `Execute()`; the `new X(…).Execute()` form emits `call` where Mathcad has `callvirt`).
- Parked: `UpdateTraceNumOfPoints`. Three source shapes failed: (1) `flag = … && num >= NumberOfPointsMin;` direct in the Set case (Quire 59 vs Mathcad 61 instructions, the Set path is short by a branch pair); (2) explicit ternary `(num >= NumberOfPointsMin ? true : false)`, same counts; (3) `if (… && num >= NumberOfPointsMin) { flag = true; }` (branch count 6 vs 5).
- Parked: `HandleActiveEquationChanged`. Three guard shapes failed: (1) early return on the null/equal test (Quire 57 vs Mathcad 58 instructions); (2) positive `if (equationControl != null && ActivePlotEquation != equationControl)`; (3) nested `if (equationControl != null) { if (ActivePlotEquation != equationControl) { … } }`. The body differs by one instruction in every shape, so the guard is not the cause; the `foreach`/`Where` closure part is the next thing to check.
- Release IL: Quire.Controls.Plots PASS (4859 checked, 0 failures) (`.mirror-cache/release-il-e6b41016c408/release-il.json`).
- Remaining PlotControl stub-marked lines: 44 (includes parked members).

## Batch 19 — size and title handlers (2 exact, 2 parked)

- Exact: `PlotControlSizeChanged` (early `if (_resizeInProgress) return;`; Mathcad's `brfalse.s` over an inline `ret`), `PlaceholderSizeChanged` (early `if (!IsLoaded && IsInPrinting) return;`, then the `WpfUtils.ExecuteOnLoad` closure).
- Parked: `ShowHidePseudoErrorFrame`. Four shapes failed: (1) original `if (flag && PlotErrorFrame == null)` with `else if` and a `break` scan; (2) early returns (`if (!flag) return;`, `return` after the create, early `ErrorCount() != 0 || PlotErrorFrame == null`): counts match, `brtrue` targets differ at #36; (3) `else { if … }` nesting; (4) loop-condition scan `num < traces.Length && !flag`. Shapes 1, 3 and 4 give `bne.un.s` at #2 with 57 vs 59 instructions.
- Parked: `PlotTitlePropertyChanged`. Four shapes failed: (1) two early returns on the property name and the sender type (first diff at #1, `string.op_Inequality` vs Mathcad's `op_Equality`); (2) positive `&& sender is PlotTitleViewModel { TitleType: var titleType }`; (3) nested positive `if (e.PropertyName == "ShowTitle") { if (sender is … plotTitleViewModel) { switch … } }`; (4) `as` local with a null test. Shapes 2–4 fail at #4 (`brfalse.s` 27 vs 28): the switch body is one instruction short.
- Release IL: Quire.Controls.Plots PASS (4863 checked, 0 failures) (`.mirror-cache/release-il-1d10456916c7/release-il.json`).
- Remaining PlotControl stub-marked lines: 42 (includes parked members).

## Batch 20 — re-test of this session's parked members (no new exact members)

- Re-tried all seven parked members with the named-local, shared-local and bool-local forms requested by the coordinator (field-initializer form does not apply to these methods). All seven still fail; they stay parked with the full shape records in their `MirrorBlocked` reasons.
  - `PreserveGraphHeightAfterShowingBelowLegend`: named bool locals `legendWideEnough` / `graphHasHeight` add two instructions (Quire 66 vs Mathcad 64) at the MinHeight block's first early return.
  - `ToggleAxisTitleVisibilityCanExecute`: named bool locals with a `sender as PlotControl` local leave 5 conditional branches against Mathcad's 6.
  - `PropagateInitialTextFormat`: named `PlotTitle` and `RichTextTitle` locals still emit `callvirt get_Title` where Mathcad emits `call`.
  - `UpdateTraceNumOfPoints`: the named bool local in a case block evaluates the range check before `IsNumberOfPointsAvailable`; Mathcad evaluates `IsNumberOfPointsAvailable` first, so the first call differs (`callvirt get_NumberOfPointsMax` vs `call get_IsNumberOfPointsAvailable`).
  - `HandleActiveEquationChanged`: the named bool local `isNewEquation` leaves 63 instructions against Mathcad's 58 (first diff at #1, `brfalse.s` vs `brfalse`).
  - `ShowHidePseudoErrorFrame`: the named bool local with a `foreach` over `Traces` still gives `bne.un.s` at #2 with 57 vs 59 instructions.
  - `PlotTitlePropertyChanged`: the named bool local with an `as` local keeps the switch one instruction short (#4, 27 vs 28).
- Release IL: Quire.Controls.Plots PASS (4863 checked, 0 failures) (`.mirror-cache/release-il-92c54af066bc/release-il.json`).
- Remaining PlotControl stub-marked lines: 42 (includes the parked members).

## Batch 21 — selected-trace type and line weight, error message (3 exact)

- Exact: `GetSelectedTracesType`, `GetSelectedTracesLineWeight`, `ErrorMessage` (the shared `GetSelectedTracesCommonValueForProperty` helper with a lambda and an `as` cast).
- Open: `GraphMinWidth` (unmarked placeholder). First shape (nested `if` blocks reading `_plotTitleViewModel` and `XAxisTitle.ViewModel` into locals): Mathcad calls `PlotTitleViewModel.get_ShowTitle` with `call`, Roslyn `callvirt`, and its locals start two slots later (first diff at #2, `stloc.0` vs `stloc.2`). Two more shapes still to try.
- Release IL: Quire.Controls.Plots PASS (4869 checked, 0 failures) (`.mirror-cache/release-il-f4e30cae2bc3/release-il.json`).
- Remaining PlotControl stub-marked lines: 39 (includes parked members and the open placeholder).

## Batch 22 — trace command CanExecute handlers (3 exact)

- Exact: `TraceSymbolLineCommandCanExecute` (positive `if (sender is PlotControl plotControl) { … }`; the decompiled `!(… is …) return;` form compiled to a branch to the end, so the early return does not match), `TraceSymbolCommandCanExecute`, `TraceLineStyleCommandCanExecute` (lambdas capturing `args`).
- Failed shape, kept for the record: `if (!(sender is PlotControl plotControl)) return;` (first diff at #4, `brtrue.s` vs `brfalse.s` to the end).
- Release IL: Quire.Controls.Plots PASS (4875 checked, 0 failures) (`.mirror-cache/release-il-8c15d45b52ff/release-il.json`).
- Remaining PlotControl stub-marked lines: 36 (includes parked members and the open GraphMinWidth placeholder).

## Batch 23 — whiteboard flag handler and plot title toggle (2 exact)

- Exact: `HandleContainedInCollapsedWhiteboardChanged` (positive `if (sender is PlotControl)`; the lambda passes the `PlotTrace` directly, no `(DependencyObject)(object)` cast: that cast emitted `castclass`, which Mathcad does not have), `TogglePlotTitleCommandExecute`.
- Release IL: Quire.Controls.Plots PASS (4881 checked, 0 failures) (`.mirror-cache/release-il-819fe9838adc/release-il.json`).
- Remaining PlotControl stub-marked lines: 34 (includes parked members and the open GraphMinWidth placeholder).

## Batch 24 — GraphMinWidth parked with three shapes

- Parked: \`GraphMinWidth\`. Three shapes failed: (1) title locals read into \`PlotTitleViewModel\` locals, with nested legend and axis checks (first diff at #2, local slot order, then \`callvirt get_ShowTitle\` vs Mathcad \`call\`); (2) direct field reads with no locals (first diff #1: Mathcad computes \`gridCellSize.Width * 4.0\` into a local before the list); (3) a named \`double item\` local plus direct field reads (first diff #13: \`callvirt\` vs Mathcad \`call\` on \`PlotTitleViewModel.get_ShowTitle\`). Both projects declare \`PlotTitleViewModel\` as a non-sealed \`public class\`, so the modifier is not the cause.
- Release IL: Quire.Controls.Plots PASS (4881 checked, 0 failures) (\`.mirror-cache/release-il-96f39f7b7347/release-il.json\`).

## Batch 25 — visibility updater, layout guards, closures and property getters (8 exact)

- Exact: `UpdateStaticXPlaceholdersVisibility` (Mathcad copies `position` into a temporary before the switch, so the switch reads `position switch { var value => value }`; a plain `switch (position)` on the local does not match), `OnRequestMoveAndResize` (early return on `sourceElement == this`), `Commit` (closure `<Commit>b__177_0` aligned), `ForceMc14GraphSize` (the `_model.GraphSize` struct reads go through a compiler temporary; early return on `&&` of the two `IsEqualTo` tests), `MakeSureYEquationsNotOutsidePlot` (two early returns, then the positive `ActualHeight > num3` block; the `Compare(...) <= 0` guard is an early return), `AssertPlotDataXml` (`[Conditional("DEBUG")]`; `string.Format` rather than an interpolated string, which Roslyn lowers to `String.Concat`), `GetMarkerView` (expression-bodied getter returning a new delegate; closure `b__226_0`), `EngineResults` getter (lambda with `if (!(wrapper is … x)) return …; return x…;`; closure `b__452_0`).
- Release IL: Quire.Controls.Plots PASS (4892 checked, 0 failures) (`.mirror-cache/release-il-631342b29cde/release-il.json`).
- Remaining PlotControl stub lines: 26 (includes the parked members and unmarked placeholders not yet attempted).

## Batch 26 — placeholder updater and equation/legend keep-inside (3 exact)

- Exact: `UpdatePlaceholders` (positive `if (X != null && Y != null)` guard; a guard return with the `foreach` try/finally is emitted inline where Mathcad shares one return), `MakeSureXEquationsNotOutsidePlot` (one early return per condition; the list locals sit in the `else` of `if (changePlotSize)`, which fixes their slots after the loop index), `MakeSurePlotLegendNotOutsidePlot` (the first three guards combined, then separate `_plotGrid` and `IsLoaded` returns; the final `else` begins with an early return, since an `else if` branches to the shared return).
- Tooling note: `reference.py` needs `PYTHONUTF8=1` on Windows, and an empty `.il` cache file from an interrupted run has to be regenerated with `--force`.
- Release IL: Quire.Controls.Plots PASS (4895 checked, 0 failures) (`.mirror-cache/release-il-c853d245e24e/release-il.json`).
- Remaining PlotControl stub lines: 23 (includes the parked members and unmarked placeholders not yet attempted).

## Batch 27 — worksheet XML conversion and region persistence (3 exact)

- Exact: `ConvertToWorkseetXmlDocumentAndValidate` (`using` around a try/catch, then a second try/catch on `XmlSchemaValidationException`; `string.Format` in the assertions), `GetRegionPersistentData` (the `BackgroundType` `TryParse` assertion first, then the positive null-checked assignments; the `plotType` object initializer with the XY/polar ternary), `SetRegionPersistentData` (`data is plotType` positive block with the `throw` after it).
- Release IL: Quire.Controls.Plots PASS (4898 checked, 0 failures) (`.mirror-cache/release-il-e6b3ac1b4ed4/release-il.json`).
- Remaining PlotControl stub lines: 20 (includes the parked members and unmarked placeholders not yet attempted).

## Batch 28 — focus delegation, graph size, trace collection (3 exact, 1 parked)

- Exact: `DelegateFocus` (early return for the pending resize-event retry, then the `try` with an inline `ret`), `SetGraphSize` (display class for the captured `numCells`; the `_model.GraphSize` reads are re-read per use; the `PlotType` switch reads through a temporary without a copy), `Traces` getter and setter (the longest-axis captures; the `OrderBy` lambda closure aligned).
- Parked: `HideFromCalculationContext` setter. The body with the `cmd`/`doMethod`/`undoMethod` closures matches Mathcad except the bool comparison: Mathcad materializes it (`ceq; ldc.i4.0; ceq; brfalse.s`), while `if (CalcIsDisabled == value) return;` gives `bne.un.s` and the positive `!=` form gives `beq.s` (35–36 entries vs 38). Parked as a `[MirrorStub, MirrorBlocked]` setter; getter unchanged.
- Release IL: Quire.Controls.Plots PASS (4906 checked, 0 failures) (`.mirror-cache/release-il-fc77fa9e33b1/release-il.json`).
- Remaining PlotControl stub lines: 16.

## Batch 29 — labels list exact; two parked with evidence

- Exact: `BuildLabelsList` (null-conditional `?.ShowTitle == true` tests; the legend `Select` lambda). Its closure is emitted as `<BuildLabelsList>b__115_0` in Quire against Mathcad `b__114_0`; the gate passes it, but the ordinal is off by one and should be checked by the maintainer (layout ordering).
- Parked: `PlotControlLoaded`. Mathcad keeps the `expressionsHidden` bool on the evaluation stack across `InitializeResizeEventsAfterLoading`, `SelectAllTraces` and `ForceMc14GraphSize` (no local; consumed by `brfalse` in the tail). A C# bool local gives a stloc/ldloc pair (Quire 163 vs Mathcad 162 entries). Not expressible through a C# local.
- Parked: `InitializeResizeEventsAfterLoading`. Body matches except the closure ordinal: Quire `<InitializeResizeEventsAfterLoading>b__110_0`, Mathcad `b__109_0`. Quire declares `PlotGraphSize` and `IsResizing` after `SelectAllTraces`, while Mathcad declares them earlier, so this member is one later in the ordinal order. Needs the maintainer's layout ordering, not a body change.
- Release IL: Quire.Controls.Plots PASS (4908 checked, 0 failures) (`.mirror-cache/release-il-7be447764d80/release-il.json`).
- Remaining PlotControl stub lines: 16 (unmarked: GraphSizeChanged, OnLayoutUpdated, KeepGraphMinSize, CompareXmls; the rest parked).

## Batch 30 — graph minimum size parked

- Parked: `KeepGraphMinSize`. Mathcad materializes the whole polar and placeholder test as a value (`ldc.i4.1`/`ldc.i4.0` around the title and legend dup-null-conditional tests, then one `brfalse.s`), 94 entries against Quire's 90 with the test as a branch chain (first difference at the `bge.un` target, #5). The `?.ShowTitle == true` and `?? false` forms both gave the branch chain.
- Unmarked, not yet matched: `GraphSizeChanged`, `OnLayoutUpdated`, `CompareXmls`.
- Release IL: Quire.Controls.Plots PASS on the stub-only tree (4908 checked, 0 failures).
- Remaining PlotControl stub lines: 16 (3 unmarked, 13 parked).

## Batch 31 — graph size change and layout update exact; XML comparison parked

- Exact: `GraphSizeChanged` (the early return on a zero previous size; the `else if` on the change test, which holds the target computation; the `_plotSizeChanging` branch falls to the final `GraphSize` store), `OnLayoutUpdated` (positive `!_referenceSizeForPostUnfixate.IsEmpty` block; Mathcad branches to one shared return, so an early return there does not match).
- Parked: `CompareXmls`. The body matches up to the numeric tail. Mathcad keeps the first `CompareDouble` argument on the stack and stores the second in a local (`stloc.s 8`, `ldloc.s 8`); C# assignment-as-argument compiles to `dup`, and a declared local evaluates `ToDouble(node2)` before `ToDouble(node1)`. The missing-attribute check needed `continue` (the call follows the non-null branch).
- Release IL: Quire.Controls.Plots PASS (4910 checked, 0 failures) (`.mirror-cache/release-il-dc9ddf8e7293/release-il.json`) on the tree with this batch and the parked members.

## Batch 32 — InitializeResizeEventsAfterLoading exact; closure ordinal fixed

- Exact: `InitializeResizeEventsAfterLoading`. Its closure was `b__110_0` against Mathcad `b__109_0`: Roslyn counts the nested `NumberOfPointsAction` enum as a member, so it moved from the top of the class to just before `SwitchExpressionsVisibility`, where Mathcad's count places it. `PlotGraphSize` is back after `SelectAllTraces` (Mathcad order). Both size checks use the goto shape: each branch re-reads `PlotGraphSize` into the same local before the height test, as Release IL does.
- Ordinal rule (probed with the same compiler): fields (consts included), property symbols, methods and accessors, explicit constructors and nested types count in source order; a closure's ordinal is the count before its containing method.
- Release IL: Quire.Controls.Plots PASS (4912 checked, 0 failures) (`.mirror-cache/release-il-0f165c0e16cb/release-il.json`). `BuildLabelsList` now compiles to `b__114_0`, matching Mathcad, so its earlier off-by-one is gone.
- Parked members unchanged: PlotControlLoaded, KeepGraphMinSize, HideFromCalculationContext setter, CompareXmls, and the other parks listed in batches 28-31.

## Batch 33 — retry parked plot-control members (2026-12-02)

- Owner: Orca task `task_96aab6256b26`; branch `feature/codex-plots-ws`.
- Reverified exact: `GraphSizeChanged` and `OnLayoutUpdated` remain exact in the full project gate.
- Retried and kept parked: `KeepGraphMinSize` with the decompiled goto layout (88 entries versus Mathcad's 94; Mathcad uses `call` for `PlotTitle.ViewModel.ShowTitle` and materializes the polar title/legend condition); `HideFromCalculationContext` setter with the nested boolean equality and a stored bool (35/36 entries versus 38; Roslyn still branches directly); `CompareXmls` with `string.Format` and a null-first missing-attribute check (223 versus 224 entries; first difference is branch target 130 versus 131 at IL entry 24). `PlotControlLoaded` remains parked: a bool local still adds the stack store/load Mathcad omits.
- The remaining PlotControl parks in batches 14-24 were unchanged; the full gate retains their recorded stubs.
- Release IL: Quire.Controls.Plots PASS, 4912 checked, 0 failures (`.mirror-cache/release-il-78df71bbf0e5/release-il.json`).
