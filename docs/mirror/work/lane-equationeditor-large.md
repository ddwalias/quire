# Quire.EquationEditor large types checkpoint

- Owner: EquationEditor large-types worker (`task_2e9dd3a8254a`, Orca session `acf15049`).
- Branch: `feature/eqed-large-hamlet-20261206` (child worktree `hamlet`, from `main`).
- Scope: `Native.PtcEquationEditor` types `m`, `l`, `a2`, `ap`, `g`, `a4`, `n`, `j`, the navigator types `bp`,
  `bg`, `bl`, `a0`, `bo`, `bj`, `bh`, `bq`, and the `ak`/`aw` parks. Earlier batch history is in `git log`.

## Batch: `l` placeholder labeler and navigation (landed on main, 435cd6c82)

- Landed earlier: `l.j`, `l.k`, `l.p`, `l.q`, `l.a(NavigatorState, Direction, ref int, ref int)`, `l.b(Direction)`,
  `l.a(Direction)`, `l.a(int)`, `l.a(Delegate1)`, `l.ar`, `l.am`, `l.an`, `l.ao`, and the static placeholder labeler `l.a(NavigatorState)`.
- Implemented in this batch (exact per `il_diff`):
  - `l.a(DelegateFunction0, Fixity?)` (navigation core). Note: the `NavigatorState a_` local is hoisted to the top of
    the method so its slot precedes `mathNode`.
  - `l.a(string, Fixity?)` via closure `a_`, `l.w(MathNode)`, `l.a()` (containment check), `l.a(FormattedString, int, IdLabels?, string[])`
    via closure `h_`, `l.ap()`, `l.ad()` (matrix viewport walk; `path` is declared before `flag`), `l.z(string)`
    (closures `e_`/`f_`; direction ternary written `!= Right ? Left : Right`), and the constructor `l(EquationModel, f)`.
- Release IL (`il_diff` over the whole type): 54 exact, 4 non-exact (below).
- Parked (blocked stubs; bodies kept in scratchpad):
  - `l.al(MathNode, Direction, Direction)`: MATRIX guard compares references with `ceq`; Roslyn emits `bne.un`.
  - `l.a(NavigatorState, Direction)` viewport overload: one `brfalse.s` target differs by one byte in the RowOf guard body.
  - `l.x(FormattedString)`: the string switch with `LIMIT_SIDE`, `ScriptableControl`, `ComboBoxControl` lays out the shared
    `return false` block before the LIMIT body in Roslyn; Mathcad places it after. No source order tried matched.
  - `l.y(InputControlTypes)`: the ComboBox branch reads `f().Current` before storing `NavigatorState.Empty`; Roslyn cannot
    emit that spill order from an idiomatic statement.
  - `l+i.a(NavigatorState)` (lambda closure): calls `aa()` with `call` in Mathcad, Roslyn emits `callvirt`.
- Blocked by language rules: `l()` (`bool`, Mathcad override of base `l()`). The member would be named `l` inside class `l`,
  which C# rejects (CS0542), and a D42 `_`-suffixed name would not override the base virtual `l()`.

## Remaining in this lane

- `ap` (about 37 stubs), `g` (about 45 stubs, visual-editor factories), `a2` iterator state machines (`a2+e_`, `a2+f_`),
  `j.a(...)` overload, `m.a4(FindReplaceQuery)` (re-verify park), `ak` (5 stubs), `aw.b` params overload check.
