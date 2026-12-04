# Quire.EquationEditor lane checkpoint (aw analysis-helper cluster)

- Owner: EquationEditor worker, Orca task `task_b75d5ae7e208`.
- Branch: `feature/codex-eqed-aw-cluster`.
- Members: `Quire.Native.PtcEquationEditor.aw`, `ak`, and `bq` only.
- Release IL report: `--base HEAD --project Quire.EquationEditor --type Quire.Native.PtcEquationEditor.ak` failed at 3298 checked; latest report is `.mirror-cache/release-il-af49db493413/release-il.json`. The full project audit before this lane passed 3239 checked with 0 failures.
- Implemented `aw` and `bq` bodies in hand-written partials and removed their generated stubs. The current-main `LinearSegment.b()` implementation is used by `ak.r()`; this worktree predates that main change, so revalidate after lane merge/rebase.
- Remaining mismatches to reverify: `aw.a(LinkedListNode<MathNodeAnalysisHandle>, Direction)`; `ak.l()`, `ak.j()`, `ak.a(NavigatorState)`, `ak.a(MathNode, Direction)`, and `ak.d(Direction, IList<MathNode>)`. The latest report confirms the `ak` mismatches other than `r()`; `r()` is pending validation against current main's `LinearSegment.b()`.
