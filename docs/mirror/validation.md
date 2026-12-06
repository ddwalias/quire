# Release IL validation

The only mirroring acceptance criterion is exact Release IL parity ([D17](decisions.md)).
All inspection and comparison commands use Release. Debug IL is never an input.

## Compare a batch

```powershell
python tools/validation/release_il.py --base main --project Quire.Mpl
python tools/validation/release_il.py --base main --project Quire.Mpl --type Quire.Mcd.Dim
```

Production projects affected by the diff are included automatically, together with every project
whose `ProjectReference` closure (its `.csproj` and imported `.props`, such as `Generated/Mirror.props`)
reaches one: a changed `const`, enum value or default argument changes its dependents' IL. `--project`
adds scope; it cannot remove an affected project. Root build configuration changes and
`docs/mirror/type-map.csv` (MethodAudit's pairing input) select all production projects. Each
invocation builds the base and current working tree with `-c Release` and `--no-incremental` into
separate temporary directories, all selected projects in one build. It builds MethodAudit in Release
**from the base commit**, and `lane_merge.py` always runs the main checkout's gate scripts (a lane's
own copy re-runs main's), so a branch cannot change the tool or the rules that judge it; a change to
MethodAudit, MirrorGen or `tools/validation` takes effect for the runs after it lands. It reads production assemblies directly, without a
test host, and never runs tests.

A run of a tree that changes MethodAudit or MirrorGen says that the base's judge judged it, and the
report's `judge` lists the changed tool paths. To test such a change before it lands, name the
projects and pass `--judge candidate`:

```powershell
python tools/validation/release_il.py --base main --project Quire.Msclr --judge candidate
```

The base is still scanned by the base commit's MethodAudit; the candidate is scanned by MethodAudit
built from a copy of the working tree's tool sources (uncommitted changes included; nothing is built
inside the tree). The usual rules then apply across the two judges: a member the base's judge called
exact must still be exact, and a member the new judge pairs for the first time must match. The report's
`verdict_changes` lists every member whose verdict differs between the two scans, and the console
prints those whose body did not change, which is what the judge's change did. Rows a candidate judge
wrote are never cached. `--judge candidate` exists only in `release_il.py`: `merge_gate.py` and
`lane_merge.py` always land with the base's judge ([D24](decisions.md)). A project that the registry of
generated assemblies (`docs/mirror/generated-assemblies.json`) names, in the base commit or in the candidate,
is judged by the generated rule (every method pairs and matches), still by the base's judge: a branch
can register a project only once it passes that rule, and cannot leave the rule in its own landing.

Base inventories are cached per project in the main checkout's `.mirror-cache/inventory-cache/`, which
every linked worktree shares (a base one lane scanned serves the others), keyed by the content of
what MethodAudit reads for it: the Git trees of the project's `ProjectReference` closure, the root
files other than `*.md`, the `src` directory names, the type map, the registry of generated assemblies,
the judge (its MethodAudit/MirrorGen trees, root files and SDK), `release_il.py` itself (the build recipe), the install's DLL listing, and
which mixed-mode (C++/CLI) members of its closure were scanned with it. Otherwise a project's rows do not
depend on what else is scanned with it. A mixed-mode reference is different because the build only
references it: references outside the build's targets are built in Debug, where a mixed-mode project builds
its IL-only C# stand-in. A base whose projects all hit is assembled from those rows without
building, whichever commit or lane stored them; any miss builds and scans them all. Base and candidate
trees hold the committed bytes (no EOL conversion or checkout filters, whatever `core.autocrlf` says),
so a stored candidate's rows can serve a later base; a candidate tree not checked out that way is not
stored. A project whose closure's build files read a file outside their directory other than through
`ProjectReference` (an `Import`, a linked item, a path through a property other than the C++ toolset's
`$(VCTargetsPath)`) is not cached. Accepted assumptions: a reference outside the build's targets is built in
Debug, so an IL-only project's public surface must not depend on its configuration (`#if DEBUG`,
`Configuration` conditions); a base assembled from cache does not repeat scan-wide checks (two projects
claiming one binding), which the candidate scan still reports; and a lane's own worktree builds use its
checked-out bytes (CRLF under `core.autocrlf`), while the gate uses committed bytes. The merge gate
stores each committed candidate it passes (in the main checkout's cache, shared by every lane), so the
next lane's base scan is usually a cache hit. Uncommitted candidates are never cached; a corrupt or
locked entry is rebuilt. Delete the folder to force a rebuild. Each run deletes entries last read or
written more than three days before the newest one (a hit refreshes an entry; idle days do not count). Each run's work directory (base
checkout and both builds) in `.mirror-cache/gate-work/` is moved to `gate-work/.trash/` when the run
ends and deleted by a background process; a killed run's directory goes after 12 hours. Scope diffs list both sides of a
renamed file, so moving a file out of a project affects that project too.

The check requires changed/new methods and every previously exact method in affected projects
to match Mathcad. Removed methods fail. Unchanged unfinished methods are reported but do not
block. Existing methods without a Mathcad counterpart may change or be removed; new ones fail
([D21](decisions.md)). A removed row whose Mathcad member (assembly, hash, token) is paired and verified in another
type, or in the same type as a declaration whose signature only renamed a type, moved with its original: a
hand-written interop declaration that gave way to the compiler-embedded copy ([D22](decisions.md)). Use `--type` or exact `--method 'Type::signature'` selections when checking members
whose IL was already unchanged; selections must exist. Selecting a type includes its stubs.

A pass covers what was checked. Every member the run neither verified nor failed is named in the
report under `skipped`, grouped by reason, with `skipped_counts` beside it and one console line per
reason: a generated stub; an unchanged member that never matched; a member without a Mathcad
counterpart (product-only, or a pairing miss when Mathcad has a member of that name and arity); MSVC
toolset support; a native body that never matched or was not compared; an engine-native body; and a
Mathcad member no Quire member pairs with. MethodAudit lists the last kind in the inventory's
`missing` for each type an audited assembly binds and for the globals of a mixed-mode original: a C#
project has a generated stub for such a member, a C++/CLI build has none, so no row would show it.
`missing` in the report is their count, or `null` when the judge predates the list. `--all` is the
completeness audit: it selects every member of the projects and also fails on those Mathcad members,
so a project is complete when `--all` passes. The merge gate's receipt keeps the counts only.

The report is `.mirror-cache/release-il-<id>/release-il.json`, with base/candidate inventories
and a build log alongside it. `--results <new directory>` selects another local location.
Exit 0 means pass; exit 1 means mismatch or inspection/build failure. When MethodAudit reports
inspection errors they are printed (first 20) and its inventory is kept in the results folder. A
method that cannot be paired or read (an ambiguous custom-modifier tie, an unreadable body) fails its
own row with the reason in `structure_differences`; it no longer aborts the scan. Reports contain artifact
identities, signatures and verdicts, not original IL. No committed validation baseline is used.

A failure reason quotes the part that differs, both sides. `declaration differs: ...` names the access
or the custom modifiers of the return type or of parameter *n* (`declaration_differences` in the
inventory). A body's reason gives the differing call target, field, type, constant or exception region
and then `first difference at #n`: the first differing entry of the instruction sequence
(`first_difference`); `Release IL differs: first difference ...` is a body whose calls, fields, types
and constants all agree. `no Mathcad counterpart: ...` says whether the type is unbound, Mathcad has
no member of that name, or which signatures Mathcad has under the name beside the one this member
maps to, so the parameter that did not map shows (`pairing_miss`). Only that one entry of an original
body is quoted; `MethodAudit --diff` prints the surrounding instructions. A run whose judge predates
these fields prints the bare reasons.

## C++/CLI candidate

```powershell
python tools/validation/release_il.py --base main --project Quire.Engine.Utl --candidate-vcxproj proofs/utl-mixed-mode/UtlPortSpike.vcxproj
```

The base is still the project's C# Release build. The candidate is built from the `.vcxproj` with
MSBuild (`-t:Rebuild -p:Configuration=Release -p:Platform=x64`, OutDir/IntDir in the temporary
directory) and must produce `<project>.dll` (its `TargetName`). It needs Windows, the Windows SDK
desktop x64 libraries, the .NET 10 SDK, and the exact compiler Mathcad used: **MSVC 19.51.36246**,
from Visual Studio 2026 **18.6.2** Build Tools with `Microsoft.VisualStudio.Component.VC.CLI.Support`.
Install it side by side from the 18.6.2 fixed-version Build Tools bootstrapper on the Visual Studio
2026 release history page, never update that instance, and check that its `cl.exe` reports
`19.51.36246`. Its toolset folder is still named `14.51.36231`, so the folder name does not identify
the build. The gate finds the instance through `vswhere` by compiler build, not `-latest`. It uses
that instance's MSBuild, gives builds of projects that contain a `.vcxproj` or reference a project
that does its path as the `QuireMsvcInstallDir` environment property, and fails a DLL whose Rich
header shows another linker build or a newer tool build. Gates for Utl's dependents (Engine, Mcd,
Efi, Engine.Native) therefore need the pinned instance too. MethodAudit reads the Mathcad install, and builds
may read it too ([D27](decisions.md)). A missing prerequisite fails the run. The path must be inside the
repository. Release is selected by configuration name; the DebuggableAttribute Debug check is not
verified for MSVC output, so exact IL matching is what rules out a Debug-shaped candidate.

The production `src/Quire.Engine.Utl` `.csproj` builds the mixed-mode DLL in Release itself, so the
plain `--project Quire.Engine.Utl` command (and `lane_merge.py`) checks that candidate. It must build
its `.vcxproj` with the MSBuild under `$(QuireMsvcInstallDir)` and fail when that property is empty.

MethodAudit reads the mixed image's metadata and IL bodies with the same exactness rules. For a
mixed-mode Quire assembly it pairs what the C++/CLI compiler emits as follows:

- C++ types the compiler emits under their C++ names (`_RTL_CRITICAL_SECTION`, `std.exception`,
  `std.basic_string<…>`, `<CrtImplementationDetails>.*`) cannot carry `[MirrorOf]`. Such a type is
  the same-named type of a Mathcad assembly the Quire assembly already binds, when the type map lists
  that original as `c++ artefact` or not at all (template instances and compiler-generated types,
  which the map leaves out), and its kind and native size match. A type the map mirrors still needs
  its reviewed `[MirrorOf]`; a type with no such original has no counterpart and fails.
- global `<Module>` functions pair with the `<Module>` of the one mixed-mode Mathcad assembly the
  Quire assembly binds (`utl-mgd`), by signature with those types mapped, and their IL is compared
  like any other method's. Unpaired ones have no counterpart and fail; their row ids are the
  signature, with custom modifiers added only where overloads share one.
- unpaired MSVC support members are reported as `toolset_support` and do not fail ([D19](decisions.md)):
  globals named `std.*`, `__std_*`, `_CRT*`, `__security_*`, `___Cxx*`, `__eh*`, `__Exception*`,
  `_atexit_*`, or exactly `_onexit`, `_getFiberPtrId`, `PtrToStringChars`, `new`, `delete`, `delete[]`,
  and types under `std.`, `<CrtImplementationDetails>` or `vc.cppcli.`. The allowance needs
  MethodAudit's `original_name_taken: false`: when the bound Mathcad assembly has a member of the
  same owner, name and arity, the row is a pairing miss and fails. Other unpaired members, including
  instantiations of Mathcad's own templates, fail; so does a member that was exact or that lost its
  counterpart.
- methods whose RVA holds native code have no IL. Against a native Mathcad counterpart with a matching
  declaration they are reported as `native_pairs`, and the gate compares their machine code with the
  counterpart's under `native_linked.py`'s rules ([D30](decisions.md)): an import thunk must import the
  same name, and any other body must pair instruction by instruction, with each address checked by what
  it refers to. The build writes a linker map (`_LINK_=/MAP`) to name the data those bodies refer to.
  A new or changed body, and one that matched before, must match (`native body differs: …`); an
  unchanged body that never matched stays out, as for IL. `native_exact` counts the matching pairs.
  Other native bodies are `unsupported` and fail. For an unpaired global whose name Mathcad has, the
  reason says whether its body equals that member's, which tells a missing pairing from a wrong body.
- removing a C# stand-in with no Mathcad counterpart (such as `_tildeSafeMutex`) passes once the
  project is mixed-mode.
- the D10 `engine_native` exemption applies only to IL-only Quire assemblies; a mixed candidate
  can emit those bodies, so it must match them.

Quire-authored types under `std` or `vc::cppcli` also receive the toolset allowance; that is an
accepted risk.

Names the compiler derives from the source path (`?A0x<hash>` anonymous namespaces, such as
`vc.cppcli.attributes.?A0x….CppInlineNamespaceAttribute` and `__clr_placement_new_t`) differ between
checkouts and never match Mathcad's. Members the original has and the candidate lacks are not
reported; only the candidate's rows are checked.

## Inspect a mismatch

```powershell
python tools/validation/il_diff.py Quire.Mcd.Dim::Div --project Quire.Mpl
python tools/reference/reference.py Mcd.Dim --il
```

`il_diff.py` builds Release production assemblies and prints the first differing instructions.
It is a diagnostic; use `release_il.py` for acceptance. The reference command reads the original
installed Mathcad artifact and caches its IL locally.

MethodAudit defaults to the strict Release comparison and rejects assemblies marked with
disabled optimization. It preserves opcode forms and local slots, resolves token operands
through the existing original-name mappings, and compares branch destinations, locals and
exception regions. A structural fingerprint alone cannot pass. Raw DLL/token bytes differ
because Quire has its own assembly identities and metadata layout. Framework assembly identity
is normalized through framework type names. Unresolved compiler-generated members fail when
changed; the workflow does not claim they have been compared.

Strict operands and locals keep what C# and C++/CLI can make differ: custom modifiers
(`modopt(IsLong)`, `modopt(IsConst)`, `modreq(IsVolatile)`, `modreq(InAttribute)`), `pinned` locals,
array shapes, signature headers (`instance`, `explicit`, unmanaged calling convention, `vararg`) and
full function-pointer signatures. Non-framework types render with their mapped assembly, so two
same-named types from different assemblies do not match; a module's own `<…>` types render as
`[<self>]`. A P/Invoke additionally compares each parameter's and the return value's attributes
(`In`/`Out`/`Optional`) and `[MarshalAs]` descriptor. RVA data typed by a modifier-qualified native
type (vtables, `ThrowInfo`) holds layout-dependent addresses and is not hashed.

Generated nested types inherit the reviewed enclosing type's mapping only when the exact
nested name exists as a compiler-generated type in the same original artifact. Unmapped
or differently numbered helpers still fail; no generated body is exempted.
A `<PrivateImplementationDetails>` container pairs with the container of the one Mathcad assembly, among
those the project's own types bind, that has one; otherwise it is unbound. It never pairs with an assembly
only another audited project binds.
Generated ordinals depend on member declaration order, including field declarations;
align source order when the compiler emits different numeric suffixes. Every member counts,
accessors and nested types included, across partial files in compile order (`Generated/`
first), so generated stubs precede hand-written members. Placeholder stubs declared in
the hand-written file keep Mathcad's order while members are unfinished.
When a hand-written placeholder needs a non-throwing body, keep `[MirrorStub]` so the IL gate
reports it as unfinished and add `[MirrorBlocked("reason")]` so MirrorGen preserves the declaration
instead of generating a duplicate. Remove both attributes when the member is implemented.

A body that is only a `MirrorStub` throw before and after is unchanged even when the
source file it records moved; it stays unfinished and is checked once implemented. A new
generated stub (regeneration mapped another member) is unfinished too when its declaration
matches its Mathcad counterpart; one without a counterpart still fails.

A body that never matched may be replaced by a generated stub of the same Mathcad member (declaration matching, paired):
the member is unfinished either way, and the change removes Quire-only logic. A body that was exact keeps its obligation,
and a non-exact body still cannot become another non-exact body.

Explicit implementation names come from their MethodImpl interface identities. Inventory
IDs/signatures use that canonical identity, while `declared_signature` retains the compiled
spelling. Changing `global::` or namespace qualification therefore does not remove a method.
Selectors accept both canonical and declared signatures.
Field `ldtoken` operands include their field type and available RVA data hash in strict IL.
A string literal starting with a pack URI that names the assembly holding it
(`/Ptc.Calculation.Core;component/…` in Mathcad, `/Quire.Calculation.Core;component/…` in Quire)
compares with that name as `<self>`; the rest must match ([D21](decisions.md)).

## Merge

```powershell
# In the clean agent branch worktree:
python C:/Projects/Quire/tools/validation/lane_merge.py mirror/<lane>-<unit>

# Check only, from a clean main checkout:
python tools/validation/merge_gate.py mirror/<lane>-<unit>
```

The lane wrapper rebases onto a fresh `origin/main` and validates the committed candidate in a
temporary clone **outside** the merge lock, so lanes validate in parallel. It then takes the lock,
fetches and fast-forwards `main`, and ends the round one of four ways, recorded under `landing.path`
in that round's receipt with the round number and the seconds spent waiting for and holding the lock:

- `validated`: `main` has not moved; the validated tip lands.
- `rebased-unaffected`: `main` moved, the rebase is clean, the rebased branch affects no more
  projects than were validated, and the new `main` commits touch none of the candidate's inputs
  (compared projects and their forward reference closure, `src/` files outside project folders,
  root files other than `*.md`, the type map, the registry of generated assemblies, MethodAudit,
  MirrorGen, `tools/validation/`, and for
  native projects their folders, `docs/mirror/native/` and the assembly map). It lands without building.
- `retry`: anything else releases the lock and starts another round against the new `origin/main`,
  so a revalidation does not hold the lock while other lanes wait to land.
- `revalidated`: in the last of three rounds, anything else is validated again under the lock, so
  a lane still lands while `main` keeps moving.

A branch that changes `tools/validation/` must also pass that folder's unit tests
(`python -m unittest discover`, run in the branch's worktree before a tree whose rules were not tested yet
is validated): the gate compares IL, so only those tests judge a change to its own rules.

A rebase conflict is aborted and its files listed. There are no stored validation refs, baseline
commits, protected-list approvals or two-stage validation records. Changes without production
inputs skip compilation. Each round's receipt is `.mirror-cache/gate-il-<id>/gate.json`; the console names the landing one.

A `gate-il-<id>` folder also holds that run's inventories and build log, so it is disposable. The record
of a round that landed is therefore copied to `.mirror-cache/receipts/gate-il-<id>.json` in the main
checkout (with `landed_at`), and so is the revalidation run of a `revalidated` landing and a
`merge_gate.py --apply` landing. Nothing in the repository deletes `receipts/`. To free space, use the
repository's cleanup and nothing else:

```powershell
python tools/validation/cache_prune.py            # lists what it would do
python tools/validation/cache_prune.py --apply    # --hours N: age limit for run folders, default 24
```

It first copies the receipt of every landed `gate-il-*` folder that is not yet in `receipts/`, whatever
its age, then removes `gate-il-*`, `release-il-*` and `native-gate-*` folders whose newest file is older
than the limit, and the temporary trees a killed gate left in the system temp directory
(`quire-il-gate-*`, `quire-release-il-*`) once older than 12 hours. It never touches `receipts/`,
`inventory-cache/`, `gate-work/` or the reference caches. Do not delete `gate-il-*` folders by hand or
from a session script: that is how landing receipts were lost.

Native projects (`src/<P>/` with `<P>.vcxproj` and no `<P>.csproj`) the branch affects are checked by
`native_gate.py` after the IL check; both must pass. A change to `docs/mirror/native/internal-targets.json`,
the assembly map, `native_bytes.py`, `native_linked.py` or `native_gate.py` selects every native project. Native work no
longer lands unchecked.

Pass the same `--project`, `--type` or `--method` selectors to `lane_merge.py` when needed.
Keep the candidate fixed during validation. Never force-push `main`.

## Regenerate the Mirror trees

`python tools/validation/mirror_regenerate.py` brings the generated trees to the current writer's output: it stamps
the `[MirrorStub]` marker on committed Generated fields that lack it (once, for trees written before the writer marked
fields), builds the production projects in Release, runs `MirrorGen emit`, and repeats build and emit until an emit
writes nothing new. The product `src/*/Generated/` trees change only through this script, run by the maintainer.
Build `tools/Quire.Tools.MirrorGen` in Release first. `MirrorGen names` allows hand-written field claims and CS0542 method
claims, rejects other hand-written uses, and checks that each generated `[MirrorName]` matches the claim emit makes.
MethodAudit validates hand-written field claims by their binding, name shape, and field type. Names reads the same Release
builds as emit, so run it after a build.

`[MirrorName("a")]` may also name a renamed method. Generated claims come from MirrorGen's member-name collision
resolution. A hand-written method may carry a claim only for the C# CS0542 case: the Mathcad name equals the declaring
type's simple name, and the C# method name is that name plus one or more underscores. For example, when implementing
the method `a` on class `a`, write `[Quire.Mirror.MirrorName("a")]` on the hand-written method `a_`; the generated stub
and its claim either stay together, or both leave the `.g.cs` when the hand-written implementation replaces it.

## Entry points

`release_il.py` checks the batch, `il_diff.py` inspects a mismatch, and `lane_merge.py` lands
it through `il_merge.py`. For native projects, `native_gate.py --base main --project <P>` is the batch
check and `native_bytes.py` the per-function harness. `native_bytes.py` is strict by default:
unverified call/address targets fail unless `--allow-unverified` is given (`--strict` is accepted and
does nothing). Export, import-slot and import-thunk targets include the relocation's addend; data
exports are byte-compared; manifest names match regardless of the `?A0x<hash>` anonymous-namespace
tag, which depends on the checkout path.

For `/GL` projects (D30), `native_linked.py --score` adds each failing export's similarity to the original (0–1),
and `native_permute.py` searches source shapes for a near miss, in the manner of decomp-permuter:

```
python tools/validation/native_permute.py --project Quire.Native.EfistatsciImpl --source mutils_mat.cpp \
    --function matdbl_sum --inline validate --symbol matdbl_sum --minutes 20
```

Write the export first, in the shape you would land, so the project builds. `--function` names the bodies to rewrite
(`name` or `file:name`, repeatable). `--symbol` names the exports to match. `--inline` expands calls to a shared
helper inside those bodies, so the search can vary a private copy without breaking the helper's other users. An
attempt that breaks an export that already matched is never kept. On a match, the change is reduced to what the match
needs, then checked strictly against every export. The tool writes `match.patch` (apply it with `git apply` from the
repository root, then run `native_gate.py` as usual) and `report.txt` under `.mirror-cache/permute/`. The working
tree is never written.

Each worker builds once with MSBuild. After that it recompiles only the changed sources, with the `cl` and `link`
commands MSBuild logged. The direct build must produce the same code as MSBuild, or the search falls back to MSBuild.
The verdict comes from a full MSBuild rebuild, as `native_gate.py` builds. A progress line prints every minute.

The search stops at the first match, after `--minutes`, or after `--patience` attempts (default 500) without
improvement. A search that stops without any improvement points to a structural difference, such as a loop shape or a
helper boundary. Read the improvement diffs and `native_linked.py --score` to see where the difference remains, then
write the shape by hand. `--minutes 0` scores a hand-written shape without searching.

The old names `validate.py`, `quick_check.py` and `merge_gate.py`
are small compatibility aliases for these Release IL commands. They contain no runtime pipeline.

The retired validators, mutation tools, acceptance lists and baselines have been removed.
Previous versions are recoverable from Git history. Product regression/differential tests
remain optional engineering tools and are not invoked by the five-step workflow.
