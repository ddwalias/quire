# MirrorName methods checkpoint

- Owner: dispatched worker task `task_97661a1b1bc9`.
- Branch: `feature/codex-mirrorname-methods`.
- Members: `Quire.Mirror.MirrorName` targets fields and methods; MirrorGen emits claims for renamed methods; MethodAudit validates provenance and pairs by the claimed Mathcad name.
- Rule: a hand-written method claim must name its declaring type and the C# method must add underscores to that name (CS0542). A generated non-CS0542 claim is trusted only when portable PDB sequence points identify a source under `Generated/`; binding, exact original signature, duplicate, and existing-name-pair checks apply to all method claims.
- Current-main names baseline: the default scan stopped at 12 missing Release outputs. With the 56 current-main Release assemblies, it reported 256 hand-written field findings, 229 missing generated field claims, one extra generated field claim, and 52 skipped projects (`486 problem(s)`). The field claims predate this task; none were moved or removed.
- Branch names: final scan used that same 56-assembly directory. It reported 230 problems: the same 229 missing and one extra generated field claims as baseline, zero hand-written usage findings, and zero method claim differences. Method claims are present on five existing generated stubs and the existing CS0542 `IdentifierNodeInfo.a__` implementation. No full emit was run.
- Tests: MethodAudit/MirrorGen Release builds succeeded; 42 MethodAudit validation tests and 4 MirrorGen event backing tests passed, including 8 method provenance cases. The lane merge validation suite passed. `git diff --check` passed.
- Real case: candidate judge paired `MathNodeDescriptorTable+a::a__(FunctionOperatorDescriptor)` to Mathcad `MathNodeDescriptorTable+a::a`; the report records the expected stub IL mismatch rather than “no counterpart.” Report: `.mirror-cache/mirrorname-methods/real-case-closure-pairing/release-il.json` (`3554 checked`).
- Release IL gate: PASS on the second round after main advanced; report: `C:\Projects\Quire\.mirror-cache\gate-il-ad2d67c652cd\gate.json`.
- Landed: main commit `4dd0ec3f7` (`Add MirrorName provenance for methods`); main is clean on `main`.
- Remaining observations: names retains only the pre-existing generated field claim findings; the demonstrated closure remains an IL mismatch because its method is a stub.
