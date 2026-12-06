# Lane: Quire.LicenseWizard app host (LicenseWizard.exe)

- Owner: Orca worker `task_a2beb0270fb4` (session `c4926d61-0e35-4543-beff-bac95b8b0c96`), coordinator `fdd6235e-0c22-404c-a221-3b766724035d`.
- Branch: `feature/licensewizard-winexe`, from `main` (`0ca750c0d`). Worktree `C:/Users/DuyDang/orca/workspaces/Quire/anthias`.
- Ruling applied: `LicenseWizard.exe` follows `MathcadPrime.exe` (commit `d232701a0`, scope in `scope-licensewizard-exe.md` Option A, D38/D40). The original is the stock .NET apphost, so no native project is created.

## What changed

- `src/Quire.LicenseWizard/Quire.LicenseWizard.csproj`: `<OutputType>WinExe</OutputType>` (with a comment). Nothing else. No `Generated/` file, no `tools/` file, no stub was touched.
- Release output (`dotnet build src/Quire.LicenseWizard/Quire.LicenseWizard.csproj -c Release`): `Quire.LicenseWizard.exe` (apphost, GUI subsystem, WPF), `Quire.LicenseWizard.dll`, `Quire.LicenseWizard.runtimeconfig.json` (`net10.0`, `Microsoft.NETCore.App` and `Microsoft.WindowsDesktop.App` 10.0.0), `Quire.LicenseWizard.deps.json`, and `Quire.License.Plpf.dll` beside them.
- Output name: `Quire.LicenseWizard.*` (the project name, as the Mirror assembly is named). The original files are `LicenseWizard.exe` / `LicenseWizard.dll`. Renaming via `AssemblyName=LicenseWizard` would change the assembly identity the gate resolves, so it is not done here.
- `OutputType` note: `src/Quire/Quire.csproj` keeps `Library` with the comment "MathcadPrime.dll is an assembly mirror; the legacy Quire application has been retired". It does not say "for IL validation", and it never emits `MathcadPrime.exe`, so no constraint of that kind applies to LicenseWizard. The `Main` entry point already exists in `src/Quire.LicenseWizard/Mirrored/LicenseWizard.App.cs`, so WinExe compiles without a new entry point.

## Gate report

- `python tools/validation/release_il.py --base main --project Quire.LicenseWizard`: **PASS**. 773 checked, 773 exact, 0 failures, 0 missing, 0 verdict changes. 1 skipped: `Model.NetworkInterfaces.GetMACs`, a generated stub (parked, as before). Report: `.mirror-cache/release-il-79e001a804ae/release-il.json`.
- Solution build (`dotnet build Quire.slnx -c Release`): 0 errors from LicenseWizard; 6 errors in `tests/Quire.Differential.Tests` (CS0103 `FieldProvenance`, `StructureReader`; CS0118 `Hashtable`) and `tools/Quire.Tools.MemberGen` (8 errors). Neither project references `Quire.LicenseWizard` (only `Quire.slnx` does), so they are not caused by this change; they were not checked against an unchanged base build.
- Consumers: no `.csproj` or `.props` references `Quire.LicenseWizard`. The only reference is `Quire.slnx`, so WinExe has no consumer to break.

## Start-up evidence (Release output run for 20 s)

- The apphost starts, the runtimeconfig resolves, and the managed `App.Main` runs.
- It fails at `App.InitializeComponent` (`App.cs:87`): `IOException: Cannot locate resource 'app.xaml'`. The original application XAML (`app.xaml`, `MainWindow.xaml` and the page XAML, compiled to BAML) is not in the mirror.

## Remaining blockers for the host to run

1. **XAML resources.** `app.xaml`, `MainWindow.xaml` and the page XAML (as BAML `Page` items with the `/Quire.LicenseWizard;component/` pack URIs) are not in the project. This is the failure above. Their source is not in the repo; the owner must say whether they are to be authored or extracted into the local cache (D15: no committed originals).
2. **`LicenseWizard.dll.config`.** The WCF endpoints (`LicenseServicePort`, `PtcAccountServicePort`) and `gcAllowVeryLargeObjects` are read from this file, which is not in the output. It must be copied from the install or authored; it is not committed.
3. **`Quire.License.Plpf` is a stub.** The copied `Quire.License.Plpf.dll` is the C# stand-in (`Generated/Mirror`, 28 `MirrorStub.NotImplemented` members). The original is C++/CLI over native `plp_*` and `liappcoremt`/`licommonmt`-family libraries (not mirrored). Its Release gate is vacuous (0 checked). Any licensing call throws until those are mirrored (D38).
4. **`GetMACs`** stays a stub (callvirt/call shape, see `lane-license-haiku.md`).
5. **Runtime.** The host is framework-dependent and needs the .NET 10 Desktop runtime (`Microsoft.WindowsDesktop.App`) installed.
