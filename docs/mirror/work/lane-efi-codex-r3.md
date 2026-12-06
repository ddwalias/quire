# EFI C++/CLI lane — codex-r3

- Owner: task_b74e2776bfe5; branch: `feature/codex-efi-r3`.
- Scope: `Quire.Efiutl`, `Quire.EfiimageImpl`, `Quire.EfidiffeqImpl`.
- Exact batches: `Quire.EfidiffeqImpl` — `Efi.Error.as_int`, `DiffEq.radau5_SB` (PASS, 102 checked; `.mirror-cache/release-il-690206061494/release-il.json`); `Quire.Efiutl` — `Efi.User.Function.Hidden1` through `Hidden5` (PASS, 168 checked; `.mirror-cache/release-il-4680ae410428/release-il.json`) and `Hidden6` through `Hidden10` (PASS, 173 checked; `.mirror-cache/release-il-03be7e159204/release-il.json`).
- Remaining: Efiutl has 11 generated stubs and 274 Mathcad members without Quire pairs; EfidiffeqImpl has 1 generated stub and 254 baseline no-pair members. Prior assigned allocator/error, Utl char/vector and EfiimageImpl wrapper work remains. EfiimageImpl baseline: `.mirror-cache/release-il-c167fcb2cce6/release-il.json` (258 no-pair).
- Re-verified parks: Efiutl vector helper still has native template assembly identity mismatch after three measured source forms; EfiimageImpl wrappers still depend on absent Efistatsci exports. `is_wchar` overload parks remain as in `lane-efi-haiku-h6.md`.
