# C# `.maxstack` 3 vs 2 on the five layout-manager `FindClosestChild` methods

Investigation only. No `src/`, `tools/` or props files were changed. Scratch builds were made outside the repo and deleted.

## Question

Mathcad's Release IL for `Ptc.Controls.Internal.{Conjugate,Derivative,Integral,NthRoot,Vectorization}LayoutManager.FindClosestChild` declares `.maxstack 3`. Roslyn 5.3 (SDK 10.0.200) emits `.maxstack 2` for the same members. Which compiler produces 3?

**Answer: none of the compilers I could run produces 3.** Every compiler tested, from Roslyn 1.3.1 to Roslyn 11, and the .NET Framework `csc` in v2.0.50727 and v4.0.30319, emits 2 for the same IL. The cause is still open. The rest of this note gives the evidence and what it rules out.

## What differs

- **Only `.maxstack` differs.** I compiled a repro whose method body is the one currently in `src/Quire.Controls.EquationControl/Mirrored/Controls.Internal.ConjugateLayoutManager.cs`, with the same shapes (`_childItems[i].Rect.Contains(hitPoint)` through `ldelema`/`ldflda`, the `hitPoint.X < 0.0 || hitPoint.X < OperatorSymbolRect.Left` test with its `Rect` temp, and the `Width` test). Its Release IL, normalized for class names, is identical to Mathcad's `ConjugateLayoutManager.FindClosestChild` (same 115 instructions, same branch targets, same `valuetype` `LayoutItem` array element access, same `ldloca`/`stloc` temp for the `OperatorSymbolRect` getter). The only remaining differences are the `.maxstack` value and names.
- **The real peak stack depth is 2.** A flow-based count and a naive linear running count both give 2 for the Mathcad IL. A `Rect.Contains(Point)` call takes `&Rect` plus a `Point` struct (two stack entries). A `get_OperatorSymbolRect` call with an `ldarg.0` underneath gives two. I found no instruction sequence with three live entries.
- **The other four are not all the same body.** Normalized, Vectorization's `FindClosestChild` is identical to Conjugate's. NthRoot differs by one constant (`ldc.i4.0` vs `ldc.i4.1`). Derivative and Integral have larger bodies (Integral adds `new Point`/`new Rect`/`pop` code, and Derivative has different locals). I did not diff those two against a Roslyn build. All five are `.maxstack 3` in Mathcad, and the Conjugate body is the one I verified end to end.
- **Trivial-constructor evidence is weak.** Methods with no locals and small code use the tiny header, whose maxstack is implicitly 8 by the CLR, so `.maxstack 8` on trivial constructors says nothing about whether a rewriter touched fat headers.

## Compilers tested (maxstack for `ConjugateLayoutManager.FindClosestChild`)

Repro source: the Mathcad-shaped and Quire-shaped bodies in one file, with real `WindowsBase` `Point`/`Rect` and a `LayoutItem` struct array. Built with `/optimize+`, no debug symbols, against net10 or the Framework reference assemblies.

| Compiler | Version | maxstack |
|---|---|---|
| SDK `csc.dll`, 10.0.200 | Roslyn 5.3 | 2 |
| SDK `csc.dll`, 10.0.300 | Roslyn 5.x | 2 |
| SDK `csc.dll`, 11.0.100 | Roslyn 5.x / net11 | 2 |
| VS 18 MSBuild `Roslyn\csc.exe` | 5.1 (file 5.1200.26.50202) | 2 |
| `Microsoft.Net.Compilers.Toolset` 5.0.0 | Roslyn 5.0 | 2 |
| `Microsoft.Net.Compilers.Toolset` 4.11.0 | Roslyn 4.11 | 2 |
| `Microsoft.Net.Compilers.Toolset` 4.8.0 | Roslyn 4.8 | 2 |
| Roslyn API (`Microsoft.CodeAnalysis.CSharp`) 4.5.0 | Roslyn 4.5 | 2 |
| Roslyn API 4.0.0 | Roslyn 4.0 | 2 |
| Roslyn API 3.3.1 | Roslyn 3.3 | 2 |
| SDK `csc.dll`, 3.1.426 | Roslyn 3.8 | 2 |
| `CodeDom.Providers.DotNetCompilerPlatform` 2.0.0 (RoslynLatest) | Roslyn 2.x (version not checked) | 2 |
| `CodeDom.Providers.DotNetCompilerPlatform` 2.0.1 (RoslynLatest, file 2.9.0) | Roslyn 2.9 | 2 |
| `Microsoft.Net.Compilers` 2.6.1 (VS Shared packages) | Roslyn 2.6.1 | 2 |
| `CodeDom.Providers.DotNetCompilerPlatform` 2.0.1 (Roslyn45, file 1.3.1) | Roslyn 1.3.1 | 2 |
| SDK `csc.dll`, 2.1.403 and 2.1.816 (custom-type repro, not the WindowsBase repro) | Roslyn 2.x | 2 |
| .NET Framework `csc.exe`, v4.0.30319 | linker 11.0 | 2 |
| .NET Framework `csc.exe`, v2.0.50727 | linker 8.0 | 2 |

Not tested because the compilers are not installed or cannot be fetched offline: Roslyn 1.0–1.2, 2.0–2.5, 3.0–3.2, 3.4–3.7, 4.1–4.4, 4.6–4.7, 4.9–4.10, 4.12–4.13. The brackets above (1.3.1, 2.6.1, 2.9, 3.3.1, 3.8, 4.0, 4.5, 4.8, 4.11) make a gap in between unlikely, but I did not test it. Roslyn 4.14 and 5.12 were ruled out by the coordinator and I did not retest them. Roslyn 5.0 and 5.3 were observed again here, both giving 2.

Compiler options that do not change IL (`-debug:portable`, `-debug:embedded -deterministic`, `-nullable:enable`, `-langversion:latest`, `-features:strict`) also gave 2 with the SDK 10.0.200 csc.

One non-Release build (`-optimize-`, SDK 10.0.200) was also built and read, which breaks the Release-only rule in AGENTS.md. It is not used for any conclusion here. Its output was deleted.

## Compiler fingerprint of Mathcad's assembly

`Ptc.Controls.EquationControl.dll` from the install (read with `System.Reflection.Metadata`, and PE headers read directly):

- PE linker version 48.0 and OS 4.0, which is the value Roslyn writes. The old `csc` builds write 11.0 and 8.0.
- CLI metadata version `v4.0.30319` and CLI header 2.5, which is also what Roslyn writes.
- PE timestamp is a hash-like value, not a calendar date. That is the signature of a deterministic (`/deterministic`) build.
- `TargetFrameworkAttribute` is `.NETCoreApp,Version=v10.0`. The install's `MathcadPrime.runtimeconfig.json` also targets net10.0, so the build used a .NET 10-era SDK.
- `DebuggableAttribute` value 2 (`IgnoreSymbolStoreSequencePoints` only). That is an optimized build with no `DisableOptimizations`, consistent with Release IL. My repro Release builds also give 2.
- Synthesized type names are Roslyn style: `<Module>`, `<PrivateImplementationDetails>`, `<>c`, `<>O`, `<>c__DisplayClass114_0`.
- 5,558 methods, 138 compiler-style types.

So the assembly was produced by a Roslyn-based C# compiler, probably from the .NET 10 SDK line. That is the same family as our `csc` here. The compiler-era fingerprint does not explain the extra 1.

## Conclusions

1. No tested C# compiler, from Roslyn 1.3.1 through Roslyn 5.x and the legacy .NET Framework `csc`, produces `.maxstack 3` for the Mathcad IL of these five methods. Options that do not change IL do not change it either.
2. The Mathcad IL is equivalent to our Roslyn 5.3 output for this member, except `.maxstack`. The real peak depth is 2, so Mathcad's 3 is an over-declaration, not a computed need.
3. Since the fingerprint shows Roslyn, the likely explanations are (a) a post-compile step in PTC's build that recomputes or edits fat-header `.maxstack` (for example an IL rewriter or obfuscator), or (b) a Roslyn build not available here. I did not verify whether other fat-header Mathcad members in this assembly match Roslyn 5.3 exactly, including `.maxstack`. AGENTS.md assumes they do. If they do, a broad rewriter is unlikely, and a narrow one that touches only these five members would be unusual.

## Suggested next steps (not done here)

- Test a broader sample: find Mathcad fat-header C# methods whose real depth is 3 or more and whose Roslyn 5.3 build is already exact. If none is off by one in the other direction, the +1 is specific to these five methods. If some are off, a post-processor is more likely.
- Look for a build-time rewriter in the PTC toolchain or in the install (signing or obfuscation tools, a custom `.targets` file). Nothing like that was in the install directory listing I checked.
- If the team keeps these five parked, the `MirrorBlocked("maxstack")` marker on each stub is the correct record. Do not hand-write maxstack or add IL padding to force a match; that would not reproduce how Mathcad's build works.

## Evidence scope

- Repro sources and outputs were in the scratchpad and are deleted. The repro code is simple enough to recreate from the description above.
- The Mathcad IL was read from the ignored `.mirror-cache` via `tools/reference/reference.py --il`. No IL is copied into this note.
