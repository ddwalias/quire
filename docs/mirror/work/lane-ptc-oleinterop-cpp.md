# Ptc.OleInterop C++/CLI migration checkpoint

- Owner: Orca task `task_9d94d27950a9`.
- Branch: `feature/codex-oleinterop-4`, based on `origin/main` at `f9f231182`.
- Members: `OleSite::ConvertOleResult`, `OleSite::set_IsEditing`, `OleSite::Run`, `PtcOleInteropHelper::GetOleObject`, and `PSiteDestructor::Release` match Release IL. The explicit `value == true` comparison preserves the required `ldc.i4.1`/`bne.un` branch. The native helper/destructor pair requires C++14 and asynchronous exception handling; the C++/CLI project builds directly from the `.vcxproj` and supplies `Quire.Mirror`/`Quire.Core` references when the wrapper has not.
- Release IL: `.mirror-cache/release-il-a2aa9d87d215/release-il.json` (PASS, 98 checked, 24 generated stubs unfinished; candidate `.vcxproj`, helper and destructor types). The ConvertOleResult batch landed as `4fec3f380`; the IsEditing batch landed as `2e0ef5324`; the Run batch is on main at `f9f231182`.
- Shared tool fix: startup support is exempt when its baseline declaration was already inexact; fix landed as `e457af181`.
- Remaining mismatches: 24 unfinished OleInterop members, including `OleSite::IsOutOfPlaceActive.get`, native pointer scopes and bodies in `OleSite`, `Dispose`/`ReleaseResources`, and module helpers. Then implement the four blocked `ExcelComponent` members.
