# Efi C++/CLI lane checkpoint

- Owner: task `task_4abfc1c6f6f1`; branch `feature/codex-efi-rest`.
- Scope: `Quire.Efiutl`, `Quire.EfiimageImpl`, and `Quire.EfidiffeqImpl`; `MplPrelude` and `McdRun` wait for the Mpl compiler lane.
- `Quire.Efiutl` batch 1: mixed-mode wrapper plus `Function` fields, constructor, `InOrOutArgs`, `function_registry`, `function_register`, `CheckError`, and `<Module>.Efi.Throw` implemented; changed methods compare exact.
- `Quire.Efiutl` Release IL: PASS, 95 checked; 174 original methods have no candidate counterpart yet; report `.mirror-cache/release-il-782d8d68d231/release-il.json`.
- `Quire.Efiutl` batch 2: `Function.Thunk` is exact; its in/out argument scan and delegate factory dispatch match all 322 Release IL instructions. The C++/CLI `unsigned char` local matches Mathcad's byte. Its invoked `Invoke*`, `Hidden*`, and fallback `TooManyArgs` bodies remain explicit noinline `MirrorStub`s.
- `Quire.Efiutl` Release IL: PASS, 96 checked; 21 generated stubs and 152 methods without candidate counterparts remain; report `.mirror-cache/release-il-47a0e7e4282c/release-il.json`.
- `Quire.Efiutl` batch 3: both `Fdelegate.dbl_to_obj` overloads are exact, including delegate type metadata and method-group construction. The `Fdelegate` constructors and `invoke_dbl_to_obj` remain marked stubs.
- `Quire.Efiutl` Release IL: PASS, 102 checked; 23 generated stubs and 168 methods without candidate counterparts remain; report `.mirror-cache/release-il-e70bf87d5077/release-il.json`.
- `Quire.EfiimageImpl` batch 1: mixed-mode wrapper and `Mcd.EnforceOrder` field, constructor, and `dv` implemented. `dv` uses an unchecked managed-reference cast because the original call omits `castclass`.
- `Quire.EfiimageImpl` Release IL: PASS, 83 checked, no failures; constructor and `dv` changed from generated stubs to exact. 132 original methods have no candidate counterpart yet; report `.mirror-cache/release-il-da92ccd18c06/release-il.json`.
- `Quire.EfiimageImpl` batch 2: `Image.correlate`, `convolve`, `dct`, and `idct` implemented exactly as forwarding methods. `convolve_correlate` and `dct_` remain marked stubs; `__declspec(noinline)` preserves the call shape in the four wrappers.
- `Quire.EfiimageImpl` Release IL: PASS, 87 checked, no failures; 2 unfinished generated stubs and 263 methods without candidate counterparts remain; report `.mirror-cache/release-il-1586571238a4/release-il.json`.
- `Quire.EfiimageImpl` batch 3: `Image.binarize` and `<Module>.Efi.Throw` implemented exactly. The three delegated `binarize_*` operations remain marked stubs.
- `Quire.EfiimageImpl` Release IL: PASS, 89 checked, no failures; 5 unfinished generated stubs and 258 methods without candidate counterparts remain; report `.mirror-cache/release-il-3ea5c42bc8e8/release-il.json`.
- `Quire.EfidiffeqImpl` batch 1: mixed-mode wrapper and `Mcd.EnforceOrder` field, constructor, and `dv` implemented. `dv` uses the same unchecked cast required by the original IL.
- `Quire.EfidiffeqImpl` Release IL: PASS, 83 checked, no failures; constructor and `dv` changed from generated stubs to exact. 226 original methods have no candidate counterpart yet; report `.mirror-cache/release-il-ed1a36d2f546/release-il.json`.
- Re-verified parks: `Efi.User.Function.TooManyArgs` mismatches because MSVC inserts `GC.KeepAlive(this)` after its call to `<Module>.Efi.Throw`; current stub-only project gate passes, report `.mirror-cache/release-il-782d8d68d231/release-il.json`. `Efi.DiffEq.pdeinterp` was tried in C++/CLI; after matching the source's `as` casts and clamp branch, C++ emits array-index operands in a different order (`ldloc.0` vs Mathcad `ldloc.s 27`); the current stub-only project gate passes, report `.mirror-cache/release-il-53318b036539/release-il.json`.
- Remaining: continue exact batches in the three C++/CLI assemblies. `MplPrelude` and `McdRun` wait for the Mpl compiler lane.
