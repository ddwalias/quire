# Quire.EquationEditor large lane checkpoint

- Owner: EquationEditor large types worker (`task_2e9dd3a8254a`).
- Branch: `feature/codex-eqed-large`.
- Members: assigned `Quire.Native.PtcEquationEditor` types `m`, `l`, `a2`, `ap`, `g`, `a4`, `n`, `j`, `bp`, `bg`, `bl`, `a0`, `bo`, `bj`, `bh`, `bq`, `ak`, and `aw`.
- Baseline Release IL report: PASS, 3,359 checked, 0 failures; `.mirror-cache/release-il-2fbc587c2b8e/release-il.json`.
- Earlier `aw` cluster checkpoint reports `aw.b(MathNode, params MathNode[])` already implemented; the supplied large-lane checkpoint did not exist on `main`.
- Batch 1: implemented `aw.a(LinkedListNode<MathNodeAnalysisHandle>, Direction)` from Mathcad IL's left/right/default selection. Release IL PASS, 3,360 checked, 0 failures; `.mirror-cache/release-il-579db90f340b/release-il.json`. Landed by `lane_merge.py` as `8404e196e` after two refreshed-base rounds.
- Batch 2: implemented `ap.a(LinkedListNode<MathNodeAnalysisHandle>, Direction)` with the reference's edge exception, navigation loop, and right-suffix handling. Release IL PASS, 3,369 checked, 0 failures; `.mirror-cache/release-il-b70de51454a4/release-il.json`.
- Batch 3: implemented `m.j(Direction)` using the reference's readonly guard and navigator-state update. Release IL PASS, 3,370 checked, 0 failures; `.mirror-cache/release-il-f3e9f0696fd0/release-il.json`.
- Re-verified the `aw.b(MathNode, MathNode[])` params overload in Mathcad `aw.il`; the hand-written overload is present.
- Batch 4: implemented `l.b(NavigatorState)` and `l.m()`; the original branch order required the early-return forms. Release IL PASS, 3,372 checked, 0 failures; `.mirror-cache/release-il-a077cf978755/release-il.json`.
- Batch 5: implemented `l.o()` using the normal-mode navigator transition. Release IL PASS, 3,373 checked, 0 failures; `.mirror-cache/release-il-d22e857c6234/release-il.json`.
- Batch 6: implemented `l.n()` after re-verifying its old base-call park; Release IL PASS, 3,401 checked, 0 failures; `.mirror-cache/release-il-be09370c3e16/release-il.json`.
- Batch 7: implemented the unfinished `a0` constructor, result accessors `a()`/`b()`, and linked-handle lookup. Release IL PASS, 3,407 checked, 0 failures; `.mirror-cache/release-il-9467a419ec65/release-il.json`.
- Batch 8: implemented `a4`'s static descriptor and singleton initialization, both constructors, and placeholder-node factory. Release IL PASS, 3,413 checked, 0 failures; `.mirror-cache/release-il-439dffa93222/release-il.json`.
- Batch 9: implemented both `a4` tree-replacement overloads. Release IL PASS, 3,416 checked, 0 failures; `.mirror-cache/release-il-31d6d794e3d3/release-il.json`.
- Batch 10: implemented `a4.a(LinkedList<MathNodeAnalysisHandle>, aq, ay)` to attach analysis results and root the selected node. Release IL PASS, 3,417 checked, 0 failures; `.mirror-cache/release-il-73973ed5174f/release-il.json`.
- Batch 11: implemented the precedence/associativity reduction loop in `a4.a(LinkedList<MathNodeAnalysisHandle>)`. Release IL PASS, 3,423 checked, 0 failures; `.mirror-cache/release-il-ea6ac0bae7d6/release-il.json`.
- Remaining: assigned methods not named in the batches above still need implementation and reference review; no parks are recorded for this lane yet.
