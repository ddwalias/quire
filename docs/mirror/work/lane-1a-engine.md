# Lane 1 worker A: Quire.Engine checkpoint

- Owner: Orca worker task_f6da4051e182 (session ca4a1d7d-817f-4767-9036-08500428d4fa).
- Branch: `feature/haiku-lane1a`, based on `origin/main` 68e538303. Scope: `Quire.Engine` only.
- Members: 89 generated stub markers in `src/Quire.Engine/Generated/Mirror/` (66 with `=> throw` bodies: 50 `IEngine`, 5 `EngMailbox`, 4 `ComponentHelpers`, 4 `RedefInfo`, 3 `AlgoInfo`; plus empty-body constructors/`Dispose` and 17 fields). No member was implemented.
- Release IL report: `python tools/validation/release_il.py --base origin/main --project Quire.Engine --all` → FAIL on the completeness audit: 786 checked, 0 exact, 3 missing; 657 failures are Quire-only types with no Mathcad counterpart (`<>z__ReadOnlyArray`1`, interpreter internals), and 104 are stubs or Quire-implemented `Factory` members that differ from iengine. Without `--all` nothing in the project changed, so the default gate has no changed members to judge.
- Mathcad `iengine` is C++/CLI (MSVC 19.51.36246; D19/D20). The C# project cannot reproduce its IL. Evidence from `iengine.il`:
  - 51 of the 136 `Engine.*` methods carry `modopt(IsLong)` on `int32` parameters; Roslyn cannot emit that modifier.
  - Trivial accessors and constructors (`AlgoInfo`, `RedefInfo`, `Entry`, `ComponentHelpers.Lock/Unlock`) use fat headers in MSVC (for example `.maxstack 1`). Roslyn emits tiny headers for those bodies, and `MethodAudit` reads tiny as `maxstack 8`.
  - `EngMailbox` has injected `GC.KeepAlive(this)` calls, C++ `~EngMailbox` cleanup, `try/finally` with `leave`, and `ValueType`-typed locals.
  - `IEngine` members are abstract in Mathcad. A C# abstract declaration would require 50 new `WorksheetEngine` implementations, which D21 rejects (the earlier engine lane found the same).
- Remaining mismatches: all 66 stubs stay open. None can match under the current C# project. The unlock is a C++/CLI `iengine` target (a `MixedMode/` project like `Quire.Engine.Utl`), which is a project-level decision, not a per-member change. `engutils-mgd` is already split out, so the MirrorGen restriction no longer blocks it.
- Follow-up (coordinator decision, option C): close Quire.Engine as blocked and do not park the 66 stubs. The C++/CLI follow-up is option A, a separate lane in `docs/mirror/work/lane-cppcli-migration.md` that ports `iengine` to a `MixedMode` `Quire.Engine.vcxproj`, citing the `modopt(IsLong)`, fat-header and `EngMailbox` findings above.
