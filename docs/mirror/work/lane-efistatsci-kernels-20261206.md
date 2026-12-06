# efistatsci_ kernel group checkpoint (2026-12-06)

- **Owner:** dispatched worker, Orca task `task_279bd8ea7e9c`.
- **Branch:** `mirror/efistatsci-wolffish`, from `main` at `d4dde3596`.
- **Landed:** `allocImagColArr` (S1 shape, `mutils_alloc.cpp`). It has one callee, `operator new[]`, which the exact `allocRealColArr` already uses, and it passes the gate as a new function.
- **Method:** each wave builds the project with the candidate source and runs `native_gate.py`. Callees that are not exact are stubbed with `__declspec(noinline)`, so only the caller's bytes are compared. Probe files were kept outside the repository (D15), and the project file was reverted after each wave.

## Measured, three shapes each (smallest first)

| Function (original bytes) | S1 | S2 | S3 | Outcome |
|---|---|---|---|---|
| `allocImagColArr` (98) | **PASS** (select form in the loop) | FAIL: length 97 | FAIL: length 135 | landed (S1) |
| `matset_malloc_matrices` (263) | FAIL: length 142 | FAIL: length 142 | FAIL: length 142 | open |
| `imguniv_grayscale_open` (209) | FAIL: length 197 | FAIL: length 177 | FAIL: length 177 | open |
| `imguniv_grayscale_close` (209) | FAIL: length 197 | FAIL: length 177 | FAIL: length 177 | open |

Shape details:

- **`allocImagColArr`:** S1 uses the ternary `imag ? imag + col*rows : nullptr` in the loop. S2 reads `imag` once and branches inside the loop. S3 tests `imag` outside the loop and runs two loops.
- **`matset_malloc_matrices`:** S1 and S2 call `validate(set)` or `check_set_f(set)`, then loop over `total` calling `matuniv_malloc` (the non-exact dispatcher, stubbed). S3 throws on each check separately, in the original's order. The original is 263 bytes; all three shapes give 142 bytes, so the difference is in the error layout and the loop, not in the checks.
- **`imguniv_grayscale_open` / `_close`:** each allocates a temporary with `src`'s dimensions and type, runs erode (open) or dilate (close) into it with `J = K = 0`, then runs the second kernel into `dst`. S1 keeps the select-form epilogue, S2 returns the first error directly, and S3 stores each error. None matches; the original's epilogue and temporary layout still differ. Both callees are non-exact exports and stub cleanly.

## Closure of the rest (not measured with shapes)

Callees are from the original's direct calls, classified against the gate's exact set. "int" means an internal target outside `internal-targets.json`. Dispatchers that belong to the earlier dispatcher lane (`matuniv_validate`, `wrap_*`, `matuniv_malloc`, `matuniv_range`, `matuniv_cast` and the like) are listed here only as callees.

| Size | RVA | Function | Non-exact callees and internal targets |
|---|---|---|---|
| 156 | `0x158c0` | `imguniv_convolve` | `matuniv_validate`, `siguniv_convolve` |
| 156 | `0x15960` | `imguniv_correlate` | `matuniv_validate`, `siguniv_correlate` |
| 179 | `0x119b0` | `imguniv_convex_hull` | `imgdbl_convex_hull`, `imgu16_convex_hull`, `imgu8_convex_hull` |
| 232 | `0x2e1f0` | `imguniv_threshold_auto` | `imgdbl_threshold_auto`, `imgu16_threshold_auto`, `imgu8_threshold_auto` |
| 237 | `0x25780` | `imguniv_write_pbm` | `imguniv_write_to_bits`, int `0x267a0` |
| 332 | `0x1f960` | `imguniv_shape_features` | `imgdbl_shape_features`, `matuniv_cast` |
| 342 | `0x16630` | `imguniv_transform_distance` | `imgdbl/imgs32/imgu16/imgu8_transform_distance` |
| 358 | `0x33090` | `imguniv_filter_quantile` | `imgdbl/imgs32/imgu16/imgu8_filter_quantile` |
| 392 | `0x60a90` | `matuniv_read_raw` | `matdbl/matflt/mats16/mats32/matu8_read_raw` |
| 474 | `0x2a060` | `imguniv_binary_dilate` | `imgdbl_binary_dilate` |
| 474 | `0x28cd0` | `imguniv_binary_erode` | `imgdbl/imgs32/imgu16/imgu8_binary_erode` |
| 552 | `0xa540` | `imguniv_connected_components` | `imgdbl`, `imgs16`, `imgs32`, `imgu8_connected_components` |
| 588 | `0x25530` | `imguniv_write_pgm` | int `0x267a0`, `matuniv_range`, `matuniv_write_ascii`, `matuniv_write_raw` |
| 616 | `0x93e40` | `siguniv_sample` | int `0x700949c8`, eight `sig*_sample` typed kernels |
| 618 | `0x73470` | `matuniv_signal_to_noise_ratio` | int `0xab71f`, `matuniv_multiply_elem`, `matuniv_subtract`, `matuniv_sum` |
| 623 | `0x26280` | `imgset_read_ppm` | int `0x264f0`, int `0x26750`, `matset_malloc_matrices`, `matset_untile`, `matuniv_read_ascii`, `matuniv_read_raw` |
| 634 | `0x25d10` | `imguniv_read_pgm` | `imguniv_read_from_bits`, int `0x264f0`, int `0x26750`, `matuniv_read_ascii`, `matuniv_read_raw` |
| 639 | `0x7b00` | `matset_assign_from_mathcad_color` | `matset_verify_allsame` |
| 658 | `0x8310` | `imguniv_edge_canny` | `imgdbl_edge_nonmaxima_suppress`, `imguniv_filter_derivative_of_gaussian`, `imguniv_threshold_hysteresis`, int `0xab6f5` |
| 780 | `0x41a00` | `matuniv_subtract` | `matuniv_cast`, `matuniv_malloc` |
| 836 | `0x23750` | `imguniv_grayscale_dilate` | `imgdbl/imgs32/imgu16/imgu8_grayscale_dilate`, `matuniv_cast`, `matuniv_malloc` |
| 836 | `0x22360` | `imguniv_grayscale_erode` | `matuniv_cast`, `matuniv_malloc` |
| 956 | `0x19450` | `imguniv_region_grow_klm` | `imgset_region_grow_klm` |
| 972 | `0x2b370` | `imguniv_binary_close` | `imgdbl_binary_dilate`, `imgdbl/imgs32/imgu16/imgu8_binary_erode`, `matuniv_malloc`, `matuniv_validate` |
| 972 | `0x2afa0` | `imguniv_binary_open` | as `imguniv_binary_close` |
| 972 | `0x8f230` | `siguniv_correlate` | `matuniv_cast`, `matuniv_malloc`, `sigcpx/sigdbl/sigs32/sigu16/sigu8_correlate` |
| 1144 | `0x8da10` | `siguniv_convolve` | `matcpx_flip_up_down`, `matuniv_cast`, `matuniv_malloc`, `sigcpx_correlate`, `sigdbl/sigs32/sigu16/sigu8_convolve` |
| 1156 | `0x11520` | `imgset_color_from_palette` | `matdbl/matflt/mats16/mats32/matu8_table_lookup`, `matset_untile`, `matset_verify_allsame`, `matuniv_validate` |
| 1196 | `0x2f060` | `imguniv_map_discrete` | seven `cls*_scalar_quantize_linear`, five `mat*_table_lookup`, `matuniv_malloc`, `matuniv_sort`, `matuniv_validate` |
| 1211 | `0x7d80` | `matset_assign_to_mathcad_color` | `matset_verify_allsame` |
| 1228 | `0x80b90` | `matuniv_threshold` | `matuniv_validate` |
| 1256 | `0x7ebf0` | `matuniv_range` | none non-exact (jump table only; dispatcher lane) |
| 1258 | `0x11030` | `imgset_color_to_grayscale` | int `0xab70d`, `matset_verify_allsame`, `matuniv_validate` |
| 1292 | `0x57420` | `matuniv_cast` | `matuniv_assign` |
| 1375 | `0x25f90` | `imgset_write_ppm` | int `0x264f0`, `0x26750`, `0x267a0`, `matset_malloc_matrices`, `matset_tile`, `matset_untile`, `matset_verify_allsame`, `matuniv_malloc`, `matuniv_range`, `matuniv_read_ascii`, `matuniv_read_raw`, `matuniv_write_ascii`, `matuniv_write_raw` |
| 2401 | `0x40890` | `matuniv_add_scalar` | `matuniv_cast`, `matuniv_malloc` |
| 2580 | `0x70c0` | `matuniv_assign_to_mathcad` | `matuniv_validate` |
| 3076 | `0x3bf00` | `imguniv_scale` | `imguniv_scale` (self), int `0xab6f5`, int `0xab70d`, `matuniv_assign_scalar`, `matuniv_cast`, `matuniv_malloc`, `matuniv_validate` |
| 3420 | `0x39340` | `imguniv_binary_thin` | one computed target (a jump, not a direct call; not resolved), five `mat*_table_lookup`, `matuniv_cast`, `matuniv_max`, `matuniv_min`, `matuniv_threshold`, `matuniv_validate`, `siguniv_correlate` |
| 3556 | `0x6cf0` | `matuniv_assign_from_mathcad` | `matuniv_validate` |
| 4316 | `0x3ae20` | `imguniv_rotate` | self, six int targets, `matcpx_flip_up_down`, `matuniv_cast`, `matuniv_extract`, `matuniv_malloc`, `matuniv_validate` |
| 7772 | `0x3a0a0` | `imguniv_binary_skeleton` | `imguniv_rotate`, six int targets, `matcpx_flip_up_down`, five `mat*_table_lookup`, `matuniv_cast`, `matuniv_extract`, `matuniv_malloc`, `matuniv_max`, `matuniv_min`, `matuniv_threshold`, `matuniv_validate`, `siguniv_correlate` |

Notes:

- `imguniv_grayscale_open`, `_close`, `matset_malloc_matrices` and `allocImagColArr` are measured above and not repeated here.
- Most entries depend on dispatchers that the dispatcher lane has not closed (`matuniv_validate`, `matuniv_cast`, `matuniv_malloc`) and on typed kernels that are themselves non-exact. None is a self-contained kernel, so landing them is blocked by the callee chain.
- `imguniv_scale` and `imguniv_binary_skeleton` call themselves or a sibling kernel. The `int` targets are internal and need manifest entries or D25 parks before a candidate can verify.
