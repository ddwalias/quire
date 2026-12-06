# efistatsci_ dispatcher and wrapper measurements (2026-12-06)

- **Owner:** dispatched worker, Orca task `task_64cf8a378e8a`.
- **Branch:** `mirror/efistatsci-wolffish`, from `main` at `85ede5ac1`.
- **Landed exports in this batch:** none. Every candidate measured here is either blocked by a non-exact callee (the choi-williams and Fourier wrappers) or not yet exact (the dispatchers).
- **Method:** each wave builds the whole project with the candidate source and runs `native_gate.py`. Typed callees that are not yet exact were stubbed with `__declspec(noinline)` so that only the caller's bytes were compared. Probe source was kept outside the repository (D15), and the project file was reverted after each measurement.

## Measured shapes (three per function)

| Function (original bytes) | Shape S1 (separate checks, ternary-free switch) | Shape S2 (combined checks / if-chain) | Shape S3 (switch with breaks / grouped cases) |
|---|---|---|---|
| `siguniv_timefreq_autocorrelate_choi_williams` (201) | **PASS** (callee stub) | **PASS** (callee stub) | FAIL: epilogue `mov rcx,rax` at `+0x37` |
| `siguniv_transform_discrete_fourier` (132) | FAIL: length 144 | FAIL: length 139 | FAIL: length 111 |
| `matuniv_validate` (216) | FAIL: length 204 | FAIL: length 179 | FAIL: 69 instructions vs 70 |
| `matuniv_wrap_data` (152) | FAIL: bytes differ at `+0x25` | FAIL: length 92 | FAIL: bytes differ at `+0x25` |
| `matuniv_wrap_matrix` (152) | FAIL: length 172 | FAIL: length 122 | FAIL: length 172 |
| `matuniv_malloc` (320) | FAIL: length 344 | FAIL: length 350 | FAIL: length 340 |

Shape details:

- **S1:** null and tag checks as separate early returns, then a switch whose cases each return. For `matuniv_validate`, integer tags use `check_src_f` and the others use `validate`.
- **S2:** combined `||` checks, and an if-chain for the dispatchers.
- **S3:** a switch that falls through to a shared block (`wrap_data`), or breaks out of the switch (`wrap_matrix`, `malloc`, `validate`), with the Fourier wrapper checking the input type first.

## Permutation search on `matuniv_validate` (shape S3)

`native_permute.py --source consumer_probe4.cpp --function matuniv_validate --symbol matuniv_validate --minutes 15` ran 90 attempts (33 did not build). The best candidate stayed at similarity 0.7626 and did not match, although the instruction count is one away (69 vs 70). No patch was kept. Under D29 this function is not parkable, because its own bytes are the thing that fails, so it stays open.

## Why nothing landed

- The choi-williams and Fourier wrappers pass or fail independently of their callees, but they cannot land until their callees are exact. The choi-williams callee `sigdbl_timefreq_autocorrelate_choi_williams` is not exact; the Fourier callees `sigdbl_transform_discrete_fourier` (323 bytes) and `sigcpx_transform_discrete_fourier` (177 bytes) are not exact.
- The dispatchers have no non-exact callees except `matuniv_malloc`, whose typed mallocs are exact. None of the four matches its original bytes in any measured shape. Their differences are in the jump-table and check layout, not in closures.

## Kernel group: classified, not measured with shapes

These functions were classified from the original's direct calls (`0x2d` through `0x3ae20`) against the gate's exact set. They were not written or measured in this batch. Blockers recorded from the call graph:

- Morphology and grayscale kernels (`imguniv_binary_close`, `_open`, `_dilate`, `_erode`, `_thin`, `_skeleton`; `imguniv_grayscale_close`, `_open`, `_dilate`, `_erode`): non-exact typed kernels and `matuniv_validate`/`matuniv_malloc`.
- Convolution and correlation (`imguniv_convolve`, `imguniv_correlate`, `siguniv_convolve`, `siguniv_correlate`): non-exact `siguniv_*` kernels.
- Shape, distance and tie-point (`imguniv_shape_features`, `imguniv_transform_distance`, `imguniv_warp_tiepoint`, `imguniv_filter_quantile`, `imguniv_filter_wiener`, `imguniv_moment_invariant`): non-exact `imgdbl_*` typed kernels.
- Connected components and convex hull (`imguniv_connected_components`, `imguniv_convex_hull`): non-exact `imgu*`/`imgs*` kernels and a jump table.
- Set, colour and PPM (`imgset_*`, `matset_*_mathcad_color`, `matset_malloc_matrices`): non-exact `matset_verify_allsame` (`0x70fb0`) and `matuniv_validate`.
- Read and write (`imguniv_read_pgm`, `imguniv_write_pgm`, `imguniv_write_pbm`, `matuniv_read_raw`, `matuniv_write_raw`, `imgset_read_ppm`, `imgset_write_ppm`): private parsers and writers at internal RVAs.
- Large dispatchers (`matuniv_cast`, `matuniv_range`, `matuniv_subtract`, `matuniv_add_scalar`, `matuniv_threshold`, `matuniv_assign_*`, `imguniv_scale`, `imguniv_rotate`, `imguniv_map_discrete`): jump tables plus non-exact universal callees.

These are unmeasured. Three shapes per function have not been recorded for them, so the kernel group is still open.

## Separate lane: DCT and timefreq closure

The 15 wrappers that match only with their typed callees in place are listed in [lane-efistatsci-consumer-remeasure-20261206.md](lane-efistatsci-consumer-remeasure-20261206.md). Their closure is recorded in its own lane file, [lane-efistatsci-dct-timefreq-closure-20261206.md](lane-efistatsci-dct-timefreq-closure-20261206.md), so it can be assigned separately.
