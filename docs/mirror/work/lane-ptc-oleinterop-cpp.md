# Ptc.OleInterop C++/CLI migration checkpoint

- Owner: Orca task `task_9d94d27950a9`.
- Branch: `feature/codex-oleinterop-4`, based on `origin/main` at `0f6fe16a6`.
- Members: `OleSite::ConvertOleResult`, `OleSite::set_IsEditing`, `OleSite::Run`, `OleSite::get_ProgId`, `OleSite::UpdateLink`, `PtcOleInteropHelper::GetOleObject`, and `PSiteDestructor::Release` match Release IL. The explicit `value == true` comparison preserves the required `ldc.i4.1`/`bne.un` branch. The native helper/destructor pair requires C++14 and asynchronous exception handling; the C++/CLI project builds directly from the `.vcxproj` and supplies `Quire.Mirror`/`Quire.Core` references when the wrapper has not. `ProgId` needs a 260-character native buffer.
- Release IL: `.mirror-cache/release-il-58592e3870ff/release-il.json` (PASS, 100 checked, 22 generated stubs unfinished; candidate `.vcxproj`, selected `UpdateLink`). The helper/destructor batch landed as `22dec44c2`; the ProgId batch landed as `0f6fe16a6`.
- Shared tool fix: startup support is exempt when its baseline declaration was already inexact; fix landed as `e457af181`.
- Remaining mismatches: 22 unfinished OleInterop members, including `OleSite::IsInPlaceActive.get`, `OleSite::IsOutOfPlaceActive.get`, other native pointer scopes and bodies, `Dispose`/`ReleaseResources`, and module helpers. Then implement the four blocked `ExcelComponent` members.
