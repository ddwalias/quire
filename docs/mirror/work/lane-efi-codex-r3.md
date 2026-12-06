# EFI C++/CLI lane — codex-r3

- Owner: task_b74e2776bfe5; landed on main as `579e576e1` (branch `mirror/efi-codex-r3-utl1`); follow-up doc-only branch `mirror/efi-codex-r3-utl2`.
- Scope: `Quire.Efiutl`, `Quire.EfiimageImpl`, `Quire.EfidiffeqImpl`.

## Landed this round

- `Quire.Efiutl` batch: `Efi.Utl.is_matrix(object, predicate_matrix, ref MatVal)` and `Efi.Utl.is_real(object, predicate_real, double*)` are exact in the C++/CLI port. Their generated stubs are removed in the same change. Release IL: PASS, 176 checked.

## Measured parks (not landed)

Each shape was built standalone and compared with `ildiff`-style IL diffs against `Efi.Utl.il`:

- `Efi.Utl.is_scalar(object)`, `is_scalar(object, ref NumVal)`, `is_matrix(object)`, `is_matrix(object, ref MatVal)`: Mathcad's null test is a single-exit `uint8` local with `brtrue`/`beq` polarity. MSVC emits `brfalse`/`bne.un` with the other arm as fallthrough for `if`/`else`, ternary, and `goto` single-exit forms; the early-return form gives the right polarity but two exits and a different local layout (15 vs 18 entries). Five shapes measured.
- `Efi.Utl.is_real(object)`, `is_real(object, double*)`, `is_int(object)`, `is_int(object, int*)`, `is_int(object, predicate_int, int*)`, `is_bool(object)`, `is_bool(object, bool*)`, `is_bool(object, predicate_bool, bool*)`: same single-exit `uint8` local pattern; the `is_bool` predicate form also needs a stored `int` temp at local 1 and `stind.i1`. Parked after 2–3 shapes each.
- `Efi.Utl.is_wchar(object, char*)` and `is_wchar(object)`: the Haiku lane's parks stand.
- `Efi.Utl.is_char` / `as_char`, the vector/matrix `is_*` and `as_*` families (`is_vector`..`as_nnint`, `is_pint`, `is_nint`, `is_npint`, `is_nnint`, `is_preal`, `is_nreal`, `is_npreal`, `is_nnreal`) depend on `Efi.Error` template helpers (`is_matrix<ofsize_t>`, `is_real<gthan>`, `is_char`, and the `as_*` helpers) that are not yet matched.

- `Efi.Utl.as_string(object, uint, string)`, `as_string(object, uint)`, `as_string(object)`: parked. The shape is Mathcad's single-exit form (`result`/`ret` locals, `brfalse` to `Efi.Throw`, `br` to the return). MSVC zero-initializes the unassigned `result` managed local with an extra `ldnull; stloc.0` at entry, which Mathcad does not have (2 measured shapes: `result` declared first and last, with `ret` assigned first; both add the initialization). Trial reverted.

## Remaining on current main (Release IL report)

- `Quire.Efiutl`: 273 Mathcad members without a Quire pair before this batch (134 `Efi.Utl` overloads, 137 `<Module>` CRT/STL/Efi.Error helpers, 1 `Function.MarshalRet`, 1 `PinnedArrayMemory.alloc`). Generated stubs remaining: `Function.Invoke1..10`, `MarshalArg`, `MarshalRet`, and the `Efi.Utl` / `Efi.Error` members listed above.
- `Quire.EfiimageImpl`: 258 no-pair members (127 `Efi.Image`); `convolve_correlate`, `dct_`, `binarize_auto`, `binarize1`, `binarize2` still depend on `efistatsci` exports.
- `Quire.EfidiffeqImpl`: 251 no-pair members (222 `<Module>` CRT/STL, 29 `Efi.DiffEq` wrappers).

Baseline Release IL report before this round: `.mirror-cache/release-il-b69c725923dd/release-il.json` (365 checked, 357 exact, 17 generated stubs, 782 no-pair). Post-batch report: `.mirror-cache/release-il-3e5592516e21/release-il.json` (PASS, 176 checked, Efiutl only).
