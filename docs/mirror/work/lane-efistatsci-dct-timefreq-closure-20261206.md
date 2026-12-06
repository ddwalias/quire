# efistatsci_ DCT and timefreq closure (separate lane, 2026-12-06)

- **Status:** unassigned. Recorded so that it can be given to an owner. No code has landed.
- **Baseline:** `native_gate.py` passes with 398 exports checked on `main` at `85ede5ac1`.

## Blocked wrappers

The following 15 wrappers match their original bytes in the shape measured in [lane-efistatsci-consumer-remeasure-20261206.md](lane-efistatsci-consumer-remeasure-20261206.md) (select-form epilogue with separate early returns). None can land until its typed callee is exact, because a stub callee fails the gate.

- `siguniv_window_raised_cosine` → `sigdbl_window_raised_cosine` (713 bytes)
- `imguniv_moment_invariant` → `imgdbl_moment_invariant` (1097)
- `imguniv_warp_tiepoint` → `imgdbl_warp_tiepoint` (551)
- `imguniv_filter_wiener` → `imgdbl_filter_wiener` (562)
- `siguniv_transform_discrete_cosine_II` → `sigdbl_transform_discrete_cosine_II` (367)
- `siguniv_transform_discrete_cosine_II_inverse` → `sigdbl_transform_discrete_cosine_II_inverse` (367)
- `siguniv_transform_discrete_cosine_II_pow2` → `sigdbl_transform_discrete_cosine_II_pow2` (537)
- `siguniv_transform_discrete_cosine_II_inverse_pow2` → `sigdbl_transform_discrete_cosine_II_inverse_pow2` (537)
- `siguniv_transform_discrete_cosine_II_2d` → `sigdbl_transform_discrete_cosine_II_2d` (520)
- `siguniv_transform_discrete_cosine_II_2d_pow2` → `sigdbl_transform_discrete_cosine_II_2d_pow2` (1150)
- `siguniv_timefreq_autocorrelate_born_jordan` → `sigdbl_timefreq_autocorrelate_born_jordan` (542)
- `siguniv_timefreq_autocorrelate_cone` → `sigdbl_timefreq_autocorrelate_cone` (1589)
- `siguniv_timefreq_autocorrelate_margeneau_hill` → `sigdbl_timefreq_autocorrelate_margeneau_hill` (1347)
- `siguniv_timefreq_autocorrelate_wigner` → `sigdbl_timefreq_autocorrelate_wigner` (2427)
- `siguniv_timefreq_autocorrelate_custom` → `sigdbl_timefreq_autocorrelate_custom` (1658)

The sizes are the original's extents, including chained unwind ranges.

## DCT-II core (measured structure)

`sigdbl_transform_discrete_cosine_II` at RVA `0x9a2b0` has a primary `.pdata` range of 190 bytes. Its direct callees are:

- `0x48710` = `matdbl_assign` (export, 355 bytes, not exact)
- `0x4b5a0` = `matdbl_transpose` (export, 217 bytes, not exact)
- `0x9cb70` (internal, 1192 bytes, unrolled by four). It calls `0x9ac40` (internal, 7981 bytes) and the import slot `0xac228`.

Neither `0x9cb70` nor `0x9ac40` is in `internal-targets.json`. Both would need either an exact body, a manifest entry with a matching candidate definition, or a D25 park with recorded shapes.

## Timefreq and Fourier cores

The `sigdbl_timefreq_autocorrelate_*` and `sigdbl_transform_discrete_cosine_II_*` variants each call internal kernels of their own. Their callees were classified from the original's direct calls. The variant table above gives the exports; the internal closure has not been mapped beyond the DCT-II core.

## Notes for the owner

- Landing order: the callee first, then its wrappers in the same batch. The smallest callee is `sigdbl_transform_discrete_cosine_II` (its closure above).
- The choi-williams wrapper (`siguniv_timefreq_autocorrelate_choi_williams`) and the Fourier wrapper (`siguniv_transform_discrete_fourier`) have the same blocking callee structure and are tracked in [lane-efistatsci-dispatchers-20261206.md](lane-efistatsci-dispatchers-20261206.md).
