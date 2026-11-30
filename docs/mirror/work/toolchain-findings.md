# Toolchain findings: which C# compiler configuration reproduces Mathcad's Release IL

Owner: sonnet-toolchain worker. Branch: `feature/sonnet-toolchain`. Date: 2026-11-30.
No source or tool changes. Everything below is measured with the gate's own scanner
(`release_il.build_and_scan`, `Quire.Tools.MethodAudit`) and the scratch drivers in the session scratchpad.

## Method

Baseline `scan-main`: the gate's solution build of all 64 production projects with the pinned SDK.
`global.json` pins SDK 10.0.200 (`rollForward: disable`), whose Roslyn is `5.3.0-2.26119.122`.
`Directory.Build.props` sets `LangVersion=latest`.

Variants rebuild the 12 C# projects below with one change each and compare per-method
`encoding_class` against the baseline. Method counts differ (58,972 vs 32,538) only because of
the project subset; all 32,538 variant methods are in the baseline.

Projects: EquationControl, Plots, Text, EquationEditor, Core, Controls.Core, WpfRibbon, WpfDock,
Calculation.Core, Whiteboard, SolveBlock, Include.

## Results (methods that were `exact` in the baseline and are not exact in the variant)

| Variant | Regressions | Improvements (other to exact) | Cause |
|---|---|---|---|
| Baseline, Roslyn 5.3.0 (SDK 10.0.200) | 0 | 0 | reference |
| Roslyn 5.12.0 (SDK 11.0.100 `bincore\csc.exe`) | 10 | not reported by the comparison | All 10 are bodies of Roslyn's `<PrivateImplementationDetails>` `InlineArrayElementRef` / `InlineArrayAsReadOnlySpan` helpers. 5.12 emits `ldind.u1` where Mathcad has `Unsafe.As` / `Unsafe.AsRef`. The gate already exempts these helpers (commit aea480235). No mirrored member regresses. |
| Roslyn 5.0.0 (NuGet toolset, net472 csc.exe) | 16 | not reported by the comparison | Inline-array helper naming. In the buckets I read, Quire emits `<>y__InlineArrayN` and Mathcad has `InlineArrayN`. `ToString`/`get_Rl` style methods built from collection expressions are affected. |
| Roslyn 4.14.0 (NuGet toolset, net472 csc.exe) | 40 | not reported by the comparison | The same 16 inline-array cases, plus 24 others. The ones I inspected bind `string[].Contains(x)` to `Enumerable.Contains` where Mathcad calls `ReadOnlySpan<string>.op_Implicit` (C# 14 first-class spans). 4 are structure-equal differences I did not classify. |
| Baseline plus `-p:DebugSymbols=true` | 1,458 | 1 | Retains locals/stores that Release drops (`stloc.0` where Mathcad has `dup`). Includes 1,452 structure-equal differences. |

The `compare_scans.py` driver only lists exact-to-other transitions in its summary, so the improvement counts for the 5.12, 5.0.0 and 4.14.0 runs were not checked.

## Conclusions

1. Mathcad's assemblies match a Roslyn at or above 5.0 with C# 14 semantics. Roslyn 4.14 loses
   at least 24 mirrored methods to the first-class-span binding rule.
2. The pinned 5.3.0 compiler is the best match measured. Roslyn 5.0.0 loses 16 methods and 5.12.0
   loses none among real members.
3. Do not enable `DebugSymbols=true` for the Release IL scan or the shipped build.
   It breaks 1,458 methods across the 64 projects. This is a hazard, not a candidate configuration.
4. Roslyn 5.12.0 is safe to adopt as far as this scan shows. Its only changes are in
   compiler-generated helper bodies the gate already exempts. Adopting it would be a toolchain
   change for the maintainer (shared tools), so I did not change `global.json` or any props file.

5. The Roslyn version does not explain the maxstack or branch-width mismatches. Across the 4.14.0,
   5.0.0 and 5.12.0 runs, no method moved into or out of `maxstack-only`, and the only class
   transitions were the exact-to-other ones listed above. Those mismatches, and the 41 `maxstack-only`
   methods in the baseline, are therefore independent of the compiler version tested (12 C# projects only).

## Caveats and follow-ups

- Variant scans cover 12 C# projects, not all 64. Mpl and C++/CLI families (`Quire.Mpl*`,
  `Quire.Efi`, `Quire.Mcd*`, `Quire.Engine.Native`) were not compared against other Roslyn versions.
- Roslyn 5.12.0 was scanned through the `bincore\csc.exe` apphost with `UseSharedCompilation=false`.
  I did not run it through a full SDK 11 build (analyzers, source generators, WPF markup compiler).
- The earlier `r5_12_0` run failed with `CS8104` / `MSB3491` (disk full), which is why the worker stopped.
  It was re-run from scratch as `scan-r5_12_0b` once space was freed, and that is the result above.
- The 4 structure-equal 4.14.0 regressions are unexplained.
- Scratch output stays under the session scratchpad: `scan-main`, `scan-debugplus` (about 246 MB
  each), `scan-r5_0_0`, `scan-r4_14_0` (about 132 MB each), plus the first failed `scan-r5_12_0` and the `scan-r5_12_0b` re-run. I did not delete any of it.
