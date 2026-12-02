# Efi C++/CLI lane checkpoint

- Owner: task `task_4abfc1c6f6f1`; branch `feature/codex-efi-rest`.
- Scope: `Quire.Efiutl`, `Quire.EfiimageImpl`, and `Quire.EfidiffeqImpl`; `MplPrelude` and `McdRun` wait for the Mpl compiler lane.
- `Quire.Efiutl` batch 1: mixed-mode wrapper plus `Function` fields, constructor, `InOrOutArgs`, `function_registry`, `function_register`, `CheckError`, and `<Module>.Efi.Throw` implemented; changed methods compare exact.
- Release IL: PASS, 110 checked, 91 exact, no failures; `.mirror-cache/release-il-9e4f6474a245/release-il.json`.
- Remaining: 174 original methods have no candidate counterpart yet. Next: continue Efiutl, then split/port EfiimageImpl and EfidiffeqImpl. `MplPrelude` and `McdRun` wait for the Mpl compiler lane.
