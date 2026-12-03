# Native third-party lane: libjpegmt



- Owner: dispatched native image-library lane; branch `feature/native-thirdparty-20261202`.

- Project: `Quire.Native.Libjpegmt`, IJG libjpeg 10 (25-Jan-2026), PTC output `libjpegmt.dll`.

- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.Libjpegmt`; PASS, 22 checked exports, report `.mirror-cache/native-gate-94bb8061856e/native.json`.

- Original DLL SHA-256: `99179c3371e5ae63fa108e2da5fbf81be5704f78b936e351b0cfeb56029212dd`; Rich linker record 33811 places it in the same toolset family as rtlcoremt and baselibmt; the earlier 19.24.33731 interpretation came from older object entries.

- Build uses upstream `jconfig.vc`, `/O2 /Ob2 /DNDEBUG`, `/GL` (WholeProgramOptimization), and `/MD`. The source version is the exact committed IJG release. The 130 initial mismatches are unresolved source/configuration differences, not toolset parks; 15 additional exports depended on parked names. `/O1 /Ob2` worsened the full comparison to 149 failures (18 exact versus 37 exact under `/O2 /Ob2`). The retained 22-export closure still verifies byte-exactly.

- 145 original exports remain parked and are omitted from the standalone `.def`; no gate exemption was used. `Quire.Native.Libjpegmt.all.def` preserves the full original 167-name import contract for LibTIFFâ€™s private dependency build.



## Parked exports



- `jcopy_block_row`

- `jcopy_markers_execute`

- `jcopy_markers_setup`

- `jcopy_sample_rows`

- `jdiv_round_up`

- `jinit_1pass_quantizer`

- `jinit_2pass_quantizer`

- `jinit_arith_decoder`

- `jinit_arith_encoder`

- `jinit_c_coef_controller`

- `jinit_c_main_controller`

- `jinit_c_master_control`

- `jinit_c_prep_controller`

- `jinit_color_converter`

- `jinit_color_deconverter`

- `jinit_compress_master`

- `jinit_d_coef_controller`

- `jinit_d_main_controller`

- `jinit_d_post_controller`

- `jinit_downsampler`

- `jinit_forward_dct`

- `jinit_huff_decoder`

- `jinit_huff_encoder`

- `jinit_input_controller`

- `jinit_inverse_dct`

- `jinit_marker_reader`

- `jinit_marker_writer`

- `jinit_master_decompress`

- `jinit_memory_mgr`

- `jinit_merged_upsampler`

- `jinit_upsampler`

- `jpeg_CreateCompress`

- `jpeg_CreateDecompress`

- `jpeg_add_quant_table`

- `jpeg_calc_jpeg_dimensions`

- `jpeg_calc_output_dimensions`

- `jpeg_consume_input`

- `jpeg_copy_critical_parameters`

- `jpeg_core_output_dimensions`

- `jpeg_default_colorspace`

- `jpeg_default_qtables`

- `jpeg_fdct_10x10`

- `jpeg_fdct_10x5`

- `jpeg_fdct_11x11`

- `jpeg_fdct_12x12`

- `jpeg_fdct_12x6`

- `jpeg_fdct_13x13`

- `jpeg_fdct_14x14`

- `jpeg_fdct_14x7`

- `jpeg_fdct_15x15`

- `jpeg_fdct_16x16`

- `jpeg_fdct_16x8`

- `jpeg_fdct_1x1`

- `jpeg_fdct_1x2`

- `jpeg_fdct_2x1`

- `jpeg_fdct_2x2`

- `jpeg_fdct_2x4`

- `jpeg_fdct_3x3`

- `jpeg_fdct_3x6`

- `jpeg_fdct_4x2`

- `jpeg_fdct_4x4`

- `jpeg_fdct_4x8`

- `jpeg_fdct_5x10`

- `jpeg_fdct_5x5`

- `jpeg_fdct_6x12`

- `jpeg_fdct_6x3`

- `jpeg_fdct_6x6`

- `jpeg_fdct_7x14`

- `jpeg_fdct_7x7`

- `jpeg_fdct_8x16`

- `jpeg_fdct_8x4`

- `jpeg_fdct_9x9`

- `jpeg_fdct_float`

- `jpeg_fdct_ifast`

- `jpeg_fdct_islow`

- `jpeg_free_large`

- `jpeg_free_small`

- `jpeg_get_large`

- `jpeg_get_small`

- `jpeg_idct_10x10`

- `jpeg_idct_10x5`

- `jpeg_idct_11x11`

- `jpeg_idct_12x12`

- `jpeg_idct_12x6`

- `jpeg_idct_13x13`

- `jpeg_idct_14x14`

- `jpeg_idct_14x7`

- `jpeg_idct_15x15`

- `jpeg_idct_16x16`

- `jpeg_idct_16x8`

- `jpeg_idct_1x1`

- `jpeg_idct_1x2`

- `jpeg_idct_2x1`

- `jpeg_idct_2x2`

- `jpeg_idct_2x4`

- `jpeg_idct_3x3`

- `jpeg_idct_3x6`

- `jpeg_idct_4x2`

- `jpeg_idct_4x4`

- `jpeg_idct_4x8`

- `jpeg_idct_5x10`

- `jpeg_idct_5x5`

- `jpeg_idct_6x12`

- `jpeg_idct_6x3`

- `jpeg_idct_6x6`

- `jpeg_idct_7x14`

- `jpeg_idct_7x7`

- `jpeg_idct_8x16`

- `jpeg_idct_8x4`

- `jpeg_idct_9x9`

- `jpeg_idct_float`

- `jpeg_idct_ifast`

- `jpeg_idct_islow`

- `jpeg_mem_available`

- `jpeg_mem_dest`

- `jpeg_mem_init`

- `jpeg_mem_src`

- `jpeg_mem_term`

- `jpeg_open_backing_store`

- `jpeg_quality_scaling`

- `jpeg_read_coefficients`

- `jpeg_read_header`

- `jpeg_resync_to_restart`

- `jpeg_save_markers`

- `jpeg_set_colorspace`

- `jpeg_set_defaults`

- `jpeg_set_linear_quality`

- `jpeg_set_quality`

- `jpeg_simple_progression`

- `jpeg_start_compress`

- `jpeg_start_decompress`

- `jpeg_start_output`

- `jpeg_std_error`

- `jpeg_std_huff_table`

- `jpeg_stdio_src`

- `jpeg_write_coefficients`

- `jpeg_write_m_header`

- `jpeg_write_marker`

- `jpeg_write_tables`

- `jround_up`

- `jtransform_adjust_parameters`

- `jtransform_execute_transform`

- `jtransform_parse_crop_spec`

- `jtransform_perfect_transform`

- `jtransform_request_workspace`
