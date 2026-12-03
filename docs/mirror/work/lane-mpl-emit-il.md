# Lane: Quire.Mpl.Emit Release IL (mplasb.dll)

- Owner: task `task_6b0533c4271f` (Orca worker `orca_session_id:c1d75762-b68a-4492-9556-7de0b98a55fd`).
- Branch: `mirror/mpl-emit-il-audit`, from `main` at `4fe0ebd52`.
- Assigned types: `ILCodeConverter`, `ILGenerator`, `ILGeneratorStore`, `ILInstruction`, `DynamicMethod`,
  `DynamicMethod_ILGenerator`, `DynamicMethod_ILGenerator_Special`, `StackDepthCalculator`,
  `StackBehaviourExtensions`, `OpCodeMapper`, `LabelManager`, `LocalBuilder`, `LocalVariableManager`,
  `TryCatchBlockInfo`, `Logger`, `LoggerAssistant`.

## Starting state

Earlier lanes already mirrored the project (see [lane-b.md](lane-b.md), Batches 1 to 7). Batch 7 recorded
zero remaining stubs. This pass verified that state rather than changing code.

- `python tools/validation/release_il.py --base main --project Quire.Mpl.Emit`: PASS, 686 checked, 686 exact,
  0 failures, 0 unfinished. Report `.mirror-cache/release-il-225f3ff8f037/release-il.json`.
- `python tools/validation/release_il.py --base main --project Quire.Mpl.Emit --all` (completeness audit): PASS,
  686 checked, 0 failures, `missing` 0, `skipped` empty, `native_pairs` 0, `toolset_support` 0.
  Report `.mirror-cache/release-il-e86644ea13db/release-il.json`.
- Stubs: no `[MirrorStub]` or `MirrorStub.NotImplemented` remains in `src/Quire.Mpl.Emit`, and
  `tools/worker-kit/openstubs.py` reports nothing open. No `[MirrorBlocked]` parks exist there.

## Throws kept on purpose

The hand-written files contain `NotImplementedException` throws. Counts in the source against the original
`.cs` for the same type: `ILGenerator` 32 and 32, `ILGeneratorStore` 13 and 13, `ILCodeConverter` 5 and 5,
`DynamicMethod_ILGenerator_Special` 1 and 1. The Release IL gate passes these bodies, so the throws are the
original's, not gaps.

## Idiom check

No `goto` and no decompiler-style digit-suffixed locals remain in the assigned files (grep check). No code
change was needed in this pass.

## Remaining mismatches

None. No parks remain for the assigned types, and the project-level `--all` audit covers the other half of
the project as well.
