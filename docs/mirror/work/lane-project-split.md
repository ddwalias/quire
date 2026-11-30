# Project split plan

One project per original assembly, in the D20 target name. File counts are current source files to move (generated `.g.cs` plus hand-written `.cs`); generated props/project files are excluded. Dependencies list direct mapped Mathcad assembly references; Mpl compiler prerequisites are noted separately.

| Split order | Current host | Original assembly → project | Files | Language | Dependencies |
|---:|---|---|---:|---|---|
| 1 | `Quire.Mpl.Modules` | `MplConstants` → `Quire.MplConstants` | 1 | Mpl | `Quire.Mpl` |
| 2 | `Quire.Mpl.Modules` | `Mpl` → `Quire.MplModule` | 5 | Mpl | `Quire.Mpl` |
| 3 | `Quire.Mpl.Modules` | `MplPrelude` → `Quire.MplPrelude` | 6 | Mpl | `Quire.Mpl` |
| 4 | `Quire.Mpl.Modules` | `MplPrimitives` → `Quire.MplPrimitives` | 1 | Mpl | `Quire.Mpl` |
| 5 | `Quire.Mpl.Modules` | `MplSexpr` → `Quire.MplSexpr` | 16 | Mpl | `Quire.Mpl` |
| 6 | `Quire.Mpl.Modules` | `Hashtable` → `Quire.Hashtable` | 3 | Mpl | `Quire.Mpl`, `Quire.MplPrelude` |
| 7 | `Quire.Mpl.Modules` | `McdRun` → `Quire.McdRun` | 42 | Mpl | `Quire.Mpl`, `Quire.MplPrelude` |
| 8 | `Quire.Mpl.Modules` | `McdStaticUnitSystem` → `Quire.McdStaticUnitSystem` | 1 | Mpl | `Quire.Mpl`, `Quire.MplPrelude` |
| 9 | `Quire.Mpl.Modules` | `MplMacro` → `Quire.MplMacro` | 1 | Mpl | `Quire.Mpl`, `Quire.MplPrelude` |
| 10 | `Quire.Mpl.Modules` | `MplUnitSystemSI` → `Quire.MplUnitSystemSI` | 1 | Mpl | `Quire.Mpl`, `Quire.MplConstants`, `Quire.MplPrelude` |
| 11 | `Quire.Mpl.Modules` | `McdStaticUnitSystemCGS` → `Quire.McdStaticUnitSystemCGS` | 1 | Mpl | `Quire.McdRun`, `Quire.McdStaticUnitSystem`, `Quire.Mpl`, `Quire.MplPrelude` |
| 12 | `Quire.Mpl.Modules` | `McdStaticUnitSystemNone` → `Quire.McdStaticUnitSystemNone` | 1 | Mpl | `Quire.McdRun`, `Quire.Mpl` |
| 13 | `Quire.Mpl.Modules` | `McdStaticUnitSystemSI` → `Quire.McdStaticUnitSystemSI` | 1 | Mpl | `Quire.McdRun`, `Quire.McdStaticUnitSystem`, `Quire.Mpl`, `Quire.MplPrelude` |
| 14 | `Quire.Mpl.Modules` | `McdStaticUnitSystemMKS` → `Quire.McdStaticUnitSystemMKS` | 1 | Mpl | `Quire.McdRun`, `Quire.McdStaticUnitSystemSI`, `Quire.Mpl` |
| 15 | `Quire.Mpl.Modules` | `McdStaticUnitSystemUS` → `Quire.McdStaticUnitSystemUS` | 1 | Mpl | `Quire.McdRun`, `Quire.McdStaticUnitSystemSI`, `Quire.Mpl` |
| 16 | `Quire.Efi` | `EfiAffine` → `Quire.EfiAffine` | 1 | Mpl | `Quire.Mpl` |
| 17 | `Quire.Efi` | `EfiBessel` → `Quire.EfiBessel` | 1 | Mpl | `Quire.Mpl` |
| 18 | `Quire.Efi` | `EfiData` → `Quire.EfiData` | 1 | Mpl | `Quire.Mpl` |
| 19 | `Quire.Efi` | `EfiDebug` → `Quire.EfiDebug` | 1 | Mpl | `Quire.Mpl` |
| 20 | `Quire.Efi` | `EfiFinance` → `Quire.EfiFinance` | 1 | Mpl | `Quire.Mpl` |
| 21 | `Quire.Efi` | `EfiFourier` → `Quire.EfiFourier` | 1 | Mpl | `Quire.Mpl` |
| 22 | `Quire.Efi` | `EfiIO` → `Quire.EfiIO` | 1 | Mpl | `Quire.Mpl` |
| 23 | `Quire.Efi` | `EfiImage` → `Quire.EfiImage` | 1 | Mpl | `Quire.Mpl` |
| 24 | `Quire.Efi` | `EfiSignal` → `Quire.EfiSignal` | 1 | Mpl | `Quire.Mpl` |
| 25 | `Quire.Efi` | `EfiSixsigma` → `Quire.EfiSixsigma` | 1 | Mpl | `Quire.Mpl` |
| 26 | `Quire.Efi` | `EfiSpecial` → `Quire.EfiSpecial` | 1 | Mpl | `Quire.Mpl` |
| 27 | `Quire.Efi` | `EfiStatistics` → `Quire.EfiStatistics` | 1 | Mpl | `Quire.Mpl` |
| 28 | `Quire.Efi` | `EfiWavelets` → `Quire.EfiWavelets` | 1 | Mpl | `Quire.Mpl` |
| 29 | `Quire.Efi` | `efiutl` → `Quire.Efiutl` | 18 | CppCli | `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Native.Utl` |
| 30 | `Quire.Efi` | `efidebug_` → `Quire.EfidebugImpl` | 1 | CppCli | `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` |
| 31 | `Quire.Efi` | `efispecial_` → `Quire.EfispecialImpl` | 1 | CppCli | `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl` |
| 32 | `Quire.Efi` | `efibessel_` → `Quire.EfibesselImpl` | 3 | CppCli | `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl` |
| 33 | `Quire.Efi` | `efigraphics_` → `Quire.EfigraphicsImpl` | 3 | CppCli | `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Native.Creo3dfit` |
| 34 | `Quire.Efi` | `eficore_` → `Quire.EficoreImpl` | 6 | CppCli | `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl` |
| 35 | `Quire.Efi` | `efisymbolics_` → `Quire.EfisymbolicsImpl` | 6 | CppCli | `Quire.Efiutl`, `Quire.Engine.Utl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl`, `Quire.Native.Utl` |
| 36 | `Quire.Efi` | `EfiCore` → `Quire.EfiCore` | 1 | Mpl | `Quire.EficoreImpl`, `Quire.Hashtable`, `Quire.McdRun`, `Quire.Mpl`, `Quire.MplPrelude` |
| 37 | `Quire.Efi` | `EfiGraphics` → `Quire.EfiGraphics` | 1 | Mpl | `Quire.EfigraphicsImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.MplPrelude` |
| 38 | `Quire.Efi` | `EfiSymbolicsMacros` → `Quire.EfiSymbolicsMacros` | 1 | Mpl | `Quire.EfisymbolicsImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.MplMacro`, `Quire.MplPrelude` |
| 39 | `Quire.Efi` | `EfiSymbolicsLabels` → `Quire.EfiSymbolicsLabels` | 6 | Mpl | `Quire.EfisymbolicsImpl`, `Quire.Engine.Utl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.MplPrelude` |
| 40 | `Quire.Efi` | `efiio-csharp` → `Quire.EfiioCsharp` | 9 | CSharp | `Quire.EficoreImpl`, `Quire.Mpl` |
| 41 | `Quire.Efi` | `efimatrix_` → `Quire.EfimatrixImpl` | 24 | CppCli | `Quire.EficoreImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl`, `Quire.Native.Utl` |
| 42 | `Quire.Efi` | `EfiMatrix` → `Quire.EfiMatrix` | 1 | Mpl | `Quire.EfiCore`, `Quire.EficoreImpl`, `Quire.EfimatrixImpl`, `Quire.McdRun`, `Quire.Mpl` |
| 43 | `Quire.Efi` | `EfiSymbolicsMap` → `Quire.EfiSymbolicsMap` | 2 | Mpl | `Quire.EfiSymbolicsLabels`, `Quire.EfisymbolicsImpl`, `Quire.Engine.Utl`, `Quire.Hashtable`, `Quire.Mpl`, `Quire.MplPrelude` |
| 44 | `Quire.Efi` | `efifourier_` → `Quire.EfifourierImpl` | 8 | CppCli | `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl` |
| 45 | `Quire.Efi` | `eficalculus_` → `Quire.EficalculusImpl` | 9 | CppCli | `Quire.EficoreImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl` |
| 46 | `Quire.Efi` | `efidiffeq_` → `Quire.EfidiffeqImpl` | 24 | CppCli | `Quire.EficoreImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl` |
| 47 | `Quire.Efi` | `efiio_` → `Quire.EfiioImpl` | 130 | CppCli | `Quire.EfiioCsharp`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl`, `Quire.Native.EfistatsciImpl` |
| 48 | `Quire.Efi` | `EfiCalculus` → `Quire.EfiCalculus` | 1 | Mpl | `Quire.EficalculusImpl`, `Quire.Mpl` |
| 49 | `Quire.Efi` | `EfiDiffEQ` → `Quire.EfiDiffEQ` | 1 | Mpl | `Quire.EfidiffeqImpl`, `Quire.EfimatrixImpl`, `Quire.McdRun`, `Quire.Mpl` |
| 50 | `Quire.Efi` | `efiimage_` → `Quire.EfiimageImpl` | 3 | CppCli | `Quire.EfifourierImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.EfifourierImpl`, `Quire.Efiutl`, `Quire.Native.EfistatsciImpl` |
| 51 | `Quire.Efi` | `efisignal_` → `Quire.EfisignalImpl` | 3 | CppCli | `Quire.EficoreImpl`, `Quire.EfifourierImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.EfifourierImpl`, `Quire.Efiutl`, `Quire.Native.EfistatsciImpl` |
| 52 | `Quire.Efi` | `efistatistics_` → `Quire.EfistatisticsImpl` | 6 | CppCli | `Quire.EfifourierImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.EfifourierImpl`, `Quire.Efiutl`, `Quire.Native.EfistatsciImpl` |
| 53 | `Quire.Efi` | `efiwavelets_` → `Quire.EfiwaveletsImpl` | 11 | CppCli | `Quire.EfifourierImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.EfifourierImpl`, `Quire.Efiutl` |
| 54 | `Quire.Efi` | `efiplot_` → `Quire.EfiplotImpl` | 62 | CSharp | `Quire.EfiMatrix`, `Quire.EficalculusImpl`, `Quire.EficoreImpl`, `Quire.EfigraphicsImpl`, `Quire.Efiutl`, `Quire.Mpl` |
| 55 | `Quire.Efi` | `EfiSymbolicsLexer` → `Quire.EfiSymbolicsLexer` | 325 | Mpl | `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsMacros`, `Quire.EfiSymbolicsMap`, `Quire.EfisymbolicsImpl`, `Quire.Engine.Utl`, `Quire.Hashtable`, `Quire.Mpl`, `Quire.MplPrelude` |
| 56 | `Quire.Efi` | `EfiPlot` → `Quire.EfiPlot` | 1 | Mpl | `Quire.EfiMatrix`, `Quire.EfiplotImpl`, `Quire.Mpl`, `Quire.MplPrelude` |
| 57 | `Quire.Efi` | `efifitting_` → `Quire.EfifittingImpl` | 15 | CppCli | `Quire.EficoreImpl`, `Quire.EfiimageImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.EfimatrixImpl`, `Quire.Efiutl` |
| 58 | `Quire.Efi` | `EfiSymbolicsParser` → `Quire.EfiSymbolicsParser` | 29 | Mpl | `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsLexer`, `Quire.EfiSymbolicsMacros`, `Quire.EfimatrixImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.MplPrelude` |
| 59 | `Quire.Efi` | `EfiFitting` → `Quire.EfiFitting` | 1 | Mpl | `Quire.EfifittingImpl`, `Quire.Mpl` |
| 60 | `Quire.Efi` | `efifinance_` → `Quire.EfifinanceImpl` | 3 | CppCli | `Quire.EfifittingImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl` |
| 61 | `Quire.Efi` | `EfiSymbolicsEmitter` → `Quire.EfiSymbolicsEmitter` | 11 | Mpl | `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsLexer`, `Quire.EfiSymbolicsMacros`, `Quire.EfiSymbolicsMap`, `Quire.EfiSymbolicsParser`, `Quire.EfimatrixImpl`, `Quire.EfisymbolicsImpl`, `Quire.Engine.Utl`, `Quire.Hashtable`, `Quire.McdRun`, `Quire.Mpl`, `Quire.MplPrelude` |
| 62 | `Quire.Efi` | `efisolver_` → `Quire.EfisolverImpl` | 16 | CppCli | `Quire.EficalculusImpl`, `Quire.EficoreImpl`, `Quire.EfifittingImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.Efiutl` |
| 63 | `Quire.Efi` | `efidata_` → `Quire.EfidataImpl` | 21 | CppCli | `Quire.EficalculusImpl`, `Quire.EfifittingImpl`, `Quire.EfistatisticsImpl`, `Quire.Efiutl`, `Quire.Engine.Misc`, `Quire.Mpl`, `Quire.MplModule`<br>native: `Quire.EfifittingImpl`, `Quire.EfistatisticsImpl`, `Quire.Efiutl` |
| 64 | `Quire.Efi` | `EfiSolver` → `Quire.EfiSolver` | 1 | Mpl | `Quire.EficoreImpl`, `Quire.EfisolverImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.MplPrelude` |
| 65 | `Quire.Efi` | `EfiSymbolics` → `Quire.EfiSymbolics` | 1 | Mpl | `Quire.EfiSymbolicsEmitter`, `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsLexer`, `Quire.EfiSymbolicsMap`, `Quire.EfiSymbolicsParser`, `Quire.EficoreImpl`, `Quire.EfisymbolicsImpl`, `Quire.Hashtable`, `Quire.McdRun`, `Quire.Mpl`, `Quire.MplPrelude` |
| 66 | `Quire.Efi` | `efisixsigma_` → `Quire.EfisixsigmaImpl` | 36 | CSharp | `Quire.EfidataImpl`, `Quire.EfifittingImpl`, `Quire.EfimatrixImpl`, `Quire.EfistatisticsImpl`, `Quire.Efiutl`, `Quire.Mpl` |
| 67 | `Quire.Mcd` | `McdDynamicEfi` → `Quire.McdDynamicEfi` | 1 | Mpl | `Quire.EfiCore`, `Quire.EfiDebug`, `Quire.EfiDiffEQ`, `Quire.EfiGraphics`, `Quire.EfiMatrix`, `Quire.EfibesselImpl`, `Quire.EficoreImpl`, `Quire.EfidataImpl`, `Quire.EfidebugImpl`, `Quire.EfidiffeqImpl`, `Quire.EfifinanceImpl`, `Quire.EfifittingImpl`, `Quire.EfifourierImpl`, `Quire.EfigraphicsImpl`, `Quire.EfiimageImpl`, `Quire.EfiioImpl`, `Quire.EfimatrixImpl`, `Quire.EfiplotImpl`, `Quire.EfisignalImpl`, `Quire.EfisixsigmaImpl`, `Quire.EfispecialImpl`, `Quire.EfistatisticsImpl`, `Quire.EfiwaveletsImpl`, `Quire.McdRun`, `Quire.Mpl` |
| 68 | `Quire.Mcd` | `McdEfi` → `Quire.McdEfi` | 1 | Mpl | `Quire.Mpl` |
| 69 | `Quire.Mcd` | `McdTranslator` → `Quire.McdTranslator` | 1 | Mpl | `Quire.Automationmgd`, `Quire.Componentsmgd`, `Quire.EfiSymbolics`, `Quire.EfiSymbolicsParser`, `Quire.EficoreImpl`, `Quire.EfigraphicsImpl`, `Quire.EfimatrixImpl`, `Quire.EfiplotImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.MplPrelude` |
| 70 | `Quire.Mcd` | `McdUnitSystemCGS` → `Quire.McdUnitSystemCGS` | 1 | Mpl | `Quire.McdRun`, `Quire.McdStaticUnitSystemCGS`, `Quire.Mpl` |
| 71 | `Quire.Mcd` | `McdUnitSystemNone` → `Quire.McdUnitSystemNone` | 1 | Mpl | `Quire.McdRun`, `Quire.McdStaticUnitSystemNone`, `Quire.Mpl` |
| 72 | `Quire.Mcd` | `McdUnitSystemSI` → `Quire.McdUnitSystemSI` | 1 | Mpl | `Quire.EficoreImpl`, `Quire.EfimatrixImpl`, `Quire.McdRun`, `Quire.McdStaticUnitSystemSI`, `Quire.Mpl`, `Quire.MplPrelude` |
| 73 | `Quire.Mcd` | `McdUnitSystemMKS` → `Quire.McdUnitSystemMKS` | 1 | Mpl | `Quire.McdRun`, `Quire.McdStaticUnitSystemMKS`, `Quire.McdUnitSystemSI`, `Quire.Mpl` |
| 74 | `Quire.Mcd` | `McdUnitSystemUS` → `Quire.McdUnitSystemUS` | 1 | Mpl | `Quire.McdRun`, `Quire.McdStaticUnitSystemUS`, `Quire.McdUnitSystemSI`, `Quire.Mpl` |
| 75 | `Quire.Engine.Native` | `mspcons-mgd` → `Quire.MspconsMgd` | 8 | CppCli | `Quire.EngutilsMgd` |
| 76 | `Quire.Engine.Native` | `mccore12` → `Quire.Mccore12` | 37 | CppCli | `Quire.EfisymbolicsImpl`, `Quire.Engine`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.Mcdepman`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`<br>native: `Quire.Native.Engutils`, `Quire.Native.Mcaduser`, `Quire.Native.Mctranslator`, `Quire.Native.Mshex`, `Quire.Native.Msmpl`, `Quire.Native.Utl` |
| 77 | `Quire.Engine.Native` | `msgen` → `Quire.Msgen` | 67 | CppCli | `Quire.Mpl`, `Quire.Mpl.Emit`<br>native: `Quire.Native.Mshex` |
| 78 | `Quire.Engine.Native` | `mslisp` → `Quire.Mslisp` | 71 | CppCli | `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.MspconsMgd`<br>native: `Quire.Native.Utl` |
| 79 | `Quire.Engine.Native` | `mcfront12` → `Quire.Mcfront12` | 52 | CppCli | `Quire.AutomationPrivate`, `Quire.Automationmgd`, `Quire.Engine`, `Quire.Engine.Misc`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.Interop.Mathcad`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mpl`, `Quire.Mslisp`, `Quire.MspconsMgd`<br>native: `Quire.Native.Mspcons`, `Quire.Native.Msprolog`, `Quire.Native.Utl` |

## Split sequence

1. `Quire.Mpl.Modules`: 15 Mpl assemblies, sorted by dependency leaves and then file count.
2. `Quire.Efi`: Mpl, C++/CLI, and C# assemblies, sorted by dependency leaves and then file count.
3. `Quire.Mcd`: Mpl assemblies, sorted by dependency leaves and then file count.
4. `Quire.Engine.Native`: split its five remaining C++/CLI assemblies into their D20 projects; the consolidated project is removed.

Every Mpl module also depends on the Mpl compiler chain (`Quire.Mpl.Emit`, `Quire.Mpl`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, and `Quire.Native.Msmpl`). Mpl source build integration and C++/CLI `.vcxproj` source migration follow later; interim projects are marked in `assembly-map.json` as required by [D-interim-split](../decisions.md).

## Checkpoint: Mpl.Modules

- Owner: `task_f41d3eea1cba`; branch `feature/codex-split`.
- Members: 15 Mpl assemblies; 82 generated source files moved into one project per assembly.
- Release IL: PASS, candidate judge; [report](../../../.mirror-cache/release-il-add2dca7b6f3/release-il.json). No exact methods changed verdict; 530 generated stubs and 119 unpaired source members remain unfinished.
- Remaining mismatches: none. The Efi and Mcd split commits are on `origin/main`; the Engine.Native split is ready on `feature/split-engine-native`.

## Checkpoint: Engine.Native

- Owner: `task_145ae57822aa`; branch `feature/split-engine-native`.
- Members: five C++/CLI assemblies; 235 generated source files moved. Mixed-mode Release targets remain enabled with C# reference assemblies for project consumers.
- Release IL: PASS, 1,516 checked, no failures or verdict changes; [report](../../../.mirror-cache/release-il-5597befe02ee/release-il.json).
- Mpl follow-up: all 14 requested interim hosts ran; 0 methods checked, 646 unverified; [report](../../../.mirror-cache/release-il-b504d9492b78/release-il.json).
