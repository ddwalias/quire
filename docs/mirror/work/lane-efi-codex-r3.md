# EFI C++/CLI lane — codex-r3

- Owner: task_b74e2776bfe5; branch: `feature/codex-efi-r3`.
- Scope: `Quire.Efiutl`, `Quire.EfiimageImpl`, `Quire.EfidiffeqImpl`.
- Batch: `Quire.EfidiffeqImpl` — `Efi.Error.as_int`, `DiffEq.radau5_SB`; both exact in Release IL. Report: `.mirror-cache/release-il-690206061494/release-il.json` (PASS, 102 checked).
- Remaining: 251 Mathcad members without Quire pairs and one generated stub in EfidiffeqImpl; prior assigned allocator/error, Utl char/vector and EfiimageImpl wrapper work remains. Baseline reports: Efiutl `release-il-dd8613725122` (274 no-pair), EfiimageImpl `release-il-c167fcb2cce6` (258 no-pair).
- Re-verified parks: Efiutl vector helper still has native template assembly identity mismatch after three measured source forms; EfiimageImpl wrappers still depend on absent Efistatsci exports. `is_wchar` overload parks remain as in `lane-efi-haiku-h6.md`.
