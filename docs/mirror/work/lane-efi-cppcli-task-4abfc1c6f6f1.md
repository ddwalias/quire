# Efi C++/CLI lane checkpoint

- Owner: task `task_4abfc1c6f6f1`; branch `feature/codex-efi-rest`.
- Scope: `Quire.Efiutl`, `Quire.EfiimageImpl`, and `Quire.EfidiffeqImpl`; `MplPrelude` and `McdRun` wait for the Mpl compiler lane.
- `Quire.Efiutl` batch 1: mixed-mode wrapper plus `Function` fields, constructor, `InOrOutArgs`, `function_registry`, `function_register`, `CheckError`, and `<Module>.Efi.Throw` implemented; changed methods compare exact.
- `Quire.Efiutl` Release IL: PASS, 110 checked, 91 exact; full lane gate PASS after the wrapper retained `net10.0` compatibility for downstream projects. 174 original methods have no candidate counterpart yet; report `.mirror-cache/release-il-99dac0b802af/release-il.json`.
- `Quire.EfiimageImpl` batch 1: mixed-mode wrapper and `Mcd.EnforceOrder` field, constructor, and `dv` implemented. `dv` uses an unchecked managed-reference cast because the original call omits `castclass`.
- `Quire.EfiimageImpl` Release IL: PASS, 83 checked, no failures; constructor and `dv` changed from generated stubs to exact. 132 original methods have no candidate counterpart yet; report `.mirror-cache/release-il-da92ccd18c06/release-il.json`.
- `Quire.EfiimageImpl` batch 2: `Image.correlate`, `convolve`, `dct`, and `idct` implemented exactly as forwarding methods. `convolve_correlate` and `dct_` remain marked stubs; `__declspec(noinline)` preserves the call shape in the four wrappers.
- `Quire.EfiimageImpl` Release IL: PASS, 87 checked, no failures; 2 unfinished generated stubs and 263 methods without candidate counterparts remain; report `.mirror-cache/release-il-1586571238a4/release-il.json`.
- `Quire.EfiimageImpl` batch 3: `Image.binarize` and `<Module>.Efi.Throw` implemented exactly. The three delegated `binarize_*` operations remain marked stubs.
- `Quire.EfiimageImpl` Release IL: PASS, 89 checked, no failures; 5 unfinished generated stubs and 258 methods without candidate counterparts remain; report `.mirror-cache/release-il-3ea5c42bc8e8/release-il.json`.
- `Quire.EfidiffeqImpl` batch 1: mixed-mode wrapper and `Mcd.EnforceOrder` field, constructor, and `dv` implemented. `dv` uses the same unchecked cast required by the original IL.
- `Quire.EfidiffeqImpl` Release IL: PASS, 83 checked, no failures; constructor and `dv` changed from generated stubs to exact. 226 original methods have no candidate counterpart yet; report `.mirror-cache/release-il-ed1a36d2f546/release-il.json`.
- Remaining: continue exact batches in the three C++/CLI assemblies. `MplPrelude` and `McdRun` wait for the Mpl compiler lane.
