# Branch-width differences in the Release IL gate: findings

Owner: haiku-branchwidth worker. Branch: `feature/haiku-branchwidth` (worktree from `main` at 2e0ef5324).
Investigation only: no change under `src/`, `tools/` or any `props`/`global.json`. Date: 2026-11-30.
Mathcad IL was read from the local cache (`.mirror-cache/`, gitignored); nothing from it is committed.

## Answer

1. **In the baseline there is no branch-width-only mismatch.** Of 58,972 methods, zero differ only by `br` vs `br.s`
   (or any other short/long pair), and zero differ by branch width plus `.maxstack`. The gate has no branch-width
   classification. Its `Exact` compares instruction mnemonics (`tools/Quire.Tools.MethodAudit/Structure.cs`), so a
   lone `br`/`br.s` difference would fail the gate; none occurs. The `other` class is 98% placeholder stubs
   (6,965 of 7,072). None of the 107 implemented `other` rows has a branch-width first difference.
2. **Branch width is a consequence, not a cause.** In Mathcad's C# assemblies a branch is long only when its
   displacement does not fit in a signed byte (±127), which is Roslyn's rule. A flip therefore happens only when the
   byte layout between a branch and its target changes. Byte changes come from non-branch encodings (`ldloc.s` vs
   `ldloc.N`, `ldc.i4.s` vs `ldc.i4`), from a changed instruction count, or from a changed block. Header fields
   such as `.maxstack` do not move code. The gate reports the underlying change as a different opcode or operand, so
   branch width surfaces only as a second symptom.
3. **`clt` + `brfalse` for a `<` test is a source form, not a compiler version.** Mathcad's `BuildUnitMonomial`
   (`Ptc.EquationEditor`) has `ldc.i4.0; clt; brfalse.s`. Roslyn 10.0.200 (the repo SDK, Roslyn 5.3) emits exactly
   that when the comparison is first stored in a `bool` (`bool negative = num < 0; if (negative)`). The plain
   `if (num < 0)` gives `ldc.i4.0; bge.s`. The opcode sequence matches Mathcad's through the whole `foreach` loop
   (first mismatch at opcode 70, in the tail after the loop). Legacy `csc` 4.0 emits the same `clt; brfalse.s` for
   the `bool` form.
4. **No IL rewriter is needed to explain branch forms in the C# assemblies.** Branch forms follow Roslyn's rule
   above. Mathcad's C# also keeps values on the evaluation stack across calls (`dup`, a value held across a call),
   which Roslyn 10 and 11 produce under `-optimize+` and legacy `csc` 4.0 / 3.5 do not. That fits a Roslyn-generation
   compiler with its stack optimiser. `Ptc.EquationEditor` carries a Dotfuscator attribute, and the team note on
   `lane-equation-editor-20261109b.md` records a renamed `<PrivateImplementationDetails>`. Both are renames. Nothing
   here shows a pass rewriting branches. Mpl-compiled assemblies are different: their branches are long (see below).

## Data and method

- Inventory: `scratchpad/scan-main/inventory.json` from the earlier baseline scan (`scan_main.py`; 58,972 methods,
  64 projects, 2,675 missing). It was built from the `sonnet-toolchain` worktree at about 17:53 on 2026-11-30, **not
  from current `main`**. `encoding_class` is not produced by the repo's gate. It comes from a scratch patch to
  `Quire.Tools.MethodAudit` (`patch_audit.py`) with classes `exact`, `maxstack-only`, `branch-form-only`,
  `maxstack+branch-form`, `other`. Over the whole scan: `exact` 41,923; `maxstack-only` 41; `other` 7,072;
  `branch-form-only` 0; `maxstack+branch-form` 0; not compared 9,936.
- Language: `docs/mirror/assembly-map.json` (`CSharp`, `CppCli`, `Mpl`, `Native`). Consistency check: no C# or Mpl
  original has native bodies. Of the C++/CLI assemblies, 10 have native bodies. The 9 `other` rows with
  `mixed_mode=true` are all C++/CLI.
- First-difference kinds are parsed from the `first_difference` text of each row (scratch script).
- Mathcad IL: `ilspycmd -il` 11.1.0 on `Ptc.EquationEditor.dll` (11.2.0 is available). The Quire side of the
  branch examples is an `exact` row, so both listings are identical by definition.

### Table 1: `other` rows by original assembly and language

"placeholder stub" means `stub_body` or `mirror_stub`, i.e. a `MirrorStub.NotImplemented` throw on the Quire side.
"implemented body" is a real Quire body that differs from Mathcad. The branch-width column is the parsed first
difference of each row, and it is zero everywhere. `maxstack-only` rows are all stub-flagged.

Kinds of first difference over all 7,072 `other` rows:

| First difference kind | Placeholder stubs (6,965) | Implemented (107) |
|---|---:|---:|
| different opcode | 6,643 | 96 |
| same opcode, operand differs | 177 | 8 |
| branch opcode / direction differs | 85 | 3 |
| header (`.maxstack`, `.locals`, `.initlocals`) | 60 | 0 |
| **branch width (`br` vs `br.s`, etc.)** | **0** | **0** |

By language: C# 1,796 (1,693 stub, 103 implemented); C++/CLI 3,111 (3,107 stub, 4 implemented; the 9 mixed-mode rows
are among them); Mpl-compiled 2,165 (all stub). Of the 81 `other` rows where `structure_matches` is true, every one is
a stub, and the difference is only in the header or layout (for example the Mpl `values` constructors with
`.maxstack 8` vs Mathcad `48`).

The 41 `maxstack-only` rows are 36 C++/CLI and 5 C#. The C++/CLI ones include the `Quire.Engine` `AlgoInfo`
constructor (`iengine`), where Quire has `.maxstack 8` and Mathcad `1`.

| Original assembly | Language | `other` | placeholder stub | implemented body | branch-width first difference | `maxstack-only` |
|---|---|---:|---:|---:|---:|---:|
| ptc.equationeditor | C# | 780 | 757 | 23 | 0 | 0 |
| efisymbolicslexer | Mpl-compiled | 728 | 728 | 0 | 0 | 0 |
| msgen | C++/CLI (mixed-mode) | 624 | 624 | 0 | 0 | 0 |
| mcfront12 | C++/CLI (mixed-mode) | 372 | 372 | 0 | 0 | 11 |
| mcdepman | C++/CLI (mixed-mode) | 271 | 271 | 0 | 0 | 4 |
| mslisp | C++/CLI (mixed-mode) | 270 | 270 | 0 | 0 | 9 |
| efisymbolicsemitter | Mpl-compiled | 262 | 262 | 0 | 0 | 0 |
| ptc.controls.worksheet | C# | 255 | 248 | 7 | 0 | 0 |
| efiutl | C++/CLI (mixed-mode) | 218 | 218 | 0 | 0 | 0 |
| mcdrun | Mpl-compiled | 217 | 217 | 0 | 0 | 0 |
| mathcadprime | C# | 190 | 187 | 3 | 0 | 0 |
| efisymbolicsparser | Mpl-compiled | 167 | 167 | 0 | 0 | 0 |
| ptc.controls.equationcontrol | C# | 146 | 121 | 25 | 0 | 5 |
| efiimage_ | C++/CLI (mixed-mode) | 137 | 137 | 0 | 0 | 0 |
| ptc.controls.plots | C# | 131 | 114 | 17 | 0 | 0 |
| efimatrix_ | C++/CLI (mixed-mode) | 130 | 130 | 0 | 0 | 0 |
| efiwavelets_ | C++/CLI (mixed-mode) | 118 | 118 | 0 | 0 | 0 |
| mcdtranslator | Mpl-compiled | 110 | 110 | 0 | 0 | 0 |
| mplprelude | Mpl-compiled | 109 | 109 | 0 | 0 | 0 |
| mcddynamicefi | Mpl-compiled | 107 | 107 | 0 | 0 | 0 |
| mccore12 | C++/CLI (mixed-mode) | 101 | 101 | 0 | 0 | 0 |
| efistatistics_ | C++/CLI (mixed-mode) | 98 | 98 | 0 | 0 | 0 |
| efidiffeq_ | C++/CLI (mixed-mode) | 93 | 93 | 0 | 0 | 0 |
| eficore_ | C++/CLI (mixed-mode) | 87 | 87 | 0 | 0 | 2 |
| efiio_ | C++/CLI (mixed-mode) | 86 | 86 | 0 | 0 | 1 |
| devcomponents.wpfribbon | C# | 82 | 82 | 0 | 0 | 0 |
| efisignal_ | C++/CLI (mixed-mode) | 76 | 76 | 0 | 0 | 0 |
| efifitting_ | C++/CLI (mixed-mode) | 75 | 75 | 0 | 0 | 3 |
| efisymbolics | Mpl-compiled | 63 | 63 | 0 | 0 | 0 |
| efisolver_ | C++/CLI (mixed-mode) | 59 | 59 | 0 | 0 | 1 |
| efisymbolics_ | C++/CLI (mixed-mode) | 55 | 55 | 0 | 0 | 1 |
| efiplot_ | C# | 50 | 49 | 1 | 0 | 0 |
| efidata_ | C++/CLI (mixed-mode) | 48 | 48 | 0 | 0 | 0 |
| ptc.controls.text | C# | 45 | 23 | 22 | 0 | 0 |
| efibessel_ | C++/CLI (mixed-mode) | 40 | 40 | 0 | 0 | 0 |
| devcomponents.wpfdock | C# | 36 | 35 | 1 | 0 | 0 |
| mplsexpr | Mpl-compiled | 32 | 32 | 0 | 0 | 0 |
| eficore | Mpl-compiled | 30 | 30 | 0 | 0 | 0 |
| iengine | C++/CLI (mixed-mode) | 30 | 26 | 4 | 0 | 2 |
| mplmacro | Mpl-compiled | 28 | 28 | 0 | 0 | 0 |
| mspcons-mgd | C++/CLI (mixed-mode) | 27 | 27 | 0 | 0 | 0 |
| efifourier_ | C++/CLI (mixed-mode) | 26 | 26 | 0 | 0 | 0 |
| efisolver | Mpl-compiled | 25 | 25 | 0 | 0 | 0 |
| efisymbolicslabels | Mpl-compiled | 24 | 24 | 0 | 0 | 0 |
| mcdstaticunitsystem | Mpl-compiled | 24 | 24 | 0 | 0 | 0 |
| efifinance_ | C++/CLI (mixed-mode) | 21 | 21 | 0 | 0 | 1 |
| eficalculus_ | C++/CLI (mixed-mode) | 20 | 20 | 0 | 0 | 0 |
| hashtable | Mpl-compiled | 20 | 20 | 0 | 0 | 0 |
| eficalculus | Mpl-compiled | 19 | 19 | 0 | 0 | 0 |
| efisymbolicsmap | Mpl-compiled | 19 | 19 | 0 | 0 | 0 |
| ptc.calculation | C# | 19 | 19 | 0 | 0 | 0 |
| efiio-csharp | C# | 17 | 17 | 0 | 0 | 0 |
| efispecial_ | C++/CLI (mixed-mode) | 16 | 16 | 0 | 0 | 0 |
| efisixsigma_ | C# | 15 | 15 | 0 | 0 | 0 |
| efimatrix | Mpl-compiled | 12 | 12 | 0 | 0 | 0 |
| mcdstaticunitsystemcgs | Mpl-compiled | 12 | 12 | 0 | 0 | 0 |
| efigraphics | Mpl-compiled | 11 | 11 | 0 | 0 | 0 |
| mcdstaticunitsystemmks | Mpl-compiled | 11 | 11 | 0 | 0 | 0 |
| mcdstaticunitsystemus | Mpl-compiled | 11 | 11 | 0 | 0 | 0 |
| mcdunitsystemcgs | Mpl-compiled | 11 | 11 | 0 | 0 | 0 |
| mcdunitsystemnone | Mpl-compiled | 11 | 11 | 0 | 0 | 0 |
| mcdunitsystemsi | Mpl-compiled | 11 | 11 | 0 | 0 | 0 |
| mpl | Mpl-compiled | 10 | 10 | 0 | 0 | 0 |
| efigraphics_ | C++/CLI (mixed-mode) | 9 | 9 | 0 | 0 | 1 |
| efisymbolicsmacros | Mpl-compiled | 9 | 9 | 0 | 0 | 0 |
| mplprimitives | Mpl-compiled | 8 | 8 | 0 | 0 | 0 |
| componentsmgd | C# | 7 | 7 | 0 | 0 | 0 |
| efiplot | Mpl-compiled | 7 | 7 | 0 | 0 | 0 |
| ptc.controls.excelcomponent | C# | 7 | 7 | 0 | 0 | 0 |
| efidebug | Mpl-compiled | 6 | 6 | 0 | 0 | 0 |
| ptc.controls.solveblock | C# | 6 | 2 | 4 | 0 | 0 |
| efidebug_ | C++/CLI (mixed-mode) | 4 | 4 | 0 | 0 | 0 |
| efidiffeq | Mpl-compiled | 4 | 4 | 0 | 0 | 0 |
| mcdstaticunitsystemsi | Mpl-compiled | 4 | 4 | 0 | 0 | 0 |
| mcdunitsystemus | Mpl-compiled | 4 | 4 | 0 | 0 | 0 |
| ptc.controls | C# | 4 | 4 | 0 | 0 | 0 |
| efifitting | Mpl-compiled | 3 | 3 | 0 | 0 | 0 |
| mcdstaticunitsystemnone | Mpl-compiled | 3 | 3 | 0 | 0 | 0 |
| mcdunitsystemmks | Mpl-compiled | 3 | 3 | 0 | 0 | 0 |
| ptc.controls.collapsiblearea | C# | 3 | 3 | 0 | 0 | 0 |
| ptc.controls.core | C# | 3 | 3 | 0 | 0 | 0 |
| efiaffine | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efibessel | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efidata | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efifinance | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efifourier | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efiimage | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efiio | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efisignal | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efisixsigma | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efispecial | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efistatistics | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| efiwavelets | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| mcdefi | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| mplconstants | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| mplunitsystemsi | Mpl-compiled | 2 | 2 | 0 | 0 | 0 |
| **total** | | **7072** | **6965** | **107** | **0** | **41** |

## Branch width in the C# assemblies (step 2)

The branch-width-only subset in C# is empty (0 rows), so there are no "pure" examples to read. Instead I read three
exact-matching C# methods with long branches to show the size rule. Displacements are measured from the end of each
branch in Mathcad's layout. Quire's listing is identical because each row is `exact`.

| Method (Quire row, `exact`) | Body | Long branches (displacement) | Short branches (max abs displacement) |
|---|---:|---|---|
| `SpecTableModel+i_::Undo()` | 205 B | `br` at 0x0e to 0xa3 (+144); `bge` at 0xa5 to 0x13 (-151) | 4 short, max 27 |
| `MathNode+Utilities::MergeWithPreviousProgram` | 224 B | `bne.un` at 0x34 (+161); `ble` at 0x3b (+154) | 8 short, max 58 |
| `MathNodeDescriptorTable+<get_ValueDescriptors>d__5::MoveNext` (Mathcad `c`) | 160 B | `leave` at 0x17 to 0x9e (+130) | `leave.s` at 0x6a (+50) and 0x95 (+7); other short branches at most 87 |

Every long branch in these three has a displacement outside ±127, and every short branch is inside it. Across all of
`Ptc.EquationEditor.dll` (C#), 138 methods over 127 bytes contain long branches. A least-fixpoint check (start with
every branch short, widen only out-of-range branches) marks one avoidable long branch in each of 6 of those methods.
My check does not reconcile the total size on those 6, so I treat it as a tool artifact that I did not resolve. The
earlier scratch stats (`stats-csharp.txt`, not re-checked here) report zero avoidable long branches for the other
C# Mathcad assemblies. Among C# assemblies, the earlier stats show avoidable long branches only in `interop.mathcad`
(100 of 133 long branches avoidable, `stats-other.txt`). The Mpl assemblies are the other exception.

What decides the layout: Roslyn lengthens only out-of-range branches. A body a few bytes longer or shorter, or with a
different non-branch encoding (for example `ldloc.s 4` vs `ldloc.3`), moves a target across the 127-byte boundary.
That is why a branch-width mismatch appears only inside methods that already differ elsewhere.

## Mpl and C++/CLI (step 2, related)

- Mpl-compiled Mathcad assemblies (`efisymbolicslexer`, `mplprelude`, `mcdrun`, `efisymbolicsparser`) use no short
  branches (`shortBr=0`). Nearly all their long branches are avoidable (127 of 127 in `efisymbolicslexer`, 111 of 112
  in `mplprelude`), and their bodies carry `.maxstack 48` (earlier scratch stats; not re-checked here). Quire's Mpl compiler (`tools/mpl/Quire.Mpl.Compiler/Program.cs`) emits `OpCodes.Br`
  and similar, which `ILGenerator` writes in long form, so it should also produce long branches and a constant
  `.maxstack` mismatch. That is untested: all 2,165 Mpl rows are still placeholder stubs, so no Mpl method has been
  compared against Mathcad.
- C++/CLI branch forms were not analysed. Its mismatches are mostly placeholders, and mixed-mode bodies are compared
  as machine code (D10).

## `clt` + `brfalse` for a `<` test (step 3)

Mathcad `BuildUnitMonomial` (`Ptc.EquationEditor`, class `XmcdToMathNodeTransform`) tests `num < 0` as
`ldc.i4.0; clt; brfalse.s`, with `num` still on the evaluation stack. The Quire side of `BuildUnitMonomial` is a
placeholder, so the table below compares compiler output only.

| Source form | Roslyn 10.0.200 (SDK, Roslyn 5.3) | Roslyn 11.0.100 | legacy `csc` 4.0 (.NET 4.0.30319) |
|---|---|---|---|
| `if (num < 0) A else B` | `ldc.i4.0; bge.s` | `ldc.i4.0; bge.s` | `stloc; ldloc; ldc.i4.0; bge.s` |
| `bool negative = num < 0; if (negative) A else B` | **`ldc.i4.0; clt; brfalse.s`** (matches Mathcad) | same | `ldc.i4.0; clt; stloc; ldloc; brfalse.s` |
| `if (!(a < b))`, int or double | `blt.s` | same | same as Roslyn |
| `if (d >= 0.0)`, double | `blt.un.s` | same | same as Roslyn |
| `if (a < b) A else B`, double | `bge.un.s` | same | same as Roslyn |
| `return a >= b;`, int / double | `clt; ldc.i4.0; ceq` / `clt.un; ldc.i4.0; ceq` | same | same as Roslyn |

In the `bool` row, Roslyn drops the `negative` local (the `clt` result feeds `brfalse` directly), and `num` stays on
the stack as in Mathcad's listing. Legacy `csc` 4.0 stores every temporary. The `!(a < b)` and `>=` rows show that
`!` and `>=` are not what produces `clt; brfalse`: they fold into `blt`/`bge` branches. The `clt` form needs the
comparison to be a value first.

Full-method check. I compiled a `BuildUnitMonomial` with Mathcad's shape (a `foreach` over `ChildNodes`,
`Math.Abs`, `if (num3 != 1 || num2 != 1)`, `bool negative = num < 0`, and a null-coalescing tail, with stand-in
helpers) using Roslyn 10.0.200. Compared opcode by opcode, the first 70 opcodes match Mathcad. That covers the whole
loop, including `clt` at index 40 (followed by `brfalse.s`), the `try`/`finally` and the first `leave` at index 56. The first
mismatch (index 70) is in the tail (`ldfld` of `m_b` vs my helper call). So the loop's branch shape is reproduced.

Corrections to other notes:
- `docs/mirror/work/lane-ptcequationeditor-native.md:30` says `clt` before a branch is something "this compiler never
  emits". That holds only for a direct `if (x < y)`. With a `bool` local the repo's Roslyn does emit `clt`. The
  `FormatUnitMonomial` (`ah`) site has the same `clt; brfalse` shape and is probably the same source form; I did not
  check it.
- The lane notes' rule that Roslyn emits `bge` for `if (x < 0)` is correct for the direct `if`.

## Compiler and rewriter conclusions

- Compiler: Mathcad's C# branch selection and its stack-held values match Roslyn 10.0.200 and 11.0.100 under
  `-optimize+`. Legacy `csc` 4.0 / 3.5 agree on branch forms for the shapes above, but do not keep values on the
  stack. I did not test Roslyn 4.14 or 5.0 on these shapes (see `toolchain-findings.md`).
- Rewriter: none is needed for branch forms. The Dotfuscator marker and the renamed `<PrivateImplementationDetails>`
  (team note `lane-equation-editor-20261109b.md`) change names only.

## Tool issue found

`tools/reference/reference.py --il` fails on Windows with `UnicodeEncodeError` (cp1252) when it writes the listing
(`listing.write_text`), and it leaves a 0-byte `.il` in the cache. Running with `PYTHONUTF8=1` works. I did not change
the tool. Suggest `encoding='utf-8'` in its `write_text`.

## Caveats

- The inventory is from the `sonnet-toolchain` worktree, not current `main`. A fresh scan can differ.
- The `encoding_class` labels come from a scratch patch to the audit tool, not from the repo.
- My least-fixpoint check reconciles total size on most methods but not on 6 (see above). Those are unresolved.
- `interop.mathcad`, the Mpl `.maxstack 48` and the C++/CLI branch forms rely on earlier scratch stats and were not
  re-derived here.

## Reproduce (clt / brfalse)

```csharp
// Compile with Roslyn 10.0.200 (-optimize+) and dump the IL.
public Node BuildUnitMonomial(XmlNode unitMonomial) {
    Node mathNode = null, mathNode2 = null;
    foreach (XmlNode childNode in unitMonomial.ChildNodes) {
        int num = Num(childNode);
        int num2 = Den(childNode);
        int num3 = Math.Abs(num);
        Node mathNode3 = Unit(childNode);
        if (num3 != 1 || num2 != 1) mathNode3 = Exp(mathNode3, num3, num2);
        bool negative = num < 0;            // Mathcad: ldc.i4.0; clt; brfalse.s
        if (negative) mathNode2 = Mul(mathNode2, mathNode3);
        else mathNode = Mul(mathNode, mathNode3);
    }
    /* tail omitted */ return mathNode;
}
```

Roslyn: `csc.dll` from `C:\Program Files\dotnet\sdk\10.0.200\Roslyn\bincore`, with `-noconfig -nostdlib` and the
`Microsoft.NETCore.App.Ref/10.0.15` reference assemblies. Dump with `ilspycmd -il`.
