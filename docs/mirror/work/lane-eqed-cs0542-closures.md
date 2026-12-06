# Quire.EquationEditor CS0542 closure group checkpoint

- Owner: dispatched worker task `task_6200ef79bffb`.
- Branch: `feature/undine` (worktree `undine`), based on `main` at `297821d70`; the requested main commits `4dd0ec3f7` and `6eb2766c0` were already in HEAD.
- Members landed (hand-written with `[MirrorName("a")]` on the CS0542 method `a__`, generated stubs removed from the `.g.cs`):
  - `LimitSideNodeInfo` static constructor and closure `a.a_` / `a.a__`.
  - `MathNodeDescriptorTable.GetFunctionOperatorDescriptor` and closure `a.a__`.
  - `TransformMathNodeToComboBoxValues.a.a__`, plus `a.b` and the static `a.a_` holder; `CanTransform` and `TransformToViewStrings` use the cached closure delegates (`a.c ??=`, `a.b_ ??=`).
  - `Native.PtcEquationEditor.a9.a_.a` (closure body, `[SkipLocalsInit]`).
  - `ComboBoxInputControlDataToSExpressionTransform.a_` static holder and `b.a(string)`.
- Release IL: `release_il.py --base main --project Quire.EquationEditor` PASS, 3587 checked, 0 failures (baseline 3580 checked).
- Measured shapes:
  - `GetFunctionOperatorDescriptor`: object initializer fails (`dup` vs `stloc.0`); explicit assignments match.
  - `CanTransform` without the delegate cache fails (no `stsfld`); `a.c ??= a.a_.a__` matches.
  - `a9.a`: fails on `.initlocals` only; `[SkipLocalsInit]` matches.
  - `TransformToViewStrings`: the outer lambda fails; the closure `b` delegate cache matches.
- Remaining parks (not changed in this checkpoint):
  - `MathNodeToRlTransformer.c_.a` and `TypeoverState.a_.a`: Mathcad calls an instance method through a captured field receiver with `call`; C# emits `callvirt` for every class-instance call on a non-`this` receiver. Batches 24 and 26 recorded three measured shapes each, all failing at the same call; this checkpoint did not re-run them.
  - `SpecTableModel` closures: no stubbed closure methods remain in `SpecTableModel.g.cs`; the `l_` and `m_` closures already have their static initializers and methods, so no change was needed.
