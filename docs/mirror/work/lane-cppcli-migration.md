# C++/CLI mirror migration notes

This spike records the path that worked for `Quire.Ptc.OleInterop`, an original C++/CLI
assembly. It complements the smaller project/declaration spikes in `lane-mcdepman-cpp.md` and
the native body work in `lane-goto-shard4-cpp.md`. Two hosting patterns are now documented:
the wrapper `.csproj` used by `Quire.Mcdepman`, and the split, own-project mapping used by
`Quire.Ptc.OleInterop`.

## Wrapper project pattern (Mcdepman)

- Keep the ordinary SDK-style `.csproj` as the production/reference project. Set `UseIJWHost`
  and have its Release target invoke the pinned MSVC 19.51.36246 MSBuild on a nested
  `MixedMode/<project>.vcxproj`, writing the mixed DLL over the SDK project's output. This lets
  .NET consumers keep a normal `ProjectReference` while Release IL validation scans the mixed
  artifact.
- Set `PlatformToolset=v145`, `CLRSupport=NetCore`, `TargetFramework=net10.0-windows`, and
  build `Release|x64`. Use the installed Build Tools from `QuireMsvcInstallDir`; do not accept
  an arbitrary MSVC version.
- Put the wrapper and `.vcxproj` in source layout and `Quire.slnx`. Add original-language
  targets to the C++/CLI table in `Rules.cs`; remove D5 deferral only when ready, and bind each
  managed type through `type-map.csv` and source `MirrorOf` attributes. The gate uses those
  bindings to pair managed members and compiler support output.
- Build the referenced C# projects before MSVC and pass their `ReferencePath` outputs to the
  C++ compiler with `/FU`. A type implementing an interface with a WPF signature such as
  `System.Windows.Int32Rect` also needs desktop `WindowsBase.dll` in `ForcedUsingFiles`; silence
  duplicate-reference warning C5271 while retaining the desktop assembly.
- C++/CLI implements `IDisposable.Dispose` with a destructor (`~Type()`); a method literally
  named `Dispose` is reserved and does not satisfy the interface. Compare the wrapper with
  `release_il.py --base main --project <project>`.

## What worked

- Give the mirror its own `.vcxproj`, solution entry, assembly mapping, and source-layout entry
  (`split: true`, `language: CppCli`). C# consumers reference the mixed-mode assembly through
  their project references; `dotnet build` does not build a `.vcxproj`.
- Keep the C++/CLI project self-buildable. This project builds `Quire.Mirror` and `Quire.Core`
  when no dependency paths are passed, and the release gate supplies the matching references
  when it builds a candidate in a temporary directory.
- Target the pinned `v145` MSVC installation (D19, 19.51.36246). Use the production
  `Release|x64` configuration and the project's real `TargetName`; do not compare Debug IL.
- C++14 plus asynchronous exception handling reproduced the helper and destructor bodies in
  this assembly. Managed helpers, native vtable calls, and COM lifetime calls can be expressed
  directly in C++/CLI, but source-level pointer scope and const qualification affect emitted
  calli signatures. For example, `GetExtent` required `int* const` on the native interface
  signature to emit both expected `IsConst` modifiers.
- Release IL comparison can verify these members with the direct `.vcxproj` candidate path:

  ```powershell
  python tools/validation/release_il.py --base main --project Quire.Ptc.OleInterop `
    --candidate-vcxproj src/Quire.Ptc.OleInterop/MixedMode/Quire.Ptc.OleInterop.vcxproj
  ```

  `lane_merge.py` runs the full production gate, including the native object-code checks, then
  repeats validation when `main` moves. Use it for landing; a focused `release_il.py` result is
  only the member-batch checkpoint.

## Gate requirements and limits

- `release_il.py --candidate-vcxproj` invokes the pinned MSBuild, builds Release assemblies,
  inventories the candidate, and compares selected or changed managed members with Mathcad.
  It reports compiler-support rows without Mathcad counterparts separately. Never commit
  original binaries, reference IL, or decompiler output; keep them in `.mirror-cache`.
- `native_gate.py` also inspects the native object/link output when `lane_merge.py` validates a
  mixed-mode project. The C++/CLI DLL must carry the pinned linker signature and match native
  bodies that have Mathcad counterparts.
- Treat calli signatures, custom modifiers, local slots, array shapes, branch targets, exception
  regions, and mapped type identities as exact. A managed type map cannot map a native-only
  struct. The parked `OleSite::.ctor` currently differs only on `_pole_img_hnd`'s field-token
  owner identity: candidate `[quire.ptc.oleinterop]POleBitmapHND_st*`, baseline
  `[ptc.oleinterop]POleBitmapHND_st*`; the candidate spelling is MethodAudit's rendering of
  the native struct's owner module, despite both project files targeting `Quire.Ptc.OleInterop`.
  This is a tool normalization gap for the maintainer to resolve.
- Some compiler startup rows are exact only when the baseline row is structurally exact; the
  startup-row rule for that case is already on main (`e457af181`). This does not exempt changed
  managed bodies or native code.
- The startup support rule on main classifies paired `LanguageSupport`,
  `_CPPCLI_IMPL_DETAILS`, `gcroot<...>`, `?A0x...`, and module startup/helper rows as D19
  compiler support only when pinned MSVC output differs from Mathcad's older compiler. Exact
  startup rows remain exactness obligations; rebase before diagnosing them.

## Per-assembly estimate

| Step | Typical effort | Work |
| --- | ---: | --- |
| Scaffold and wire the project | 0.5–1 day | Add the `.vcxproj`, mappings, solution entry, consumer references, and direct Release build. |
| Inventory and implement straightforward members | 1–3 days | Read original Release IL, establish type/ordinal order, then implement simple properties, delegates, and wrappers in small gated batches. |
| Recover native interop bodies | 2–5 days | Resolve pointer scopes, custom modifiers, array layouts, COM ownership, exception regions, and native signatures; estimates grow with each distinct ABI/helper family. |
| Full lane validation and landing | 0.5–1 day of engineering | Run the pinned full gate, resolve regressions, write the checkpoint, and land; shared queue time is additional elapsed time. |

For each interim C# host, allow about half a day to inventory managed and native-artifact types
and dependencies, half a day to add the wrapper or split project and consumer references, then
1–3 days per 20–40 straightforward managed members. A small mostly managed assembly is roughly
2–4 engineering days; an interop-heavy assembly with COM ownership, callbacks, native templates,
or exception regions can take 1–2 weeks. Add about half a day for the final committed full gate
and landing, excluding shared validation queue time. Re-estimate after the first complete native
ABI/body family and keep each dependency boundary as its own checkpoint.
