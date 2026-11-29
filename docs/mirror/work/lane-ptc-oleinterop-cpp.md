# Ptc.OleInterop C++/CLI migration checkpoint

- Owner: Codex, branch `feature/codex-oleinterop-2`.
- Members attempted: `PtcOleInterop.OleEventArgs` as the compiler and mapping slice; the complete assembly inventory is `OleEventArgs`, `PtcOleInteropHelper`, `PSiteDestructor`, `OleSite`, and nested `OleSite.POleEventDelegate` (plus `OleEventDelegate`).
- Release build: pinned MSVC 19.51.36246 succeeds with 0 warnings and 0 errors.
- Release IL report: `.mirror-cache/release-il-00582d87f890/release-il.json` (FAIL, 82 checked; `OleEventArgs::.ctor` matches. There are 29 failures in C++/CLI module startup/helper bodies and 64 unpaired generated/support rows; 1 MSVC toolset support row is explicitly reported as unverifiable under D19).
- Remaining mismatches: align the mixed-mode runtime support methods with the original build, port `PtcOleInteropHelper`, `PSiteDestructor`, `OleSite`, `OleSite.POleEventDelegate` and `OleEventDelegate`, then implement `ChartContainerModel`, `ExcelContainerModel` and `OleObjectModel` constructors and `OleSiteManager.DisposeOleSiteInstances` in the ExcelComponent source. The target lane gate has not passed and none of these remaining members is claimed complete.
