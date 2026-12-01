# Ptc.EquationEditor: `call` where C# emits `callvirt` (finding, needs a user decision)

Owner: maintainer. Date: 2026-12-01. Evidence only; no tool or build change made.

## What the workers hit

- EquationModel (Haiku worker, branch feature/haiku-eqmodel): nested closure members `ai_.a(string, object)`, `l_`/`m_` members call a
  non-virtual method on a **field** receiver with `call`. Roslyn emits `callvirt` for every non-virtual instance call on a
  reference-typed field (the null check), so the Mathcad shape cannot be produced from C# source. Also `a_.a(string, MathNode)`
  (`callvirt` on a `newobj` receiver where Mathcad has `call`) and `aj_` (interface `callvirt` vs concrete `call`).
- MathNode (Codex worker): `a_+a__::a()` reports `call` versus `callvirt`.

## Why this is probably the obfuscator

- `Ptc.EquationEditor.dll` is the one Mathcad assembly with a `DotfuscatorAttribute` and with renamed members (268 of 492 types and
  37% of methods have one- or two-character names; see the metadata scan in this session's notes).
- Obfuscators commonly run a "call optimisation" that turns `callvirt` into `call` when the target is known non-virtual. The
  pattern appears on many different receivers (field, newobj, concrete-vs-interface), which a source difference would not explain.
- The other C# assemblies (EquationControl, Plots, ...) have no such marker, and the maxstack scan found them clean apart from six
  methods (docs/mirror/work/maxstack-scan-findings.md).

This is an inference, not a measurement: nobody has compared the same method before and after Dotfuscator.

## Consequence

Members of Ptc.EquationEditor whose Mathcad body uses `call` on a reference receiver where Roslyn would emit `callvirt` cannot reach
exact Release IL from C#. Workers park them with evidence. The count so far: the 12 EquationModel nested closure members plus the
MathNode iterator method; the full set is unknown until the assembly is finished.

## Options for the user

A. Accept: park these members as a known obfuscator artifact (like the six maxstack-only methods).
B. Add a post-compile IL step to Quire.EquationEditor's Release build that rewrites `callvirt` to `call` on non-virtual targets the
   way the original did, validated against the exact members already landed (they must stay exact). This reproduces the
   original pipeline but adds a build tool the mirror does not otherwise have.
C. First verify the inference: find which `callvirt`/`call` pairs differ across all exact-comparable EquationEditor methods and
   whether the rule is uniform (every non-virtual, non-null-checked receiver). A worker can do this with MethodAudit's inventory.
