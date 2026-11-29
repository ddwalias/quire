# EquationModel lane checkpoint

- Owner: EquationEditor dispatched worker; branch `feature/codex-eqmodel`.
- Landed commits: `7fcfd464f` (`aa_`–`ae_`, seven methods) and `53b364049` (`ag_`, `ah_`, `VisualHistory`, and `aj_` constructor/dispose/reset/current/generic enumerator methods); both passed `lane_merge`, most recently `gate-il-7fb9849f89c8`.
- Current batch: `g_::a` retained as `[MirrorBlocked]` after Release IL showed Roslyn `callvirt get_AllowExpressionsOnly` where Mathcad emits `call`. Release IL PASS, 2,841 checked (`.mirror-cache/release-il-76365985d6a7/release-il.json`); lint passed before the blocker declaration.
- Parked: `ai_::a` (`callvirt get_CurrentModeNavigatorState` vs Mathcad `call` at instruction 2), `aj_::MoveNext` (branch target `beq.s 10` vs `beq.s 22` at normalized instruction 10), non-generic `aj_` enumerator body, and `af_::a` (root setter `call` vs Roslyn `callvirt`).
- Other remaining EquationModel work: `a_`, abstract navigator `b_`, remaining commands blocked on `callvirt` of a new `e_`, and the two result-format setters blocked by the `dup`/`ldftn` stack shape.
