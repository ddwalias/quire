# Ptc.OleInterop C++/CLI migration checkpoint

- Owner: Orca task `task_9d94d27950a9`.
- Branch: `feature/codex-oleinterop-4`, based on `origin/main` at `22dec44c2`.
- Members: `OleSite::ConvertOleResult`, `OleSite::set_IsEditing`, `OleSite::Run`, `OleSite::get_ProgId`, `PtcOleInteropHelper::GetOleObject`, and `PSiteDestructor::Release` match Release IL. The explicit `value == true` comparison preserves the required `ldc.i4.1`/`bne.un` branch. The native helper/destructor pair requires C++14 and asynchronous exception handling; the C++/CLI project builds directly from the `.vcxproj` and supplies `Quire.Mirror`/`Quire.Core` references when the wrapper has not. `ProgId` needs a 260-character native buffer.
- Release IL: `.mirror-cache/release-il-fabf554defcd/release-il.json` (PASS, 99 checked, 23 generated stubs unfinished; candidate `.vcxproj`, selected `ProgId`). The helper/destructor batch landed as `22dec44c2`.
- Shared tool fix: startup support is exempt when its baseline declaration was already inexact; fix landed as `e457af181`.
- Remaining mismatches: 23 unfinished OleInterop members, including `OleSite::IsInPlaceActive.get`, `OleSite::IsOutOfPlaceActive.get`, other native pointer scopes and bodies, `Dispose`/`ReleaseResources`, and module helpers. Then implement the four blocked `ExcelComponent` members.
