# Quire.Controls.EquationControl, worker A checkpoint

- Owner: lane 2 (Controls) worker A, task_3b5d3c580048.
- Branch: `feature/haiku-lane2a`, from `origin/main` cae3ffecd.
- Scope: Quire.Controls.EquationControl only. The five `*LayoutManager.FindClosestChild` methods are skipped (parked maxstack-only difference).

## Batch 1: VisualMathNode

- Members implemented exactly: `FontManager`, `ScreenBounds`, `ParentNode`, `Font`, `CoreElements`, `CoreElementsTopLine`, `OperandChanged` (static and instance), `ArrangeChild`, `MeasureOverride`, `ArrangeOverride`, `OnRender`, `PropertyChanged`, `MeasureOverideCompleted`, abstract `EffectiveBaselineY`, `EffectiveScriptBaselineY`, `GetNodeAtPoint`, and the `_fontManager` field.
- Parked: the `.ctor()`. The original stores `_alignmentPoint` before the base constructor call; C# always calls the base constructor first. Kept as a blocked stub with the original empty body.
- Release IL: PASS, 5098 checked, 0 failures (`.mirror-cache/` report in the scratchpad run `b3`). Baseline before the batch was 5070 exact.
- Remaining mismatches: none in this batch. Unfinished members in the project: 139.

## Batch 2: VisualPlaceholderNode

- Partial `Mirrored/Controls.Internal.VisualPlaceholderNode.cs`: fields `_char`, `_strokeBrush`, `_fillBrush`, `_placeholderRect`, `_placeholderBox`; static constructor (PlaceholderColorProperty registration); constructor; `PlaceHolderBoxSize`, `PlaceHolderSize`, `Geometry`, `TextBaselineY`, `EffectiveBaselineY`, `EffectiveScriptBaselineY`, `MeasureStaticLayout`, `CreateFormattedCharPlaceholder`, `BuildPlaceholderBox`, `UpdateText`, `OnRender`, `OnPlaceholderColorChanged`, `OnShowOperatorOnlyWhenActiveChanged`, `GetNodeAtPoint`, and `OnPlaceholderColorPropertyChanged`.
- Shape notes: object initializers compile to `dup`, so the original's two-statement form is used for the metadata and the binding; `BuildPlaceholderBox` is one expression (Roslyn's struct temp for `PlaceHolderSize.Width`).
- Release IL: PASS, 5115 checked, 0 failures. `PlaceholderColorProperty` stays a generated field stub (its initializer lives in the hand-written static constructor).

## Batch 3: VisualInputControlNode

- Partial `Mirrored/Controls.Internal.VisualInputControlNode.cs`: fields, `IsAdornerFocused`, `DataExchangeModel`, `MathChildren`, `HandleMouseDown`, `HandleOpenEditingMode`, `HandleGotFocusOrLostFocus`, `ArrangeStaticLayout`, `GetNodeAtPoint`, `NavigateInto`, `OnPreviewKeyDown`, `OnControlLostKeyboardFocusOrDataChanged`.
- Parked (generated bodies kept, no behaviour change from main): the constructor (its lambda is `<.ctor>b__3_0` in Mathcad, Quire's closure ordinal is not aligned, and reordering did not fix it) and `MeasureStaticLayout` (a local slot differs: Roslyn places the ink-box local in slot 1 where Mathcad uses slot 0).
- Release IL: PASS, 5127 checked, 0 failures. Unfinished in the project: 111.
- Remaining: VisualMathRegionNode (24 stubs) and the EquationControl placeholders.

## Remaining (not started)

- `VisualMathRegionNode` generated stubs.
- `EquationControl.cs` placeholders and `SpecTableControl` items (pre-existing non-exact members, not changed).
