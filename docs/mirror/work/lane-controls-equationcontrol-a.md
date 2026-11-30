# Quire.Controls.EquationControl, worker A checkpoint

- Owner: lane 2 (Controls) worker A, task_3b5d3c580048.
- Branch: `feature/haiku-lane2a`, from `origin/main` cae3ffecd.
- Scope: Quire.Controls.EquationControl only. The five `*LayoutManager.FindClosestChild` methods are skipped (parked maxstack-only difference).

## Batch 1: VisualMathNode

- Members implemented exactly: `FontManager`, `ScreenBounds`, `ParentNode`, `Font`, `CoreElements`, `CoreElementsTopLine`, `OperandChanged` (static and instance), `ArrangeChild`, `MeasureOverride`, `ArrangeOverride`, `OnRender`, `PropertyChanged`, `MeasureOverideCompleted`, abstract `EffectiveBaselineY`, `EffectiveScriptBaselineY`, `GetNodeAtPoint`, and the `_fontManager` field.
- Parked: the `.ctor()`. The original stores `_alignmentPoint` before the base constructor call; C# always calls the base constructor first. Kept as a blocked stub with the original empty body.
- Release IL: PASS, 5098 checked, 0 failures (`.mirror-cache/` report in the scratchpad run `b3`). Baseline before the batch was 5070 exact.
- Remaining mismatches: none in this batch. Unfinished members in the project: 139.

## Remaining (not started)

- `VisualPlaceholderNode`, `VisualInputControlNode`, `VisualMathRegionNode` generated stubs.
- `EquationControl.cs` placeholders and `SpecTableControl` items (pre-existing non-exact members, not changed).
