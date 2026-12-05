# Lane: Quire.LicenseWizard (and Quire.License.Plpf)

- Owner: Haiku worker (Orca task `task_e3a165153094`); branch `mirror/licensewizard-haiku`, child worktree of `main`.
- Members landed so far: svcutil data contracts `ldapAttribute`, `attributeModification`-style DTOs of `Ptc.Account`
  (`isCustomer`, `isCustomerResponse`, `isPartner`, `isPartnerResponse`, `modifyAccount`, `modifyAccountResponse`); authored
  `Model.Locality`, `Model.PerfectureLocality`, `LicenseServiceException`; converters `ShowErrorMessageConverter`,
  `ShowIfCheckedConverter`, `InverseBooleanToVisibilityConverter`, `IndeterminateProgressTypeConverter`.
- Release IL report (batch 4): `python tools/validation/release_il.py --base main --project Quire.LicenseWizard` PASS,
  108 checked, 108 exact, 0 failures.
- Method of the svcutil DTOs: the ILSpy view of the original (cached, `.mirror-cache`) is the source; attributes kept.
- Idiom exceptions (IL-driven): `IndeterminateProgressTypeConverter.Convert` uses `value is int` then `(int)value` (the pattern
  form differs); `Locality.ToString` uses `string.Format("{0} ({1})", ...)` (the original was compiled to String.Format, not the
  interpolated-string handler).
- Remaining: about 660 generated stubs (WCF clients, service helpers, WPF pages, MainWindow, App, ProductInfo, LicenseService,
  AccountServiceHelper, NetworkInterfaces, CollectedData, PageModel, BackgroundWorker, ProgressStatusBox, ErrorMessageBox ...).
  Ten `.cctor` members pair with nothing until the static field initializers are written.
- Plpf: not started (see the Plpf section once written).
