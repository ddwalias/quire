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

## Batch 5: VisualMathRegionNode closure members (layout applied)

- Ran `layout.py` (dry first) on the partial: members are in Mathcad order; the static fields moved into the partial; constructors are blocked placeholders (`MirrorStub` + `MirrorBlocked`, non-throwing body).
- Exact now: `RefreshView`, `SetupCommands`, `BuildAndExecPasteCmd` (the `using` lambda stores its result in a `bool` before the block), `BuildAndExecCutCmd`, `RemoveWarnings`, `BackUpLabeledIdDictionary`, `IsLabeledIdDictionaryEqualToBackUp`, `HandleGotFocus` (early return on `IsLogicalFocusWithin`).
- Release IL: PASS, 5157 checked, 0 failures. Unfinished: 100.
- Still open: `AutomateKeypress`, `FireCanSwitchToLineBreakOperator`, the `.cctor` (static DependencyProperty initialization), the two constructors (placeholders), the five parked members, and the EquationControl placeholders.

## Batch 6: parked members re-diffed with the fixed ildiff.py

- Exact now: `SetWarnings` and `FireCanInsertInputControl` (the message string and the `ref` argument are scoped in their own blocks to match the original local slots).
- Parked again (throw body, `MirrorBlocked`): `HandleLostFocus` (brtrue sense at #19), `SetError(IEngineError, IList)` (brfalse sense at #81), `RecursiveRemoveOfEditors` (pattern temporary and enumeration locals; the original stores `IVisualMathNodeWithMathChildren` in slot 0 and `mathChildren` as an array).
- Release IL: PASS, 5159 checked, 0 failures. Unfinished: 98.
- Still open: `AutomateKeypress` (string concat shape), `FireCanSwitchToLineBreakOperator` (interface namespace), `.cctor` (static DependencyProperty initialization), the two constructors (placeholders), the three parked members above, and the EquationControl placeholders.

## Batch 7: FireCanSwitchToLineBreakOperator

- Exact now. `IButtonCommandParameter` resolves through the `Quire.DevComponents.WpfRibbon` using (added to the partial).
- Release IL: PASS, 5160 checked, 0 failures. Unfinished: 97.
- Still open: `AutomateKeypress` (the original keeps a `List<string>` on the evaluation stack across the whole method; no natural C# form found yet), `.cctor`, the two constructors (placeholders), the three parked members, and the EquationControl placeholders.

## Batch 8: VisualMathRegionNode static constructor

- Exact now. Hand-written `static VisualMathRegionNode()` in the partial: `TypeOfThis`, the `EquationRoot` and `Location` registrations (object initializers for the metadata), `RootPaddingProperty` as `AddOwner`, and the `ProhibitMouseClick` / `WarningDisplayFilter` overrides with the static handlers.
- Release IL: PASS, 5161 checked, 5161 exact, 0 failures. Unfinished: 97.
- Still open: `AutomateKeypress`, the two constructors (placeholders), the three parked members, and the EquationControl placeholders.

## Batch 23: RubberBandHighlighter

- Exact: `GetChildRect` (idiomatic `new Rect` with inline `child.RenderSize`/`DesiredSize`; `Rect val = Rect.Empty` before the branch, as Mathcad calls `get_Empty` there).
- Parked again (no exact form): `get_IsParentVisibilitySensitive` and `get_ResizableParentNode` were re-tried in the idiomatic decompiled form. Evidence: the `ble.s` vs `ble` encoding (Mathcad's long form at the first early exit) and the second pattern temp slot (stloc.0 in Mathcad, stloc.2 in Roslyn).
- Parked again: `AreLinesRectanglesNotIntersect_DEBUG` (Mathcad materializes the second `ContainsStepRange` test as a bool with `ldc.i4.1; brtrue`), `OnRender` (Mathcad emits a three-target switch for the two-case CornerStyle switch; Roslyn emits an if chain).
- Release IL: PASS, 5185 checked, 5185 exact, 0 failures. Unfinished: 80.

## Batch 24: Fence and VisualLinearUnaryNode parks with corrected evidence

- `Fence.CalculateGlyphGap(ExtendedFont)` (protected Point): the body matches Mathcad except one `ldstr`. Mathcad names `Ptc.Controls.Core` in the font pack URI; Quire's resource is in `Quire.Controls.Core`, and a URI that names another assembly is compared as written, so the literal cannot match without pointing Quire at an assembly it does not load. Kept parked with `throw`. Decision needed: `VerticalFence` calls this overload (`CalculateGlyphGap(Font).Y`), so it throws `NotImplemented` at runtime on main.
- `VisualLinearUnaryNode.GetNodeAtPoint`: shape matches through the symbol test and the `Point`. The `SymbolBounds` Rect local is numbered after `generalTransform` in Roslyn (block-scoped locals follow the method-level ones), while Mathcad numbers it between the `Point` and `generalTransform`. Parked with that reason.
- Earlier evidence for the `Fence` park (the second ink box reusing a Rect local) was wrong: the real blocker is the URI literal.
- Gate: PASS on the earlier batch; this batch changes park-reason text only.

## Batch 25: measure and switch members retried; parks with gate evidence

- `VisualNthRootOperatorNode.MeasureStaticLayout` and `VisualDerivativeOperatorNodeBase.MeasureStaticLayout`: decompiled bodies gated; both fail at the first local store (Mathcad's array local is slot 3 with slots 0-2 assigned later; Roslyn gives the array slot 0). Parked again with that reason. The earlier NthRoot reason (`foreach` with no element local) was not what the gate showed.
- `VisualOutfixNodeEditor.UpdateParens` and `VisualScoper.OnScoperModeChanged`: two-case (plus default) switches. Mathcad emits a switch opcode; Roslyn emits an if chain for two cases (same as `OnRender`). Not gated; the `UpdateParens` reason was corrected from an unverified local-order claim to the switch.
- Not attempted this batch: `VisualMultiLineAligningBinaryOperatorNode.GetSymbolRectangle`, `VisualComboBoxControlNode.OnPreviewKeyDown`, `ComboBoxTableModel.GetColumnCells`, `VisualDerivativeOperatorNodeBase.ModifyChildMathFormat` (no Quire pair; investigate the base signature first). Their existing parks name specific compiler differences.
- Gate: FAIL for the two gated bodies before revert; after revert the working tree is reason-only text. Unfinished: 80.

## Batch 22: AllButFirstCell retry (parked again)

- Original IL after the `DevAssert(CellCount > 0)` guard: `ldarg.0; ldfld _cells; ldc.i4.1; Skip<CellData>; stloc.0; ldloc.0; ret`.
- Shape 1 (local declared, assigned in one statement, then returned): Quire `ret`, Mathcad `stloc.0` at #15 (gate 1).
- Shape 2 (same statements inside a nested block after the guard): same difference at #15 (gate 2).
- Shape 3 (`return allButFirst = _cells.Skip(1);`): same difference at #15 (gate 3). Roslyn never emits the store-then-load pair for a return.
- Still parked as an unmarked placeholder. Release IL: 5184 exact, 81 unfinished, 0 failures.

## Batch 21: PlaceholderColorProperty field and VisualBinaryOperatorNodeEditor

- `PlaceholderColorProperty` is declared in the hand-written partial and its generated field stub is removed. Fields are not counted by the gate, so this changes no count.
- `VisualBinaryOperatorNodeEditor`: the `.cctor` (metadata with `AffectsRender` and a `PropertyChangedCallback +=`), `OperatorSelected` get/set, `OnOperatorSelectedPropertyChanged`, and `OnOperatorSelectedChanged` (the element's `Visibility` as `selected ? Hidden : Visible`, then each highlighter's `Visibility` as `selected ? Visible : Hidden`). The earlier `MirrorBlocked` reasons (`dup` on the receiver, the ternary) did not apply to the natural forms.
- Release IL: PASS, 5184 checked, 5184 exact, 0 failures. Unfinished: 81.

## Batch 20: VisualMathRegionNode.AutomateKeypress

- Exact now. The `List<string>` the original keeps on the evaluation stack is a named `operators` local created from the four named strings, and the stack-residency parking reason was the same mistake as for `Clone`: the named form matches. The `string.Concat(string, char)` calls resolve to `Concat(object, object)`, which is the IL's boxed-char overload.
- Release IL: PASS, 5179 checked, 5179 exact, 0 failures. Unfinished: 85.
- Still open: `AllButFirstCell` (a named local returned directly is removed by Roslyn in Release; the expression form changes the return sequence; parked), and the `PlaceholderColorProperty` generated field stub.

## Batch 19: EquationControl.Clone

- Exact with a named `isInPasting` local declared right after `isInPrinting`, and the `isInPasting | isInPrinting` check in the natural place. The original's evaluation-stack residency of `GetIsInPasting(this)` (the earlier parking reason) does not block the gate; the named-local form passes. The one-shape-before attempt, with `GetIsInPasting` in the final condition, differed at IL #2 and was not kept.
- Release IL: PASS, 5178 checked, 5178 exact, 0 failures. Unfinished: 86.

## Batch 18: VisualMathRegionNode (GestureManager, DelegateFunction1) constructor

- Exact now. The two fields the original stores first, `_isSymbolicEvalKeywordsShown` and `_previouseKeys`, are declared with initializers (`true` and `string.Empty`), and the constructor body follows the original order: the text-element and IME calls, the gesture managers and bindings, `SetupCommands`, `Focusable`, `FocusVisualStyle`, the visual factory, the error-display delegate, `Loaded`, and the event handlers. The earlier parking reason (stores before the base call) was wrong for this constructor; the gate passes with the initializer form.
- Release IL: PASS, 5175 checked, 5175 exact, 0 failures. Unfinished: 87.

## Batch 17: EquationControl.ConvertAnyFormattedMatrixToDisplayMatrix

- Exact now. One `matrix` local serves both the direct matrix and the united value's matrix, so the original's second matrix local reuses slot 0. The united-value branch is a nested `if`: `matrix = unitedValue.Value as IMatrixResultNode;` as its own statement, then `if (matrix != null && !IsUnitedMatrixUniform(unitedValue))`. An assignment inside the condition compiled to `dup` and did not match.
- Release IL: PASS, 5174 checked, 5174 exact, 0 failures. Unfinished: 88.

## Batch 16: EquationControl layout and ComponentCookieMultiThreaded

- layout.py (fixed upstream) ran on Controls.EquationControl.cs and reordered the partial into Mathcad order. Alone it moved the `.ctor` closure from `b__152` to `b__151`.
- With the layout applied, `ComponentCookieMultiThreaded { get; }` is exact: the auto-property is right once the layout has put it in Mathcad order.
- The constructor then failed at the first field store: Mathcad stores `_isSymbolicEvalKeywordsShown = true` before the `RequestRemove` delegate cache. Moving the field declaration above `RequestRemove` fixed it.
- Release IL: PASS, 5171 checked, 5171 exact, 0 failures. Unfinished: 89.

## Batch 15: VisualMathRegionNode.RecursiveRemoveOfEditors

- Exact now, first attempt with the natural form: a `foreach (Adorner adorner in adorners)` over the adorners array with the `VisualAdorner` removal test, a `foreach (object child in visual.Children)` recursion, and an `IVisualMathNodeWithMathChildren` pattern over `foreach (object mathChild in withChildren.MathChildren)`.
- Release IL: PASS, 5170 checked, 5170 exact, 0 failures. Unfinished: 90.

## Batch 14: EquationControl.CollectSizes_ForTestsOnly

- Exact now. The original assigns `size.Height = size.Height - (...)` rather than a compound `-=`, which Roslyn emits with `dup`; the explicit form matches. The `DoubleComparer.DefaultDoubleComparer` checks and the `OfType` loop with the recursive call and the first-error-wins `result` match.
- Release IL: PASS, 5169 checked, 5169 exact, 0 failures. Unfinished: 91.
- Parked after trying: `ConvertAnyFormattedMatrixToDisplayMatrix` (three shapes tried; the if-chain differs only in the local slot of `matrixValue`, which the original reuses from the first `as` local; a switch moves the closure allocation; a mixed shape puts the closure in the wrong slot). `Clone` (the original keeps `GetIsInPasting(this)` on the evaluation stack across the body, the same residency as `AutomateKeypress`).

## Batch 13: EquationControl.InputControlOnEquationActivated

- Exact now, first attempt. `InputControlTypes? inputControlType = param as InputControlTypes?`, then the `!_view.IsVisible && param != null` assertion, then a `switch` on `GetValueOrDefault()`: the `ComboBoxControl` case builds the self-removing `handlePostActivated` closure, and the other six types share the `MoveLeft` and `FireInsertOperator("DEFINITION")` block.
- Release IL: PASS, 5168 checked, 5168 exact, 0 failures. Unfinished: 92.

## Batch 12: VisualMathRegionNode parameterless constructor

- Exact now: `internal VisualMathRegionNode() : this(new GestureManager(), EngineErrorMessages.GetDisplayMessage) { }`. The method-group delegate cache (`<>O`) matches the original's cached-delegate shape.
- Still parked: the `(GestureManager, DelegateFunction1)` constructor. The original stores `_isSymbolicEvalKeywordsShown` and `_previouseKeys` before the base `VisualMathNode` constructor call; C# always calls the base constructor first, so the reason text now says that.
- Release IL: PASS, 5165 checked, 5165 exact, 0 failures. Unfinished: 93.

## Batch 11: VisualMathRegionNode.SetError(IEngineError, IList)

- Exact now, first attempt. The body is the early `RemoveError` return, the `elements` list filled in a `foreach` with an `as UIElement` and `AssertNotNull`, then the `ErrorHighlighter` initializer, `message` with the `GetErrorDisplayText` and `ScriptingError` overrides, and the `ErrorMessage` early return.
- Release IL: PASS, 5164 checked, 5164 exact, 0 failures. Unfinished: 94.

## Batch 10: VisualMathRegionNode.HandleLostFocus

- Exact now. The condition is `if (!IsLogicalFocusWithin) { if (e.Handled && AssertNotNull(...).Passed) { _ = BlockFocus; return; } return; }`, then `if (canBlockFocus != null && IsAdornerFocused) return;`, then `if (!IsKeyboardFocusWithin && !Activating) { ... }`. The two returns in the first block keep Release IL's two `ret`s; the `!a && !b` form gives the shared-exit branch layout.
- Release IL: PASS, 5163 checked, 5163 exact, 0 failures. Unfinished: 95.

## Batch 9: EquationControl.ToggleAlgorithmOption

- Exact now: `if (!IsAlgorithmSupportOptions()) { DevAssert(false); return; }`, then a `string` switch with `multiStart` and `optimize` cases, then `FireAlgorithmChanged()`.
- Release IL: PASS, 5162 checked, 5162 exact, 0 failures. Unfinished: 96.
- Not landed: `public int ComponentCookieMultiThreaded { get; }` (auto-property) matches its own body but shifts the EquationControl closure ordinals by +1 (`<.ctor>b__152_0` became `b__153_0`, and `Activate`, `FireRequestEvaluation`, `SymbolicEvalKeywordsStateUndoRedoSupport`, `get_Warnings` moved the same way), which fails 15 members. The member stays a placeholder until the ordinal cause is understood.

## Stopped here: remaining work and blockers

- Project state on `main` (29e53f856): Release IL gate PASS, 5127 exact, 111 unfinished.
- VisualMathRegionNode (24 stubs): constructors, `SetupCommands`, `RefreshView`, the focus handlers and `.cctor` DependencyProperty fields need closure ordinals (`<>c`, `<.ctor>b__N_k`) or static initialization that earlier workers recorded as blocked (see `lane-eqcontrol-visualMathRegion.md`). Not started in this batch.
- Reference lookup from worktrees is fixed on main (`_ref.py`). The remaining ordinal blocker: `tools/worker-kit/layout.py` asserts on `IVisualMathRegionNode.Focus` (explicit interface implementation at partial line ~1050; the tsv names it `Ptc.EquationEditor.View.IVisualMathRegionNode.Focus`), so the partial cannot be reordered by the tool. `ildiff.py` also picks a same-named private method from another type (`VisualInputScriptableControlNodeBase.HandleLostFocus`), so diffs for same-named members need a manual check.
- EquationControl placeholders (`Controls.EquationControl.cs`, 6 unmarked placeholders incl. `Clone`, `ToggleAlgorithmOption`, `InputControlOnEquationActivated`, `CollectSizes_ForTestsOnly`) and `ComboBoxRow.AllButFirstCell` remain as they were.

## Remaining (not started)

- `VisualMathRegionNode` generated stubs.
- `EquationControl.cs` placeholders and `SpecTableControl` items (pre-existing non-exact members, not changed).

## Batch 26: AllButFirstCell retried with four more shapes (parked), PlaceholderColorProperty checked

- `PlaceholderColorProperty`: already a hand-written field in `Mirrored/Controls.Internal.VisualPlaceholderNode.cs` with no generated stub (batch 21). Nothing to change.
- `ComboBoxRow.AllButFirstCell` (original: guard, then `_cells.Skip(1)` through `stloc.0; ldloc.0; ret`). Gate each, all FAIL:
  - Shape 4 (named local assigned, unrelated `CellCount` read, then returned): extra `get_CellCount` call at #6, and the store/load pair is still dropped.
  - Shape 5 (local null-checked, then returned): extra `brtrue.s`; Mathcad has no branch after the guard.
  - Shape 6 (ternary `CellCount > 1 ? Skip(1) : Empty` assigned to the local): extra `get_CellCount` and branch at #5.
  - Shape 7 (`for` loop building a `List<ICellData>`): different IL from #5.
- Earlier shapes (batch 22): named local returned directly, nested block, `return x = ...`. All still drop the pair.
- Parked with `[MirrorBlocked]` (reason names all seven shapes).
- Release IL: PASS, 5185 checked, 5185 exact, 0 failures. Unfinished: 80 (55 generated stub, 25 unchanged and never matched, 7 no Quire pair).
- Remaining open groups for the next pass: the 25 unchanged-unmatched members (EquationControl overrides, SpecTableControl constructors and EndInit, EquationControlChildCalculatable), and the 55 generated stubs (EditableComboBoxVisualTable, VisualMatrixNode, RubberBandHighlighter, the three InputControlEngine* classes, the layout managers' FindClosestChild, HorizontalFence, MatrixResizeAdorner). `Fence.CalculateGlyphGap` remains parked for its URI literal.
- `tools/worker-kit/openstubs.py` reads `Generated/Mirror/*.g.cs`, which this project does not have, so it lists only `ComboBoxRow`. Use the gate's `unfinished` count and skipped list instead.

## Batch 27: unmatched members (25 to 3)

- Exact now (Release IL PASS): EquationControl `OnTemplateChanged`, `OnContextMenuClosing`, `OnGotFocus`, `OnGotKeyboardFocus` (guard-return form `if (e.NewFocus != this) return;`), `OnTextInput`, `EndInit`, `MeasureOverride`, `ShouldSerializeContent`, `ShouldSerializeProperty`; SpecTableControl `OnPreviewGotKeyboardFocus`, the three chaining constructors, `EndInit`, `OnLostKeyboardFocus`; the nested `EquationControlChildCalculatable` constructor and the six `Set*` overrides.
- Still unmatched, left as they were on main (a changed body that does not match fails the gate, so they stay as the main forwarders or empty body):
  - `OnKeyDown`: Mathcad keeps `ldc.i4 155; pop` (a discarded constant); Roslyn Release drops it.
  - `OnContextMenuOpening`: Mathcad's string switch has its case blocks in a different IL order (its `numol` compare sits after `minimize`; `SetContextMenu` sections are reordered); the goto-label form still differs.
  - `SpecTableControl(ISpecTableModel)`: Mathcad runs the field initializers (`Map`, `OnGotFocusEvent`, the `PropertyChanged` handler) before the `ContentControl` constructor call, which C# initializers cannot express.
- Release IL: PASS, 5207 checked, 5207 exact, 0 failures. Unfinished: 58 (55 generated stubs, 3 unmatched as above).

## Batch 28: re-attempts (partial)

- `SpecTableControl(ISpecTableModel)`: exact now. The field initializers sit on the fields in the original order (`Map`, `OnGotFocusEvent`, `RequestRemove`, `PropertyChanged`), so Roslyn emits them before the base call as Mathcad does; the constructor body is the original body.
- `EquationControl.OnKeyDown`: not matched. Mathcad emits `ldc.i4 155; pop` for a discarded constant, and Roslyn Release drops discarded constants, including `_ = (Key)155`. Left as main's forwarder.
- `EquationControl.OnContextMenuOpening`: the switch sections now follow Mathcad's order (odesolve, numol, find/minerr, maximize/minimize, genfit, polyroots). The remaining difference is the branch form of each `hasValue` break (Mathcad keeps `brtrue; br`, Roslyn threads to one `brfalse`), which leaves the method four instructions short. Left as main's forwarder.
- Layout-manager `FindClosestChild` (Conjugate, Derivative, Integral, NthRoot, Vectorization): the only difference on Conjugate is `.maxstack` (Mathcad 3, IL needs 2). Park reason corrected; no source form can change the declared depth.
- Not re-attempted this batch: the other MirrorBlocked stubs. Their recorded reasons are branch-width and branch-polarity shapes of the same kind as above.

## Batch 29: MirrorBlocked re-attempts (branch-width and polarity parks re-checked)

- Owner: child worktree of main, branch `feature/haiku-eqcontrol-3`.
- Exact now (Release IL gate PASS, 5216 checked): `HorizontalFence.MeasureOverride` (the ternary `!_geometry.IsEmpty() ? Bounds.Height : 0.0` keeps Mathcad's polarity; the reverse-coordinates arm stores per arm with an if/else), `EditableComboBoxVisualTable.DeleteChildFrameworkElementAtRowColumn`, `MoveFocusedElementAndUpdateSelectedRowAfterRowsDeleted` (assignment ternary, no locals), `HandleColumnsDeleted` (the column direction is `FocusNavigationDirection.Previous/Next` enum ternary; `flag ? 1 : 0` compiled to `cgt.un`), `OnArrowKeyPressWhileThereAreSelectedCellsActivateFirstCellSelected`.
- Re-parked with the re-verified reason: `HorizontalFence.OnRender` (local numbering: Mathcad numbers the first block's locals before the method-level `loc`; Roslyn numbers method-level locals first), `EditableComboBoxVisualTable.HandleInsertColumn` (the `||` chain's last operand is `!IsNotEmpty()`; Mathcad keeps the Right arm as the fall-through; every Roslyn form tried emits brfalse to Right).
- Unfinished in the project: 50 generated stubs.

## Batch 30: branch-width and polarity parks retried

- Exact now: `SpecTableControl.GetISearchableEnumerator` (`from == null ? 0 : FindIndex(...)`; the `!=` form put the zero arm on the fall-through), `PythonDetector.GetPythonInstallationPath` (the registry-key guard as a nested `if`, not `continue`, so the using-block exit matches), `InputScriptableControlModelWithInputs.EngineResultForSerialization` (object initializer with indexers; the empty-initializer reason was wrong), `InputScriptableControlModelWithInputs.RunScriptInternal` (the `out` locals are declared in Mathcad's slot order: `exception` before `scriptControlObject`), `MatrixResizeAdorner.CalculateThresholds` (the text-node check is an early return, so the trailing `ret` is not shared).
- Re-parked with evidence: `ComboBoxTableModel.GetColumnCells` (Mathcad stores the Select result and returns it; Roslyn drops that store-load pair, the same as `AllButFirstCell`; the old branch-width reason was not the cause), `MatrixResizeAdorner.ArrangeOverride` (try-block return-value slot before `position`), `VisualMatrixNode.NodeChildren` (Mathcad's copy-target store-then-reload).

## Batch 31: more parks re-checked

- Exact now: `VisualMathRegionNode.RecursiveRemoveOfEditors` (the earlier park was wrong: the natural `foreach` over the adorner array with the `is VisualAdorner` pattern and the `IVisualMathNodeWithMathChildren withChildren` pattern match), `EditableComboBoxVisualTable.MoveFocusedElement` (early return on the assertion; the direction range test is `(uint)` compares, `ble.un` and `bgt.un`), `EditableComboBoxVisualTable.OnPreviewMouseMove` (the two `return`s are explicit guards, not one `&&` block), `MatrixDisplayHelper` constructor (int offset locals directly; a bool local adds `cgt.un` for `? 1 : 0`).
- Re-parked with evidence: `InputControlEngineVBScript.ScriptInternalInputsInit` (Mathcad copies the `int?` parameter to a temporary and lowers `== 0` as a non-short-circuit `and`; Roslyn reads through `ldarga.s`), `EditableComboBoxVisualTable.MeasureOverride` (slot order: Mathcad numbers the Margin temporaries before the named Size local).
- Unfinished in the project: the remaining blocked list is in the next checkpoint.

## Batch 32: VisualMatrixNode and RubberBandHighlighter re-checked

- Exact now: `VisualMatrixNode.ConstructMatrixGrid` (the cell-position decrements are `cellPosition.Row -= 1` / `.Column -= 1`; the `--` form adds a temporary store, the prefix form adds a store-load pair).
- Re-parked with evidence: `VisualMatrixNode.PopulateMatrixHeadings` (the statement order matches; Mathcad's local slots interleave Label, string and int slots with the struct temporaries), `VisualMatrixNode.ArrangeOverride` (castclass on `this`, the visibility ternary's null arm on the opposite side, and the nested assignment stored with dup and no reload), `VisualMultiLineAligningBinaryOperatorNode.GetSymbolRectangle` (pattern variable slot ahead of the Rect), `RubberBandHighlighter.AreLinesRectanglesNotIntersect_DEBUG` (the second negated ContainsStepRange test is materialized as a value in Mathcad).
- Not re-attempted in this checkpoint: the rest of the blocked list (see the report).

## Batch 33: VBScript ParseOutputCells re-checked (parked)

- The natural dynamic form matches in call-site order, but the binder flags differ (`ldc.i4.s 16` for the foreach element conversion in Mathcad, `ldc.i4.0` in Roslyn) and the locals are numbered differently. Parked with that reason.

## Status at the end of this pass

- Exact (landed in batches 29-32): `HorizontalFence.MeasureOverride`, `EditableComboBoxVisualTable.DeleteChildFrameworkElementAtRowColumn`, `MoveFocusedElementAndUpdateSelectedRowAfterRowsDeleted`, `HandleColumnsDeleted`, `OnArrowKeyPressWhileThereAreSelectedCellsActivateFirstCellSelected`, `MoveFocusedElement`, `OnPreviewMouseMove`, `SpecTableControl.GetISearchableEnumerator`, `PythonDetector.GetPythonInstallationPath`, `InputScriptableControlModelWithInputs.EngineResultForSerialization`, `InputScriptableControlModelWithInputs.RunScriptInternal`, `MatrixResizeAdorner.CalculateThresholds`, `VisualMathRegionNode.RecursiveRemoveOfEditors`, `MatrixDisplayHelper` constructor, `VisualMatrixNode.ConstructMatrixGrid` (15 members).
- Blocked attributes still in the project: 41 (from 56). Re-parked with new evidence this pass: 14. Not re-attempted yet: `AddInternalScripts`, `AllButFirstCell` (seven shapes were tried in batch 26; not re-run), `CoreElements`, `FillMatrix`, `GetNodeAtPoint`, `InitializeComponent` (XAML loader), `MeasureStaticLayout` (x2), `OnPreviewKeyDown`, `OnScoperModeChanged` and `UpdateParens` (two-case switches), `ParseOutputCells` (JScript, Python), `ScriptInternalInputsInit` (JScript, Python), `SetupResizeIndicatorBehaviour`, `CalculateGlyphGap` (URI literal), `IsParentVisibilitySensitive`, `ResizableParentNode`, RubberBand `OnRender`, and the five `FindClosestChild` (the known maxstack exception).

## Batch 34: exact and re-parked members (dispatch 2, part 1)

- Exact now: `VisualScoper.OnScoperModeChanged` (an `if` / `else if` chain on the two modes, not a switch), `VisualLinearUnaryNode.GetNodeAtPoint` (all locals declared up front in Mathcad's slot order).
- Re-parked with evidence: `VisualDerivativeOperatorNodeBase.CoreElements` (the iterator state-machine name depends on the member's position: Mathcad d__8, Quire d__15 or d__27 in other placements), `VisualOutfixNodeEditor.UpdateParens` (the root node stays on the stack and the `nodeChildren` store-then-reload differs; the switch uses brtrue), `VisualDerivativeOperatorNodeBase.MeasureStaticLayout` and `VisualNthRootOperatorNode.MeasureStaticLayout` (Mathcad keeps `num2` on the stack across the call; assignment-in-expression adds a dup in Roslyn), `VisualComboBoxControlNode.OnPreviewKeyDown` (Mathcad switches on `key - 21` with no temporary; Roslyn stores the value before the jump-table switch), `VisualMatrixNode.SetupResizeIndicatorBehaviour` (the body matches; the lambda closure ordinal is `<>9__75_0` in Mathcad and `<>9__87_0` in Quire, fixed by member position in the class).
- `InputControlEngineVBScript.ScriptInternalInputsInit` and `ParseOutputCells` keep the reasons from batches 31 and 33.

## Batch 35: remaining scripted-engine and RubberBand members re-attempted (dispatch 2, part 2)

- Exact now: `InputControlEnginePython.ParseOutputCells`. The string switch's null test goes to `default` first in Mathcad; a `case null:` section ahead of the string cases with `goto default;` reproduces that branch (commented in the file).
- Re-parked with evidence:
  - `RubberBandHighlighter.IsParentVisibilitySensitive` and `ResizableParentNode`: the natural form and a declared `as` variable both leave Mathcad's local slot order (the user variable first, the property-pattern temporaries after it); the Count > 0 guard is `ble` in Mathcad and `ble.s` in Roslyn.
  - `RubberBandHighlighter.OnRender`: with an explicit empty `Squared` case the CornerStyle switch matches (three targets). The only remaining difference is the switch temporary (Mathcad slot 4, before the Geometry local at slot 5).
  - `InputControlScriptingEngine.AddInternalScripts`: the natural body matches the `?.Count` test and the Outputs call. Mathcad re-reads `OutputFieldSize` into the Size local before each test and shares one return.
  - `InputControlEnginePython.FillMatrix`: the foreach element is kept in its own object local in Mathcad (ldloc; get_Current; stloc) and folded by Roslyn; the dynamic call-site fields are numbered in reverse.
  - `InputControlEngineJScript.ParseOutputCells`: binder flags for the dynamic IEnumerable conversion are `ldc.i4.s 16` in Mathcad and `ldc.i4.0` in Roslyn (as in the VBScript member); locals are numbered differently.
- `InputControlEngineJScript.ScriptInternalInputsInit` and `InputControlEnginePython.ScriptInternalInputsInit` (re-verified): the JScript natural body compares with the same first hunk as VBScript (Mathcad copies the `int?` parameter to a temporary and reads it with ldarg.2; Roslyn uses ldarga.s; the `== 0` test is an unshort-circuited `and`). The Python member has the identical preamble in source, so the same hunk applies there; its body differs only in the string forms.
- Not re-attempted: `ComboBoxRow.AllButFirstCell` (seven shapes tried in batch 26); `Fence.CalculateGlyphGap` (a URI literal in the body, parked for a coordinator decision); the known exceptions (five `FindClosestChild`, `EquationControl.OnKeyDown`, `InitializeComponent`).

## Batch 36: JScript parser retry and current gate

- Re-tried `InputControlEngineJScript.ParseOutputCells` with an explicit `(IEnumerable)` cast in the `foreach` source. This changed the dynamic binder flags to the Mathcad value; the first remaining difference was a branch target two instructions later (gate: 271 vs 273 instructions), with local ordering still different. Reverted the body to its recorded stub and updated its park reason.
- At the starting `main` commit (`b5cecfbd7`), the full Release gate passed: 5230 checked, 0 failures, 38 generated stubs unfinished. `main` advanced during this pass to `99248b1d2`; it includes the `Fence.CalculateGlyphGap` pack-URI equivalence fix, so the old worktree's subsequent gate against moving `main` reports that stale Fence stub as a mismatch. `lane_merge.py` must rebase this checkpoint onto current `main` and rerun the gate before landing.
- Other requested retries remain recorded with their member-specific Release IL findings in batches 31-35. After rebasing, the recorded parks to retain are the five `FindClosestChild` maxstack differences, `EquationControl.OnKeyDown`, and the current re-verified generated stubs; `Fence.CalculateGlyphGap` is now exact on current `main`.
