# EquationModel lane checkpoint

- Owner: EquationEditor dispatched worker; branch `feature/codex-eqmodel`.
- Landed commits: `7fcfd464f` (`aa_`–`ae_`, seven methods) and `53b364049` (`ag_`, `ah_`, `VisualHistory`, and `aj_` constructor/dispose/reset/current/generic enumerator methods); both passed `lane_merge`, most recently `gate-il-7fb9849f89c8`.
- Current batch: `a_` helpers and closure methods; Release IL PASS, 2,878 checked (`.mirror-cache/release-il-c9b165e677c7/release-il.json`); lint passed. Three methods remain `[MirrorBlocked]`: tuple lookup local address (`ldloca.s 2` vs `ldloca.s 3` at instruction 6), expression lookup closure field order (Quire `stfld a+e::a` vs Mathcad `ldfld a+d::a` at instruction 19), and identifier-list local slot (`stloc.s 4` vs `stloc.1` at instruction 8).
- Parked: `ai_::a` (`callvirt get_CurrentModeNavigatorState` vs Mathcad `call` at instruction 2), `af_::a` (root setter `call` vs Roslyn `callvirt`), `g_::a` (getter callvirt vs call), and `aj_`'s non-generic enumerator and MoveNext blockers.
- Other remaining EquationModel work: `a_`, abstract navigator `b_`, remaining commands blocked on `callvirt` of a new `e_`, and the two result-format setters blocked by the `dup`/`ldftn` stack shape.
