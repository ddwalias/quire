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
