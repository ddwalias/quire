# Quire.EquationEditor lane checkpoint (haiku, batch B)

- Owner: EquationEditor worker (Claude, Haiku 5.5), Orca task task_dd6970ae8bf3.
- Branch: `feature/haiku-eqed-20261203` (worktree `haiku-eqed-20261203`, created from `main`).
- Assembly: `Quire.EquationEditor` (managed members, `src/Quire.EquationEditor`). Release IL only.
- Baseline (before this lane): `release_il.py --base main --project Quire.EquationEditor`
  PASS, 3218 checked, 0 failures; 587 generated stubs, 644 product-only, 53 unpaired, 23 unchanged-never-matched.

## Batch 1: RedefinitionWarning

- `CreateMathNodeWarning` (static) implemented in `Mirrored/EquationEditor.RedefinitionWarning.cs`, with the
  six private setters `a(EngineRedefInfo)`, `c(string)`, `b(IdLabels?)`, `c(EngineDefType)`, `b(string)`, `a(bool)`.
- The field `c` became `c_` with `[MirrorName("c")]` (it clashed with the `c(...)` setters, which Mathcad has
  as a field and method of the same name, legal in IL only).
- The old park (object initializer cannot call private setters) was wrong: a builder chain of named setter
  calls on a local produces the same IL.

## Remaining (see the batches below as they land)

- Readable `Quire.EquationEditor.*` types still open: see the stub list in the next batches.
- Native `Quire.Native.PtcEquationEditor.*` types: 400 stub members at the start of this lane.
