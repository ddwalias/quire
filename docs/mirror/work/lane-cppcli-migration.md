# C++/CLI migration notes

## What works

- Keep the ordinary SDK-style `.csproj` as the production/reference project. Set `UseIJWHost` and have its Release target invoke the pinned MSVC 19.51.36246 MSBuild on a nested `MixedMode/<project>.vcxproj`, writing the mixed DLL over the SDK project's output. This lets .NET consumers use a normal `ProjectReference` while Release IL validation builds the same production artifact.
- The `.vcxproj` must set `PlatformToolset` to `v145`, `CLRSupport` to `NetCore`, `TargetFramework` to `net10.0-windows`, and build `Release|x64`. Use the installed Build Tools path from `QuireMsvcInstallDir`; never accept an arbitrary MSVC version.
- Add `.vcxproj` and wrapper `.csproj` paths through `docs/mirror/source-layout.json`, and list the wrapper in `Quire.slnx`. Add original-language targets to the C++/CLI table in `Rules.cs`; when an assembly is no longer deferred, remove its D5 deferral and add each managed type to `type-map.csv` and its source `[MirrorOf]` attribute. MethodAudit uses that reviewed binding to resolve both the member and the mixed artifact's compiler support output.
- C# consumers reference the wrapper project. The wrapper must build referenced C# projects first, capture their `ReferencePath` outputs and pass them to the C++ compiler with `/FU` through `ForcedUsingFiles`. This is how `Quire.Mcdepman` makes managed dependency types available to MSVC.
- Compare via `release_il.py --base main --project <project>`, which follows the wrapper and scans the mixed DLL. Toolset output is accepted under D19 only when the candidate's reviewed type bindings identify the original mixed-mode assembly; a mapped managed type in the candidate is what lets MethodAudit anchor those support rows.

## Per-assembly migration estimate

For each interim C# host, allow roughly 0.5 day to identify the assembly's managed and C++-artifact types and dependency closure; 0.5 day to add the wrapper, mixed project, source layout and consumer references; then 1–3 days per 20–40 managed methods to port idiomatically, compare Release IL and fix compiler-shape differences. Assemblies with native interfaces, callbacks, COM ownership or compiler-generated C++ templates need additional time for layouts and calling conventions. Treat each dependency boundary as a separate checkpoint; a useful initial slice is one small managed type that proves the mixed build and reviewed type binding before porting its consumers.

After a passing first slice, subsequent batches within the same assembly are usually 0.5–2 days each. Budget another 0.5 day to run the committed lane gate, resolve integration issues, and land. Re-estimate after the first 20–40 methods; this is a planning range, not a substitute for the per-assembly IL inventory.
