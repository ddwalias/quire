# Ptc.OleInterop C++/CLI migration checkpoint

- Owner: Orca task `task_9d94d27950a9`.
- Branch: `feature/codex-oleinterop-4`, rebased onto `origin/main` at `359f026e0`.
- Members: `OleSite::ConvertOleResult` and `OleSite::set_IsEditing` match Release IL. The explicit `value == true` comparison preserves the required `ldc.i4.1`/`bne.un` branch. The C++/CLI project builds directly from the `.vcxproj`; direct builds compile `Quire.Mirror` and `Quire.Core` references when the C# wrapper has not supplied them.
- Release IL: `.mirror-cache/release-il-1c7c09d1742a/release-il.json` (PASS, 90 checked, 27 generated stubs unfinished; candidate `.vcxproj`, selected `set_IsEditing`). The ConvertOleResult batch landed as `4fec3f380` after lane validation pass.
- Shared tool fix: startup support is exempt when its baseline declaration was already inexact; fix landed as `e457af181`.
- Remaining mismatches: 27 unfinished OleInterop members, including `PtcOleInteropHelper.GetOleObject`, `PSiteDestructor.Release`, the native pointer scopes and bodies in `OleSite`, `Dispose`/`ReleaseResources`, and module helpers. Then implement the four blocked `ExcelComponent` members.
