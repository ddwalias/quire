# Ptc.EquationEditor: evidence for the original Dotfuscator pipeline (checkpoint)

Owner: haiku-dotfuscator worker. Branch: `feature/haiku-dotfuscator` (worktree from `main` at f7afbbb84).
Date: 2026-12-01. Investigation only: no change under `src/`, `tools/`, props or build files. No original binary,
decompiled code or IL is committed (D15). Counts and Quire-side identities only.

## Answer

1. **The callvirt-to-call rewrite is not uniform, so a uniform rewriter cannot reproduce Mathcad.** Mathcad keeps
   `callvirt` on non-virtual calls with field, local, argument and call-result receivers at the same rate as Roslyn
   does. A rule that rewrites every non-`this` reference receiver would change **491 of the 2,497 previously exact
   members** of Ptc.EquationEditor. A rule limited to `newobj` receivers would change 47.
2. **Dotfuscator is not demonstrated to do this at all.** No Dotfuscator documentation found describes a
   call/callvirt rewrite, and I could not run one: the Dotfuscator edition and version that produced the
   original is not installed (details below).
3. **Recommendation: do not build a Dotfuscator step or a callvirt-to-call rewriter.** Keep the parked members
   parked with this evidence. The remaining call-form differences are per site (for example a concrete method
   called through an interface), so each should be judged from its source shape, not from a global pass.

Step 3 (run Dotfuscator over the Release build, compare) was not reached. Step 2 stopped at a licence/version
gap, and step 1 already shows the premise does not hold.

## Step 1: what the original DLL carries

From reflection over `Ptc.EquationEditor.dll` (metadata only; the assembly is not executed):

| Item | Observed |
|---|---|
| `DotfuscatorAttribute` (assembly level) | constructor arguments `("93724:1:0:7.4.0+405c09bfdd", 0)` |
| Attribute class | present, not renamed; its members are renamed to `a` and `c` |
| Product/edition | not stated in the string. Microsoft's docs name the Community 6 line for Visual Studio 2022, which does not match the `7.4.0` stamp. The original build was therefore probably not Community 6. Not verified. |
| Renaming | visible: 255 nested class headers with one- or two-letter names, against 19 in the Roslyn build of the same sources. `'<Module>'` keeps its name. No class named `PrivateImplementationDetails` exists (the lane note records a renamed one). |
| `ldstr` / `switch` / `leave` | 3,290 / 55 / 360 in the original, against 3,607 / 37 / 286 in the Roslyn build. No string-decryption helper was identified; control-flow obfuscation was not analysed. |
| `tail.` prefixes | none (this is C#, consistent with the earlier maxstack scan) |
| Debugger attributes (`DebuggerHidden`/`DebuggerStepThrough`) | 115 in the original, 54 in the Roslyn build. Not explained. |
| `.custom` attribute lines | 1,374 in the original, 5,212 in the Roslyn build. Not analysed. Possibly removed attributes. |

What is **not** shown by the IL: any transformation on call forms (see step 2 below).

## Step 1 (cont.): call and callvirt by receiver kind

Method: `ilspycmd -il` on the original and on the Release build of Quire.EquationEditor (the gate's build). A
linear stack model over each body records the producer of each call's receiver. Sites counted: `call` or `callvirt`
to a non-virtual, non-static, non-abstract instance method declared in the same assembly, not on a value type.
A receiver is `this` for `ldarg.0`, and `captured-this` for a field load whose type is the closure's enclosing
class (how Roslyn passes a captured `this`). Results:

| Receiver kind | Original `callvirt` | Original `call` | Roslyn `callvirt` | Roslyn `call` |
|---|---:|---:|---:|---:|
| `this` | 2 | 2,577 | 1 | 2,157 |
| local (`ldloc`) | 2,515 | 22 | 869 | 7 |
| argument (`ldarg`) | 616 | 4 | 463 | 9 |
| `ldarg.0` in a static body | 208 | 3 | 175 | 1 |
| field (`ldfld`) | 740 | 0 | 498 | 0 |
| static field (`ldsfld`) | 43 | 0 | 32 | 0 |
| call result | 960 | 0 | 435 | 0 |
| `newobj` result | 198 | 29 | 133 | 6 |
| captured `this` | 99 | 27 | 91 | 20 |
| unresolved by the model | 653 | 121 | 206 | 121 |

Reading:

- Field receivers are `callvirt` in both (740 and 498, with no `call`). The premise that every field-receiver call
  is `call` in the original is false.
- `this` is `call` in both, as Roslyn does for `this`.
- The minority `call` forms (locals about 1%, arguments under 2%, captured `this` 18–21%, `newobj` 4–13%) appear in
  Roslyn's own output too. Captured-`this` and `newobj` are the categories where the original uses `call` more often
  than Roslyn (27 of 126 against 20 of 111; 29 of 227 against 6 of 139). They are the only places where the data
  even hints at a post-compile difference, and the per-kind counts show that they are not a rule.
- Targets that are sealed classes do not separate the two forms (a handful of sites in both).

### Exact members (the decisive check)

- Previously exact members have IL identical to Roslyn's, so their call census must match on both sides. 2,465 of the
  2,497 exact members with a mapped body do. The other 32 differ because the target lookup uses each dump's own type
  names, which differ between the original and the Quire build; this is a limit of the tool, not a finding.
- A **uniform rule** (rewrite every `callvirt` on a non-`this`, non-virtual reference receiver to `call`) would
  change **491** exact members, with these sites: field 213, local 463, argument 224, call result 285, `ldarg.0` in a
  static body 102, `newobj` 122, captured `this` 79, static field 30.
- A **`newobj`-only** rule would change **47** exact members.

So the original keeps `callvirt` on those receivers in code that Roslyn reproduces exactly. Any global pass that
flips them would break members that match today, which the gate forbids.

### First differences of the non-exact members

Of 1,098 non-exact members with bodies, the first differing instruction is often not a call form at all. Examples
of the kinds seen in the gate report (Quire-side identities only):

- A different callee: the same accessor pattern calls another method of the same class in the original.
- Concrete versus interface: Quire calls `IEnumerable<MathNode>.GetEnumerator` through the interface, and the
  original calls the concrete class method. This is a source choice (call the concrete member), not an IL pass.

## Step 2: obtaining Dotfuscator (official channels only)

| Source | Result |
|---|---|
| Visual Studio 2026 Professional (`C:\Program Files\Microsoft Visual Studio\18\Professional`) | No Dotfuscator files found. The Community component is offered in the Visual Studio Installer under Individual components (`PreEmptive Protection - Dotfuscator`), per Microsoft's docs. **Not installed**: it changes the user's Visual Studio install and needs the user's approval. |
| Installed Dotfuscator Community Edition | `C:\Program Files (x86)\Microsoft Visual Studio 9.0\Application\PreEmptive Solutions\Dotfuscator Community Edition`: version 4.0.2008.11000 (2008, `dfengine.dll` 5/30/2008). It is far older than the `7.4.0` stamp and targets the .NET 2.0 runtime, so it is not expected to read this .NET 10 assembly. **Not run.** |
| User profile | `AppData\Local\PreEmptive Solutions\Dotfuscator Community Edition\6.0` holds a user profile only; no 6.x binaries. |
| NuGet (nuget.org search) | Only `PreEmptive.Protection.Checks.Attributes` 2.0.0 (PreEmptive Solutions): a runtime-check attribute library, not the obfuscator engine. Not a route to the original pipeline. |
| Dotfuscator Professional 7.x | Licence-only. Not available here. No key was sought or used. |

What is needed to go further: the user's decision on (a) installing the Community 6 component through the Visual
Studio Installer, and (b) if the original's exact edition matters, a licence for the Professional build that
stamped `7.4.0`. Neither is needed for the conclusion above, because the premise fails on the original's own data.

## Step 3: not reached

No Dotfuscator configuration was written and no Dotfuscator output was compared. The gate was not run on a
post-processed assembly. The Release gate for Quire.EquationEditor on this branch passes (3,209 members checked,
all exact; 53 Mathcad members have no Quire pair; 644 are product-only; 593 are generated stubs).

## Wiring, if the user still wants a post-compile step

Not proposed. A step would run after the Release build of `src/Quire.EquationEditor` on
`obj/Release/net10.0-windows/Quire.EquationEditor.dll`, and a validation run would have to show that the 491 (or
47) members above stay exact. The data says it cannot. No tool or build commit is offered.

## Community 4.0 experiment (installed tool, no installs, no keys)

Goal: run the installed Community 4.0 over a scratch copy of the Release `Quire.EquationEditor.dll` and measure
whether it changes call forms. **Result: the tool could not be run on this machine, so no output exists to measure.**

What was checked, in order:

- **Feature list.** Its config format is the 2.1 DTD: `renaming` (with `keephierarchy`/`keepnamespace` and a map
  output), `controlflow` (`disable`), `stringencrypt` (`disable`), `removal` (unused-member pruning, with trigger
  lists), `linking`, `premark`, `signing`, `eventlist`. The CLI usage keys in its resources cover the same areas
  (`-g`, `-i`, `-p`, `-q`, `-v`, `-c`, and option keys for renaming, pruning, encryption, control flow, linking and
  premark; the exact switch spellings were not confirmed). None of the keys mentions calls, devirtualisation or
  optimisation of call forms. The strings `callvirt` and `SizeReductionOptimization`
  in `dfengine.dll` are an opcode name and a GUI label; no switch was found for either.
- **Runtime.** The CLR 2.0 runtime, which the tool requests, starts: a probe built with the 2.0 compiler ran and
  printed its version. So the runtime is not the cause.
- **Running the tool.** `dotfuscator.exe` is a GUI-subsystem program. Every headless form exits with code 1 and
  writes nothing: `-v hello_config.xml` (the bundled sample, as in its `run.bat`), `-?`, `-c hello_config.xml`, and
  the same with an absolute path. `-q` and no-argument launches do not exit; they open the Dotfuscator window.
- **GUI.** The window opened (one attempt), but the session was locked at that point, so the window could not be
  read, and the process was closed. No licence prompt was seen or answered. The Dotfuscator user profile holds
  preference keys only; no key or licence was entered or changed.
- **Not tried.** A GUI run of the Release DLL with each option set, which would need an unlocked session the user
  can watch. This is the next step if the user wants it.

Consequence for the question: no measurement of callvirt-to-call behaviour by Community 4.0 exists yet. The edition
does not list a call-optimisation switch in its config or CLI, so the most likely outcome of a run is that its
renaming and pruning options leave call forms unchanged. That is an expectation, not a result.

Features needed to reproduce the original, from the evidence in this document: a call-form rewrite that the
original's edition provides. Nothing installed here exposes one. The original's `7.4.0` build is the place to
look, and that is not available.

## Limits

- The census is a linear stack model. Its unresolved receivers (about 650 in the original, 200 in Roslyn) are not
  classified, so the table is strong for the resolved kinds and silent on the rest.
- Captured-`this` detection is by type (the field's type is the closure's enclosing class); it is not a proof that
  the field holds `this`.
- Control-flow and string obfuscation were not measured beyond counts. Attribute removal was not analysed.
- The scripts (`callshape.py`, `compare_shapes.py`, `regress_count.py`) are scratch analysis in the session
  scratchpad, not committed. They read the ignored build output and the gate's inventory.

## Checkpoint

- Owner: haiku-dotfuscator worker. Branch: `feature/haiku-dotfuscator`.
- Members: none changed. Release IL gate for Quire.EquationEditor: PASS (3,209 checked, all exact) on the unchanged tree.
- Community 4.0 experiment: blocked. The installed GUI tool exits 1 for every headless form and its window could not
  be observed (session locked). No output to measure; call-form behaviour of Community 4.0 is unknown.
- Remaining: a GUI run in an unlocked session (if the user wants it), and the user's decisions above. The parked
  members stay parked with this evidence.
