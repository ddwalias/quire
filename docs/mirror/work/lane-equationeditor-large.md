# Quire.EquationEditor large types checkpoint

- Owner: EquationEditor large-types worker (`task_2e9dd3a8254a`, Orca session `acf15049`).
- Branch: `feature/eqed-large-hamlet-20261206` (child worktree `hamlet`, from `main`).
- Scope: `Native.PtcEquationEditor` types `m`, `l`, `a2`, `ap`, `g`, `a4`, `n`, `j`, the navigator types `bp`,
  `bg`, `bl`, `a0`, `bo`, `bj`, `bh`, `bq`, and the `ak`/`aw` parks. Earlier batch history is in `git log`.

## Batch: `l` navigation members (this checkpoint)

- Implemented: `l.j(Direction)`, `l.k(Direction)`, `l.p(Direction)` (vertical navigatability walk),
  `l.a(NavigatorState, Direction, ref int, ref int)`, `l.b(Direction)`, `l.a(Direction)`, `l.q(Direction)`,
  `l.a(int)`, `l.a(Delegate1<NavigatorState>)`, `l.ar(NavigatorState)`, `l.am()`, `l.an()`, `l.ao()`.
- Release IL (full project gate, `--base main`): PASS, 3,597 checked, 0 failures, 3,597 exact.
- Parked as blocked stubs, bodies kept out of the tree:
  - `l.al(MathNode, Direction, Direction)`: Mathcad compares MathNode references in the MATRIX guard with
    `ceq` followed by a branch. Roslyn emits `bne.un` for `!=` in a branch, and bool locals shift every slot.
    No form matched after bool locals, `==` negation, and reordering the CarriesValue branch.
  - `l.a(NavigatorState, Direction)` (matrix viewport overload): structure and instructions match; one
    `brfalse.s` target differs by one byte in the RowOf guard body (between Mathcad offset 36 and Quire 37).
  - `l+i.a(NavigatorState)` (lambda closure): calls `aa()` with `call` in Mathcad, Roslyn emits `callvirt`
    on a non-`this` receiver.
- Closure `l+i` (`i_`) fields are exact (fields are not gated); its method is parked.

## Remaining in this lane (not started in this batch)

- `l`: `a(string, Fixity?)`, `w(MathNode)`, `a(DelegateFunction0, Fixity?)`, static `a(NavigatorState)`,
  `a()`, `a(FormattedString, int, IdLabels?, string[])`, `al`-helpers, `l()`, `x`/`y`/`z`/`ab`/`ad`/`ap` base-call
  stubs (re-verify: Mathcad bodies are real overrides, not base calls), constructor with `f` field.
- `ap` (about 37 stubs), `g` (about 45 stubs, the visual-editor factories), `a2` iterator state machines (`a2+e_`, `a2+f_`),
  `j.a(...)` overload, `m.a4(FindReplaceQuery)` (re-verify park), `ak` (5 stubs).

