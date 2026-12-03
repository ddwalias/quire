# Lane plots-haiku-b (Quire.Controls.Plots, Quire.EfiplotImpl)

- Owner: Orca task `task_a187f7467e1a` (haiku worker).
- Branch: `feature/haiku-plots-20261203`, worktree `C:/Users/DuyDang/orca/workspaces/Quire/haiku-plots-20261203`.
- Baseline (`main` 99cc9f380): `release_il.py --base main --project Quire.Controls.Plots --project Quire.EfiplotImpl` PASS, 5186 checked; 94 generated stubs skipped, 16 pairing misses, 18 unchanged-unmatched.

## Batch 1 — Efi.Util (EfiplotImpl)

- Members: static fields `MARKER`, `NEG_MARKER`, `VAL_NEG_MARKER` with their initializers (so the `.cctor` exists), `ToDouble(object, int)`, `CheckDim`. Hand-written: `src/Quire.EfiplotImpl/Mirrored/Efi.Util.cs`; stubs removed from `Generated/Mirror/Efi.Util.g.cs`.
- Shapes: `ToDouble` uses `if (numVal == null || ((DimVal)numVal).IsReal != 1) { if (paramno >= 0) Raise; else return MARKER; } return numVal.Real;` (Mathcad shares one return block; the early-return form failed). The `(DimVal)` cast selects the `DimVal::get_IsReal` token.
- Release IL: PASS for EfiplotImpl (`--project Quire.EfiplotImpl`): 277 checked, 277 exact, 0 failures. Report: `.mirror-cache/release-il-09c43a1a8c27/release-il.json`.
- Parked (placeholder, `MirrorStub` + `MirrorBlocked`): `Util.IsPureReal`. Mathcad calls `CoreExports.mcabs` with its second `num_val&` argument carrying `modopt(IsConst)`, which C# cannot emit; the call target differs.
- Still open in Util: `FixOutliers` (5-argument `out` overload, calls `Median`, not attempted yet).

## Remaining mismatches / open work

- Quire.Controls.Plots: about 60 generated stubs open (PlotControl, VisualDataCollection, EquationList, TraceModel, PlotModel, PlotTrace/ViewModel static initializers, Plot3D axis helpers, Presenter.PlotPresenter.HandleEquationAdded). Not yet attempted in this lane.
- Quire.EfiplotImpl: remaining stubs listed in `docs/mirror/work/lane-Quire.Efi-lane.md` (parks re-verification pending).
