# Worker kit

Helpers for implementing mirrored members. They read the Mathcad install at run time (through `tools/reference/reference.py`)
and keep everything they generate in the ignored `.mirror-cache`; no original code, IL or `members.tsv` is ever written into the
repo (D15). Run them from any worktree with Python 3; `ildiff.py` also needs `ilspycmd` on `PATH`.

- `_ref.py`: shared helper that finds (or generates with `reference.py`) the cached `.cs`/`.il`/`.members.tsv` of one Mathcad type.
- `getm.py`: print the original source of members matching a regex. `python tools/worker-kit/getm.py Ptc.Controls.Plots Ptc.Controls.Plots.PlotLegend LegendWidth`
- `ildiff.py`: unified diff of one member's Release IL, original vs the Quire build in a worktree (build with `release_il.py` first). `python tools/worker-kit/ildiff.py . Ptc.Controls.Plots Ptc.Controls.Plots.Presenter.PlotPresenter Quire.Controls.Plots.Presenter.PlotPresenter CheckTraceVsPlotType`
- `anchors.py`: closure/iterator ordinals (`<M>b__N_k`, `DisplayClassN_0`, `<M>d__N`) the original uses, keyed by owning member, as JSON. `python tools/worker-kit/anchors.py Ptc.Controls.Plots Ptc.Controls.Plots.PlotLegend > anchors.json`
- `layout.py`: reorder a mirrored partial into Mathcad member order so those ordinals line up. `python tools/worker-kit/layout.py src/P/Mirrored/T.cs src/P/Generated/Mirror/T.g.cs <members.tsv from the cache> anchors.json --dry`
- `park.py`: replace one hand-written method with a `[MirrorStub][MirrorBlocked("reason")]` stub. `python tools/worker-kit/park.py src/P/Mirrored/T.cs "void Foo\(" "why no source form matches"`
- `openstubs.py`: list stubs that have no `MirrorBlocked` reason, i.e. still open work. `python tools/worker-kit/openstubs.py src/Quire "^TextStyle"`
