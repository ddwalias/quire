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

## Batch 4: VisualMathRegionNode (non-closure members)

- Exact: `OnMouseMove` (if/else assignment shape), `OnInput` (if/else-if on the click count), `SetError(IEngineError, IVisualMathNode)`.
- Parked with `MirrorBlocked` (throw body as generated): `SetWarnings` (foreach local slot), `HandleLostFocus` (ICanBlockFocus branch layout), `FireCanInsertInputControl` (pattern local slot), `SetError(IEngineError, IList)` (branch layout), `RecursiveRemoveOfEditors` (enumeration local slots).
- Added usings: `System.Windows.Controls`, `System.Windows.Documents`, `Quire.Calculation.Core`, `Quire.EquationEditor`.
- Release IL: PASS, 5130 checked, 0 failures. Unfinished in the project: 108.
- Still open: closure members (`RefreshView`, `SetupCommands`, `HandleGotFocus`, `BuildAndExecPasteCmd`, `BuildAndExecCutCmd`, `RemoveWarnings`, `BackUpLabeledIdDictionary`, `IsLabeledIdDictionaryEqualToBackUp`), `AutomateKeypress` (string concat form), `FireCanSwitchToLineBreakOperator`, constructors and `.cctor` fields.

## Stopped here: remaining work and blockers

- Project state on `main` (29e53f856): Release IL gate PASS, 5127 exact, 111 unfinished.
- VisualMathRegionNode (24 stubs): constructors, `SetupCommands`, `RefreshView`, the focus handlers and `.cctor` DependencyProperty fields need closure ordinals (`<>c`, `<.ctor>b__N_k`) or static initialization that earlier workers recorded as blocked (see `lane-eqcontrol-visualMathRegion.md`). Not started in this batch.
- Blocker for ordinal work: `tools/worker-kit/anchors.py`, `layout.py`, `_ref.py` and `ildiff.py` look up the Mathcad reference in the main checkout's `.mirror-cache`, but `tools/reference/reference.py` run from a worktree writes into the worktree's own `.mirror-cache`. The lookup then fails ("no reference file"), so closure ordinals cannot be calibrated from this worktree without a maintainer fix.
- EquationControl placeholders (`Controls.EquationControl.cs`, 6 unmarked placeholders incl. `Clone`, `ToggleAlgorithmOption`, `InputControlOnEquationActivated`, `CollectSizes_ForTestsOnly`) and `ComboBoxRow.AllButFirstCell` remain as they were.

## Remaining (not started)

- `VisualMathRegionNode` generated stubs.
- `EquationControl.cs` placeholders and `SpecTableControl` items (pre-existing non-exact members, not changed).
