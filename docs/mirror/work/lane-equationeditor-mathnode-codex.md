# Quire.EquationEditor MathNode lane checkpoint

- Owner: MathNode dispatched worker (`task_93312286ecb8`)
- Branch: `feature/codex-eqed-mathnode`
- Assembly: `Quire.EquationEditor`
- Scope: `Quire.EquationEditor.Tree.MathNode` and nested types only.

## Release IL checkpoint

- Landed exact groups: initial 174-member batch, RLID traversal, `SplitNode`, and constant RLID traversal (`5067cc8c3`).
- Pending commits on `feature/codex-eqed-mathnode-next`: subtree membership, automatic identifier labels, and child insertion mediation; each passed Release IL before the next group.
- `CheckIsMultiline` now matches via an `is true` boolean pattern and `[SkipLocalsInit]`, preserving Mathcad's `ceq` and `.initlocals False`.

## MirrorBlocked members

- `MathNode+a_+a__::a()`: the Mathcad call to `MathNode+a::a(int32)` uses the captured `c` field receiver; the Quire method is non-virtual, but Roslyn emits `callvirt` for that field receiver.
- `MathNode+b_::a()`: the Mathcad NodeInfo access uses the captured outer `MathNode` field receiver; Roslyn emits `callvirt`.
- `MathNode+c_::a()`: the Mathcad NodeInfo access uses the captured outer `MathNode` field receiver; Roslyn emits `callvirt`.

The generated declarations for these members were replaced by handwritten `[MirrorStub]` / `[MirrorBlocked]` placeholders so MirrorGen will preserve the explicit blockers. Other unfinished MathNode members remain generated stubs.
