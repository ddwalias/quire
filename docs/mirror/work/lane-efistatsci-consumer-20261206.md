# efistatsci_ consumer exports checkpoint (2026-12-06)

- **Owner:** dispatched worker, Orca task `task_e571ac758a8e`.
- **Branch:** `mirror/efistatsci-wolffish`, from `main` at `297821d70`.
- **Scope:** the native exports that `efiimage_`, `efisignal_`, `efiio_` and `efistatistics_` import from `efistatsci_.dll`, which block the C++/CLI wrappers in `Quire.EfiimageImpl` and its siblings. Lane history is in [lane-h.md](lane-h.md).

## Baseline (re-run today)

`python tools/validation/native_gate.py --base main --project Quire.Native.EfistatsciImpl`
→ **PASS, 398 checked** (`.mirror-cache/native-gate-56c89c27d178/native.json`, ignored, D15).

## Consumer gap

The 78 unique `efistatsci_` imports across the four consumer DLLs were read from the installed Mathcad DLLs' import directories (scratch parser, nothing committed; D15).

- **Exact now (9):** `allocRealColArr`, `imguniv_map_invert`, `matdbl_malloc`, `matdbl_sum`, `matset_free`, `matset_free_matrices`, `matset_malloc`, `matuniv_histogram`, `mutil_malloc`.
- **Not exact (69):** each has a `lane-h.md` entry recording the attempts and the blocker. No new exact batch was found in this session, so nothing was landed as code.

Grouped by the blocker that `lane-h.md` records:

| Blocker (as recorded in lane-h.md) | Names |
|---|---|
| Universal dispatchers over typed leaves; original uses an image-base-relative jump table (D29) | `matuniv_wrap_data`, `matuniv_wrap_matrix`, `matuniv_threshold`, `matuniv_range`, `matuniv_subtract`, `matuniv_validate`, `matuniv_cast`, `matuniv_add_scalar`, `matuniv_malloc`, `matuniv_signal_to_noise_ratio`, `matuniv_mean_squared_error`, `imguniv_shape_features`, `imguniv_rotate`, `imguniv_scale`, `imguniv_map_discrete` |
| Private morphology, convolution or transform closures not reproduced | `imguniv_binary_close`, `imguniv_binary_dilate`, `imguniv_binary_erode`, `imguniv_binary_open`, `imguniv_binary_skeleton`, `imguniv_binary_thin`, `imguniv_grayscale_close`, `imguniv_grayscale_dilate`, `imguniv_grayscale_erode`, `imguniv_grayscale_open`, `imguniv_convolve`, `imguniv_correlate`, `imguniv_connected_components`, `imguniv_convex_hull`, `imguniv_edge_canny`, `imguniv_region_grow_klm`, `imguniv_transform_distance`, `imguniv_warp_tiepoint`, `imguniv_filter_quantile`, `imguniv_filter_wiener`, `imguniv_moment_invariant`, `imguniv_threshold_auto` |
| Signal: sampling, windows, time-frequency and DCT dispatchers that depend on unfinished `sigdbl_*` typed targets | `siguniv_sample`, `siguniv_window_raised_cosine`, `siguniv_convolve`, `siguniv_correlate`, `siguniv_timefreq_autocorrelate_*` (6), `siguniv_transform_discrete_*` (6) |
| Set, color and PPM helpers that call non-exact `matset_verify_allsame` / `matuniv_validate` | `imgset_color_from_palette`, `imgset_color_to_grayscale`, `imgset_read_ppm`, `imgset_write_ppm`, `matset_assign_from_mathcad_color`, `matset_assign_to_mathcad_color`, `matset_malloc_matrices`, `matuniv_assign_from_mathcad`, `matuniv_assign_to_mathcad` |
| Universal read and write dispatchers | `imguniv_read_pgm`, `imguniv_write_pgm`, `imguniv_write_pbm`, `matuniv_read_raw`, `matuniv_write_raw` |
| Allocator with a register-assignment difference | `allocImagColArr` (98 bytes; 5 bytes off, `mov r10,rax` vs `mov r9,rax` at `+0x2a`, per lane-h) |

The table is grouped by name pattern; the blocker text is lane-h's. Some names (for example the `imguniv_*` morphology entries) may appear under more than one blocker; each is counted once above.

## Not done this session

- No candidate source was written or measured in this session. The park evidence above is lane-h's, and the three-shape entries dated 2026-12-06 are the most recent. Older entries have not been re-measured against today's gate.
- No commit lands an exact export. The only change in this batch is this checkpoint.
- The remaining 69 consumer exports, and the wider 320-odd exports outside the consumer path, stay open.
