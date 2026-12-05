# Efi C++/CLI lane checkpoint (haiku-h6)

- Owner: task `task_e5dd128bb71d`; branch `feature/haiku-h6-efi`.
- Scope: `Quire.Efiutl`, `Quire.EfiimageImpl`, `Quire.EfidiffeqImpl`.

## Quire.Efiutl (batch)

- Implemented `Function.TooManyArgs`, `Fdelegate` constructors (mem-initializer list, so MSVC places the base `object::.ctor` last as in Mathcad), `invoke_dbl_to_dbl`, `_pure`, `_img`, `invoke_dbl_to_cplx`, and `invoke_cplx_to_cplx`.
- Generated stubs removed in the same change: `TooManyArgs`, both `Fdelegate` constructors, `invoke_dbl_to_cplx`, `invoke_cplx_to_cplx`.
- Park resolved: `TooManyArgs` and the invoke methods' fallback `Efi.Throw` gets `GC.KeepAlive(this)` added by MSVC unless code follows the call. A file-local `EFI_THROW_NORETURN` macro (`Throw` followed by `__assume(0)`) keeps `Efi::Throw` a plain call. A `[[noreturn]]` on `Efi::Throw` itself regressed `Efi.Error.as_real`/`as_bool`; a `[[noreturn]]` forceinline wrapper added a no-counterpart member. Both were discarded.
- Release IL: PASS, 163 checked, no failures; report `.mirror-cache/release-il-fcd85da9f10b/release-il.json`.

## Re-verified parks (measured)

- `Efi.Fdelegate` constructors: shape A (body assignments, base call first, recorded earlier) fails; shape B (mem-initializer list) is exact. Resolved.
- `Efi.Fdelegate.invoke_dbl_to_cplx` / `invoke_cplx_to_cplx`: shape A (explicit success-path `KeepAlive`, `Efi.Throw` fallback) adds a second `KeepAlive` at the shared exit; shape B (`return;` after the success-path `KeepAlive`) matches instructions, with only parameter names differing (`result`/`value` vs `res`/`v`, not in Release IL). Resolved.
- `Efi.User.Function.TooManyArgs`: shape A (plain `Efi.Throw; return nullptr`) adds `GC.KeepAlive(this)`; shape B (`[[noreturn]] Efi::Throw`) is exact but regresses `as_real`/`as_bool`; shape C (`__forceinline` `[[noreturn]]` wrapper) adds a no-counterpart member; shape D (file-local macro with `__assume(0)`) is exact with no new member. Resolved with D.

## Still parked

- `Efi.User.Function.Invoke1..10`, `Hidden1..10`, `MarshalArg`, `MarshalRet`: depend on unmatched Efiutl native allocation members (`ImcAllocator::allocate_array`, `MathcadArrayAllocate`); not re-attempted in this batch.
- `Quire.EfiimageImpl`: `Image.convolve_correlate`, `dct_`, `binarize_auto`, `binarize1`, `binarize2` remain blocked. `main` still has no `convolve_or_correlate`, `conv_corr_1D_apply_shift`, binarize, or dct exports in `Quire.Native.EfistatsciImpl`, so there is nothing to unblock them.
## Quire.EfidiffeqImpl (batch)

- Implemented `PdeDims` 8-argument constructor (mem-initializer list for the two field stores, then the original's `Core.sub`, `Matrix.div`, and bottom checks) and `to_int`. Generated stubs for both removed in the same change.
- Park resolved: `to_int` exact with a file-local `EFI_THROW_NORETURN` (`Throw` then `__assume(0)`) and the receiver keep-alive kept only on the success path. The recorded extra `GC.KeepAlive` after `get_IsInt` did not appear with this shape. `PdeDims` constructor exact (108 instructions).
- Release IL: PASS, 100 checked (was 98); the C4702 suppression is needed for the same reason as Efiutl.
- `to_int` and the constructor differ from Mathcad only in parameter names (`x`, `left`... vs `value`), which Release IL does not compare.

## Still parked

- `Efi.User.Function.Invoke1..10`, `Hidden1..10`, `MarshalArg`, `MarshalRet`: depend on unmatched Efiutl native allocation members (`ImcAllocator::allocate_array`, `MathcadArrayAllocate`); not re-attempted in this batch.
- `Quire.EfiimageImpl`: `Image.convolve_correlate`, `dct_`, `binarize_auto`, `binarize1`, `binarize2` remain blocked. `main` still has no `convolve_or_correlate`, `conv_corr_1D_apply_shift`, binarize, or dct exports in `Quire.Native.EfistatsciImpl`, so there is nothing to unblock them.
