# EquationModel lane checkpoint

- Owner: EquationEditor dispatched worker; branch `feature/codex-eqmodel`.
- Landed batch: nested undo command `e_` work by earlier workers is on `main`; this lane's commit `Mirror EquationModel format and navigation closures` passed `lane_merge` validation (`gate-il-b839bfa56819`) and was queued for the merge lock. Its final landing is pending.
- Implemented in the current batch: nested helpers `aa_`–`ae_` (seven methods); their Release IL matched. Lint passed.
- Current work: `ag_`, `ah_`, `VisualHistory`, and `aj_` constructor/dispose/reset/current/generic enumerator methods. They matched in the last Release IL run; the run also saw stale `SpecTableModel` rows because `origin/main` advanced during validation. Rebase onto the current `origin/main` and rerun before landing.
- Parked: `ai_::a` (`callvirt get_CurrentModeNavigatorState` vs Mathcad `call` at instruction 2), `aj_::MoveNext` (branch target `beq.s 10` vs `beq.s 22` at normalized instruction 10), and non-generic `aj_` enumerator body not yet implemented. Earlier `af_::a` also needs a C# `call` for the root setter where Roslyn emits `callvirt`.
- Other remaining EquationModel work: `g_`, `c_`, `a_`, abstract navigator `b_`, remaining commands blocked on `callvirt` of a new `e_`, and the two result-format setters blocked by the `dup`/`ldftn` stack shape.
- Last full project report: `.mirror-cache/release-il-5c84a9354b52/release-il.json` — 2811 checked; failed only the stale `SpecTableModel` members, `ai_::a`, and `aj_::MoveNext`. The validation is against an older local `main`; use fresh `origin/main` for the next comparison.
