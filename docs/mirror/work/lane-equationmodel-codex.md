# EquationModel lane checkpoint

- Owner: EquationEditor dispatched worker; branch `feature/codex-eqmodel`.
- Landed commits: `7fcfd464f` (`aa_`–`ae_`, seven methods) and `53b364049` (`ag_`, `ah_`, `VisualHistory`, and `aj_` constructor/dispose/reset/current/generic enumerator methods); both passed `lane_merge`, most recently `gate-il-7fb9849f89c8`.
- Current batch: `c_` constructor, direct restore overload, full restore overload, static evaluation-node helper, tuple dictionary helper, nested tuple helper, and the `Warnings`/scaling setter methods reached by the restore path. Release IL PASS, 2,836 checked (`.mirror-cache/release-il-96ea45f88771/release-il.json`); lint passed before the full restore overload was added.
- Parked: `ai_::a` (`callvirt get_CurrentModeNavigatorState` vs Mathcad `call` at instruction 2), `aj_::MoveNext` (branch target `beq.s 10` vs `beq.s 22` at normalized instruction 10), non-generic `aj_` enumerator body, and `af_::a` (root setter `call` vs Roslyn `callvirt`).
- Other remaining EquationModel work: `g_`, `a_`, abstract navigator `b_`, remaining commands blocked on `callvirt` of a new `e_`, and the two result-format setters blocked by the `dup`/`ldftn` stack shape.
