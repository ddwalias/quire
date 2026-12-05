# EquationControl park re-verification

- Owner: dispatched worker `task_2ddd7193791e`. Branch `feature/equationcontrol-reverify`, from main `aef8944e4`.
- Project: `Quire.Controls.EquationControl`.

## Batch 1

- Release IL PASS: `python tools/validation/release_il.py --base main --project Quire.Controls.EquationControl`; 5,244 checked. 34 generated stubs, 2 no-pair members, and 2 unchanged unmatched bodies remain unverified/skipped in the report.
- Implemented: `VisualMathNode::.ctor` (the `_alignmentPoint` store is a field initializer in Mathcad order); `VisualInputControlNode::.ctor` (exact after placing three existing handlers before the constructor to reproduce `<.ctor>b__3_0`); `VisualDerivativeOperatorNodeBase::.ctor`, `ModifyChildMathFormat`, `CopyOrderOperandToOrderSymbol`, `CoreElements`, `get_TextBaselineY`, and `get_OperatorSymbolTopLeft` compare exact.
- Remaining parks are unchanged pending re-verification; inspect the 34 generated stubs and prior EquationControl checkpoints before the next batch.
