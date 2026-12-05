# Lane controls-plots-haiku-c (Quire.Controls.Plots)

- Owner: Orca task `task_17e47f30dbb3` (haiku worker).
- Branch: `feature/haiku-controls-plots-20261204`, worktree `haiku-controls-plots-20261204`.
- Baseline (`main`): `release_il.py --base main --project Quire.Controls.Plots` PASS, 4912 exact; 45 generated stubs, 17 unchanged-never-matched, 12 pairing misses.

## Batch 1 (in progress)

- VisualDataCollection: `Initialize`, `UpdateVisualPoints`, `LogicalDataChanged`, `CreateContourVisualData`, `GetEnumerator` (iterator), `SetContoursLineStyle`, `SetColorScheme`, `SetLineWeight`, `SetContoursLineColor`, explicit static constructor (type is not beforefieldinit in Mathcad). Release IL exact for all of them and for the constructor and its closures (after restoring the leading static fields before `CommandBindings`).
- TraceModel: `SetResult`, `AnalyzeResultData`; static initializers for `_effectsTickPattern` and `_angularRange` (placed in Mathcad order). Release IL exact for both and for the nested-closure ordinals. Field order was adjusted (`_isTypeDefault`, `_resultValid` before the events; `_lineStyle` and `_angularRange` before `LineStyle`) because the layout model counted nested types as ordinals, which Roslyn does not.
- EquationList: `ArrangeEquationsHorizontally` exact.
- PlotAxis3D: nothing landed.

## Batch 2

- PlotGraphAxis `IPlotAxisView.LegendActualWidth` setter (explicit interface header must be unqualified, or Roslyn's closure name carries `global::`) and PlotGraphAngularAxis `CollectElementsForTraversal` iterator (stub removed from the .g.cs). Both Release IL exact; gate verdict `exact`.
- PlotLegend `IPlotLegend.LegendWidth` setter: parked again (see below). Body is exact locally, but the closure is an instance lambda on PlotLegend named from the Quire interface namespace, so Mathcad's `<Ptc.Controls.Plots.Presenter.IPlotLegend.set_LegendWidth>b__30_0` has no matching name.

## Batch 3

- PlotControl `DeserializeMathFormat`, `InCustomInitialization`, `FirstChildItem`, `LastChildItem` and `CalculatableChildren` accessors: Release IL exact (namespace rename only), with `[DesignerSerializationVisibility(Hidden)]` on the two block properties.
- PlotViewModelBase `HideFromCalculationContext` setter: parked (see below).

## Batch 5

- ContourPlotModel `GetHiddenAndVisibleCalculatables` iterator: outer method and `MoveNext` state machine Release IL exact (namespace rename only; state machine `d__57` matches).

## Batch 6

- PlotModel3D `GetHiddenAndVisibleCalculatables` iterator: outer method and `MoveNext` Release IL exact (namespace rename only). Members were reordered with `layout.py` so the state machine ordinal `d__31` matches; the nested `PropertyNames` stub block moved into the hand-written partial.

## Batch 7

- PlotControlBase `ShouldSerializeProperty`: Release IL exact (the three excluded dependency properties, then `base.ShouldSerializeProperty`; the cast form does not compile against a protected member).

## Batch 8

- PlotControl `DeserializeLabeledIdFormat` accessors: get and set Release IL exact (the setter forwards to both equation collections, as in batch 3's `DeserializeMathFormat`).

## Batch 10

- PlotViewModel static constructor: Release IL exact. It was missing, so `ActivateCommand` and `ShowAxisExpressionsCommand` were null at runtime; now `ActivateCommand` uses an inline `InputGestureCollection` initializer (dup form) and `ShowAxisExpressionsCommand` comes from `RegionCommands`.

## Batch 11

- PlotModel static constructor (`_defaultViewPortDpi` = 96 x 96): exact. Placed after `GetDefaultTraceType` because the constructor counts toward the closure ordinal; `get_SortedTraces` and `GetDefaultTraceType` closures stay exact.

## Batch 12

- PlotModel parameterless constructor: exact as a `this(PlotType.XY, default DPI, three new PlotTitleModel)` chain. The five-argument constructor it chains to is now exact (batch 13).

## Batch 13

- PlotModel five-argument constructor: exact. Mathcad's stores of `_traces`, `_showAxisExpressions` and `_graphSize` happen before the base call; they are now field initializers in that declaration order. Roslyn emits field initializers before the base constructor call (checked on a sample type), so the earlier note that C# cannot produce this order was wrong.

## Batch 4

- PlotModel3D `AttachOrDetachLimitEditorEventHandlers`: method body and the `<AttachOrDetachLimitEditorEventHandlers>b__0` display-class lambda Release IL exact (namespace rename only; display class ordinal 40 matches).

## Parks (re-verified this batch)

- PlotViewModelBase `HideFromCalculationContext` setter: Mathcad materializes the inequality as `ceq, ldc.i4.0, ceq` before `brfalse`; every C# form (`!=`, `== false`, early return) emits `beq`/`bne.un`. Body otherwise matches.
- PlotViewModelBase `ModelPropertyChanged`: Release IL emits the `ComputeAreAxisExpresionsVisible` block before the `UpdateShowControlLevelErrorFrameForNestedError` block; if/else-if, negated-nested and early-return forms all emit the blocks in the reverse order. Not parked: the gate counts a stub over the original base-call placeholder as a body difference, so the placeholder stays as it was.
- ContourPlotControl `Width`/`Height` forwarders: no Mathcad member table in the cache to check against; left as they are and not verified.
- PlotAxis3D `GetRelativeDistanceInWorld`: Mathcad keeps five unused local slots that Roslyn never emits; body otherwise identical.
- PlotAxis3D `CreateTickmarkModelVisual3D`: Mathcad keeps the new ModelVisual3D on the stack (dup) across construction; Roslyn emits a named local.
- PlotLegend `IPlotLegend.LegendWidth` setter: the lambda `WpfUtils.ExecuteOnLoad(this, () => ...)` is a `PlotLegend` instance method (no display class), and its name contains the interface namespace. Mathcad names it `<Ptc.Controls.Plots.Presenter.IPlotLegend.set_LegendWidth>b__30_0`; the gate's lookup by the Quire name finds no counterpart. The name cannot match under namespace mapping. Shape and body are otherwise exact.
- PlotModel `GraphRegionXmlNode` setter: Mathcad keeps the `value` parameter copy and the traces and graph-size nodes in named locals (stloc/ldloc rather than `dup`), with the loop index in local 5. Roslyn Release folds the copy and the node locals, so about 40 instructions differ; no idiomatic body reproduced the locals layout.
- EquationList `GetEquationListItem` and `HandleInsertItemToLegendCommand`: IL identical except the closure display-class ordinal (one short); cause not identified.

## Remaining mismatches

- Still open: PlotControl (set_DeserializeLabeledIdFormat, set_HideFromCalculationContext, get_TraceModels, GraphMinWidth, event handlers, cctor-related), PlotModel (createPlot, cctor, ctor), PlotPresenter.HandleEquationAdded, PlotViewModelBase ctor, PlotModel3D members (ctor, Dispose), PlotTrace and PlotViewModel static initializers, EvaluativeEquationControl (existing parks to re-verify).

## Batch 5 (task_17e47f30dbb3, branch feature/haiku-controls-plots-20261204)

- Exact: `TraceModel` constructor (`_axes`, `_equations` and `_isTypeDefault = true` as field initializers, body in Mathcad order); `PlotModel3D` constructor (eleven field initializers in declaration order); `PlotGraphLinearAxis` constructor (`_savedLength = NaN`, base arguments from `AxisModelDefinitionCollection`, then `HandleOrientationChanged` and `AxisTitle`); `PlotViewModelBase<TModel>` constructor (two field initializers); `PlotViewModelBase<TModel>.ModelPropertyChanged` (a string `switch`, which Roslyn lays out as Mathcad's sequential `brtrue` tests).
- Finding: this SDK's Roslyn emits instance field initializers before the base constructor call, so Mathcad's initializer-before-base order is reproduced by initializers, not a compiler limit. The earlier "field initializer before base call" notes apply only to fields whose initializer is not a plain initializer.
- Re-verified park, cause now identified: `EvaluativeEquationControl` change handlers (`IsUserSetValueChanged`, `RealResultValueChanged`, `IsActiveChanged`, `ErrorChanged`, `FontSizeChanged`). Release drops a user local whose reads all sit in one basic block (`isinst; dup`), while Mathcad keeps `stloc.0`/`ldloc.0`. A local survives only across a branch (as in `DisplayNumberFormatChanged`), and these bodies have none. Scratch test of six source shapes reproduced this; stays parked.

## Batch 6 (task_17e47f30dbb3)

- Exact: `PlotViewModelBase<TModel>` static initializer (`ShowAxisExpressionsCommand = RegionCommands.ShowAxisExpressionsCommand`; the `.cctor` pairs and matches); `PlotTrace` static constructor (`_typeOfThis`, 22 dependency-property registrations and `_printerDpi`, `IsInPrintingProperty` in Mathcad order; Quire's enum names: `CalculatingStatus.Idle` is Mathcad's `NotComputing`). The existing `IsInPrintingPropertyChanged` is used. Release IL identical after namespace normalisation.
- Note: `tools/worker-kit/ildiff.py` cannot locate a generic type's header (`Type`1<(...) TModel>`) and falls back to another type's member; use the type's own dump for generic types.

## Batch 7 (task_17e47f30dbb3)

- Exact: `PlotViewModelBase<TModel>.HideFromCalculationContext` setter and its two display-class closures, and `PlotControl.HideFromCalculationContext` setter and its closures (earlier park "ceq, ldc.i4.0, ceq before brfalse" re-verified and resolved). The change test is a stored bool, `bool changed = CalcIsDisabled != value;`, followed by `if (changed)`: Roslyn drops the stored bool and emits `ceq; ldc.i4.0; ceq; brfalse`, and the early return becomes the epilogue jump Mathcad uses. `CompoundCommand cmd;` stays at method scope (declared before the test, assigned inside the block) so the display class is `DisplayClass36_0` (PlotViewModelBase) and the ordinal matches.
- Scratch experiments (not committed): `bool same = a != b; if (same) return;` and `bool keep = !same; if (keep)` both give the Mathcad `ceq; ldc.i4.0; ceq; brfalse` shape; `if (a == b) return;` and `== false` / `!= true` / `same != false` give `bne.un` or a plain `ceq; brfalse`.
- Tool note: `tools/worker-kit/ildiff.py` and `ildiff2` cannot pick out a generic type's members, and the name-only matcher can pair same-named methods of different types; `ilcmp.py` (scratch) compares every same-named method, so the gate remains the authority.

## Batch 8 (task_17e47f30dbb3, branch feature/haiku-controls-plots-20261204)

- Exact (scratch IL compare, Release): `PlotControl.PlotTitlePropertyChanged` (string switch on `ShowTitle`, `as` local with null guard); `PlotControl.ShowHidePseudoErrorFrame` (per-trace loop with early breaks); `PlotControl.PreserveGraphHeightAfterShowingBelowLegend` (61 entries; Mathcad keeps one inline `ret` per failed test, which is the `||` / early-return form, not the nested positive `&&` form).
- Parked, now with cause: `PlotControl.CompareXmls`. Body matches Mathcad instruction for instruction (221 entries) once the lambda display class number is normalised, but Quire emits `<>c__DisplayClass466_0` where Mathcad emits `465_0`. The ordinal is not a simple member index (ids 86/90 and 467 are off by one, 155 to 414 and 479 agree), so the cause is not identified. Stub restored with the reason; the body is kept in the scratchpad.
- Parked, unchanged: `PlotControl.ToggleAxisTitleVisibilityCanExecute` (Mathcad copies the `CanExecuteRoutedEventArgs` parameter into a local after the sender guard; C# does not emit that copy). `PlotControl.UpdateTraceNumOfPoints` (the Set case's shared false exit is merged by Roslyn).
- `EvaluativeEquationControl` change handlers: park reason updated to the identified cause (a user local whose reads all sit in one basic block is elided; Mathcad keeps `stloc`/`ldloc`).

## Remaining mismatches (after batch 8)

- PlotControl still parked: `CompareXmls` (ordinal 466 vs 465), `ToggleAxisTitleVisibilityCanExecute`, `UpdateTraceNumOfPoints`, `KeepGraphMinSize`, `GraphMinWidth`, `PropagateInitialTextFormat`, `HandleActiveEquationChanged` (+ closure), `GetMarkerEquation`, `TraceModels`, `PlotControlLoaded`.
- Not yet re-verified in this batch: PlotGraphAxis.GetMajorTickmaks, PlotPresenter.HandleEquationAdded, PlotModel createPlot and GraphRegionXmlNode setter, AxisModel.SetXmlNode, PlotAxis3D GetRelativeDistanceInWorld and CreateTickmarkModelVisual3D, EquationList GetEquationListItem and HandleInsertItemToLegendCommand, PlotLegend setter, generated const stubs for PropertyNames in Generated/Mirror, PlotTrace.CopiedImageRenderer Bitmap/ViewPortRect fields.

## Batch 9 (task_17e47f30dbb3, chained from batch 8)

- Exact: `PlotPresenter.HandleEquationAdded` (222 entries). Two shape changes from the parked form: the locals `index2` then `num` are declared in that order (Mathcad's slot 1 is `index2`), and the trace-count test is a single-use bool (`bool isLastEquation = ...; if (isLastEquation)`), which Roslyn emits as `ceq; brfalse` with no local.
- Re-verified park, cause now stated: `PlotGraphAxis.GetMajorTickmaks`. Plain source gives 87 entries against Mathcad's 93: Mathcad materialises the whole nested label test as a bool with four merge points (`br.s; ldc.i4.0/1; br.s; brtrue.s`) before one `brtrue.s`; no source form tried reproduces that merge, so it stays parked.
- Re-verified park, cause now stated: `PlotAxis3D.CreateTickmarkModelVisual3D`. Mathcad creates the `ModelVisual3D` first and keeps it on the stack until a final `dup`; C# keeps a new object on the stack only as a call argument, and the object-initializer form dups before the content is built, so it stays parked.
- Re-verified park, cause now stated: `PlotControl.get_TraceModels`. Mathcad stores the OrderBy result in local 0 and reloads it in the same block (`stloc.0; ldloc.0; ret`); Roslyn drops a local written and read in one block. The only variant that keeps the local (assigning it before the branch) reads `_model` first, which changes the first instructions, so it stays parked.

## Batch 10 (task_17e47f30dbb3, chained from batch 9)

- No code change landed in this batch; every attempted body was reverted to its stub.
- Re-verified park, new shape tried: `PlotModel.createPlot`. Plain source gives 128 entries against Mathcad's 130; the first difference is at entry 6, where Mathcad keeps `stloc.1` before the null test on `xmlNode` and Roslyn emits `dup; stloc.1` (the store is immediately reloaded for the null test). No source form keeps the store, so it stays parked.
- Re-verified park, same cause: `AxisModel.SetXmlNode` (first null-checked local, the same stloc/ldloc adjacency). Not re-run with a body in this batch.
- Re-verified park, cause restated: `EvaluativeEquationControl` change handlers. The local is read in one block (`DevAssert(local != null)` followed by a member access), so Roslyn drops it to `dup`. Keeping it needs a branch that Mathcad's IL does not have.
- Re-verified park, cause restated: `PlotControl.UpdateTraceNumOfPoints`. Mathcad materialises each failed test with its own `ldc.i4.0`; Roslyn merges them into one shared false exit. No new source shape was tried in this batch.
- Ordinal analysis (not resolved): `EquationList` closure ordinals. Methods, lambda ordinals (ArrangeEquationsHorizontally 87, SetMinMaxWidth 88, get_Equations 36, OnIsKeyboardFocusWithinChanged 73) and the source member order around the parked methods all match Mathcad. Between SetMinMaxWidth(double,double) (88) and GetEquationListItem (96), Mathcad's ordinal advances by eight over six methods; the Quire source order advances by seven. The extra slot is not located yet.

## Batch 11 (task_17e47f30dbb3): shape work for the parks, close-out evidence

Each row lists the distinct measured shapes (Release build, IL compare against the Mathcad cache) and the first difference of each shape.

- Exact: `PlotAxis3D.CreateTickmarkModelVisual3D`. The earlier park (dup on the stack) was wrong: a separate `MaterialGroup` local, then `GeometryModel3D`, then `modelVisual3D.Content` gives 17/17 entries. The inline `MaterialGroup` initializer evaluates the mesh first (first difference at entry 1).
- Parked, not exact in the gate: `PlotLegend.IPlotLegend.LegendWidth` setter. The body matches Mathcad (22 entries) and its lambda (10 entries), but the gate compares the `ldftn` operand, which names the closure `<Quire.Controls.Plots.Presenter.IPlotLegend.set_LegendWidth>b__30_0` where Mathcad has `<Ptc.Controls.Plots.Presenter.IPlotLegend...>`; the gate fails on that name, so the setter stays a stub.
- `PlotModel.createPlot`, 3 shapes: `XmlNode` then `if (x == null) throw` (first difference entry 6: Mathcad `stloc.1`, Roslyn `dup`); `is null` (same); `?? throw` (same).
- `PlotGraphAxis.GetMajorTickmaks`, 3 shapes: plain (entry 2: Mathcad merges the label test into a materialised bool, Roslyn emits `brfalse` to a single exit); bool local for the label test (entry 2: label test evaluated before the null check); nested ifs (entry 2: same merge missing).
- `AxisModel.SetXmlNode`, 3 shapes: plain (entry 1: Mathcad copies `value` into local 0, Roslyn does not); parameter copy `node = value` (entry 9: local slot 17 against 16, Mathcad has one more XmlNode local before the switch temporary); inlined domain xpath (entry 9: string switch temporary slot 17 against 15).
- `PlotAxis3D.GetRelativeDistanceInWorld`, 3 shapes: plain (entry 9: Mathcad `stloc.s 4`, Roslyn `stloc.0`: unused temporary slots); fully inlined (entry 0: Mathcad evaluates `screenDist` first); partly inlined (entry 4: local slot order).
- `PlotControl.get_TraceModels`, 3 shapes: plain (entry 2: branch layout, 17 against 19 entries); `_model` read before the branch (entry 1: Mathcad tests the axes first); ternary (entry 2: branch layout, 19/19 entries).
- `PlotControl.GetMarkerEquation`, 3 shapes: plain (entry 25: Mathcad `stloc.1`, Roslyn `dup`); ternary cast with an object local (entry 10: Mathcad `isinst`, Roslyn `stloc.0`); object temporary with `as` (entry 25: same as plain).
- `PlotControl.ToggleAxisTitleVisibilityCanExecute`, 4 shapes: pattern guard (entry 4: Mathcad early return to a shared `ret`); ternary bool (entry 4: same); parameter copy `args = e` (entry 4: same); `as` local guard (entry 4: same).
- `PlotControl.KeepGraphMinSize`, 3 shapes: combined polar condition with `else` (entry 5: outer width test exit targets the shared height block); bool locals (entry 5: same); nested else (entry 5: same). The callvirt difference the park names is after entry 5 and not reached.
- `PlotControl.PlotControlLoaded`, 3 shapes: plain bool local (entry 29: branch target, 160 against 159 entries); bool with operands reordered (entry 1: getter order changes, not a valid source); ternary (entry 29: same as plain).
- `PlotModel.GraphRegionXmlNode` setter, 3 shapes: plain (entry 0: Mathcad copies `value` first); parameter copy (entry 8: Mathcad `stloc.2`, Roslyn `dup`, 83 against 81 entries); graph-size cast removed (entry 8: same).
- `EquationList.GetEquationListItem`, 3 shapes: plain (normalised DisplayClass 95 to 96: EQUAL, so the ordinal is the only difference); block-bodied lambda (entry 0: ordinal); `Where(...).First()` (entry 10: different call, and ordinal). Ordinal cause still not identified: Mathcad uses eight ordinals across the six members between `SetMinMaxWidth(double,double)` and this method, Quire seven.
- `EquationList.HandleInsertItemToLegendCommand`, 3 shapes: cast lambda, `new Action` lambda, `DispatcherObject` cast: each EQUAL after normalising DisplayClass 107 to 108; ordinal cause as above.
- Already measured earlier (three or more shapes each, recorded in batches 5 to 10): EvaluativeEquationControl handlers, `UpdateTraceNumOfPoints`, `CompareXmls`, `HandleActiveEquationChanged`, `GraphMinWidth`, `PropagateInitialTextFormat`.
- `PlotLegend.IPlotLegend.LegendWidth` setter, 3 shapes: plain (body EQUAL, 22 entries, and lambda EQUAL, 10 entries; the gate fails only on the `ldftn` closure name, which is Quire-namespaced where Mathcad has `Ptc`, so this is a gate name-mapping limit, not an IL difference); `_pendingLegendWidth.HasValue` read directly (entry 5: Mathcad `ldfld`, Roslyn `ldflda`); `value != 0.0` positive form (entry 2: Mathcad `bne.un.s`, Roslyn `beq.s`).
- Tool note: `ilcmp.py` cannot pair explicit interface members (`IPlotLegend.*`) even when they match; use `bodycmp.py` (literal header, Ptc/Quire normalised) for those.
