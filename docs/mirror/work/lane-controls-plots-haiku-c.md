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

- PlotLegend `IPlotLegend.LegendWidth` setter; PlotGraphAxis `IPlotAxisView.LegendActualWidth` setter (explicit interface header must be unqualified, or Roslyn's closure name carries `global::`); PlotGraphAngularAxis `CollectElementsForTraversal` iterator (stub removed from the .g.cs). All three Release IL exact.

## Parks (re-verified this batch)

- PlotAxis3D `GetRelativeDistanceInWorld`: Mathcad keeps five unused local slots that Roslyn never emits; body otherwise identical.
- PlotAxis3D `CreateTickmarkModelVisual3D`: Mathcad keeps the new ModelVisual3D on the stack (dup) across construction; Roslyn emits a named local.
- EquationList `GetEquationListItem` and `HandleInsertItemToLegendCommand`: IL identical except the closure display-class ordinal (one short); cause not identified.

## Remaining mismatches

- Still open: PlotControl (most members), PlotModel (createPlot, GraphRegionXmlNode setter, cctor, ctor), PlotPresenter.HandleEquationAdded, PlotGraphAngularAxis.CollectElementsForTraversal, PlotGraphAxis / PlotLegend explicit setters, PlotViewModelBase setter and ctor, PlotModel3D members, PlotTrace and PlotViewModel static initializers, ContourPlotModel.GetHiddenAndVisibleCalculatables, EvaluativeEquationControl (existing parks to re-verify).
