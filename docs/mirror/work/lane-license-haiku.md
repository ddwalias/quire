# Lane: Quire.LicenseWizard and Quire.License.Plpf

- Owner: Haiku worker (Orca task `task_e3a165153094`, dispatch `ctx_5e6d78017dc1`).
- Branch: `mirror/licensewizard-haiku` (worktree of `main`). Last landed batch: `4f5e044bb` (batch 24).

## Quire.LicenseWizard

- Release IL (`python tools/validation/release_il.py --base main --project Quire.LicenseWizard`): PASS, 773 checked,
  773 exact, 0 failures, 0 missing, 1 unfinished (generated stub, not implemented).
- Members landed in batches 1-24: svcutil data contracts and WCF client/contract partials (`Ptc.Account`, `Ptc.License`),
  `Model.LicenseService`, `Model.AccountServiceHelper`, `Model.LicenseServiceHelper`, `Model.CollectedData`,
  `Model.ProductInfo`, `Model.ProductSpy`, `Model.NetworkInterfaces` (except `GetMACs`), `Model.Locality`,
  `Model.PerfectureLocality`, `Model.BackgroundWorker`, `LicenseServiceException`, converters, `ProductInfo.Constants`,
  `XamlGeneratedNamespace.GeneratedInternalTypeHelper`, `LicenseWizardCommandLineArguments`, `App`, `BasePage`,
  `ProductCode` control, `ProgressStatusBox`, `InfoPopup`, `ErrorMessageBox`, `DonePage`, `ProvideInfoPage`,
  `AcquireLicensePage`, `LoginPage`, `ConfigureLicensePage`, `WelcomePage`, `MainWindow`, `CreatePTCAccountPage`.
- Project changes: `Quire.LicenseWizard.csproj` adds a ProjectReference to `Quire.License.Plpf` (NetworkInterfaces needs
  `Quire.PtcLicensePlpf.LicenseImpl`) and `System.Management` 10.0.0 (the original references `System.Management`).

### Remaining mismatches

- `Model.NetworkInterfaces.GetMACs` stays a generated stub (parked). The Mathcad IL calls `ManagementObjectSearcher.Get`
  with `callvirt` on a `newobj` receiver; C# source compiles that call to `call`, so the exact shape cannot be written in
  C#. Same family as the open callvirt/call decision in `docs/mirror/work/equationeditor-callvirt-finding.md`.

## Quire.License.Plpf

- Not mirrored. The original is C++/CLI: `LicenseImpl` calls native `plp_*` functions and `cu_UnIndent`, and reads
  native `std::string` globals through `<Module>`. The Release gate reports PASS with 0 checked and 31 generated stubs,
  which is vacuous (nothing measured).
- The C# stand-in in `src/Quire.License.Plpf` stays as is; it exists only so LicenseWizard compiles.

## Blockers (one each)

1. Plpf native closure: the native import libraries for the Plpf `plp_*`/`cu_UnIndent`/`std::string` symbols are not in
   the repo (`docs/mirror/native/exports.txt` has the Creo DLL exports but no buildable native projects for
   liappcoremt, licommonmt, lutilsmt, dlmmgrmt, asyncoremt, baselibmt, rtlcoremt, coretools_sh, coreutils_sh,
   exitlogger_app_sh). A MixedMode vcxproj cannot be built until that closure exists.
2. `LicenseWizard.exe` native host: the native launcher is not mirrored; only the managed `App.Main` is.
