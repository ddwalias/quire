# efistatsci_ consumer gap: re-measurement (2026-12-06)

- **Owner:** dispatched worker, Orca task `task_8a146e98e3ff`.
- **Branch:** `mirror/efistatsci-wolffish`, from `main` at `297821d70`.
- **Baseline:** `native_gate.py --base main --project Quire.Native.EfistatsciImpl` passes with 398 checked (today).
- **Landed exports in this batch:** none. No candidate became exact and landable; see below.

## What was measured

Machine code was read from the original `efistatsci_.dll` with the pinned `dumpbin /disasm`. Scratch output stayed outside the repository (D15). Each open consumer export was classified by its direct callees, with its current gate status:

- **Wrappers** (the `siguniv_*` / `imguniv_*` entry points that check their arguments and forward to a typed `sigdbl_*` / `imgdbl_*` export). Callees are exports, not internal targets.
- **Dispatchers** that the original compiles to an image-relative jump table (D29). Their callees are mostly exact typed leaves, but the table has not been reproduced.
- **Kernels** that call private internal targets outside any manifest, or depend on many non-exact exports.

## Wrapper group: 15 functions measured with four shapes each

Each wave builds the whole candidate project and runs `native_gate.py`. Typed callees were stubbed (`__declspec(noinline)`, returning `nullptr`) so that a wrapper's bytes could be compared without its closure. A stub fails by itself, and the wrapper's verdict is independent of that.

| Shape | Checks | Epilogue | Result for the 15 wrappers |
|---|---|---|---|
| A | combined `\|\|` checks | `if (e = f()) return e; return nullptr;` | all fail at the epilogue (`mov rcx,rax` vs `xor ecx,ecx`) |
| B | combined `\|\|` checks | `e = f(); return e ? e : nullptr;` | all fail on length (33–69 bytes vs 62–107 in the original) |
| C | separate early returns | `e = f(); return e ? e : nullptr;` | same lengths as B; MSVC merges the identical return blocks |
| D | separate early returns | `r = nullptr; if (e = f()) r = e; return r;` | **all 15 match** their original bytes |

Shape D (the source of the probe is kept outside the repository) is the form that matches. The original keeps an explicit select (`xor ecx,ecx; test rax,rax; cmovne rcx,rax`), and the ternary form folds to a tail jump, which is why B and C fail.

The 15 wrappers, all matching under shape D:

- `siguniv_window_raised_cosine`
- `imguniv_moment_invariant`
- `siguniv_transform_discrete_cosine_II`, `_inverse`, `_pow2`, `_inverse_pow2`, `_2d`, `_2d_pow2`
- `siguniv_timefreq_autocorrelate_born_jordan`, `_cone`, `_margeneau_hill`, `_wigner`, `_custom`
- `imguniv_warp_tiepoint`, `imguniv_filter_wiener`

## Why nothing landed

Each wrapper's typed callee is a non-exact export. Landing a wrapper requires the callee to be exact, because a new function must pass the gate, and a stub does not. The 15 callees are: `sigdbl_window_raised_cosine` (713 bytes), `imgdbl_moment_invariant` (1097), `imgdbl_warp_tiepoint` (551), `imgdbl_filter_wiener` (562), `sigdbl_transform_discrete_cosine_II` (367), `_inverse` (367), `_pow2` (537), `_inverse_pow2` (537), `_2d` (520), `_2d_pow2` (1150), and `sigdbl_timefreq_autocorrelate_born_jordan` (542), `_cone` (1589), `_margeneau_hill` (1347), `_wigner` (2427), `_custom` (1658). None of them is exact today.

## Not measured in this batch

- `siguniv_timefreq_autocorrelate_choi_williams` (201 bytes; its typed callee is the `sigdbl` choi-williams export) and `siguniv_transform_discrete_fourier` (132 bytes; selects `sigcpx`/`sigdbl` by input type) are wrappers with extra logic. They have not been written or measured.
- Dispatchers blocked by the jump table: `matuniv_validate`, `matuniv_wrap_data`, `matuniv_wrap_matrix`, `matuniv_malloc`, `matuniv_range`, `matuniv_subtract`, `matuniv_threshold`, `matuniv_add_scalar`, `matuniv_cast`, `matuniv_assign_*`, `matuniv_read_raw`, `matuniv_write_raw`, and similar.
- Kernels with private internal calls or large closures (morphology, grayscale, convolution, correlation, DCT/timefreq internals, set/PPM and color conversion, `allocImagColArr` with its internal target at `0xaa750`). No shapes were written for these.

So three measured shapes per function exist only for the 15 wrappers, and even there the landing is blocked by the typed callees.

## Remaining work

1. Make the 15 typed callees exact, smallest first: `sigdbl_transform_discrete_cosine_II` (367 bytes), then `_inverse`, `_pow2`, `_inverse_pow2`, then the rest. Each then lands with its wrapper in the same batch.
2. Measure choi-williams and Fourier with the same four-shape waves.
3. Re-measure the dispatcher and kernel groups against the current gate, with the closures named first.
