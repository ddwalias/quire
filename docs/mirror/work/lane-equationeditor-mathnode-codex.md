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
- On `MathNode+h_`, `IEnumerator.Reset` and non-generic `IEnumerator.Current` now match. Generic `IEnumerator<MathNode>.Current` remains a stub because implementing it triggers the MethodAudit pairing error recorded below; Release IL report `.mirror-cache/release-il-28993fd79edd/release-il.json` has no MathNode mismatches (the gate also reports unrelated SpecTableModel changes on main).
- `f()` now constructs the bound `i_` iterator with Mathcad's `IteratorStateMachineAttribute`, constructor, and captured `d` field; the candidate Release IL comparison reported no MathNode mismatches in `.mirror-cache/release-il-085d8ae82a82/release-il.json` (that full-tree run includes unrelated stale-base mismatches elsewhere in the assembly).
- `MathNode+h_::b()` and `a()` now dispose the outer and inner child enumerators with Mathcad's state updates; `.mirror-cache/release-il-f103b66a15b1/release-il.json` reports no MathNode mismatches (the full-tree run compares against a stale local base).
- `MathNode+g_`, `h_`, and `i_` constructors now initialize the state and managed-thread fields as Mathcad does; `.mirror-cache/release-il-9716b976acb9/release-il.json` reports no MathNode mismatches (the full-tree run compares against a stale local base).
- `MathNode+g_` and `i_` cleanup helpers now dispose their two child enumerators with the matching state transitions; `.mirror-cache/release-il-0768566bbc51/release-il.json` reports no MathNode mismatches (the full-tree run compares against a stale local base).
- `MathNode+a_::get_Item` and `set_Item` now forward through the backing list and child-parent updater; `.mirror-cache/release-il-940811cb0041/release-il.json` reports no MathNode mismatches (the full-tree run compares against a stale local base).
- `MathNode+a_::IEnumerable<MathNode>.GetEnumerator` now constructs the bound `b_` state machine, and `MathNode+a_+b_::.ctor(int)` initializes its state; `.mirror-cache/release-il-547734f599ba/release-il.json` reports no MathNode mismatches.
- `MathNode+a_+b_::Dispose`, `Reset`, and both `Current` accessors are implemented; `MoveNext` remains a stub after Release IL showed a field-order mismatch at #4 and branch mismatch Quire `brtrue.s 8` vs Mathcad `brfalse.s 6`.
- `MathNode+g_::Reset` and non-generic `IEnumerator.Current` are implemented; `.mirror-cache/release-il-26ad6a885c4d/release-il.json` has no `g_` mismatches.
- `MathNode+i_::Reset` and non-generic `IEnumerator.Current` are implemented; `.mirror-cache/release-il-514dadae8d08/release-il.json` has no `i_` mismatches.
- `MathNode+Utilities::c(MathNode, int)` and `b(MathNode, int)` match; `.mirror-cache/release-il-38578fc197d7/release-il.json` passes with 3,183 methods checked.
- `MathNode+Utilities::a(MathNode, r)` matches; `.mirror-cache/release-il-6bb1d7c39fab/release-il.json` passes with 3,182 methods checked.
- `MathNode::WalkSubTree()` factory matches; `.mirror-cache/release-il-c56ce6c9056a/release-il.json` passes with 3,184 methods checked.
- `MathNode+a_+b_::MoveNext` and its creating `GetEnumerator` factory match with the bottom-tested iterator shape; `.mirror-cache/release-il-9b72f8b9f553/release-il.json` passes with 3,188 methods checked.
- `MathNode::Descriptor.set` now creates creator-bound closure classes `<>c__DisplayClass374_0/1`; `.mirror-cache/release-il-f124dc35f657/release-il.json` passes with 3,191 methods checked.
- `CheckIsMultiline` now matches via an `is true` boolean pattern and `[SkipLocalsInit]`, preserving Mathcad's `ceq` and `.initlocals False`.

## MirrorBlocked members

- `MathNode+a_+a__::a()`: the Mathcad call to `MathNode+a::a(int32)` uses the captured `c` field receiver; the Quire method is non-virtual, but Roslyn emits `callvirt` for that field receiver.
- `MathNode+h_::System.Collections.Generic.IEnumerator<MathNode>.get_Current()`: MethodAudit reports exactly: no Mathcad counterpart: Ptc.EquationEditor Ptc.EquationEditor.Tree.MathNode+h has no member named System.Collections.Generic.IEnumerator`1<Ptc.EquationEditor.Tree.MathNode>.get_Current.

Generated declarations for blocked members are replaced by handwritten `[MirrorStub]` / `[MirrorBlocked]` placeholders so MirrorGen will preserve the explicit blockers.

## Parked MathNode members

- `MathNode+a_+a__::a()`: Mathcad calls `a(int)` through captured collection field `c`; Roslyn emits `callvirt` for that class reference. See `equationeditor-callvirt-finding.md` and `dotfuscator-evidence.md`.
- `MathNode+a_::a(MathNode, int)`: Mathcad spills its creator-bound `a__` closure to a local before assigning fields, while Release Roslyn keeps the closure on the evaluation stack with `dup`; first IL difference is instruction #1. No source form found reproduced the local spill.
- `MathNode+g_::MoveNext`, `MathNode+h_::MoveNext`, and `MathNode+i_::MoveNext`: each Mathcad body calls `MathNode.get_Children` through captured root field `d` with `call`; Roslyn emits `callvirt` for that class reference. The corresponding original IL call sites are at lines 3076, 3482, and 3928 of the cached MathNode IL listing; see the two callvirt evidence documents above.
- `MathNode+h_::IEnumerator<MathNode>.get_Current()`: product-only member with no Mathcad counterpart, as reported by MethodAudit.

`TreeList`, `HasNonLabeledIdDescendants`, and `IsNonLabeledId` remain product-only and unchanged.

## Current batch: identifier validation helpers

- Owner: MathNode dispatched worker (`task_b1dec3c0ae9b`); branch `feature/codex-eqed-mathnode`, rebased on `origin/main` at `c4bfdea0b` before this batch.
- Implemented `MathNode::b(Panacea&)`, `MathNode::a(Panacea&)`, and the original-name helper methods `MathNode::b()` / `MathNode::a()` used by those checks. Removed only the matching generated stub declarations.
- Tried `MathNode+a+a::a()` with a local copy of captured list field `c`; Release IL matched except the single `callvirt` where Mathcad emits `call` for `a(int)`. Restored its placeholder and retained the explicit blocker; the field receiver cannot be lowered to the required opcode by this C# form.
- Release IL report: `.mirror-cache/release-il-942c139378c8/release-il.json` — PASS, 3,200 checked; all four selected validation helpers matched.
- `python tools/lint/lint.py --base origin/main` passed after the helper aliases were added.
- `MathNode+b_::a()` and `MathNode+c_::a()` remain blocked on captured outer-instance receivers (`call` vs Roslyn `callvirt`). `MathNode+h_::IEnumerator<MathNode>.get_Current()` remains product-only with no Mathcad counterpart.
- The five unrelated baseline failures in the earlier full project report are present on `origin/main` without this batch: `MathNode::get_TreeList`, `MathNode::b(Panacea&)`, `MathNode::a(Panacea&)`, `MathNode::get_HasNonLabeledIdDescendants`, and `MathNode::get_IsNonLabeledId`. The first three are generated or product-only entries; the last two properties have no Mathcad counterpart under those Quire names.

## Current batch: iterator Current accessors

- Rebased on current `origin/main` before this batch.
- Implemented `MathNode+g_::IEnumerator<MathNode>.Current` and `MathNode+i_::IEnumerator<MathNode>.Current` as direct reads of their yielded-node field, removing only those two generated stubs. Left `MathNode+h_::IEnumerator<MathNode>.Current` as a generated product-only member as directed.
- Release IL report: `.mirror-cache/release-il-cb6deb4e9e43/release-il.json` — PASS, 3,204 checked; both selected accessors matched.

## Current batch: iterator generic enumerator factories

- Rebased on current `origin/main` before this batch.
- Implemented `IEnumerable<MathNode>.GetEnumerator()` for `g_`, `h_`, and `i_`; their state/thread checks, reuse path, clone constructor, and captured root assignment match Mathcad. Removed only the three generated factory stubs.
- Release IL report: `.mirror-cache/release-il-2dabfbb65bd3/release-il.json` — PASS, 3,208 checked; all three selected factories matched.

## Current batch: non-generic iterator enumerators

- Rebased on current `origin/main` before this batch.
- Implemented `IEnumerable.GetEnumerator()` for `g_`, `h_`, and `i_`, removing only those three generated stubs. Each calls a same-class `h()` factory directly so Roslyn emits Mathcad's `call` opcode; casting to `IEnumerable<MathNode>` emitted a mismatching `callvirt`.
- Release IL report: `.mirror-cache/release-il-360cc53f7cbc/release-il.json` — PASS, 3,215 checked; all three selected accessors matched.
- The separate `g_`, `h_`, and `i_` `MoveNext` methods remain generated stubs for a follow-up batch; `h_::IEnumerator<MathNode>.Current` remains product-only as directed.

## Current batch: iterator cleanup and remaining MathNode stubs

- Rebased on `origin/main` at `03d930eb7` before this batch.
- Implemented `g_`, `h_`, and `i_` `IDisposable.Dispose`; all three match Release IL. Their nested-finally shape includes a labeled leave because Mathcad bypasses the inner cleanup for intermediate states.
- Parked `g_`, `h_`, and `i_` `IEnumerator.MoveNext`: Mathcad calls `MathNode.get_Children` through captured root field `d`, while Roslyn emits `callvirt` for the class reference. The exact call sites are at cached IL lines 3076, 3482, and 3928; evidence is in `equationeditor-callvirt-finding.md` and `dotfuscator-evidence.md`.
- Tried `MathNode+a_::a(MathNode, int)`, but Release IL still differs at instruction #1: Roslyn retains the creator-bound `a__` closure on the evaluation stack with `dup`, while Mathcad spills it to a local. It remains an explicit `[MirrorStub]` / `[MirrorBlocked]` placeholder; its generated stub declaration was removed.
- Lint passed. Release IL report: `.mirror-cache/release-il-2b5c632c65b3/release-il.json` — PASS, 3,218 checked; the implemented Dispose methods and all previously exact MathNode members match.
