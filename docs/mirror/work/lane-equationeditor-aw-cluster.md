# Quire.EquationEditor lane checkpoint (aw analysis-helper cluster)

- Owner: EquationEditor worker, Orca task `task_b75d5ae7e208`.
- Branch: `feature/codex-eqed-aw-cluster`.
- Members: `Quire.Native.PtcEquationEditor.aw`, `ak`, and `bq` only.
- Release IL report: PASS, 25,277 checked, 0 failures; latest report is `C:/Projects/Quire/.mirror-cache/gate-il-32782c4b55a8/gate.json`.
- Implemented `aw`, `ak.r()`, and `bq` bodies in hand-written partials and removed the `aw` and `bq` generated stubs. `ak.r()` calls the mapped `LinearSegment.b()` through the `LinearSegment` type so its call target matches Mathcad.
- Remaining mismatches, all re-verified parks: `aw.a(LinkedListNode<MathNodeAnalysisHandle>, Direction)`; `ak.l()`, `ak.j()`, `ak.a(NavigatorState)`, `ak.a(MathNode, Direction)`, and `ak.d(Direction, IList<MathNode>)`.
