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
