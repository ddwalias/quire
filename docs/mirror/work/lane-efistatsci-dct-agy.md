# efistatsci_ DCT-II closure checkpoint (2026-12-06)

- **Owner:** dispatched worker, Orca task `task_1b91c3dca074`.
- **Branch:** `mirror/efistatsci-dct-closure`, child worktree of `main` at `6b118b4f5`.
- **Landed:** nothing. The export and its internal core are not exact, and neither is parked.
- **Scope:** `Quire.Native.EfistatsciImpl` only. No shared tool, manifest or other project was edited.

## Corrections to the lane docs

- `matdbl_assign` (`0x48710`) and `matdbl_transpose` (`0x4b5a0`) are exact on `main`. The baseline gate passes with 399 checked, and both names are in the checked list. [lane-efistatsci-dct-timefreq-closure-20261206.md](lane-efistatsci-dct-timefreq-closure-20261206.md) says "not exact" and is stale for these two.
- The DCT-II closure is therefore exactly two internal functions, plus import thunks.

## Closure of `sigdbl_transform_discrete_cosine_II` (`0x9a2b0`, 367 bytes)

| Callee | RVA | Size | Kind | Status |
|---|---|---|---|---|
| `matdbl_assign` | `0x48710` | 355 | export | exact on `main` |
| `matdbl_transpose` | `0x4b5a0` | 217 | export | exact on `main` |
| core | `0x9cb70` | 1192 | internal, 308 instructions | not mirrored, not in manifest |
| FFT kernel | `0x9ac40` | 7981 | internal, 1810 instructions | not mirrored, not in manifest |
| `0xab6fb`, `0xab731` | | | import thunks (`jmp [slot]`) | verified by import name |
| `0xac228` | | | import slot, allocator via `ctx+0x80` | verified by import name |

- `0x9cb70` allocates a complex work buffer of `2*rows*cols` elements from `ctx->allocator`, copies the operand into it with index arithmetic, runs a progress loop that uses `comisd`/`ucomisd` against a step value, calls `0x9ac40` once per row, and then copies results back.
- `0x9ac40` is a mixed-radix transform. It factors the length with `idiv` by 4 and by 2, runs a radix-4 loop, and keeps the same progress accounting as `0x9cb70`. It has many branches, so a source form that is off by one operation changes the whole body.
- No manifest entry exists for `0x9cb70` or `0x9ac40`. Under the linked rules (D30), the export cannot verify while either internal function is unmatched and unparked.

## Measured shapes for the export (three, core stubbed)

The probe compiled with a `__declspec(noinline)` stub for `0x9cb70`. The stub is a call of the same size, so the lengths below reflect the export's own code. Each shape failed the gate on length.

| Shape | Checks | Epilogue | Length (original 367) |
|---|---|---|---|
| S1 | separate early returns per operand, `Illegal data value` for dimension and size | `result = nullptr; if (error) result = error` after a swap flag | 358 |
| S2 | one helper per operand (`check_dct_operand`) | tail-return on the swapped path | 354 |
| S3 | S1 checks | early return when not swapped, then `error ? error : nullptr` | 336 |

Findings from the checks: the original returns `Illegal data value` (not `array size mismatch`) for non-positive dimensions and a size mismatch, and `array size mismatch` only for the `src`/`dst` shape comparison. None of the three shapes matches the original's branch layout, and the swap-flag path in the original is closer to S1 than to S2 or S3.

## Gate reports

- Baseline on `main` (no candidate): `Native bytes: PASS; 399 checked` (`.mirror-cache/native-gate-c6bd7ef747b3`).
- Probes S1, S2, S3: `FAIL; 400 checked`. The only failure is the new export, by length (358, 354, 336). No regressions. Probe sources are kept in the ignored cache (`.mirror-cache/dct/sig_dct_s1.cpp`, `sig_dct_s3.cpp`; S2 was overwritten by S3) and were removed from the tree.

## Remaining blockers

1. **`0x9cb70` (core, 1192 bytes):** no measured shape. It needs three shapes and a manifest entry, or a D25 park with its evidence.
2. **`0x9ac40` (FFT kernel, 7981 bytes):** no measured shape. It is the dominant cost of the closure, and a byte-exact reconstruction needs the original's operation order. Three shapes are required before a D25 park is considered.
3. **Export shapes:** all three stubbed shapes fail on length. The export cannot be measured as landable until the core is exact or parked.
4. **The 14 other wrappers' typed callees** (timefreq, Fourier, and the other DCT variants) have their own internal closures, not mapped here.

Nothing here is landable in a single batch. Named open items for the owner: decide whether `0x9ac40` is worth a multi-session reconstruction or should be parked under D25 with three recorded shapes, and assign `0x9cb70` with it.
