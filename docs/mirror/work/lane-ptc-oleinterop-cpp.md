# Ptc.OleInterop C++/CLI migration checkpoint

- Owner: Orca task `task_9d94d27950a9`.
- Branch: `feature/codex-oleinterop-4`, rebased onto `origin/main` at `359f026e0`.
- Members: `OleSite::ConvertOleResult` now matches Release IL. The C++/CLI project can build directly from the `.vcxproj`; direct builds compile the `Quire.Mirror` and `Quire.Core` references when the C# wrapper has not supplied them.
- Release IL: `.mirror-cache/release-il-40f2489f0b82/release-il.json` (PASS, 89 checked, 28 generated stubs unfinished; run against the `.vcxproj` with the candidate judge).
- Shared tool fix: startup support is exempt when its baseline declaration was already inexact; tool commit `7af8af7ee7bb846db5c02ff0c9017485b8e787a3` is separate for maintainer cherry-pick.
- Remaining mismatches: 28 unfinished OleInterop members, including `PtcOleInteropHelper.GetOleObject`, `PSiteDestructor.Release`, the native pointer scopes and bodies in `OleSite`, `Dispose`/`ReleaseResources`, and module helpers. Then implement the four blocked `ExcelComponent` members.
