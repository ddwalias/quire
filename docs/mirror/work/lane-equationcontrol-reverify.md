# EquationControl park re-verification

- Owner: dispatched worker `task_2ddd7193791e`. Branch `feature/equationcontrol-reverify`, from main `aef8944e4`.
- Project: `Quire.Controls.EquationControl`.

## Batch 1

- Release IL PASS: `python tools/validation/release_il.py --base main --project Quire.Controls.EquationControl`; 5,244 checked. 34 generated stubs, 2 no-pair members, and 2 unchanged unmatched bodies remain unverified/skipped in the report.
- Implemented: `VisualMathNode::.ctor` (the `_alignmentPoint` store is a field initializer in Mathcad order); `VisualInputControlNode::.ctor` (exact after placing three existing handlers before the constructor to reproduce `<.ctor>b__3_0`); `VisualDerivativeOperatorNodeBase::.ctor`, `ModifyChildMathFormat`, `CopyOrderOperandToOrderSymbol`, `CoreElements`, `get_TextBaselineY`, and `get_OperatorSymbolTopLeft` compare exact.
- Remaining parks are unchanged pending re-verification; inspect the 34 generated stubs and prior EquationControl checkpoints before the next batch.

## Batch 2

- Release IL PASS: `python tools/validation/release_il.py --base main --project Quire.Controls.EquationControl`; 5,245 checked. 33 generated stubs, 2 no-pair members, and 2 unchanged unmatched bodies remain unverified/skipped.
- `RubberBandHighlighter.AreLinesRectanglesNotIntersect_DEBUG`: the original `!A && !B` form and direct `A || B` both differ. The ternary `A ? true : B` reproduces the legacy materialized-boolean branch exactly.
- `VisualInputControlNode.MeasureStaticLayout` remains parked after three measured shapes: natural locals reverse the DpiScale/Rect slots; an explicit DpiScale assignment duplicates the struct temp and raises maxstack; `is var` plus a Rect assignment expression gets the slot order but emits a second Rect temp and `dup`.
- Remaining parks are pending individual re-verification; see the report's skipped list.

## Batch 3

- Landed: `a04a46a0e`; main gate PASS.
- `RubberBandHighlighter.ResizableParentNode` now matches with two separate, guarded `as`-local blocks; the local sequence is VisualMathNode, VisualInputScriptableControlNode, VisualMathNode, VisualMathNode, VisualInputScriptableControlNode as in Mathcad.
- `RubberBandHighlighter.IsParentVisibilitySensitive` remains parked after three shapes: nested type/property patterns reorder locals and shorten the guard branch; explicit locals with null-conditional access add dup/null scaffolding; explicit locals with nested guards put the interface and VisualMathNode temporaries in the opposite slots.
- Release IL PASS: `python tools/validation/release_il.py --base main --project Quire.Controls.EquationControl`; 5,246 checked. 32 generated stubs, 2 no-pair members, and 2 unchanged unmatched bodies remain unverified/skipped.

## Subsequent park probes

- `VisualMultiLineAligningBinaryOperatorNode.GetSymbolRectangle`: the ternary and statement forms reverse the VisualSymbolNode/Rect local order. A type-pattern switch allocates Rect in slot 0, VisualSymbolNode in slot 1, and a second Rect in slot 2; Mathcad uses VisualSymbolNode slot 0 and Rect slot 1. Park retained after three measured forms.

## Current re-verification

- `VisualMatrixNode.SetupResizeIndicatorBehaviour` now matches Release IL. The ordered declaration layout places Mathcad's 24 preceding fields before this method, preserving its `b__75_0` closure ordinal; the guard-return form matches the `IsResizeIndicator` branch polarity.
- `VisualMatrixNode.MeasureOverride` remains parked after five Release shapes. The natural form reverses the initial double/Size locals; the assignment-expression form evaluates `_matrixGrid` before the font call and puts the Rect temporary at slot 14; a scoped Rect plus explicit declaration order restores the initial Rect slot but leaves subsequent locals shifted; the final explicit local form removes the conditional `dup` with nested guards but differs in branch arithmetic and Size temporary allocation (Mathcad keeps the sum on the stack while Roslyn materializes it). Release build passed; `ildiff.py` confirmed these remaining differences.
- `ComboBoxRow.AllButFirstCell` now matches Release IL after three shapes. The decompiled return omitted Mathcad's `stloc.0; ldloc.0`; `Skip(1) is var result ? result : null` emitted the pair but inferred `IEnumerable<CellData>`; casting to `IEnumerable<ICellData>` before the same `var` pattern produced Mathcad's interface-typed local and exact store/load sequence. The unusual pattern has a source comment tying it to the IL requirement.
- `ComboBoxTableModel.GetColumnCells` now matches after the decompiled return differed by the two-instruction local store/load, which shifted the assert branch target. Casting the `Select` result to `IEnumerable<IReadonlyCellData>` before the same `var` pattern restored the interface-typed local and the target branch offset; closure `<>c__DisplayClass26_0` also matched Mathcad.
- `VisualMatrixNode.NodeChildren` now matches after two forms. The decompiled form with a named `children` collection and `UIElement[] copyTarget` emitted two `UIElement[]` locals and an extra store/load; calling `_matrixGrid.Children.CopyTo(array, 0)` directly emitted Mathcad's one `UIElement[]` local and `stloc.1; ldloc.1` copy-target sequence.
- `RubberBandHighlighter.IsParentVisibilitySensitive` remains parked after five measured shapes. With six upfront locals, nested guards restore Mathcad's exact local slots and long guards to the shared false return, but Roslyn emits `brtrue` to the second-parent path for `IsInputsAreaShown`; Mathcad emits `brfalse` to the true return and falls through to the second-parent path. The other four tested forms remain described in the member's `MirrorBlocked` reason.
- `VisualMatrixNode.ArrangeOverride` now matches after six forms. The direct ancestor call removes the redundant `castclass`; `ShowIndices || IsFocused ? Visible : Hidden` gives Mathcad's branch direction; and `HeadingsVisibility = (visibility = value)` emits the required `dup; stloc.1; call` order without a temporary. The decompiled assignment order spills a temporary and reverses the branch target; storing the condition in a bool also allocates extra locals.
- `EditableComboBoxVisualTable.HandleInsertColumn` remains parked after a fourth shape. The named `isAtTextStart` bool adds `ceq` and branch instructions around `!IsNotEmpty()` and duplicates the `Direction` local; Mathcad's four slots are `IReadonlyCellData`, `TextBox`, `Direction`, `object`, with one direction store at the join and Right as the fall-through. The three previous shapes and their branch-polarity mismatch remain summarized in the member's `MirrorBlocked` reason.
- `EditableComboBoxVisualTable.MeasureOverride` remains parked after a third shape. Predeclaring Thickness and Size locals then assigning them puts those first two locals in Mathcad's slots, but adds a third `double` for the Size constructor, reads Margin only once before the midpoint calls, and Roslyn materializes the base Size return; Mathcad reloads Margin at each use and keeps the base return value on the evaluation stack through the remaining statements.
- `VisualDerivativeOperatorNodeBase.MeasureStaticLayout` remains parked after a third shape. Replacing the width temporary with direct `DesiredSize` property expressions repeats child/property loads and makes the node array local slot 0, before Mathcad's double slot; the other tested forms either materialize `num2` or use `dup` plus a temporary.
- `RubberBandHighlighter.OnRender` now matches after three shapes. Keep the ordered source declarations for `Rect[] interiorBounds`, `HighlightCornerStyle cornerStyle`, then `Geometry seed`; the explicit style local and empty `Squared` case reproduce Mathcad's slots 3, 4 and 5, and the Release IL differs only by Ptc/Quire names. The initial explicit-switch form had Geometry and switch locals reversed.
