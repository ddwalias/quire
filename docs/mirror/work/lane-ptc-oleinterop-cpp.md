# Ptc.OleInterop C++/CLI migration checkpoint

- Owner: Codex, branch `feature/codex-oleinterop-3`.
- Members: C++/CLI project, source mapping and consumer reference are in place. Exact bodies currently include `OleEventArgs::.ctor`, `OleSite::DisposeInstances`, the event accessors, `get_IsRunning`, `get_SiteCreated`, and `UpdateStorage`; the other authored members remain explicitly marked `MirrorStub` placeholders.
- Release build: pinned MSVC 19.51.36246 succeeds.
- Release IL report: `.mirror-cache/release-il-d90daf0496b7/release-il.json` (PASS, 116 checked; 86 exact; 29 unfinished stubs; 30 MSVC toolset support rows and 67 unpaired generated/support rows skipped under the gate rules).
- Remaining mismatches: 29 unfinished bodies in `PtcOleInteropHelper`, `PSiteDestructor` and `OleSite` (including its native pointer scopes, resource disposal and module helpers); then implement `ChartContainerModel`, `ExcelContainerModel` and `OleObjectModel` constructors and `OleSiteManager.DisposeOleSiteInstances` in the ExcelComponent source. The gate has not yet been run on the committed lane checkpoint.
