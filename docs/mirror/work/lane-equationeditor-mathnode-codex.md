# Quire.EquationEditor MathNode lane checkpoint

- Owner: MathNode dispatched worker (`task_93312286ecb8`)
- Branch: `feature/codex-eqed-mathnode`
- Assembly: `Quire.EquationEditor`
- Scope: `Quire.EquationEditor.Tree.MathNode` and nested types only.

## Release IL checkpoint

- Landed exact groups: initial 174-member batch, RLID traversal, `SplitNode`, constant RLID traversal, subtree membership, automatic identifier labels, and child insertion mediation.
- `CheckIsMultiline` now matches with an `is true` boolean pattern and `[SkipLocalsInit]`, preserving Mathcad's `ceq` and `.initlocals False`.
- `ToString`, `e()`, `a(int)`, and `h()` are implemented and pass in `.mirror-cache/release-il-192a07e525ce/release-il.json` (2,193 checked).
- `h()` calls the original `g()` tree-list accessor. `g()` now constructs the bound `h_` iterator explicitly, matching Mathcad's `IteratorStateMachineAttribute`, constructor, and captured `d` field in Release IL; the iterator implementation remains pending.
- `CheckIsMultiline` now matches via an `is true` boolean pattern and `[SkipLocalsInit]`, preserving Mathcad's `ceq` and `.initlocals False`.

## MirrorBlocked members

- `MathNode+a_+a__::a()`: the Mathcad call to `MathNode+a::a(int32)` uses the captured `c` field receiver; the Quire method is non-virtual, but Roslyn emits `callvirt` for that field receiver.
- `MathNode+b_::a()`: the Mathcad NodeInfo access uses the captured outer `MathNode` field receiver; Roslyn emits `callvirt`.
- `MathNode+c_::a()`: the Mathcad NodeInfo access uses the captured outer `MathNode` field receiver; Roslyn emits `callvirt`.

The generated declarations for these members were replaced by handwritten `[MirrorStub]` / `[MirrorBlocked]` placeholders so MirrorGen will preserve the explicit blockers. Other unfinished MathNode members remain generated stubs.
