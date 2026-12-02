# ICU 68.2 native mirror checkpoint

- Owner: Orca task `task_88681a43df92`.
- Branch: `feature/native-icu68-origin`, based on `origin/main` `d65df2dba`.
- Exact batch: `Quire.Native.Udata68::icudt68_dat` matches from the checksum-verified ICU 68.2 source archive; `.mirror-cache/native-gate-147e7d05f60c/native.json` PASS, one export checked.
- `udata68` builds from `source/data/in/icudt68l.dat` into a COFF data section, links with its original ordinal export, and reproduces the original exported payload exactly. The ICU source archive remains extracted only under `.mirror-cache/third-party/icu-68.2`.
- Remaining: `Quire.Native.Ucore68` and `Quire.Native.Ui18n68`; their export definition files are generated locally but their source projects/build flags are not yet implemented or gated.
