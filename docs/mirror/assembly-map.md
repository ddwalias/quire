# Assembly dependency map

Generated from installed Mathcad assembly metadata, PE imports and evaluated Release project references.
Snapshot: 2026-12-05T22:04:23+00:00; revision `4013c90e3c39`.

This is a planning aid for step 1 of the [five-step workflow](PLAN.md). It adds no validation step.

Each Mathcad assembly has one Quire target project; interim C# hosts are explicitly marked until the
Mpl or C++/CLI source build is ready ([D20](decisions.md)).
An arrow **A → B** means B depends on A: complete A before starting B. Frameworks and packages are
treated as available. Native DLLs are mirrored as native projects and share the completion order: a
stopgap import library does not make one available. They are outside the IL gate (D10). Mpl modules
also depend on the Mpl compiler
(`mplasb`, `mplrun`, `msgen`, `msclr`, and native ports of `msmpl` and `mshex`).

“Ready” concerns dependencies, not ownership. Check [WORK](WORK.md) before claiming files.

## Ready now

| Complete next | Language | Newly eligible assemblies |
|---|---|---|
| `Quire.Automation` | CSharp | None yet; other prerequisites remain |
| `Quire.AutomationPrivate` | CSharp | None yet; other prerequisites remain |
| `Quire.Core` | CSharp | `Quire.Calculation.Core`, `Quire.DevComponents.WpfRibbon`, `Quire.Media3D` |
| `Quire.DevComponents.WpfDock` | CSharp | None yet; other prerequisites remain |
| `Quire.EngNotebook.Automation` | CSharp | None yet; other prerequisites remain |
| `Quire.EngNotebookPlus.Automation` | CSharp | None yet; other prerequisites remain |
| `Quire.Engine.Misc` | CSharp | None yet; other prerequisites remain |
| `Quire.Interop.Mathcad` | CSharp | None yet; other prerequisites remain |
| `Quire.Interop.MathcadOld` | CSharp | None yet; other prerequisites remain |
| `Quire.Interop.VSInterfacesLib` | CSharp | None yet; other prerequisites remain |
| `Quire.Mpl.Emit` | CSharp | `Quire.Mpl` |
| `Quire.Native.Cryptomt` | Native | None yet; other prerequisites remain |
| `Quire.Native.Libgifmt` | Native | None yet; other prerequisites remain |
| `Quire.Native.Libjpegmt` | Native | None yet; other prerequisites remain |
| `Quire.Native.Libtiffmt` | Native | None yet; other prerequisites remain |
| `Quire.Native.Mshex` | Native | `Quire.Native.Engutils` |
| `Quire.Native.Mspcons` | Native | None yet; other prerequisites remain |
| `Quire.Native.Rtlcoremt` | Native | `Quire.Native.Utfstrmt` |
| `Quire.Native.Udata68` | Native | `Quire.Native.Ucore68` |
| `Quire.Native.Utl` | Native | `Quire.Engine.Utl`, `Quire.Native.EfisymbolicsUmgd`, `Quire.Native.Mcaduser` |
| `Quire.Native.Xercescmt` | Native | None yet; other prerequisites remain |
| `Quire.Native.ZlibNgmt` | Native | `Quire.Native.Libpngmt` |
| `Quire.Utils` | CSharp | None yet; other prerequisites remain |

## Completion order

Assemblies in a row can be worked on independently after every earlier dependency is complete.
The rows are dependency order, not a claim that any assembly is already complete.

| Wave | Assemblies |
|---|---|
| 1 | `Quire.Automation`, `Quire.AutomationPrivate`, `Quire.Core`, `Quire.DevComponents.WpfDock`, `Quire.EngNotebook.Automation`, `Quire.EngNotebookPlus.Automation`, `Quire.Engine.Misc`, `Quire.Interop.Mathcad`, `Quire.Interop.MathcadOld`, `Quire.Interop.VSInterfacesLib`, `Quire.Mpl.Emit`, `Quire.Native.Cryptomt` (native), `Quire.Native.Libgifmt` (native), `Quire.Native.Libjpegmt` (native), `Quire.Native.Libtiffmt` (native), `Quire.Native.Mshex` (native), `Quire.Native.Mspcons` (native), `Quire.Native.Rtlcoremt` (native), `Quire.Native.Udata68` (native), `Quire.Native.Utl` (native), `Quire.Native.Xercescmt` (native), `Quire.Native.ZlibNgmt` (native), `Quire.Utils` |
| 2 | `Quire.Calculation.Core`, `Quire.DevComponents.WpfRibbon`, `Quire.Engine.Utl`, `Quire.Media3D`, `Quire.Mpl`, `Quire.Native.EfisymbolicsUmgd` (native), `Quire.Native.Engutils` (native), `Quire.Native.Libpngmt` (native), `Quire.Native.Mcaduser` (native), `Quire.Native.Msprolog` (native), `Quire.Native.Ucore68` (native), `Quire.Native.Utfstrmt` (native) |
| 3 | `Quire.Controls.Core`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Baselibmt` (native), `Quire.Native.Creo3dfit` (native), `Quire.Native.I18nmt` (native), `Quire.Native.Ui18n68` (native) |
| 4 | `Quire.EquationEditor`, `Quire.Native.Asyncoremt` (native), `Quire.Native.CoretoolsSh` (native), `Quire.Native.I18nxmt` (native), `Quire.Native.Msmpl` (native) |
| 5 | `Quire.Controls.EquationControl`, `Quire.EfiAffine`, `Quire.EfiBessel`, `Quire.EfiData`, `Quire.EfiDebug`, `Quire.EfiFinance`, `Quire.EfiFourier`, `Quire.EfiIO`, `Quire.EfiImage`, `Quire.EfiSignal`, `Quire.EfiSixsigma`, `Quire.EfiSpecial`, `Quire.EfiStatistics`, `Quire.EfiWavelets`, `Quire.McdEfi`, `Quire.MplConstants`, `Quire.MplModule`, `Quire.MplPrelude`, `Quire.MplPrimitives`, `Quire.MplSexpr`, `Quire.Native.Dlmmgrmt` (native), `Quire.Ptc.OleInterop` |
| 6 | `Quire.Controls.Include`, `Quire.Controls.Text`, `Quire.Efiutl`, `Quire.Hashtable`, `Quire.McdRun`, `Quire.McdStaticUnitSystem`, `Quire.MplMacro`, `Quire.MplUnitSystemSI`, `Quire.Native.CoreutilsSh` (native), `Quire.Native.Srvcmgrmt` (native) |
| 7 | `Quire.Controls.Plots`, `Quire.Controls.Whiteboard`, `Quire.EfibesselImpl`, `Quire.EficoreImpl`, `Quire.EfidebugImpl`, `Quire.EfigraphicsImpl`, `Quire.EfispecialImpl`, `Quire.EfisymbolicsImpl`, `Quire.McdStaticUnitSystemCGS`, `Quire.McdStaticUnitSystemNone`, `Quire.McdStaticUnitSystemSI`, `Quire.Native.EfistatsciImpl` (native), `Quire.Native.Limanifestmt` (native), `Quire.Native.Mctranslator` (native) |
| 8 | `Quire.Controls.CollapsibleArea`, `Quire.Controls.SolveBlock`, `Quire.EfiCore`, `Quire.EfiGraphics`, `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsMacros`, `Quire.EfiioCsharp`, `Quire.EfimatrixImpl`, `Quire.McdStaticUnitSystemMKS`, `Quire.McdStaticUnitSystemUS`, `Quire.McdUnitSystemCGS`, `Quire.McdUnitSystemNone`, `Quire.Native.Licommonmt` (native) |
| 9 | `Quire.EfiMatrix`, `Quire.EfiSymbolicsMap`, `Quire.EficalculusImpl`, `Quire.EfidiffeqImpl`, `Quire.EfifourierImpl`, `Quire.EfiioImpl`, `Quire.McdUnitSystemSI`, `Quire.Native.Liappcoremt` (native), `Quire.Native.Lutilsmt` (native) |
| 10 | `Quire.EfiCalculus`, `Quire.EfiDiffEQ`, `Quire.EfiSymbolicsLexer`, `Quire.EfiimageImpl`, `Quire.EfiplotImpl`, `Quire.EfisignalImpl`, `Quire.EfistatisticsImpl`, `Quire.EfiwaveletsImpl`, `Quire.McdUnitSystemMKS`, `Quire.McdUnitSystemUS`, `Quire.Native.TeleconUtils` (native) |
| 11 | `Quire.EfiPlot`, `Quire.EfiSymbolicsParser`, `Quire.EfifittingImpl`, `Quire.Native.ExitloggerAppSh` (native) |
| 12 | `Quire.EfiFitting`, `Quire.EfiSymbolicsEmitter`, `Quire.EfidataImpl`, `Quire.EfifinanceImpl`, `Quire.EfisolverImpl`, `Quire.License.Plpf` |
| 13 | `Quire.Automationmgd`, `Quire.EfiSolver`, `Quire.EfiSymbolics`, `Quire.EfisixsigmaImpl`, `Quire.LicenseWizard` |
| 14 | `Quire.Automation.Native`, `Quire.Componentsmgd`, `Quire.EngutilsMgd`, `Quire.McdDynamicEfi` |
| 15 | `Quire.Engine`, `Quire.McdTranslator`, `Quire.MspconsMgd` |
| 16 | `Quire.Calculation`, `Quire.Mcdepman`, `Quire.Mslisp` |
| 17 | `Quire.Controls.ExcelComponent`, `Quire.Mccore12` |
| 18 | `Quire.Controls.Worksheet`, `Quire.Mcfront12` |
| 19 | `Quire.Controls`, `Quire.Mceng` |
| 20 | `Quire` |

## Hosts and support projects

A D2 host still holds assemblies whose target project does not exist yet in the original language.
Splitting one out means creating its target and moving its members in the same change.

| Project | Role | Mathcad assemblies it still hosts |
|---|---|---|
| `Quire.Efi` | D2 host | `efibessel_`, `eficalculus_`, `eficore_`, `efidata_`, `efidebug_`, `efifinance_`, `efifitting_`, `efifourier_`, `efigraphics_`, `efiio_`, `efimatrix_`, `efisignal_`, `efisolver_`, `efispecial_`, `efistatistics_`, `efisymbolics_`, `efiwavelets_` |
| `Quire.Mirror` | support (no Mathcad counterpart) | None |
| `Quire.Mpl.Runtime` | support (no Mathcad counterpart) | None |

## Native projects

| Target | Original | Imports from Mathcad DLLs | Imported by |
|---|---|---|---|
| `Quire.Native.Asyncoremt` | `asyncoremt.dll` | `Quire.Native.Baselibmt`, `Quire.Native.Rtlcoremt` | `Quire.License.Plpf`, `Quire.Native.CoreutilsSh`, `Quire.Native.Dlmmgrmt`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.Liappcoremt`, `Quire.Native.Licommonmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Srvcmgrmt` |
| `Quire.Native.Baselibmt` | `baselibmt.dll` | `Quire.Native.Rtlcoremt`, `Quire.Native.Utfstrmt` | `Quire.License.Plpf`, `Quire.Native.Asyncoremt`, `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.Dlmmgrmt`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.Liappcoremt`, `Quire.Native.Licommonmt`, `Quire.Native.Limanifestmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Srvcmgrmt`, `Quire.Native.TeleconUtils` |
| `Quire.Native.CoretoolsSh` | `coretools_sh.dll` | `Quire.Native.Baselibmt`, `Quire.Native.I18nmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Utfstrmt` | `Quire.License.Plpf`, `Quire.Native.CoreutilsSh`, `Quire.Native.ExitloggerAppSh`, `Quire.Ptc.OleInterop` |
| `Quire.Native.CoreutilsSh` | `coreutils_sh.dll` | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.Dlmmgrmt`, `Quire.Native.I18nmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Utfstrmt` | `Quire.License.Plpf`, `Quire.Native.ExitloggerAppSh` |
| `Quire.Native.Creo3dfit` | `creo3dfit.dll` | `Quire.Native.Ucore68` | `Quire.EfigraphicsImpl` |
| `Quire.Native.Cryptomt` | `cryptomt.dll` | None | `Quire.Native.ExitloggerAppSh` |
| `Quire.Native.Dlmmgrmt` | `dlmmgrmt.dll` | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Rtlcoremt` | `Quire.License.Plpf`, `Quire.Native.CoreutilsSh`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.Liappcoremt`, `Quire.Native.Licommonmt`, `Quire.Native.Limanifestmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Srvcmgrmt`, `Quire.Native.TeleconUtils` |
| `Quire.Native.EfistatsciImpl` | `efistatsci_.dll` | `Quire.Efiutl` | `Quire.EfiimageImpl`, `Quire.EfiioImpl`, `Quire.EfisignalImpl`, `Quire.EfistatisticsImpl` |
| `Quire.Native.EfisymbolicsUmgd` | `efisymbolics-umgd.dll` | `Quire.Native.Utl` | None |
| `Quire.Native.Engutils` | `engutils.dll` | `Quire.Native.Mshex` | `Quire.EngutilsMgd`, `Quire.Mccore12`, `Quire.Native.Mctranslator` |
| `Quire.Native.ExitloggerAppSh` | `exitlogger_app_sh.dll` | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.Cryptomt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Licommonmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.TeleconUtils` | `Quire.License.Plpf` |
| `Quire.Native.I18nmt` | `i18nmt.dll` | `Quire.Native.Rtlcoremt`, `Quire.Native.Ucore68`, `Quire.Native.Utfstrmt` | `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.I18nxmt`, `Quire.Native.Licommonmt`, `Quire.Native.Limanifestmt` |
| `Quire.Native.I18nxmt` | `chartappole_sh/i18nxmt.dll` | `Quire.Native.I18nmt`, `Quire.Native.Ui18n68` | None |
| `Quire.Native.Liappcoremt` | `liappcoremt.dll` | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Licommonmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt` | `Quire.License.Plpf` |
| `Quire.Native.Libgifmt` | `chartappole_sh/libgifmt.dll` | None | None |
| `Quire.Native.Libjpegmt` | `chartappole_sh/libjpegmt.dll` | None | None |
| `Quire.Native.Libpngmt` | `chartappole_sh/libpngmt.dll` | `Quire.Native.ZlibNgmt` | None |
| `Quire.Native.Libtiffmt` | `chartappole_sh/libtiffmt.dll` | None | None |
| `Quire.Native.Licommonmt` | `licommonmt.dll` | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.I18nmt`, `Quire.Native.Limanifestmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt` | `Quire.License.Plpf`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.Liappcoremt`, `Quire.Native.Lutilsmt` |
| `Quire.Native.Limanifestmt` | `limanifestmt.dll` | `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.I18nmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt`, `Quire.Native.Utfstrmt`, `Quire.Native.Xercescmt` | `Quire.Native.Licommonmt` |
| `Quire.Native.Lutilsmt` | `lutilsmt.dll` | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Licommonmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt` | `Quire.License.Plpf`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.TeleconUtils` |
| `Quire.Native.Mcaduser` | `mcaduser.dll` | `Quire.Native.Utl` | `Quire.Mccore12` |
| `Quire.Native.Mctranslator` | `mctranslator.dll` | `Quire.Efiutl`, `Quire.Native.Engutils`, `Quire.Native.Mshex`, `Quire.Native.Msmpl`, `Quire.Native.Mspcons`, `Quire.Native.Msprolog`, `Quire.Native.Utl` | `Quire.Mccore12` |
| `Quire.Native.Mshex` | `mshex.dll` | None | `Quire.EfiAffine`, `Quire.EfiBessel`, `Quire.EfiCalculus`, `Quire.EfiCore`, `Quire.EfiData`, `Quire.EfiDebug`, `Quire.EfiDiffEQ`, `Quire.EfiFinance`, `Quire.EfiFitting`, `Quire.EfiFourier`, `Quire.EfiGraphics`, `Quire.EfiIO`, `Quire.EfiImage`, `Quire.EfiMatrix`, `Quire.EfiPlot`, `Quire.EfiSignal`, `Quire.EfiSixsigma`, `Quire.EfiSolver`, `Quire.EfiSpecial`, `Quire.EfiStatistics`, `Quire.EfiSymbolics`, `Quire.EfiSymbolicsEmitter`, `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsLexer`, `Quire.EfiSymbolicsMacros`, `Quire.EfiSymbolicsMap`, `Quire.EfiSymbolicsParser`, `Quire.EfiWavelets`, `Quire.Hashtable`, `Quire.Mccore12`, `Quire.McdDynamicEfi`, `Quire.McdEfi`, `Quire.McdRun`, `Quire.McdStaticUnitSystem`, `Quire.McdStaticUnitSystemCGS`, `Quire.McdStaticUnitSystemMKS`, `Quire.McdStaticUnitSystemNone`, `Quire.McdStaticUnitSystemSI`, `Quire.McdStaticUnitSystemUS`, `Quire.McdTranslator`, `Quire.McdUnitSystemCGS`, `Quire.McdUnitSystemMKS`, `Quire.McdUnitSystemNone`, `Quire.McdUnitSystemSI`, `Quire.McdUnitSystemUS`, `Quire.MplConstants`, `Quire.MplMacro`, `Quire.MplModule`, `Quire.MplPrelude`, `Quire.MplPrimitives`, `Quire.MplSexpr`, `Quire.MplUnitSystemSI`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Engutils`, `Quire.Native.Mctranslator`, `Quire.Native.Msmpl` |
| `Quire.Native.Msmpl` | `msmpl.dll` | `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Utl` | `Quire.EfiAffine`, `Quire.EfiBessel`, `Quire.EfiCalculus`, `Quire.EfiCore`, `Quire.EfiData`, `Quire.EfiDebug`, `Quire.EfiDiffEQ`, `Quire.EfiFinance`, `Quire.EfiFitting`, `Quire.EfiFourier`, `Quire.EfiGraphics`, `Quire.EfiIO`, `Quire.EfiImage`, `Quire.EfiMatrix`, `Quire.EfiPlot`, `Quire.EfiSignal`, `Quire.EfiSixsigma`, `Quire.EfiSolver`, `Quire.EfiSpecial`, `Quire.EfiStatistics`, `Quire.EfiSymbolics`, `Quire.EfiSymbolicsEmitter`, `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsLexer`, `Quire.EfiSymbolicsMacros`, `Quire.EfiSymbolicsMap`, `Quire.EfiSymbolicsParser`, `Quire.EfiWavelets`, `Quire.EngutilsMgd`, `Quire.Hashtable`, `Quire.Mccore12`, `Quire.McdDynamicEfi`, `Quire.McdEfi`, `Quire.McdRun`, `Quire.McdStaticUnitSystem`, `Quire.McdStaticUnitSystemCGS`, `Quire.McdStaticUnitSystemMKS`, `Quire.McdStaticUnitSystemNone`, `Quire.McdStaticUnitSystemSI`, `Quire.McdStaticUnitSystemUS`, `Quire.McdTranslator`, `Quire.McdUnitSystemCGS`, `Quire.McdUnitSystemMKS`, `Quire.McdUnitSystemNone`, `Quire.McdUnitSystemSI`, `Quire.McdUnitSystemUS`, `Quire.MplConstants`, `Quire.MplMacro`, `Quire.MplModule`, `Quire.MplPrelude`, `Quire.MplPrimitives`, `Quire.MplSexpr`, `Quire.MplUnitSystemSI`, `Quire.Native.Mctranslator` |
| `Quire.Native.Mspcons` | `mspcons.dll` | None | `Quire.Mcfront12`, `Quire.Native.Mctranslator`, `Quire.Native.Msprolog` |
| `Quire.Native.Msprolog` | `msprolog.dll` | `Quire.Native.Mspcons`, `Quire.Native.Utl` | `Quire.Mcfront12`, `Quire.Native.Mctranslator` |
| `Quire.Native.Rtlcoremt` | `rtlcoremt.dll` | None | `Quire.License.Plpf`, `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.Dlmmgrmt`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.I18nmt`, `Quire.Native.Liappcoremt`, `Quire.Native.Licommonmt`, `Quire.Native.Limanifestmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Srvcmgrmt`, `Quire.Native.TeleconUtils`, `Quire.Native.Utfstrmt` |
| `Quire.Native.Srvcmgrmt` | `srvcmgrmt.dll` | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Rtlcoremt` | `Quire.Native.Liappcoremt`, `Quire.Native.Licommonmt`, `Quire.Native.Limanifestmt`, `Quire.Native.Lutilsmt` |
| `Quire.Native.TeleconUtils` | `telecon_utils.dll` | `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Rtlcoremt` | `Quire.Native.ExitloggerAppSh` |
| `Quire.Native.Ucore68` | `ucore68.dll` | `Quire.Native.Udata68` | `Quire.Native.Creo3dfit`, `Quire.Native.I18nmt`, `Quire.Native.Ui18n68` |
| `Quire.Native.Udata68` | `udata68.dll` | None | `Quire.Native.Ucore68` |
| `Quire.Native.Ui18n68` | `chartappole_sh/ui18n68.dll` | `Quire.Native.Ucore68` | `Quire.Native.I18nxmt` |
| `Quire.Native.Utfstrmt` | `utfstrmt.dll` | `Quire.Native.Rtlcoremt` | `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.I18nmt`, `Quire.Native.Limanifestmt` |
| `Quire.Native.Utl` | `utl.dll` | None | `Quire.EfimatrixImpl`, `Quire.EfisymbolicsImpl`, `Quire.Efiutl`, `Quire.Engine`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mceng`, `Quire.Mcfront12`, `Quire.Mslisp`, `Quire.Native.EfisymbolicsUmgd`, `Quire.Native.Mcaduser`, `Quire.Native.Mctranslator`, `Quire.Native.Msmpl`, `Quire.Native.Msprolog` |
| `Quire.Native.Xercescmt` | `xercescmt.dll` | None | `Quire.Native.Limanifestmt` |
| `Quire.Native.ZlibNgmt` | `chartappole_sh/zlib-ngmt.dll` | None | `Quire.Native.Libpngmt` |

## Dependency graph

Solid arrows are references of split projects. Dashed arrows come from the original Mathcad references
and native imports. Transitive references are omitted.

```mermaid
flowchart TD
    a0["Quire.Automation.Native (CSharp)"]
    a1["Quire.Automationmgd (CSharp)"]
    a2["Quire.Componentsmgd (CSharp)"]
    a3["Quire.DevComponents.WpfDock (CSharp)"]
    a4["Quire.DevComponents.WpfRibbon (CSharp)"]
    a5["Quire.EfiAffine (Mpl)"]
    a6["Quire.EfiBessel (Mpl)"]
    a7["Quire.EfibesselImpl (CppCli)"]
    a8["Quire.EfiCalculus (Mpl)"]
    a9["Quire.EficalculusImpl (CppCli)"]
    a10["Quire.EfiCore (Mpl)"]
    a11["Quire.EficoreImpl (CppCli)"]
    a12["Quire.EfiData (Mpl)"]
    a13["Quire.EfidataImpl (CppCli)"]
    a14["Quire.EfiDebug (Mpl)"]
    a15["Quire.EfidebugImpl (CppCli)"]
    a16["Quire.EfiDiffEQ (Mpl)"]
    a17["Quire.EfidiffeqImpl (CppCli)"]
    a18["Quire.EfiFinance (Mpl)"]
    a19["Quire.EfifinanceImpl (CppCli)"]
    a20["Quire.EfiFitting (Mpl)"]
    a21["Quire.EfifittingImpl (CppCli)"]
    a22["Quire.EfiFourier (Mpl)"]
    a23["Quire.EfifourierImpl (CppCli)"]
    a24["Quire.EfiGraphics (Mpl)"]
    a25["Quire.EfigraphicsImpl (CppCli)"]
    a26["Quire.EfiImage (Mpl)"]
    a27["Quire.EfiimageImpl (CppCli)"]
    a28["Quire.EfiIO (Mpl)"]
    a29["Quire.EfiioImpl (CppCli)"]
    a30["Quire.EfiioCsharp (CSharp)"]
    a31["Quire.EfiMatrix (Mpl)"]
    a32["Quire.EfimatrixImpl (CppCli)"]
    a33["Quire.EfiPlot (Mpl)"]
    a34["Quire.EfiplotImpl (CSharp)"]
    a35["Quire.EfiSignal (Mpl)"]
    a36["Quire.EfisignalImpl (CppCli)"]
    a37["Quire.EfiSixsigma (Mpl)"]
    a38["Quire.EfisixsigmaImpl (CSharp)"]
    a39["Quire.EfiSolver (Mpl)"]
    a40["Quire.EfisolverImpl (CppCli)"]
    a41["Quire.EfiSpecial (Mpl)"]
    a42["Quire.EfispecialImpl (CppCli)"]
    a43["Quire.EfiStatistics (Mpl)"]
    a44["Quire.EfistatisticsImpl (CppCli)"]
    a45["Quire.EfiSymbolics (Mpl)"]
    a46["Quire.EfisymbolicsImpl (CppCli)"]
    a47["Quire.EfiSymbolicsEmitter (Mpl)"]
    a48["Quire.EfiSymbolicsLabels (Mpl)"]
    a49["Quire.EfiSymbolicsLexer (Mpl)"]
    a50["Quire.EfiSymbolicsMacros (Mpl)"]
    a51["Quire.EfiSymbolicsMap (Mpl)"]
    a52["Quire.EfiSymbolicsParser (Mpl)"]
    a53["Quire.Efiutl (CppCli)"]
    a54["Quire.EfiWavelets (Mpl)"]
    a55["Quire.EfiwaveletsImpl (CppCli)"]
    a56["Quire.EngutilsMgd (CppCli)"]
    a57["Quire.Hashtable (Mpl)"]
    a58["Quire.Engine (CppCli)"]
    a59["Quire.Interop.Mathcad (CSharp)"]
    a60["Quire.AutomationPrivate (CSharp)"]
    a61["Quire.Interop.MathcadOld (CSharp)"]
    a62["Quire.Interop.VSInterfacesLib (CSharp)"]
    a63["Quire.LicenseWizard (CSharp)"]
    a64["Quire (CSharp)"]
    a65["Quire.Mccore12 (CppCli)"]
    a66["Quire.McdDynamicEfi (Mpl)"]
    a67["Quire.McdEfi (Mpl)"]
    a68["Quire.Mcdepman (CppCli)"]
    a69["Quire.McdRun (Mpl)"]
    a70["Quire.McdStaticUnitSystem (Mpl)"]
    a71["Quire.McdStaticUnitSystemCGS (Mpl)"]
    a72["Quire.McdStaticUnitSystemMKS (Mpl)"]
    a73["Quire.McdStaticUnitSystemNone (Mpl)"]
    a74["Quire.McdStaticUnitSystemSI (Mpl)"]
    a75["Quire.McdStaticUnitSystemUS (Mpl)"]
    a76["Quire.McdTranslator (Mpl)"]
    a77["Quire.McdUnitSystemCGS (Mpl)"]
    a78["Quire.McdUnitSystemMKS (Mpl)"]
    a79["Quire.McdUnitSystemNone (Mpl)"]
    a80["Quire.McdUnitSystemSI (Mpl)"]
    a81["Quire.McdUnitSystemUS (Mpl)"]
    a82["Quire.Mceng (CppCli)"]
    a83["Quire.Mcfront12 (CppCli)"]
    a84["Quire.Engine.Misc (CSharp)"]
    a85["Quire.MplModule (Mpl)"]
    a86["Quire.Mpl.Emit (CSharp)"]
    a87["Quire.MplConstants (Mpl)"]
    a88["Quire.MplMacro (Mpl)"]
    a89["Quire.MplPrelude (Mpl)"]
    a90["Quire.MplPrimitives (Mpl)"]
    a91["Quire.Mpl (CSharp)"]
    a92["Quire.MplSexpr (Mpl)"]
    a93["Quire.MplUnitSystemSI (Mpl)"]
    a94["Quire.Msclr (CppCli)"]
    a95["Quire.Msgen (CppCli)"]
    a96["Quire.Mslisp (CppCli)"]
    a97["Quire.MspconsMgd (CppCli)"]
    a98["Quire.Calculation (CSharp)"]
    a99["Quire.Calculation.Core (CSharp)"]
    a100["Quire.Controls (CSharp)"]
    a101["Quire.Controls.CollapsibleArea (CSharp)"]
    a102["Quire.Controls.Core (CSharp)"]
    a103["Quire.Controls.EquationControl (CSharp)"]
    a104["Quire.Controls.ExcelComponent (CSharp)"]
    a105["Quire.Controls.Include (CSharp)"]
    a106["Quire.Controls.Plots (CSharp)"]
    a107["Quire.Controls.SolveBlock (CSharp)"]
    a108["Quire.Controls.Text (CSharp)"]
    a109["Quire.Controls.Whiteboard (CSharp)"]
    a110["Quire.Controls.Worksheet (CSharp)"]
    a111["Quire.Core (CSharp)"]
    a112["Quire.EngNotebook.Automation (CSharp)"]
    a113["Quire.EngNotebookPlus.Automation (CSharp)"]
    a114["Quire.EquationEditor (CSharp)"]
    a115["Quire.License.Plpf (CppCli)"]
    a116["Quire.Automation (CSharp)"]
    a117["Quire.Media3D (CSharp)"]
    a118["Quire.Ptc.OleInterop (CppCli)"]
    a119["Quire.Utils (CSharp)"]
    a120["Quire.Engine.Utl (CppCli)"]
    a121["Quire.Native.Asyncoremt (Native)"]
    a122["Quire.Native.Baselibmt (Native)"]
    a123["Quire.Native.CoretoolsSh (Native)"]
    a124["Quire.Native.CoreutilsSh (Native)"]
    a125["Quire.Native.Creo3dfit (Native)"]
    a126["Quire.Native.Cryptomt (Native)"]
    a127["Quire.Native.Dlmmgrmt (Native)"]
    a128["Quire.Native.EfistatsciImpl (Native)"]
    a129["Quire.Native.EfisymbolicsUmgd (Native)"]
    a130["Quire.Native.Engutils (Native)"]
    a131["Quire.Native.ExitloggerAppSh (Native)"]
    a132["Quire.Native.I18nmt (Native)"]
    a133["Quire.Native.I18nxmt (Native)"]
    a134["Quire.Native.Liappcoremt (Native)"]
    a135["Quire.Native.Libgifmt (Native)"]
    a136["Quire.Native.Libjpegmt (Native)"]
    a137["Quire.Native.Libpngmt (Native)"]
    a138["Quire.Native.Libtiffmt (Native)"]
    a139["Quire.Native.Licommonmt (Native)"]
    a140["Quire.Native.Limanifestmt (Native)"]
    a141["Quire.Native.Lutilsmt (Native)"]
    a142["Quire.Native.Mcaduser (Native)"]
    a143["Quire.Native.Mctranslator (Native)"]
    a144["Quire.Native.Mshex (Native)"]
    a145["Quire.Native.Msmpl (Native)"]
    a146["Quire.Native.Mspcons (Native)"]
    a147["Quire.Native.Msprolog (Native)"]
    a148["Quire.Native.Rtlcoremt (Native)"]
    a149["Quire.Native.Srvcmgrmt (Native)"]
    a150["Quire.Native.TeleconUtils (Native)"]
    a151["Quire.Native.Ucore68 (Native)"]
    a152["Quire.Native.Udata68 (Native)"]
    a153["Quire.Native.Ui18n68 (Native)"]
    a154["Quire.Native.Utfstrmt (Native)"]
    a155["Quire.Native.Utl (Native)"]
    a156["Quire.Native.Xercescmt (Native)"]
    a157["Quire.Native.ZlibNgmt (Native)"]
    a1 --> a0
    a60 --> a1
    a47 --> a1
    a59 --> a1
    a119 --> a1
    a1 --> a2
    a62 --> a2
    a111 --> a4
    a145 -.-> a5
    a145 -.-> a6
    a53 -.-> a7
    a9 --> a8
    a32 -.-> a9
    a11 --> a10
    a57 --> a10
    a69 --> a10
    a53 -.-> a11
    a145 -.-> a12
    a9 -.-> a13
    a21 -.-> a13
    a44 -.-> a13
    a84 -.-> a13
    a145 -.-> a14
    a53 -.-> a15
    a17 --> a16
    a69 --> a16
    a32 --> a17
    a145 -.-> a18
    a21 -.-> a19
    a21 --> a20
    a27 -.-> a21
    a145 -.-> a22
    a32 -.-> a23
    a25 --> a24
    a69 --> a24
    a53 -.-> a25
    a125 -.-> a25
    a145 -.-> a26
    a23 --> a27
    a128 -.-> a27
    a145 -.-> a28
    a30 -.-> a29
    a32 -.-> a29
    a128 -.-> a29
    a11 --> a30
    a10 --> a31
    a32 --> a31
    a11 -.-> a32
    a34 --> a33
    a31 --> a34
    a9 --> a34
    a25 --> a34
    a145 -.-> a35
    a23 -.-> a36
    a128 -.-> a36
    a145 -.-> a37
    a13 --> a38
    a40 --> a39
    a69 --> a39
    a9 -.-> a40
    a21 -.-> a40
    a145 -.-> a41
    a53 -.-> a42
    a145 -.-> a43
    a23 -.-> a44
    a128 -.-> a44
    a47 --> a45
    a53 -.-> a46
    a120 -.-> a46
    a52 --> a47
    a46 --> a48
    a69 --> a48
    a50 --> a49
    a51 --> a49
    a46 --> a50
    a69 --> a50
    a88 --> a50
    a48 --> a51
    a57 --> a51
    a49 --> a52
    a32 --> a52
    a85 --> a53
    a145 -.-> a54
    a23 -.-> a55
    a1 --> a56
    a130 -.-> a56
    a89 --> a57
    a56 -.-> a58
    a115 -.-> a63
    a116 --> a64
    a100 --> a64
    a3 --> a64
    a112 --> a64
    a113 --> a64
    a115 -.-> a64
    a68 --> a65
    a142 -.-> a65
    a143 -.-> a65
    a14 --> a66
    a16 --> a66
    a24 --> a66
    a7 --> a66
    a15 --> a66
    a19 --> a66
    a29 --> a66
    a34 --> a66
    a36 --> a66
    a38 --> a66
    a42 --> a66
    a55 --> a66
    a145 -.-> a67
    a58 --> a68
    a89 --> a69
    a89 --> a70
    a69 --> a71
    a70 --> a71
    a74 --> a72
    a69 --> a73
    a69 --> a74
    a70 --> a74
    a74 --> a75
    a2 --> a76
    a45 --> a76
    a34 --> a76
    a71 --> a77
    a72 --> a78
    a80 --> a78
    a73 --> a79
    a32 --> a80
    a74 --> a80
    a75 --> a81
    a80 --> a81
    a83 --> a82
    a84 --> a83
    a65 --> a83
    a96 --> a83
    a145 -.-> a85
    a145 -.-> a87
    a89 --> a88
    a145 -.-> a89
    a145 -.-> a90
    a86 --> a91
    a145 -.-> a92
    a87 --> a93
    a89 --> a93
    a91 --> a94
    a144 -.-> a94
    a91 --> a95
    a144 -.-> a95
    a97 --> a96
    a56 --> a97
    a99 --> a98
    a58 --> a98
    a111 --> a99
    a110 --> a100
    a109 --> a101
    a99 --> a102
    a4 --> a103
    a114 --> a103
    a98 --> a104
    a109 --> a104
    a118 --> a104
    a103 --> a105
    a108 --> a106
    a117 --> a106
    a109 --> a107
    a103 --> a108
    a105 --> a109
    a108 --> a109
    a101 --> a110
    a104 --> a110
    a106 --> a110
    a107 --> a110
    a102 --> a114
    a91 --> a114
    a111 -.-> a115
    a131 -.-> a115
    a134 -.-> a115
    a111 --> a117
    a111 --> a118
    a123 -.-> a118
    a155 -.-> a120
    a122 -.-> a121
    a154 -.-> a122
    a122 -.-> a123
    a132 -.-> a123
    a123 -.-> a124
    a127 -.-> a124
    a151 -.-> a125
    a121 -.-> a127
    a53 -.-> a128
    a155 -.-> a129
    a144 -.-> a130
    a124 -.-> a131
    a126 -.-> a131
    a150 -.-> a131
    a151 -.-> a132
    a154 -.-> a132
    a132 -.-> a133
    a153 -.-> a133
    a139 -.-> a134
    a157 -.-> a137
    a140 -.-> a139
    a132 -.-> a140
    a149 -.-> a140
    a156 -.-> a140
    a139 -.-> a141
    a155 -.-> a142
    a53 -.-> a143
    a130 -.-> a143
    a147 -.-> a143
    a94 -.-> a145
    a95 -.-> a145
    a155 -.-> a145
    a146 -.-> a147
    a155 -.-> a147
    a127 -.-> a149
    a141 -.-> a150
    a152 -.-> a151
    a151 -.-> a153
    a148 -.-> a154
```

## Status

Only a split project can be complete. Stub counts of an unsplit assembly are its host’s.
IL counts are the last recorded Release audit of that original’s rows.

| Target | Original | Language | Host | Required | Stub bodies | Scope | Status | Last recorded exact IL |
|---|---|---|---|---|---:|---|---|---|
| `Quire.Automation.Native` | `automation.dll` | CSharp | split | `Quire.Automationmgd`, `Quire.Interop.Mathcad`, `Quire.Mpl` | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Automationmgd` | `automationmgd.dll` | CSharp | split | `Quire.AutomationPrivate`, `Quire.EfiSymbolicsEmitter`, `Quire.Interop.Mathcad`, `Quire.Mpl`, `Quire.Utils` | 0 | active / mixed | unconfirmed | Not recorded |
| `Quire.Componentsmgd` | `componentsmgd.dll` | CSharp | split | `Quire.Automationmgd`, `Quire.Interop.Mathcad`, `Quire.Interop.VSInterfacesLib`, `Quire.Mpl` | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.DevComponents.WpfDock` | `DevComponents.WpfDock.dll` | CSharp | split | None | 2 | deferred / out of scope | incomplete | Not recorded |
| `Quire.DevComponents.WpfRibbon` | `DevComponents.WpfRibbon.dll` | CSharp | split | `Quire.Core` | 30 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiAffine` | `efiaffine.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiBessel` | `efibessel.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfibesselImpl` | `efibessel_.dll` | CppCli | `Quire.Efi` | `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiCalculus` | `eficalculus.dll` | Mpl | split | `Quire.EficalculusImpl`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 18 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EficalculusImpl` | `eficalculus_.dll` | CppCli | `Quire.Efi` | `Quire.EficoreImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiCore` | `eficore.dll` | Mpl | split | `Quire.EficoreImpl`, `Quire.Hashtable`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 29 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EficoreImpl` | `eficore_.dll` | CppCli | `Quire.Efi` | `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiData` | `efidata.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfidataImpl` | `efidata_.dll` | CppCli | `Quire.Efi` | `Quire.EficalculusImpl`, `Quire.EfifittingImpl`, `Quire.EfistatisticsImpl`, `Quire.Efiutl`, `Quire.Engine.Misc`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiDebug` | `efidebug.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 5 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfidebugImpl` | `efidebug_.dll` | CppCli | `Quire.Efi` | `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiDiffEQ` | `efidiffeq.dll` | Mpl | split | `Quire.EfidiffeqImpl`, `Quire.EfimatrixImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 3 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfidiffeqImpl` | `efidiffeq_.dll` | CppCli | split | `Quire.EficoreImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 123 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiFinance` | `efifinance.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfifinanceImpl` | `efifinance_.dll` | CppCli | `Quire.Efi` | `Quire.EfifittingImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiFitting` | `efifitting.dll` | Mpl | split | `Quire.EfifittingImpl`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 2 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfifittingImpl` | `efifitting_.dll` | CppCli | `Quire.Efi` | `Quire.EficoreImpl`, `Quire.EfiimageImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiFourier` | `efifourier.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfifourierImpl` | `efifourier_.dll` | CppCli | `Quire.Efi` | `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiGraphics` | `efigraphics.dll` | Mpl | split | `Quire.EfigraphicsImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 10 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfigraphicsImpl` | `efigraphics_.dll` | CppCli | `Quire.Efi` | `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`, `Quire.Native.Creo3dfit` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiImage` | `efiimage.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiimageImpl` | `efiimage_.dll` | CppCli | split | `Quire.EfifourierImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`, `Quire.Native.EfistatsciImpl` | 144 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiIO` | `efiio.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiioImpl` | `efiio_.dll` | CppCli | `Quire.Efi` | `Quire.EfiioCsharp`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`, `Quire.Native.EfistatsciImpl` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiioCsharp` | `efiio-csharp.dll` | CSharp | split | `Quire.EficoreImpl`, `Quire.Mpl` | 1 | active / mixed | incomplete | Not recorded |
| `Quire.EfiMatrix` | `efimatrix.dll` | Mpl | split | `Quire.EfiCore`, `Quire.EficoreImpl`, `Quire.EfimatrixImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 11 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfimatrixImpl` | `efimatrix_.dll` | CppCli | `Quire.Efi` | `Quire.EficoreImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`, `Quire.Native.Utl` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiPlot` | `efiplot.dll` | Mpl | split | `Quire.EfiMatrix`, `Quire.EfiplotImpl`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 6 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiplotImpl` | `efiplot_.dll` | CSharp | split | `Quire.EfiMatrix`, `Quire.EficalculusImpl`, `Quire.EficoreImpl`, `Quire.EfigraphicsImpl`, `Quire.Efiutl`, `Quire.Mpl` | 14 | active / mixed | incomplete | Not recorded |
| `Quire.EfiSignal` | `efisignal.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfisignalImpl` | `efisignal_.dll` | CppCli | `Quire.Efi` | `Quire.EficoreImpl`, `Quire.EfifourierImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`, `Quire.Native.EfistatsciImpl` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiSixsigma` | `efisixsigma.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfisixsigmaImpl` | `efisixsigma_.dll` | CSharp | split | `Quire.EfidataImpl`, `Quire.EfifittingImpl`, `Quire.EfimatrixImpl`, `Quire.EfistatisticsImpl`, `Quire.Efiutl`, `Quire.Mpl` | 1 | active / mixed | incomplete | Not recorded |
| `Quire.EfiSolver` | `efisolver.dll` | Mpl | split | `Quire.EficoreImpl`, `Quire.EfisolverImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 24 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfisolverImpl` | `efisolver_.dll` | CppCli | `Quire.Efi` | `Quire.EficalculusImpl`, `Quire.EficoreImpl`, `Quire.EfifittingImpl`, `Quire.EfimatrixImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiSpecial` | `efispecial.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfispecialImpl` | `efispecial_.dll` | CppCli | `Quire.Efi` | `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiStatistics` | `efistatistics.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfistatisticsImpl` | `efistatistics_.dll` | CppCli | `Quire.Efi` | `Quire.EfifourierImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule`, `Quire.Native.EfistatsciImpl` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiSymbolics` | `efisymbolics.dll` | Mpl | split | `Quire.EfiSymbolicsEmitter`, `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsLexer`, `Quire.EfiSymbolicsMap`, `Quire.EfiSymbolicsParser`, `Quire.EficoreImpl`, `Quire.EfisymbolicsImpl`, `Quire.Hashtable`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 66 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfisymbolicsImpl` | `efisymbolics_.dll` | CppCli | `Quire.Efi` | `Quire.Efiutl`, `Quire.Engine.Utl`, `Quire.Mpl`, `Quire.MplModule`, `Quire.Native.Utl` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EfiSymbolicsEmitter` | `efisymbolicsemitter.dll` | Mpl | split | `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsLexer`, `Quire.EfiSymbolicsMacros`, `Quire.EfiSymbolicsMap`, `Quire.EfiSymbolicsParser`, `Quire.EfimatrixImpl`, `Quire.EfisymbolicsImpl`, `Quire.Engine.Utl`, `Quire.Hashtable`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 242 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiSymbolicsLabels` | `efisymbolicslabels.dll` | Mpl | split | `Quire.EfisymbolicsImpl`, `Quire.Engine.Utl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 13 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiSymbolicsLexer` | `efisymbolicslexer.dll` | Mpl | split | `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsMacros`, `Quire.EfiSymbolicsMap`, `Quire.EfisymbolicsImpl`, `Quire.Engine.Utl`, `Quire.Hashtable`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 80 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiSymbolicsMacros` | `efisymbolicsmacros.dll` | Mpl | split | `Quire.EfisymbolicsImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplMacro`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 8 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiSymbolicsMap` | `efisymbolicsmap.dll` | Mpl | split | `Quire.EfiSymbolicsLabels`, `Quire.EfisymbolicsImpl`, `Quire.Engine.Utl`, `Quire.Hashtable`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 16 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiSymbolicsParser` | `efisymbolicsparser.dll` | Mpl | split | `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsLexer`, `Quire.EfiSymbolicsMacros`, `Quire.EfimatrixImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 110 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Efiutl` | `efiutl.dll` | CppCli | split | `Quire.Mpl`, `Quire.MplModule`, `Quire.Native.Utl` | 232 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiWavelets` | `efiwavelets.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.EfiwaveletsImpl` | `efiwavelets_.dll` | CppCli | `Quire.Efi` | `Quire.EfifourierImpl`, `Quire.Efiutl`, `Quire.Mpl`, `Quire.MplModule` | 0 (host) | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EngutilsMgd` | `engutils-mgd.dll` | CppCli | split | `Quire.Automationmgd`, `Quire.Mpl`, `Quire.Native.Engutils`, `Quire.Native.Msmpl`, `Quire.Native.Utl` | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Hashtable` | `hashtable.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 15 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Engine` | `iengine.dll` | CppCli | `Quire.Engine` | `Quire.Automationmgd`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.Interop.Mathcad`, `Quire.Mpl`, `Quire.Native.Utl` | 73 (host) | active / mixed | incomplete | Not recorded |
| `Quire.Interop.Mathcad` | `interop.mathcad.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.AutomationPrivate` | `interop.mathcadautomationprivate.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Interop.MathcadOld` | `interop.mathcadold.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Interop.VSInterfacesLib` | `interop.vsinterfaceslib.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.LicenseWizard` | `LicenseWizard.dll` | CSharp | split | `Quire.Core`, `Quire.License.Plpf` | 608 | deferred / out of scope | incomplete | Not recorded |
| `Quire` | `MathcadPrime.dll` | CSharp | split | `Quire.Automation`, `Quire.Calculation`, `Quire.Calculation.Core`, `Quire.Controls`, `Quire.Controls.Core`, `Quire.Controls.EquationControl`, `Quire.Controls.ExcelComponent`, `Quire.Controls.Include`, `Quire.Controls.Plots`, `Quire.Controls.Text`, `Quire.Controls.Worksheet`, `Quire.Core`, `Quire.DevComponents.WpfDock`, `Quire.DevComponents.WpfRibbon`, `Quire.EngNotebook.Automation`, `Quire.EngNotebookPlus.Automation`, `Quire.EquationEditor`, `Quire.License.Plpf` | 18 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Mccore12` | `mccore12.dll` | CppCli | split | `Quire.EfisymbolicsImpl`, `Quire.Engine`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.Mcdepman`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Native.Engutils`, `Quire.Native.Mcaduser`, `Quire.Native.Mctranslator`, `Quire.Native.Mshex`, `Quire.Native.Msmpl`, `Quire.Native.Utl` | 80 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdDynamicEfi` | `mcddynamicefi.dll` | Mpl | split | `Quire.EfiCore`, `Quire.EfiDebug`, `Quire.EfiDiffEQ`, `Quire.EfiGraphics`, `Quire.EfiMatrix`, `Quire.EfibesselImpl`, `Quire.EficoreImpl`, `Quire.EfidataImpl`, `Quire.EfidebugImpl`, `Quire.EfidiffeqImpl`, `Quire.EfifinanceImpl`, `Quire.EfifittingImpl`, `Quire.EfifourierImpl`, `Quire.EfigraphicsImpl`, `Quire.EfiimageImpl`, `Quire.EfiioImpl`, `Quire.EfimatrixImpl`, `Quire.EfiplotImpl`, `Quire.EfisignalImpl`, `Quire.EfisixsigmaImpl`, `Quire.EfispecialImpl`, `Quire.EfistatisticsImpl`, `Quire.EfiwaveletsImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 106 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdEfi` | `mcdefi.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Mcdepman` | `mcdepman.dll` | CppCli | split | `Quire.EfisymbolicsImpl`, `Quire.Engine`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.Mpl`, `Quire.Native.Utl` | 255 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdRun` | `mcdrun.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 141 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdStaticUnitSystem` | `mcdstaticunitsystem.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 25 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdStaticUnitSystemCGS` | `mcdstaticunitsystemcgs.dll` | Mpl | split | `Quire.McdRun`, `Quire.McdStaticUnitSystem`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 11 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdStaticUnitSystemMKS` | `mcdstaticunitsystemmks.dll` | Mpl | split | `Quire.McdRun`, `Quire.McdStaticUnitSystemSI`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 10 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdStaticUnitSystemNone` | `mcdstaticunitsystemnone.dll` | Mpl | split | `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 2 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdStaticUnitSystemSI` | `mcdstaticunitsystemsi.dll` | Mpl | split | `Quire.McdRun`, `Quire.McdStaticUnitSystem`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 3 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdStaticUnitSystemUS` | `mcdstaticunitsystemus.dll` | Mpl | split | `Quire.McdRun`, `Quire.McdStaticUnitSystemSI`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 10 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdTranslator` | `mcdtranslator.dll` | Mpl | split | `Quire.Automationmgd`, `Quire.Componentsmgd`, `Quire.EfiSymbolics`, `Quire.EfiSymbolicsParser`, `Quire.EficoreImpl`, `Quire.EfigraphicsImpl`, `Quire.EfimatrixImpl`, `Quire.EfiplotImpl`, `Quire.McdRun`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 109 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdUnitSystemCGS` | `mcdunitsystemcgs.dll` | Mpl | split | `Quire.McdRun`, `Quire.McdStaticUnitSystemCGS`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 10 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdUnitSystemMKS` | `mcdunitsystemmks.dll` | Mpl | split | `Quire.McdRun`, `Quire.McdStaticUnitSystemMKS`, `Quire.McdUnitSystemSI`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 2 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdUnitSystemNone` | `mcdunitsystemnone.dll` | Mpl | split | `Quire.McdRun`, `Quire.McdStaticUnitSystemNone`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 10 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdUnitSystemSI` | `mcdunitsystemsi.dll` | Mpl | split | `Quire.EficoreImpl`, `Quire.EfimatrixImpl`, `Quire.McdRun`, `Quire.McdStaticUnitSystemSI`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 10 | deferred / out of scope | incomplete | Not recorded |
| `Quire.McdUnitSystemUS` | `mcdunitsystemus.dll` | Mpl | split | `Quire.McdRun`, `Quire.McdStaticUnitSystemUS`, `Quire.McdUnitSystemSI`, `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 3 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Mceng` | `mceng.dll` | CppCli | split | `Quire.Engine`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.Mccore12`, `Quire.Mcfront12`, `Quire.Mpl`, `Quire.Mslisp`, `Quire.Native.Utl` | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Mcfront12` | `mcfront12.dll` | CppCli | split | `Quire.AutomationPrivate`, `Quire.Automationmgd`, `Quire.Engine`, `Quire.Engine.Misc`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.Interop.Mathcad`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mpl`, `Quire.Mslisp`, `Quire.MspconsMgd`, `Quire.Native.Mspcons`, `Quire.Native.Msprolog`, `Quire.Native.Utl` | 327 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Engine.Misc` | `mcmisc.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.MplModule` | `mpl.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Mpl.Emit` | `mplasb.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.MplConstants` | `mplconstants.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.MplMacro` | `mplmacro.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 29 | deferred / out of scope | incomplete | Not recorded |
| `Quire.MplPrelude` | `mplprelude.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 123 | deferred / out of scope | incomplete | Not recorded |
| `Quire.MplPrimitives` | `mplprimitives.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 8 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Mpl` | `mplrun.dll` | CSharp | split | `Quire.Mpl.Emit` | 0 | active / mixed | unconfirmed | Not recorded |
| `Quire.MplSexpr` | `mplsexpr.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.MplUnitSystemSI` | `mplunitsystemsi.dll` | Mpl | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.MplConstants`, `Quire.MplPrelude`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Msmpl` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Msclr` | `msclr.dll` | CppCli | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Native.Mshex` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Msgen` | `msgen.dll` | CppCli | split | `Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Native.Mshex` | 398 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Mslisp` | `mslisp.dll` | CppCli | split | `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.MspconsMgd`, `Quire.Native.Utl` | 220 | deferred / out of scope | incomplete | Not recorded |
| `Quire.MspconsMgd` | `mspcons-mgd.dll` | CppCli | split | `Quire.EngutilsMgd` | 20 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Calculation` | `Ptc.Calculation.dll` | CSharp | split | `Quire.Automationmgd`, `Quire.Calculation.Core`, `Quire.Core`, `Quire.Engine`, `Quire.Interop.Mathcad`, `Quire.Mpl` | 14 | active / mixed | incomplete | Not recorded |
| `Quire.Calculation.Core` | `Ptc.Calculation.Core.dll` | CSharp | split | `Quire.Core` | 0 | active / mixed | unconfirmed | Not recorded |
| `Quire.Controls` | `Ptc.Controls.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Controls.EquationControl`, `Quire.Controls.ExcelComponent`, `Quire.Controls.Include`, `Quire.Controls.Plots`, `Quire.Controls.Worksheet`, `Quire.Core`, `Quire.DevComponents.WpfRibbon`, `Quire.EquationEditor` | 4 | active / mixed | incomplete | Not recorded |
| `Quire.Controls.CollapsibleArea` | `Ptc.Controls.CollapsibleArea.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Controls.Whiteboard`, `Quire.Core` | 2 | active / mixed | incomplete | Not recorded |
| `Quire.Controls.Core` | `Ptc.Controls.Core.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Core` | 3 | active / mixed | incomplete | Not recorded |
| `Quire.Controls.EquationControl` | `Ptc.Controls.EquationControl.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Core`, `Quire.DevComponents.WpfRibbon`, `Quire.EquationEditor` | 22 | active / mixed | incomplete | Not recorded |
| `Quire.Controls.ExcelComponent` | `Ptc.Controls.ExcelComponent.dll` | CSharp | split | `Quire.Automationmgd`, `Quire.Calculation`, `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Controls.EquationControl`, `Quire.Controls.Whiteboard`, `Quire.Core`, `Quire.Interop.Mathcad`, `Quire.Ptc.OleInterop` | 1 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Controls.Include` | `Ptc.Controls.Include.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Controls.EquationControl`, `Quire.Core` | 0 | active / mixed | unconfirmed | Not recorded |
| `Quire.Controls.Plots` | `Ptc.Controls.Plots.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Controls.EquationControl`, `Quire.Controls.Text`, `Quire.Core`, `Quire.DevComponents.WpfRibbon`, `Quire.EquationEditor`, `Quire.Media3D` | 22 | active / mixed | incomplete | Not recorded |
| `Quire.Controls.SolveBlock` | `Ptc.Controls.SolveBlock.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Controls.EquationControl`, `Quire.Controls.Whiteboard`, `Quire.Core`, `Quire.EquationEditor` | 0 | active / mixed | unconfirmed | Not recorded |
| `Quire.Controls.Text` | `Ptc.Controls.Text.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Controls.EquationControl`, `Quire.Core` | 10 | active / mixed | incomplete | Not recorded |
| `Quire.Controls.Whiteboard` | `Ptc.Controls.Whiteboard.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Controls.EquationControl`, `Quire.Controls.Include`, `Quire.Controls.Text`, `Quire.Core` | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Controls.Worksheet` | `Ptc.Controls.Worksheet.dll` | CSharp | split | `Quire.Calculation`, `Quire.Calculation.Core`, `Quire.Controls.CollapsibleArea`, `Quire.Controls.Core`, `Quire.Controls.EquationControl`, `Quire.Controls.ExcelComponent`, `Quire.Controls.Include`, `Quire.Controls.Plots`, `Quire.Controls.SolveBlock`, `Quire.Controls.Text`, `Quire.Controls.Whiteboard`, `Quire.Core`, `Quire.DevComponents.WpfRibbon`, `Quire.Engine`, `Quire.EquationEditor` | 114 | active / mixed | incomplete | Not recorded |
| `Quire.Core` | `Ptc.Core.dll` | CSharp | split | None | 0 | active / mixed | unconfirmed | Not recorded |
| `Quire.EngNotebook.Automation` | `Ptc.EngNotebook.Automation.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EngNotebookPlus.Automation` | `Ptc.EngNotebookPlus.Automation.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.EquationEditor` | `Ptc.EquationEditor.dll` | CSharp | split | `Quire.Calculation.Core`, `Quire.Controls.Core`, `Quire.Core`, `Quire.Mpl` | 282 | active / mixed | incomplete | Not recorded |
| `Quire.License.Plpf` | `Ptc.License.Plpf.dll` | CppCli | `Quire.License.Plpf` | `Quire.Core`, `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.Dlmmgrmt`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.Liappcoremt`, `Quire.Native.Licommonmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Rtlcoremt` | 28 (host) | deferred / out of scope | incomplete | Not recorded |
| `Quire.Automation` | `Ptc.MathcadPrime.Automation.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Media3D` | `Ptc.Media3D.dll` | CSharp | split | `Quire.Core` | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Ptc.OleInterop` | `Ptc.OleInterop.dll` | CppCli | split | `Quire.Core`, `Quire.Native.CoretoolsSh` | 10 | deferred / out of scope | incomplete | Not recorded |
| `Quire.Utils` | `utilsmgd.dll` | CSharp | split | None | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Engine.Utl` | `utl-mgd.dll` | CppCli | split | `Quire.Native.Utl` | 0 | deferred / out of scope | unconfirmed | Not recorded |
| `Quire.Native.Asyncoremt` | `asyncoremt.dll` | Native | native project | `Quire.Native.Baselibmt`, `Quire.Native.Rtlcoremt` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.Baselibmt` | `baselibmt.dll` | Native | native project | `Quire.Native.Rtlcoremt`, `Quire.Native.Utfstrmt` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.CoretoolsSh` | `coretools_sh.dll` | Native | native project | `Quire.Native.Baselibmt`, `Quire.Native.I18nmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Utfstrmt` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.CoreutilsSh` | `coreutils_sh.dll` | Native | native project | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.Dlmmgrmt`, `Quire.Native.I18nmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Utfstrmt` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Creo3dfit` | `creo3dfit.dll` | Native | native project | `Quire.Native.Ucore68` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Cryptomt` | `cryptomt.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Dlmmgrmt` | `dlmmgrmt.dll` | Native | native project | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Rtlcoremt` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.EfistatsciImpl` | `efistatsci_.dll` | Native | native project | `Quire.Efiutl` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.EfisymbolicsUmgd` | `efisymbolics-umgd.dll` | Native | native project | `Quire.Native.Utl` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Engutils` | `engutils.dll` | Native | native project | `Quire.Native.Mshex` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.ExitloggerAppSh` | `exitlogger_app_sh.dll` | Native | native project | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.Cryptomt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Licommonmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.TeleconUtils` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.I18nmt` | `i18nmt.dll` | Native | native project | `Quire.Native.Rtlcoremt`, `Quire.Native.Ucore68`, `Quire.Native.Utfstrmt` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.I18nxmt` | `chartappole_sh/i18nxmt.dll` | Native | native project | `Quire.Native.I18nmt`, `Quire.Native.Ui18n68` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Liappcoremt` | `liappcoremt.dll` | Native | native project | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Licommonmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.Libgifmt` | `chartappole_sh/libgifmt.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Libjpegmt` | `chartappole_sh/libjpegmt.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Libpngmt` | `chartappole_sh/libpngmt.dll` | Native | native project | `Quire.Native.ZlibNgmt` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Libtiffmt` | `chartappole_sh/libtiffmt.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Licommonmt` | `licommonmt.dll` | Native | native project | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.I18nmt`, `Quire.Native.Limanifestmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.Limanifestmt` | `limanifestmt.dll` | Native | native project | `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.I18nmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt`, `Quire.Native.Utfstrmt`, `Quire.Native.Xercescmt` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.Lutilsmt` | `lutilsmt.dll` | Native | native project | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Licommonmt`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.Mcaduser` | `mcaduser.dll` | Native | native project | `Quire.Native.Utl` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Mctranslator` | `mctranslator.dll` | Native | native project | `Quire.Efiutl`, `Quire.Native.Engutils`, `Quire.Native.Mshex`, `Quire.Native.Msmpl`, `Quire.Native.Mspcons`, `Quire.Native.Msprolog`, `Quire.Native.Utl` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Mshex` | `mshex.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Msmpl` | `msmpl.dll` | Native | native project | `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Mshex`, `Quire.Native.Utl` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Mspcons` | `mspcons.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Msprolog` | `msprolog.dll` | Native | native project | `Quire.Native.Mspcons`, `Quire.Native.Utl` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Rtlcoremt` | `rtlcoremt.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Srvcmgrmt` | `srvcmgrmt.dll` | Native | native project | `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Rtlcoremt` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.TeleconUtils` | `telecon_utils.dll` | Native | native project | `Quire.Native.Baselibmt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Rtlcoremt` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.Ucore68` | `ucore68.dll` | Native | native project | `Quire.Native.Udata68` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Udata68` | `udata68.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Ui18n68` | `chartappole_sh/ui18n68.dll` | Native | native project | `Quire.Native.Ucore68` | 0 | outside the IL gate (D10) | not started | Not recorded |
| `Quire.Native.Utfstrmt` | `utfstrmt.dll` | Native | native project | `Quire.Native.Rtlcoremt` | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Utl` | `utl.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.Xercescmt` | `xercescmt.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |
| `Quire.Native.ZlibNgmt` | `chartappole_sh/zlib-ngmt.dll` | Native | native project | None | 0 | outside the IL gate (D10) | unconfirmed | Not recorded |

## Not mirrored

Every other DLL and EXE in the install, with the reason it has no Quire project ([scope](scope.md),
[decisions](decisions.md)). “Used by” lists the units whose original references or imports it.

| File | Kind | Treatment | Used by |
|---|---|---|---|
| `axiom/win_nt/x86e_win64/AXIOMSys.exe` | native | dependency: FriCAS for Axiom | None |
| `chartappole_sh/asyncoremt.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/baselibmt.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/chartappole_sh.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/chartdir70.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/coretools_sh.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/coreutils_sh.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/dlmmgrmt.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/i18nmt.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/ic_sh.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/libui_sh.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_chinese_cn_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_chinese_tw_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_french_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_german_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_italian_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_japanese_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_korean_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_portuguese_br_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_russian_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/chartl10n/text/compiled_resource/chartl10n_spanish_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_chinese_cn_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_chinese_tw_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_french_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_german_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_italian_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_japanese_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_korean_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_portuguese_br_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_russian_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/apps/chartapp/text/compiled_resource/chartapp_spanish_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_chinese_cn_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_chinese_tw_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_french_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_german_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_italian_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_japanese_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_korean_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_portuguese_br_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_russian_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/proe/uitools/text/compiled_resource/uitools_spanish_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/resources/text/compiled_resource/pro_default_resources.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/rtlcoremt.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/ucore68.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/udata68.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/unifilesmt.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `chartappole_sh/utfstrmt.dll` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `ClearScript.Core.dll` | managed | dependency: Microsoft.ClearScript | `Quire.Controls.EquationControl` |
| `ClearScript.Windows.Core.dll` | managed | dependency: Microsoft.ClearScript | `Quire.Controls.EquationControl` |
| `ClearScript.Windows.dll` | managed | dependency: Microsoft.ClearScript | `Quire.Controls.EquationControl` |
| `concrt140.dll` | native | not needed: MSVC runtime redistributable | None |
| `DocumentFormat.OpenXml.dll` | managed | dependency: DocumentFormat.OpenXml | `Quire.Controls.Core` |
| `Ijwhost.dll` | native | toolchain: .NET host shim the C++/CLI build ships | `Quire.EfibesselImpl`, `Quire.EficalculusImpl`, `Quire.EficoreImpl`, `Quire.EfidataImpl`, `Quire.EfidebugImpl`, `Quire.EfidiffeqImpl`, `Quire.EfifinanceImpl`, `Quire.EfifittingImpl`, `Quire.EfifourierImpl`, `Quire.EfigraphicsImpl`, `Quire.EfiimageImpl`, `Quire.EfiioImpl`, `Quire.EfimatrixImpl`, `Quire.EfisignalImpl`, `Quire.EfisolverImpl`, `Quire.EfispecialImpl`, `Quire.EfistatisticsImpl`, `Quire.EfisymbolicsImpl`, `Quire.Efiutl`, `Quire.EfiwaveletsImpl`, `Quire.Engine`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.License.Plpf`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mceng`, `Quire.Mcfront12`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Mslisp`, `Quire.MspconsMgd`, `Quire.Ptc.OleInterop` |
| `knitro1510.dll` | native | substitute: IPOPT or NLopt for Knitro (D6) | `Quire.EfisolverImpl` |
| `libimalloc.dll` | native | substitute: MathNet.Numerics for Intel oneMKL (D6) | None |
| `libiomp5md.dll` | native | substitute: MathNet.Numerics for Intel oneMKL (D6) | None |
| `LicenseWizard.exe` | native | pending: LicenseWizard native host, mirrored under D38 | None |
| `MathcadPrime.exe` | native | app host: built with the Quire project | None |
| `mfc140u.dll` | native | not needed: MSVC runtime redistributable | `Quire.EfiioImpl` |
| `Microsoft.Extensions.ObjectPool.dll` | managed | dependency: Microsoft.Extensions.ObjectPool | None |
| `mkl_core.2.dll` | native | substitute: MathNet.Numerics for Intel oneMKL (D6) | None |
| `mkl_def.2.dll` | native | substitute: MathNet.Numerics for Intel oneMKL (D6) | None |
| `mkl_intel_thread.2.dll` | native | substitute: MathNet.Numerics for Intel oneMKL (D6) | `Quire.EfidiffeqImpl`, `Quire.EfifourierImpl`, `Quire.EfimatrixImpl` |
| `mkl_vml_cmpt.2.dll` | native | substitute: MathNet.Numerics for Intel oneMKL (D6) | None |
| `mkl_vml_def.2.dll` | native | substitute: MathNet.Numerics for Intel oneMKL (D6) | None |
| `msvcp140.dll` | native | not needed: MSVC runtime redistributable | `Quire.EfidataImpl`, `Quire.EfidiffeqImpl`, `Quire.EfigraphicsImpl`, `Quire.EfiimageImpl`, `Quire.EfiioImpl`, `Quire.EfisignalImpl`, `Quire.EfisymbolicsImpl`, `Quire.Efiutl`, `Quire.EfiwaveletsImpl`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.License.Plpf`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mceng`, `Quire.Mcfront12`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Mslisp`, `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.EfisymbolicsUmgd`, `Quire.Native.Engutils`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.Licommonmt`, `Quire.Native.Mcaduser`, `Quire.Native.Mctranslator`, `Quire.Native.Mshex`, `Quire.Native.Msmpl`, `Quire.Native.Mspcons`, `Quire.Native.Msprolog`, `Quire.Native.Rtlcoremt`, `Quire.Native.TeleconUtils`, `Quire.Native.Ucore68`, `Quire.Native.Utl`, `Quire.Ptc.OleInterop` |
| `nrtftree-library.dll` | managed | dependency: vendored NRtfTree LGPL compatibility fork | `Quire.Controls.Core`, `Quire.Controls.Worksheet` |
| `prod_dcu.exe` | native | pending: PTC Creo platform, mirrored under D38 | None |
| `Python.Runtime.dll` | managed | dependency: pythonnet | `Quire.Controls.EquationControl` |
| `runtimes/win/lib/net10.0/System.Management.dll` | managed | dependency: System.Management | None |
| `System.ServiceModel.Duplex.dll` | managed | dependency: System.ServiceModel (dotnet/wcf) | None |
| `System.ServiceModel.Http.dll` | managed | dependency: System.ServiceModel (dotnet/wcf) | `Quire.LicenseWizard` |
| `System.ServiceModel.Primitives.dll` | managed | dependency: System.ServiceModel (dotnet/wcf) | `Quire.LicenseWizard` |
| `System.ServiceModel.Security.dll` | managed | dependency: System.ServiceModel (dotnet/wcf) | None |
| `System.Windows.Interactivity.dll` | managed | substitute: Microsoft.Xaml.Behaviors.Wpf | `Quire` |
| `vcomp140.dll` | native | not needed: MSVC runtime redistributable | `Quire.Native.Creo3dfit` |
| `vcruntime140.dll` | native | not needed: MSVC runtime redistributable | `Quire.EfibesselImpl`, `Quire.EficalculusImpl`, `Quire.EficoreImpl`, `Quire.EfidataImpl`, `Quire.EfidebugImpl`, `Quire.EfidiffeqImpl`, `Quire.EfifinanceImpl`, `Quire.EfifittingImpl`, `Quire.EfifourierImpl`, `Quire.EfigraphicsImpl`, `Quire.EfiimageImpl`, `Quire.EfiioImpl`, `Quire.EfimatrixImpl`, `Quire.EfisignalImpl`, `Quire.EfisolverImpl`, `Quire.EfispecialImpl`, `Quire.EfistatisticsImpl`, `Quire.EfisymbolicsImpl`, `Quire.Efiutl`, `Quire.EfiwaveletsImpl`, `Quire.Engine`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.License.Plpf`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mceng`, `Quire.Mcfront12`, `Quire.Msclr`, `Quire.Msgen`, `Quire.Mslisp`, `Quire.MspconsMgd`, `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.Cryptomt`, `Quire.Native.Dlmmgrmt`, `Quire.Native.EfistatsciImpl`, `Quire.Native.EfisymbolicsUmgd`, `Quire.Native.Engutils`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.I18nmt`, `Quire.Native.I18nxmt`, `Quire.Native.Liappcoremt`, `Quire.Native.Libgifmt`, `Quire.Native.Libjpegmt`, `Quire.Native.Libpngmt`, `Quire.Native.Libtiffmt`, `Quire.Native.Licommonmt`, `Quire.Native.Limanifestmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Mcaduser`, `Quire.Native.Mctranslator`, `Quire.Native.Mshex`, `Quire.Native.Msmpl`, `Quire.Native.Mspcons`, `Quire.Native.Msprolog`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt`, `Quire.Native.TeleconUtils`, `Quire.Native.Ucore68`, `Quire.Native.Udata68`, `Quire.Native.Ui18n68`, `Quire.Native.Utfstrmt`, `Quire.Native.Utl`, `Quire.Native.Xercescmt`, `Quire.Native.ZlibNgmt`, `Quire.Ptc.OleInterop` |
| `vcruntime140_1.dll` | native | not needed: MSVC runtime redistributable | `Quire.EfidataImpl`, `Quire.EfidiffeqImpl`, `Quire.EfifittingImpl`, `Quire.EfifourierImpl`, `Quire.EfiimageImpl`, `Quire.EfiioImpl`, `Quire.EfimatrixImpl`, `Quire.EfisignalImpl`, `Quire.EfispecialImpl`, `Quire.EfistatisticsImpl`, `Quire.EfisymbolicsImpl`, `Quire.Efiutl`, `Quire.EfiwaveletsImpl`, `Quire.License.Plpf`, `Quire.Mccore12`, `Quire.Mcfront12`, `Quire.Native.Asyncoremt`, `Quire.Native.Baselibmt`, `Quire.Native.CoretoolsSh`, `Quire.Native.CoreutilsSh`, `Quire.Native.Dlmmgrmt`, `Quire.Native.EfistatsciImpl`, `Quire.Native.EfisymbolicsUmgd`, `Quire.Native.Engutils`, `Quire.Native.ExitloggerAppSh`, `Quire.Native.I18nmt`, `Quire.Native.Liappcoremt`, `Quire.Native.Licommonmt`, `Quire.Native.Limanifestmt`, `Quire.Native.Lutilsmt`, `Quire.Native.Mcaduser`, `Quire.Native.Mctranslator`, `Quire.Native.Mshex`, `Quire.Native.Msmpl`, `Quire.Native.Mspcons`, `Quire.Native.Msprolog`, `Quire.Native.Rtlcoremt`, `Quire.Native.Srvcmgrmt`, `Quire.Native.TeleconUtils`, `Quire.Native.Ucore68`, `Quire.Native.Ui18n68`, `Quire.Native.Utl`, `Quire.Native.Xercescmt` |

## Satellite resource assemblies

Localised resources ship beside their assembly in one folder per culture. Quire builds its own from
Quire-authored resources ([D21](decisions.md)).

| Assembly | Cultures |
|---|---|
| `Quire` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Calculation.Core` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.CollapsibleArea` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.Core` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.EquationControl` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.ExcelComponent` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.Include` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.Plots` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.SolveBlock` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.Text` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.Whiteboard` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.Controls.Worksheet` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.DevComponents.WpfDock` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.DevComponents.WpfRibbon` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `Quire.LicenseWizard` | de, en-US, es, fr, it, ja, ko, ru, zh-CN, zh-TW |
| `System.Windows.Interactivity.dll` | de, en, es, fr, it, ja, ko, ru, zh-Hans, zh-Hant |

## Regenerate / explore the next unlocks

```powershell
python tools/validation/assembly_map.py
python tools/validation/assembly_map.py --assume-complete Quire.Core
```

The scenario changes the readiness calculation only. It does not grant an IL pass or edit completion records.
Whole-assembly completion requires the assembly’s own project, all mapped original methods represented and
every compiled method matching, with current artifact identities. A source with no stubs is not sufficient.

The companion `assembly-map.json` holds every unit with its original references, native imports, scope
counts, host and project references.
