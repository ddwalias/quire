using Microsoft.VisualBasic.FileIO;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using Quire.Tools.MirrorGen;

// `members ASSEMBLY TYPE`: the identity of an original artifact and the token and signature of every method of a type
// and its nested types, which an evidence record cites (tools/reference/reference.py).
if (args is ["members", var assemblyPath, var typeName])
{
    var artifact = new Artifact(assemblyPath);
    Console.WriteLine($"# {artifact.Name} {artifact.Version}\n# SHA-256: {artifact.Hash}\n# MVID: {artifact.Mvid}");
    var members = artifact.Methods.Where(m => m.Owner == typeName || m.Owner.StartsWith(typeName + "+")).ToList();
    foreach (var m in members)
        Console.WriteLine($"0x{m.Token:x8}\t{m.Owner}\t{m.Key}\t{m.Access}{(m.BodyRva == 0 ? "\tno body" : "")}");
    // A type without methods (a struct, a field-only class, an interface that only inherits) is still a type.
    return members.Count > 0 || artifact.Model.Types.Any(t => t.FullName == typeName) ? 0 : 1;
}
var options = new Dictionary<string, List<string>>();
for (int i = 0; i < args.Length; i += 2)
{
    if (i + 1 >= args.Length || args[i] is not ("--repo" or "--assemblies" or "--install" or "--output" or "--project" or "--diff"))
        throw new ArgumentException("MethodAudit --repo DIR --assemblies RELEASE_DIR --install DIR (--output FILE | --diff KEY ...) [--project NAME ...]");
    if (!options.TryGetValue(args[i], out var list)) options[args[i]] = list = [];
    list.Add(args[i + 1]);
}
string One(string name) => options.TryGetValue(name, out var values) && values.Count == 1
    ? Path.GetFullPath(values[0]) : throw new ArgumentException($"Exactly one {name} is required");
// `--diff KEY`: instead of the inventory, print to stdout where each matching method's instructions first differ from
// Mathcad's (Structure.Diff); KEY is a type, `Type::Name` (every overload) or an inventory key `Type::signature`.
var diffs = options.GetValueOrDefault("--diff");
string repo = One("--repo"), assemblies = One("--assemblies"), install = One("--install");
string? output = diffs == null ? One("--output") : null;
int shown = 0;
var projects = options.GetValueOrDefault("--project") ?? Directory.GetFiles(Path.Combine(repo, "docs/mirror/manifest"), "*.txt")
    .Select(Path.GetFileNameWithoutExtension).OfType<string>().ToList();
var rows = new List<object>();
var errors = new List<string>();
// Quire type -> every (Mathcad type, Mathcad assembly) the type map binds it to: one Quire name stands for one type per
// Mathcad assembly when a source file is linked into each, or a native header compiled into several.
var reviewed = new Dictionary<string, List<string[]>>();
// (Mathcad assembly, Mathcad type) of every row the type map lists other than as a C++ artefact: those types are
// mirrored, or excluded for a reason a C++/CLI build cannot share (see the same-name binding below).
var listed = new HashSet<(string Assembly, string Type)>();
var cppArtifacts = new HashSet<(string Assembly, string Type)>();
var mathcadAssemblies = new HashSet<string>();  // lower-case, every assembly the type map lists
using (var csv = new TextFieldParser(Path.Combine(repo, "docs/mirror/type-map.csv")))
{
    csv.SetDelimiters(",");
    csv.HasFieldsEnclosedInQuotes = true;
    csv.ReadFields();
    while (!csv.EndOfData)
    {
        var fields = csv.ReadFields()!;
        if (fields[5] is "missing" or "exists" or "exists-elsewhere" or "shared source (linked into each assembly)"
            or "duplicate (shared native header)")
        {
            if (!reviewed.TryGetValue(fields[4], out var bound)) reviewed[fields[4]] = bound = [];
            bound.Add([fields[1], Path.GetFileNameWithoutExtension(fields[0])]);
        }
        if (fields[5] != "c++ artefact") listed.Add((Path.GetFileNameWithoutExtension(fields[0]).ToLowerInvariant(), fields[1]));
        if (fields[5] is "c++ artefact" or "duplicate (shared native header)")
            cppArtifacts.Add((Path.GetFileNameWithoutExtension(fields[0]).ToLowerInvariant(), fields[1]));
        mathcadAssemblies.Add(Path.GetFileNameWithoutExtension(fields[0]).ToLowerInvariant());
    }
}
// Windows names assemblies case-insensitively; the type map records install file names, not assembly names.
bool Reviewed(string quireType, string[] binding) => binding.Length >= 2 && reviewed.TryGetValue(quireType, out var bound)
    && bound.Any(b => b[0] == binding[0] && string.Equals(b[1], binding[1], StringComparison.OrdinalIgnoreCase));
string InstallFile(string assembly)
{
    var found = Directory.EnumerateFiles(install, "*.dll")
        .Where(f => string.Equals(Path.GetFileNameWithoutExtension(f), assembly, StringComparison.OrdinalIgnoreCase)).ToList();
    return found.Count == 1 ? found[0]
        : throw new FileNotFoundException($"{(found.Count == 0 ? "no" : "several")} {assembly}.dll in {install}");
}
var originals = new Dictionary<string, Artifact>(StringComparer.OrdinalIgnoreCase);
var quire = new List<Artifact>();
foreach (string project in projects.Distinct())
{
    try
    {
        var artifact = new Artifact(Path.Combine(assemblies, project + ".dll"));
        if (artifact.OptimizationsDisabled)
            throw new InvalidDataException("Debug assemblies are not accepted; rebuild with -c Release");
        quire.Add(artifact);
    }
    catch (Exception e) { errors.Add($"{project}: cannot inspect required assembly: {e.Message}"); }
}
// Each Quire copy of a name bound in several Mathcad assemblies claims its own binding. Two copies claiming one would
// both pair with that original and leave another unchecked.
var claims = new Dictionary<(string Name, string Type, string Assembly), (string Assembly, List<string> Projects)>();
foreach (var artifact in quire)
    foreach (var t in artifact.Model.Types.Where(t => t.MirrorOf != null))
    {
        var binding = t.MirrorOf!.Split(',').Select(s => s.Trim()).ToArray();
        if (!Reviewed(t.FullName, binding))
        {
            errors.Add($"{t.FullName}: MirrorOf does not match the reviewed type-map binding");
            continue;
        }
        string assembly = binding[1];
        if (reviewed[t.FullName].Count > 1)
        {
            var key = (t.FullName, binding[0], assembly.ToLowerInvariant());
            if (!claims.TryGetValue(key, out var claim)) claims[key] = claim = (assembly, []);
            claim.Projects.Add(artifact.Name);
        }
        if (originals.ContainsKey(assembly)) continue;
        try { originals[assembly] = new Artifact(InstallFile(assembly)); }
        catch (Exception e) { errors.Add($"{assembly}: original unavailable: {e.Message}"); }
    }
foreach (var ((name, type, _), (assembly, claimants)) in claims.Where(c => c.Value.Projects.Count > 1))
    errors.Add($"{name}: {string.Join(", ", claimants)} all claim the binding {type}, {assembly}; each copy binds its own");
// A reviewed binding no copy claims is not an error: Quire keeps one copy of a type a native header duplicates into
// several Mathcad assemblies (one [MirrorOf]), so the other assemblies' bindings stay unclaimed.
// Bindings by declaring Quire assembly and type: the same name may be bound differently in each project.
var typeNames = new Dictionary<(string Assembly, string Name), string[]>();
foreach (var artifact in quire)
    foreach (var t in artifact.Model.Types.Where(t => t.MirrorOf != null))
        typeNames.TryAdd((artifact.Name, t.FullName), t.MirrorOf!.Split(',').Select(s => s.Trim()).ToArray());
// Generated assemblies have no source [MirrorOf]. Their reviewed project-to-install binding is opt-in and
// isolated in docs/mirror/generated-assemblies.json; within it, type identity is the full metadata name. No file is an
// empty registry; a malformed one still fails the run.
string registry = Path.Combine(repo, "docs/mirror/generated-assemblies.json");
Dictionary<string, GeneratedAssemblyBinding> generatedBindings = !File.Exists(registry) ? [] : JsonSerializer.Deserialize<Dictionary<string, GeneratedAssemblyBinding>>(
    File.ReadAllText(registry), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
foreach (var artifact in quire.Where(a => generatedBindings.ContainsKey(a.Name)
    && a.Model.Types.Any(t => t.FullName.StartsWith("Mathcad.", StringComparison.Ordinal))))
{
    var generatedBinding = generatedBindings[artifact.Name];
    string assembly = generatedBinding.Assembly;
    if (!originals.TryGetValue(assembly, out var original))
    {
        try { originals[assembly] = original = new Artifact(InstallFile(assembly)); }
        catch (Exception e) { errors.Add($"{artifact.Name}: generated binding {assembly} unavailable: {e.Message}"); continue; }
    }
    var candidateTypes = artifact.Model.Types.Select(t => t.FullName).ToHashSet(StringComparer.Ordinal);
    var originalTypes = original.Model.Types.Select(t => t.FullName).ToHashSet(StringComparer.Ordinal);
    foreach (var name in candidateTypes.Except(originalTypes)) errors.Add($"{artifact.Name}: unpaired generated type {name}");
    var allowedMissing = generatedBinding.AllowedMissingTypes.ToHashSet(StringComparer.Ordinal);
    foreach (var name in allowedMissing.Except(originalTypes)) errors.Add($"{artifact.Name}: allowed missing type is absent from original: {name}");
    foreach (var name in originalTypes.Except(candidateTypes).Except(allowedMissing)) errors.Add($"{artifact.Name}: missing generated type {name}");
    foreach (var name in candidateTypes.Intersect(originalTypes))
        typeNames[(artifact.Name, name)] = [name, assembly];
}
// A COM interface the compiler embedded from an interop assembly (NoPIA, D22: [TypeIdentifier]) has no source to carry
// [MirrorOf]. It binds to the original's embedded copy: the type of the same name in a Mathcad assembly the project mirrors,
// or, for an interop type the Quire project names differently (MathcadAutomationPrivate.* lives in Quire.AutomationPrivate),
// the type map's binding of that Quire name in such an assembly. Only the project's own assemblies are searched, so its rows
// do not depend on what else is audited.
foreach (var artifact in quire)
{
    var mirrored = typeNames.Where(t => t.Key.Assembly == artifact.Name).Select(t => t.Value[1])
        .Distinct(StringComparer.OrdinalIgnoreCase).Where(originals.ContainsKey).ToList();
    foreach (var type in artifact.Model.Types.Where(t => t.IsEmbeddedInterop && t.MirrorOf == null))
    {
        var found = mirrored.SelectMany(assembly => reviewed.GetValueOrDefault(type.FullName, [])
                .Where(b => string.Equals(b[1], assembly, StringComparison.OrdinalIgnoreCase)).Select(b => b[0])
                .Append(type.FullName).Distinct().Select(name => (Assembly: originals[assembly], Name: name)))
            .Where(o => o.Assembly.Model.Types.Any(t => t.FullName == o.Name && t.IsEmbeddedInterop)).ToList();
        if (found.Count == 1) typeNames[(artifact.Name, type.FullName)] = [found[0].Name, found[0].Assembly.Name];
    }
}
// A C++/CLI build emits the C++ types it uses (Windows SDK records, STL, CRT and template instances) under their C++
// names, where no [MirrorOf] can be written. In a mixed-mode Quire assembly such a type is the type of the same name, kind
// and native size in a Mathcad assembly the Quire assembly binds, when the type map lists that original as a C++ artefact
// or not at all (template instances and compiler-generated types, which it leaves out). A type the map mirrors or excludes
// otherwise still needs its reviewed [MirrorOf]; a type without such an original stays unbound and has no counterpart.
// Only an audited assembly's C++ types bind so: the gate keys a project's cached rows by which mixed-mode references it
// audited with it.
foreach (var artifact in quire.Where(a => !a.IlOnly))
{
    var bound = typeNames.Where(t => t.Key.Assembly == artifact.Name).Select(t => t.Value[1].ToLowerInvariant()).ToHashSet();
    foreach (var type in artifact.Model.Types.Where(t => t.MirrorOf == null))
    {
        if (reviewed.ContainsKey(type.FullName)) continue;
        var same = originals.Values.Where(o => bound.Contains(o.Name.ToLowerInvariant()) && !listed.Contains((o.Name.ToLowerInvariant(), type.FullName))
            && o.Model.Types.Any(t => t.FullName == type.FullName && t.Kind == type.Kind && t.NativeSize == type.NativeSize)).ToList();
        if (same.Count == 1) typeNames[(artifact.Name, type.FullName)] = [type.FullName, same[0].Name];
    }
}
// Synthesized types cannot carry a source MirrorOf. Inherit an exact nested name where possible; obfuscated names pair
// through the already-paired source method that constructs or targets each helper.
string[]? GeneratedBinding(Artifact artifact, TypeModel type)
{
    if (typeNames.TryGetValue((artifact.Name, type.FullName), out var own)) return own;
    // Roslyn emits this assembly-level container without a source type to inherit from. It binds by its
    // compiler-generated metadata identity, like a nested generated helper, to the one Mathcad assembly among those its
    // own types bind that has the container; otherwise it stays unbound. Only its own: another audited project's
    // original would make a project's rows depend on what else is audited with it (the gate caches them per project).
    if (type.CompilerGenerated && type.DeclaringType == null && type.FullName == "<PrivateImplementationDetails>")
    {
        var mirrored = typeNames.Where(t => t.Key.Assembly == artifact.Name).Select(t => t.Value[1])
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var candidates = originals.Values.Where(original => mirrored.Contains(original.Name)
            && original.Model.Types.Any(t => t.FullName == type.FullName && t.CompilerGenerated)).ToList();
        if (candidates.Count == 1)
            return typeNames[(artifact.Name, type.FullName)] = [type.FullName, candidates[0].Name];
    }
    if (!type.CompilerGenerated || type.DeclaringType is not { } parentName) return null;
    var parent = artifact.Model.Types.SingleOrDefault(t => t.FullName == parentName);
    if (parent == null || GeneratedBinding(artifact, parent) is not { } binding
        || !originals.TryGetValue(binding[1], out var original)) return null;
    string nested = binding[0] + type.FullName[parentName.Length..];
    var sameName = original.Model.Types.SingleOrDefault(t => t.FullName == nested && t.CompilerGenerated);
    if (sameName != null) return typeNames[(artifact.Name, type.FullName)] = [nested, binding[1]];
    // A different nested name is bound only by the already-paired creator method below. Shape alone could select an
    // unrelated helper or guess where Mathcad and Quire both have several compiler-generated types.
    return null;
}
static bool CompilerNested(TypeModel type) => type.Name.StartsWith('<') || type.Name.StartsWith("<>c", StringComparison.Ordinal);
string CompilerNestedShape(TypeModel type, Func<TypeSig, TypeSig> map) =>
    $"{type.Kind}|{Canonical.Write(type.BaseType is null ? new NamedSig("", "") : Corlib(map(type.BaseType)))}|"
    + string.Join(";", type.Interfaces.Select(i => Canonical.Write(Corlib(map(i)))).Order(StringComparer.Ordinal)) + "|"
    + string.Join(";", type.Fields.Select(f => Canonical.Write(Corlib(map(f.Type))))) + "|"
    + type.Methods.Count;
// MSVC embeds the managed argument's C++ name in the native gcroot TypeDef and its module methods.
// Bind only an emitted global gcroot with a reviewed local argument and a matching original layout.
var gcrootTypes = new Dictionary<(string Assembly, string Name), string>();
const string gcrootPrefix = "gcroot<", gcrootSuffix = " ^>";
foreach (var artifact in quire.Where(a => !a.IlOnly))
    foreach (var type in artifact.Model.Types)
    {
        var name = type.FullName;
        if (type.NativeSize is null || !name.StartsWith(gcrootPrefix, StringComparison.Ordinal)
            || !name.EndsWith(gcrootSuffix, StringComparison.Ordinal)) continue;
        var argument = name[gcrootPrefix.Length..^gcrootSuffix.Length].Replace("::", ".");
        if (!typeNames.TryGetValue((artifact.Name, argument), out var binding)
            || !reviewed.ContainsKey(argument) || !originals.TryGetValue(binding[1], out var original)) continue;
        var mapped = gcrootPrefix + binding[0].Replace(".", "::") + gcrootSuffix;
        if (mapped == name || !original.Model.Types.Any(t => t.FullName == mapped && t.Kind == type.Kind
                && t.NativeSize == type.NativeSize)) continue;
        if (typeNames.TryAdd((artifact.Name, name), [mapped, binding[1]]))
            gcrootTypes.Add((artifact.Name, name), mapped);
    }
var referenced = new Dictionary<string, AssemblyModel?>();
var assemblyNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
// A type of a project not audited here (one a signature or a call names) maps through the reviewed type map, as its
// own [MirrorOf] would; the audited projects' bindings were checked against it above. Where the type map binds the
// name in several assemblies, the [MirrorOf] of the Quire assembly declaring it decides, if it is a reviewed binding.
// The assembly is named as its metadata names it, which the type map's file name may not match in case.
// Memoized: Map asks for every named type of every signature and body, and nothing Bind reads changes after the
// GeneratedBinding pass above (typeNames, reviewed, cppArtifacts, originals are only written before it).
var bindings = new Dictionary<(string Assembly, string Name), string[]?>();
string[]? Binding(string assembly, string name) =>
    bindings.TryGetValue((assembly, name), out var known) ? known : bindings[(assembly, name)] = Bind(assembly, name);
string[]? Bind(string assembly, string name)
{
    // An audited assembly's [MirrorOf] names the Mathcad assembly as written; it is named canonically, as an unaudited
    // one's binding is below, so the name does not depend on what else is audited.
    if (typeNames.TryGetValue((assembly, name), out var own)) return [own[0], CanonicalAssembly(own[1])];
    // A referenced TlbImp-generated project has no [MirrorOf] attributes. Bind its actual types by the
    // registered original and metadata name even when that project is not part of this audit.
    if (generatedBindings.TryGetValue(assembly, out var generated))
        return ReferencedGeneratedBinding(assembly, name, generated);
    if (!reviewed.TryGetValue(name, out var bound))
    {
        // A local or call-site signature may name a native type directly even when the Quire map records
        // it under a project-specific name (for example EHExceptionRecord in Mcdepman's C++/CLI body).
        var projectAssemblies = typeNames.Where(t => t.Key.Assembly.Equals(assembly, StringComparison.OrdinalIgnoreCase))
            .Select(t => t.Value[1]).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var candidates = reviewed.Values.SelectMany(v => v).Where(b => b[0] == name
            && projectAssemblies.Contains(b[1]) && originals.TryGetValue(b[1], out var original)
            && original.Model.Types.Any(t => t.FullName == name))
            .DistinctBy(b => (b[0], b[1]))
            .ToList();
        return candidates.Count == 1 ? [name, CanonicalAssembly(candidates[0][1])] : null;
    }
    // References can name a facade/consumer assembly even when the defining Quire type lives in another project.
    // Prefer the defining project's reviewed binding so the consumer's reference identity cannot change the verdict.
    var definitions = typeNames.Where(t => t.Key.Name == name).Select(t => t.Value).DistinctBy(t => (t[0], t[1])).ToList();
    if (definitions.Count == 1) return [definitions[0][0], CanonicalAssembly(definitions[0][1])];
    string[]? binding = bound.Count == 1 ? bound[0] : null;
    if (binding == null && bound.Any(b => cppArtifacts.Contains((b[1].ToLowerInvariant(), b[0]))))
    {
        // A reviewed C++ artefact may be shared by several Mathcad assemblies. Bind the reference to
        // the same-named original in the Mathcad assembly this Quire project itself mirrors.
        var projectAssemblies = typeNames.Where(t => t.Key.Assembly.Equals(assembly, StringComparison.OrdinalIgnoreCase))
            .Select(t => t.Value[1]).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var candidates = bound.Where(b => projectAssemblies.Contains(b[1])
            && originals.TryGetValue(b[1], out var original) && original.Model.Types.Any(t => t.FullName == b[0]))
            .ToList();
        if (candidates.Count == 1) binding = candidates[0];
    }
    if (binding == null)
    {
        if (!referenced.TryGetValue(assembly, out var model))
        {
            string path = Path.Combine(assemblies, assembly + ".dll");
            referenced[assembly] = model = File.Exists(path) ? MetadataLoader.Load(path) : null;
        }
        binding = model?.Types.FirstOrDefault(t => t.FullName == name)?.MirrorOf?.Split(',').Select(s => s.Trim()).ToArray();
        if (binding == null || !Reviewed(name, binding)) return null;
    }
    return [binding[0], CanonicalAssembly(binding[1])];
}
string[]? ReferencedGeneratedBinding(string assembly, string name, GeneratedAssemblyBinding generated)
{
    if (!referenced.TryGetValue(assembly, out var model))
    {
        string path = Path.Combine(assemblies, assembly + ".dll");
        referenced[assembly] = model = File.Exists(path) ? MetadataLoader.Load(path) : null;
    }
    if (model?.Types.Any(t => t.FullName == name) != true) return null;
    if (!originals.TryGetValue(generated.Assembly, out var original))
    {
        try { originals[generated.Assembly] = original = new Artifact(InstallFile(generated.Assembly)); }
        catch (Exception e) when (e is IOException or BadImageFormatException) { return null; }
    }
    return original.Model.Types.Any(t => t.FullName == name) ? [name, CanonicalAssembly(generated.Assembly)] : null;
}
string CanonicalAssembly(string assembly)
{
    if (!assemblyNames.TryGetValue(assembly, out var canonical))
    {
        try { canonical = originals.TryGetValue(assembly, out var loaded) ? loaded.Name : MetadataLoader.Load(InstallFile(assembly))?.Name ?? assembly; }
        catch (Exception e) when (e is IOException or BadImageFormatException) { canonical = assembly; }
        assemblyNames[assembly] = canonical;
    }
    return canonical;
}
var owned = new Dictionary<Artifact, ILookup<string, RawMethod>>();
ILookup<string, RawMethod> Owned(Artifact a) => owned.TryGetValue(a, out var byOwner) ? byOwner : owned[a] = a.Methods.ToLookup(m => m.Owner);
TypeSig Map(TypeSig sig) => sig switch
{
    NamedSig n => Binding(n.Assembly, n.Name) is { } b ? n with { Name = b[0], Assembly = b[1], Args = [.. n.Args.Select(Map)] }
        : n with { Args = [.. n.Args.Select(Map)] },
    ArraySig a => a with { Element = Map(a.Element) },
    ByRefSig b => b with { Element = Map(b.Element) },
    PointerSig p => p with { Element = Map(p.Element) },
    _ => sig
};
string Key(MethodModel m, bool map) => Signatures.Method(m.Name, m.GenericParams.Length, m.Params.Select(p => map ? Map(p.Type) : p.Type), map ? Map(m.Return) : m.Return, m.Static);
string ComparisonKey(MethodModel m, bool map, TypeModel type, Func<TypeSig, TypeSig>? normalize = null) => Signatures.Method(Canonical.MethodName(m, map ? Map : null, type),
    m.GenericParams.Length, m.Params.Select(p => normalize?.Invoke(map ? Map(p.Type) : p.Type) ?? (map ? Map(p.Type) : p.Type)),
    normalize?.Invoke(map ? Map(m.Return) : m.Return) ?? (map ? Map(m.Return) : m.Return), m.Static);
// A .NET Framework original (the TlbImp interop assemblies) names BCL types in mscorlib, where the Quire build's
// reference assemblies name System.Runtime. Only that spelling is unified; a type .NET moved elsewhere still differs.
TypeSig Corlib(TypeSig sig) => sig switch
{
    NamedSig n => n with { Assembly = n.Assembly == "mscorlib" ? "System.Runtime" : n.Assembly, Args = [.. n.Args.Select(Corlib)] },
    ArraySig a => a with { Element = Corlib(a.Element) },
    ByRefSig b => b with { Element = Corlib(b.Element) },
    PointerSig p => p with { Element = Corlib(p.Element) },
    _ => sig
};
// A compiler helper is best identified by its creator: the same already-paired source method's IL names the Quire
// helper and its Mathcad counterpart. This handles several similarly shaped closures without guessing across a type.
foreach (var artifact in quire)
    foreach (var ownerBinding in typeNames.Where(t => t.Key.Assembly == artifact.Name).ToList())
    {
        if (!originals.TryGetValue(ownerBinding.Value[1], out var original)) continue;
        string ownerName = ownerBinding.Key.Name, originalOwner = ownerBinding.Value[0];
        foreach (var raw in Owned(artifact)[ownerName])
        {
            string key;
            try { key = artifact.ComparisonKey(raw, Map); }
            catch (BadImageFormatException) { continue; }
            var creators = Owned(original)[originalOwner].Where(m =>
            {
                try { return original.ComparisonKey(m, Corlib) == key; }
                catch (BadImageFormatException) { return false; }
            }).ToList();
            if (creators.Count == 0)
                creators = Owned(original)[originalOwner].Where(m => m.Name == raw.Name
                    && Signatures.Method("", raw.Signature.GenericParameterCount, raw.Signature.ParameterTypes.Select(Map), Map(raw.Signature.ReturnType), raw.Static)
                        == Signatures.Method("", m.Signature.GenericParameterCount, m.Signature.ParameterTypes.Select(Corlib), Corlib(m.Signature.ReturnType), m.Static)).ToList();
            if (creators.Count != 1) continue;
            var created = artifact.GeneratedTypesUsedBy(raw.Token);
            var originalsCreated = original.GeneratedTypesUsedBy(creators[0].Token);
            if (created.Count == 0 || created.Count != originalsCreated.Count) continue;
            for (int i = 0; i < created.Count; i++)
            {
                var mine = artifact.Model.Types.SingleOrDefault(t => t.FullName == created[i]);
                var theirs = original.Model.Types.SingleOrDefault(t => t.FullName == originalsCreated[i]);
                bool sameShape = mine is not null && theirs is not null
                    && CompilerNestedShape(mine, Map) == CompilerNestedShape(theirs, Corlib);
                bool uniqueCreatedPair = created.Count == 1 && originalsCreated.Count == 1;
                if (mine is null || theirs is null || mine.DeclaringType != ownerName || theirs.DeclaringType != originalOwner
                    || !CompilerNested(mine) || (!sameShape && !uniqueCreatedPair)) continue;
                typeNames[(artifact.Name, mine.FullName)] = [theirs.FullName, original.Name];
            }
        }
    }
foreach (var artifact in quire)
    foreach (var type in artifact.Model.Types.Where(t => t.CompilerGenerated))
        GeneratedBinding(artifact, type);
// Compiler anonymous types (<>f__AnonymousTypeN) carry no source MirrorOf and are named in the namespace of the code that
// uses them: Quire's in Quire's namespace, Mathcad's in Mathcad's. A Quire one binds to the anonymous type of an original
// the assembly mirrors that has the same shape: generic arity, and the same properties (name and mapped type) in the same
// order, which is also the order of its constructor. Among several of that shape, the original in the namespace the
// Quire namespace maps to (read from the assembly's other bindings), then the one of the same name. A type with no single
// match stays unbound and has no counterpart. Bindings read so far are rebuilt afterwards, as the types they named are
// now bound.
static bool IsAnonymousType(TypeModel t) => t.CompilerGenerated && t.DeclaringType == null && t.Name.StartsWith("<>f__AnonymousType", StringComparison.Ordinal);
string AnonymousShape(TypeModel t, Func<TypeSig, TypeSig> map) => $"{t.GenericParams.Length}|" + string.Join(";", t.Properties
    .Select(p => $"{p.Name}:{Canonical.Write(Corlib(map(p.Type)))}"));
foreach (var artifact in quire)
{
    var anonymous = artifact.Model.Types.Where(IsAnonymousType).ToList();
    if (anonymous.Count == 0) continue;
    var mirrored = typeNames.Where(t => t.Key.Assembly == artifact.Name).Select(t => t.Value[1]).ToHashSet(StringComparer.OrdinalIgnoreCase);
    var spaces = typeNames.Where(t => t.Key.Assembly == artifact.Name)
        .Select(t => (Quire: artifact.Model.Types.FirstOrDefault(q => q.FullName == t.Key.Name)?.Namespace, Mathcad: t.Value[0]))
        .Where(t => t.Quire != null)
        .Select(t => (t.Quire!, Mathcad: t.Mathcad[..Math.Max(0, t.Mathcad.LastIndexOf('.'))]))
        .Distinct().ToList();
    foreach (var type in anonymous)
    {
        if (typeNames.ContainsKey((artifact.Name, type.FullName))) continue;
        string shape = AnonymousShape(type, Map);
        var found = originals.Values.Where(o => mirrored.Contains(o.Name))
            .SelectMany(o => o.Model.Types.Where(t => IsAnonymousType(t) && AnonymousShape(t, Corlib) == shape).Select(t => (Original: o, Type: t)))
            .ToList();
        if (found.Count > 1)
        {
            var mapped = spaces.Where(s => s.Item1 == type.Namespace).Select(s => s.Mathcad).Distinct().ToList();
            var inSpace = mapped.Count == 1 ? found.Where(f => f.Type.Namespace == mapped[0]).ToList() : [];
            found = inSpace.Count > 0 ? inSpace : found;
        }
        if (found.Count > 1) found = [.. found.Where(f => f.Type.Name == type.Name)];
        if (found.Count == 1) typeNames[(artifact.Name, type.FullName)] = [found[0].Type.FullName, found[0].Original.Name];
    }
}
bindings.Clear();
// Renamed fields: the MirrorName provenance MirrorGen emitted on each Quire field (FieldProvenance). Each claim is checked
// against the owner (bound as the type map or the declaring assembly's [MirrorOf] says), the Mathcad field (static-ness,
// access and type), and the shape of a rename (the Quire name is the Mathcad name plus underscores). A Mathcad field two
// Quire fields claim fails both claims. Claims of assemblies outside the audited closure are not read.
var fieldRenames = new Dictionary<(string Assembly, string Type, string Field), string>();
// Compiler-generated nested types have no MirrorName source annotation. Their fields are emitted in metadata order;
// after the type pair has been established, map the corresponding fields by ordinal and mapped type.
foreach (var artifact in quire)
    foreach (var type in artifact.Model.Types.Where(t => t.CompilerGenerated && t.DeclaringType != null))
    {
        if (!typeNames.TryGetValue((artifact.Name, type.FullName), out var binding)
            || !originals.TryGetValue(binding[1], out var original)) continue;
        var counterpart = original.Model.Types.SingleOrDefault(t => t.FullName == binding[0]);
        if (counterpart == null || type.Fields.Count != counterpart.Fields.Count) continue;
        for (int i = 0; i < type.Fields.Count; i++)
        {
            var mine = type.Fields[i];
            var theirs = counterpart.Fields[i];
            if (Canonical.Write(Corlib(Map(mine.Type))) == Canonical.Write(Corlib(theirs.Type)))
                fieldRenames[(artifact.Name, type.FullName, mine.Name)] = theirs.Name;
        }
    }
var closure = new Dictionary<string, Artifact>(StringComparer.OrdinalIgnoreCase);
foreach (var a in quire) closure[a.Name] = a;
foreach (var name in quire.SelectMany(a => a.Metadata.AssemblyReferences.Select(h => a.Metadata.GetString(a.Metadata.GetAssemblyReference(h).Name))).ToList())
{
    if (closure.ContainsKey(name) || !File.Exists(Path.Combine(assemblies, name + ".dll"))) continue;
    try { closure[name] = new Artifact(Path.Combine(assemblies, name + ".dll")); }
    catch (Exception e) { errors.Add($"{name}: referenced assembly cannot be read for its rename provenance: {e.Message}"); }
}
var resolved = new List<(string Assembly, string Type, string Field, string MathcadField, string[] Binding, Artifact Owner, TypeModel Declaring, FieldModel Declared)>();
foreach (var artifact in closure.Values)
    foreach (var (type, field, mathcadField) in FieldProvenance.Read(artifact.Metadata))
    {
        var audited = quire.Contains(artifact);
        var declaring = artifact.Model.Types.SingleOrDefault(t => t.FullName == type);
        var quireField = declaring?.Fields.SingleOrDefault(f => f.Name == field);
        if (declaring is null || quireField is null) { errors.Add($"{artifact.Name}: MirrorName on no field {type}::{field}"); continue; }
        string[]? bound = audited
            ? (typeNames.TryGetValue((artifact.Name, type), out var known) ? known : null)
            : declaring.MirrorOf?.Split(',').Select(s => s.Trim()).ToArray();
        if (bound is null || bound.Length < 2 || !Reviewed(type, bound))
        { errors.Add($"{artifact.Name}: {type} is not a reviewed binding for {field}'s rename to {mathcadField}"); continue; }
        resolved.Add((artifact.Name, type, field, mathcadField, bound, artifact, declaring, quireField));
    }
var targets = resolved.GroupBy(r => (Assembly: r.Binding[1].ToLowerInvariant(), Type: r.Binding[0], Field: r.MathcadField))
    .Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
foreach (var r in resolved)
{
    string claim = $"{r.Assembly}|{r.Type}|{r.Field} -> {r.Binding[0]}::{r.MathcadField}";
    if (targets.Contains((r.Binding[1].ToLowerInvariant(), r.Binding[0], r.MathcadField)))
    { errors.Add($"field provenance: {r.Binding[0]}::{r.MathcadField} is claimed twice: {claim}"); continue; }
    if (!(r.Field.Length > r.MathcadField.Length && r.Field.StartsWith(r.MathcadField, StringComparison.Ordinal)
        && r.Field[r.MathcadField.Length..].All(c => c == '_')))
    { errors.Add($"field provenance: {r.Field} is not {r.MathcadField} plus underscores: {claim}"); continue; }
    if (!originals.TryGetValue(r.Binding[1], out var mathcadAssembly))
    {
        try { originals[r.Binding[1]] = mathcadAssembly = new Artifact(InstallFile(r.Binding[1])); }
        catch (Exception e) { errors.Add($"field provenance: {r.Binding[1]} unavailable for {claim}: {e.Message}"); continue; }
    }
    var original = mathcadAssembly.Model.Types.SingleOrDefault(t => t.FullName == r.Binding[0]);
    var target = original?.Fields.SingleOrDefault(f => f.Name == r.MathcadField);
    if (original is null || target is null) { errors.Add($"field provenance: no field {r.Binding[0]}::{r.MathcadField}: {claim}"); continue; }
    if (target.Static != r.Declared.Static || target.Access != r.Declared.Access
        || Canonical.Write(Corlib(Map(r.Declared.Type))) != Canonical.Write(Corlib(target.Type)))
    { errors.Add($"field provenance: {r.Type}::{r.Field} differs from {r.Binding[0]}::{r.MathcadField} in static, access or type: {claim}"); continue; }
    fieldRenames[(r.Assembly, r.Type, r.Field)] = r.MathcadField;
}
// Auto-event fields: a Quire event's compiler-generated backing field carries the event's name, Mathcad's is obfuscated.
// The Mathcad field is what the original event's add and remove accessors both operate on (read from their IL, no claim),
// the same field MirrorGen leaves out of the generated source (EventBacking). It maps only for a field-like event of the
// original (one field, both accessors in a compare-exchange loop) whose field has the Quire field's static-ness, access
// and type and that no other claim targets. Every other event (Mathcad's over a static RoutedEvent, say) is left
// unmapped without an inventory error: the member comparison decides, and a real mismatch shows as the event's
// accessors not being exact. A generated stub event takes part like any other, so members already written against its
// field compare.
var claimed = resolved.Select(r => (r.Binding[1].ToLowerInvariant(), r.Binding[0], r.MathcadField)).ToHashSet();
foreach (var artifact in closure.Values)
    foreach (var (type, eventName, field) in EventFields.AutoEvents(artifact.Metadata))
    {
        var declaring = artifact.Model.Types.SingleOrDefault(t => t.FullName == type);
        string[]? bound = quire.Contains(artifact)
            ? (typeNames.TryGetValue((artifact.Name, type), out var known) ? known : null)
            : declaring?.MirrorOf?.Split(',').Select(s => s.Trim()).ToArray();
        if (declaring is null || bound is null || bound.Length < 2 || !Reviewed(type, bound)) continue;
        if (!originals.TryGetValue(bound[1], out var mathcadAssembly))
        {
            try { originals[bound[1]] = mathcadAssembly = new Artifact(InstallFile(bound[1])); }
            catch (Exception) { continue; }  // the member audit reports an unavailable original
        }
        if (EventFields.AccessorFields(mathcadAssembly.Metadata, mathcadAssembly.Pe, bound[0], eventName) is not var (adder, remover, fieldLike)
            || !fieldLike || adder.Count != 1 || remover.Count != 1 || adder[0] != remover[0] || adder[0].StartsWith('?')) continue;
        string mathcadField = adder[0];
        var declared = declaring.Fields.SingleOrDefault(f => f.Name == field);
        var original = mathcadAssembly.Model.Types.SingleOrDefault(t => t.FullName == bound[0]);
        var target = original?.Fields.SingleOrDefault(f => f.Name == mathcadField);
        if (declared is null || target is null
            || target.Static != declared.Static || target.Access != declared.Access
            || Canonical.Write(Corlib(Map(declared.Type))) != Canonical.Write(Corlib(target.Type))
            || !claimed.Add((bound[1].ToLowerInvariant(), bound[0], mathcadField))) continue;
        fieldRenames[(artifact.Name, type, field)] = mathcadField;
    }
var originalKeys = new Dictionary<(Artifact Artifact, int Token), string>();
// An explicit interface implementation pairs with the original's method that implements the same interface member
// through MethodImpl, whatever that method is called: Mathcad's are obfuscated private methods (d, g, ...). Name pairing
// comes first; this is only for a Quire explicit implementation that no method of the original matches by name.
var implementationKeys = new Dictionary<(Artifact Artifact, int Token), string?>();
string? ImplementationKey(Artifact artifact, RawMethod raw)
{
    if (implementationKeys.TryGetValue((artifact, raw.Token), out var key)) return key;
    try { key = artifact.ImplementationKey(raw, Corlib); }
    catch (BadImageFormatException) { key = null; }
    return implementationKeys[(artifact, raw.Token)] = key;
}
string OriginalKey(Artifact artifact, RawMethod raw)
{
    if (originalKeys.TryGetValue((artifact, raw.Token), out var key)) return key;
    // An original whose metadata is ambiguous pairs with nothing, so only the Quire methods that would pair with it fail.
    try { key = artifact.ComparisonKey(raw, Corlib); }
    catch (BadImageFormatException) { key = $"<ambiguous 0x{raw.Token:x8}>"; }
    return originalKeys[(artifact, raw.Token)] = key;
}
// The global functions of a mixed-mode Quire assembly pair with those of the one mixed-mode Mathcad assembly its types
// bind: <Module> carries no [MirrorOf], and that original is its only C++/CLI counterpart. Null otherwise.
Artifact? ModuleOriginal(Artifact artifact)
{
    if (artifact.IlOnly) return null;
    var mixed = typeNames.Where(t => t.Key.Assembly == artifact.Name).Select(t => originals.GetValueOrDefault(t.Value[1]))
        .OfType<Artifact>().Where(o => !o.IlOnly).Distinct().ToList();
    return mixed.Count == 1 ? mixed[0] : null;
}
// Each artifact's methods by declaring type, in metadata order, so pairing does not scan every method per method.
// A mixed-mode original's globals by their key, its types unified as for type members (OriginalKey): mscorlib is
// System.Runtime.
var globalKeys = new Dictionary<Artifact, ILookup<string, RawMethod>>();
string GlobalName(Artifact artifact, RawMethod raw)
{
    string name = raw.Name;
    if (name.StartsWith(gcrootPrefix, StringComparison.Ordinal)
        && name.IndexOf(gcrootSuffix + ".", StringComparison.Ordinal) is var end && end >= 0)
    {
        end += gcrootSuffix.Length;
        if (gcrootTypes.TryGetValue((artifact.Name, name[..end]), out var mapped))
        {
            string suffix = name[end..];
            // A gcroot conversion operator also spells its return type in the decorated method name.
            // Change that spelling only if it is the same managed type as the verified template argument.
            if (raw.Signature.ReturnType is NamedSig result && result.Args.IsEmpty && result.Assembly == artifact.Name
                && result.Name.Replace(".", "::") == name[gcrootPrefix.Length..(end - gcrootSuffix.Length)]
                && typeNames.TryGetValue((artifact.Name, result.Name), out var binding))
            {
                static string Decorate(string type) => string.Join("@", type.Split('.').Reverse()) + "@@";
                foreach (string prefix in new[] { "..PE$AAV", "..PE$AAU" })
                    if (suffix == prefix + Decorate(result.Name))
                        return mapped + prefix + Decorate(binding[0]);
            }
            return mapped + suffix;
        }
    }
    return StructureReader.AnonymousModuleInitializerName(name) ?? name;
}
ILookup<string, RawMethod> Globals(Artifact module) => globalKeys.TryGetValue(module, out var byKey) ? byKey
    : globalKeys[module] = Owned(module)["<Module>"].ToLookup(m => Signatures.Method(StructureReader.AnonymousModuleInitializerName(m.Name) ?? m.Name, m.Signature.GenericParameterCount,
        m.Signature.ParameterTypes.Select(Corlib), Corlib(m.Signature.ReturnType), m.Static));
// Keys leave out custom modifiers, which C# cannot write (C++/CLI's IsLong, IsConst...). They only break a tie between
// originals that differ in nothing else, for the one whose modifiers are the Quire method's. A tie they leave is that
// method's failure (no counterpart), not the run's.
RawMethod? Counterpart(RawMethod raw, Artifact original, List<RawMethod> sameKey, ref string? problem)
{
    if (sameKey.Count > 1)
    {
        var tied = sameKey.Where(m => m.Modifiers == raw.Modifiers).ToList();
        if (tied.Count != 1)
            problem = $"{sameKey.Count} methods of {original.Name} match and custom modifiers "
                + $"do not single one out: {string.Join(", ", sameKey.Select(m => $"0x{m.Token:x8}"))}";
        sameKey = tied.Count == 1 ? tied : [];
    }
    return sameKey.SingleOrDefault();
}
// Problem: why a method could not be paired or read; its row fails with it instead of the whole run.
var matched = new List<(Artifact Artifact, RawMethod Raw, TypeModel? Type, MethodModel? Method, Artifact? Original, RawMethod? Counterpart, string? Problem)>();
foreach (var artifact in quire)
{
    var types = artifact.Model.Types.ToLookup(t => t.FullName);
    foreach (var raw in artifact.Methods)
    {
        var type = types[raw.Owner].SingleOrDefault();
        string? problem = null;
        // C++/CLI global functions and CRT support live on <Module>, which has no type model. A global function pairs
        // with the original's of the same mapped signature, and is compared like any other method.
        if (type == null)
        {
            if (raw.Owner != "<Module>")
            {
                matched.Add((artifact, raw, null, null, null, null, $"no type model for {raw.Owner}"));
                continue;
            }
            var module = ModuleOriginal(artifact);
            string key = Signatures.Method(GlobalName(artifact, raw), raw.Signature.GenericParameterCount, raw.Signature.ParameterTypes.Select(Map),
                Map(raw.Signature.ReturnType), raw.Static);
            var global = module == null ? null : Counterpart(raw, module, [.. Globals(module)[key]], ref problem);
            matched.Add((artifact, raw, null, null, module, global, problem));
            continue;
        }
        var candidates = type.Methods.Concat(type.Properties.SelectMany(p => new[] { p.Getter, p.Setter }))
            .Concat(type.Events.SelectMany(e => new[] { e.Adder, e.Remover })).OfType<MethodModel>()
            .Where(m => Key(m, false) == raw.Key).Distinct().ToList();
        // C++/CLI overloads that differ only in custom modifiers share a key; models keep metadata order, so the n-th
        // method of the key is the n-th model.
        var method = candidates.Count == 1 ? candidates[0] : candidates.ElementAtOrDefault(Owned(artifact)[raw.Owner]
            .Where(m => m.Key == raw.Key).TakeWhile(m => !ReferenceEquals(m, raw)).Count());
        if (method == null)
        {
            matched.Add((artifact, raw, type, null, null, null, $"{candidates.Count} method models for {raw.Key}"));
            continue;
        }
        RawMethod? counterpart = null;
        Artifact? original = null;
        if (typeNames.TryGetValue((artifact.Name, type.FullName), out var fields) && originals.TryGetValue(fields[1].Trim(), out original))
        {
            // The method's key is the same for every original candidate: compute it once, not per candidate.
            var key = ComparisonKey(method, true, type, generatedBindings.ContainsKey(artifact.Name) ? Corlib : null);
            var sameKey = Owned(original)[fields[0].Trim()].Where(m => OriginalKey(original, m) == key).ToList();
            if (sameKey.Count == 0 && method.Access == Access.Private && method.Implements.Length == 1)
                sameKey = [.. Owned(original)[fields[0].Trim()].Where(m => ImplementationKey(original, m) == key)];
            // Compiler-generated member names often encode the source method and ordinal. Once the enclosing helper has
            // been bound, pair otherwise-unmatched members by metadata order and full mapped signature.
            if (sameKey.Count == 0 && type.CompilerGenerated && CompilerNested(type))
            {
                var mine = Owned(artifact)[raw.Owner].ToList();
                var theirs = Owned(original)[fields[0].Trim()].ToList();
                string SignatureShape(RawMethod m, Func<TypeSig, TypeSig> map) =>
                    Signatures.Method("", m.Signature.GenericParameterCount, m.Signature.ParameterTypes.Select(map), map(m.Signature.ReturnType), m.Static);
                var signatureMatches = theirs.Where(m => SignatureShape(raw, Map) == SignatureShape(m, Corlib)).ToList();
                if (signatureMatches.Count == 1) sameKey = signatureMatches;
                else
                {
                    int ordinal = mine.FindIndex(m => m.Token == raw.Token);
                    if (ordinal >= 0 && ordinal < theirs.Count && SignatureShape(raw, Map) == SignatureShape(theirs[ordinal], Corlib))
                        sameKey = [theirs[ordinal]];
                }
            }
            counterpart = Counterpart(raw, original, sameKey, ref problem);
        }
        matched.Add((artifact, raw, type, method, original, counterpart, problem));
    }
}
// Mathcad members no member of the audited assembly pairs with: those of each type the assembly binds, and the globals of
// the mixed-mode original its <Module> pairs with. A C# project carries a generated stub for every member, so a missing
// one is a row; a C++/CLI build has no stubs, and a member it lacks is in no row. Listed per audited assembly.
var missing = new List<object>();
foreach (var artifact in quire)
{
    var paired = matched.Where(m => m.Artifact == artifact && m.Counterpart != null && m.Problem == null)
        .Select(m => (m.Original!, m.Counterpart!.Token)).ToHashSet();
    var owners = typeNames.Where(t => t.Key.Assembly == artifact.Name)
        .Select(t => (Quire: t.Key.Name, Mathcad: t.Value[0].Trim(), Original: originals.GetValueOrDefault(t.Value[1].Trim()))).ToList();
    if (ModuleOriginal(artifact) is { } module) owners.Add(("<Module>", "<Module>", module));
    foreach (var (quireType, mathcadType, original) in owners.OrderBy(o => o.Quire, StringComparer.Ordinal))
    {
        if (original == null) continue;
        foreach (var m in Owned(original)[mathcadType].Where(m => !paired.Contains((original, m.Token))))
            missing.Add(new { project = artifact.Name, type = quireType, original = new { assembly = original.Name, type = m.Owner,
                signature = m.Key, token = m.Token, token_hex = $"0x{m.Token:x8}", native_code = m.NativeCode } });
    }
}
// An anonymous initializer's source-path hash changes between base and candidate build directories. Normalize it
// only when its complete signature is unique within the module; ambiguous names keep their raw identities.
string GlobalIdentity(RawMethod raw) => Signatures.Method(StructureReader.AnonymousModuleInitializerName(raw.Name) ?? raw.Name,
    raw.Signature.GenericParameterCount, raw.Signature.ParameterTypes, raw.Signature.ReturnType, raw.Static);
var globalIdentityCounts = matched.Where(m => m.Raw.Owner == "<Module>" && m.Type == null)
    .GroupBy(m => (m.Artifact, Key: GlobalIdentity(m.Raw))).ToDictionary(g => g.Key, g => g.Count());
// A row's identity: a type member's comparison key, stable across explicit-interface source qualifiers (its metadata
// key when it has no model, or when the key is ambiguous, which fails the row); a global's metadata key.
var keys = matched.Select((string Key, string? Problem) (m) =>
{
    if (m.Type == null && m.Raw.Owner == "<Module>")
    {
        string key = GlobalIdentity(m.Raw);
        return (StructureReader.ModuleInitializerIdentity(m.Raw.Name, m.Raw.Key, key, globalIdentityCounts[(m.Artifact, key)]), null);
    }
    if (m.Type == null || m.Method == null) return (m.Raw.Key, null);
    try { return (m.Artifact.ComparisonKey(m.Raw), null); }
    catch (BadImageFormatException e) { return (m.Raw.Key, e.Message); }
}).ToList();
// Keys omit custom modifiers, so C++/CLI overloads can share one, globals of a module and members of a type alike: those
// add their modifiers to their identity, and the token only where that still leaves a tie.
var ids = new Dictionary<(Artifact, int), (string Id, string? Problem)>();
foreach (var group in matched.Zip(keys).GroupBy(p => (p.First.Artifact, Owner: p.First.Type == null ? null : p.First.Raw.Owner, p.Second.Key)))
    foreach (var byModifiers in group.GroupBy(p => p.First.Raw.Modifiers))
        foreach (var (m, (key, problem)) in byModifiers)
            ids[(m.Artifact, m.Raw.Token)] = (key + (group.Count() == 1 ? "" : $" [{m.Raw.Modifiers}]")
                + (byModifiers.Count() == 1 ? "" : $"@0x{m.Raw.Token:x8}"), problem);
// Calls to Quire methods are named after their Mathcad counterparts; types after their MirrorOf binding.
var originalNames = matched.Where(m => m.Counterpart != null)
    .ToDictionary(m => (m.Artifact.Name, m.Raw.Token), m => m.Counterpart!.Name);

// Strict comparison names each type with its assembly: Quire's mapped through the binding of the assembly declaring it
// (the reference's resolution scope, not the assembly reading it). An unbound type keeps its own Quire or Mathcad
// assembly, so it cannot match a Mathcad type of the same name elsewhere; framework types stay unqualified, and a
// module's own compiler types (<Module>, <PrivateImplementationDetails>) are its own (StructureReader).
// Every Mathcad assembly the type map lists, loaded or not, so a project's rows do not depend on what else is audited.
var products = ProjectLayout.Projects(repo, ".csproj").Concat(ProjectLayout.Projects(repo, ".vcxproj"))
    .Select(p => p.ToLowerInvariant())
    .Concat(quire.Select(a => a.Name.ToLowerInvariant())).Concat(mathcadAssemblies).ToHashSet();
var structures = new Dictionary<Artifact, StructureReader>();
StructureReader Reader(Artifact a, bool isQuire) => structures.TryGetValue(a, out var reader) ? reader
    : structures[a] = new StructureReader(a.Metadata, a.Pe, new StrictSigProvider(a.Name),
        isQuire ? token => originalNames.GetValueOrDefault((a.Name, token)) : _ => null,
        bind: isQuire ? Binding : (_, _) => null,
        products: products,
        fieldNames: isQuire ? (assembly, type, field) => fieldRenames.GetValueOrDefault((assembly, type, field)) : null);
// Stable body hashes identify changed Release methods independently of metadata token numbering.
var bodies = quire.ToDictionary(a => a, a => new StructureReader(a.Metadata, a.Pe, new SigProvider(a.Name), _ => null, root: repo));
// D19: an unpaired mixed-mode member whose bound Mathcad assembly has a member of the same owner, name and arity is a
// pairing miss, not compiler support Mathcad's build lacked.
// Null when there is no single Mathcad assembly to look in, so the gate fails closed.
bool? OriginalNameTaken(Artifact artifact, RawMethod raw, TypeModel? type, Artifact? original, RawMethod? counterpart)
{
    if (artifact.IlOnly || counterpart != null) return false;
    var mixed = original ?? ModuleOriginal(artifact);
    if (mixed == null) return null;
    string owner = type != null && typeNames.TryGetValue((artifact.Name, type.FullName), out var fields) ? fields[0].Trim() : raw.Owner;
    int arity = raw.Signature.ParameterTypes.Length;
    return Owned(mixed)[owner].Any(m => m.Name == raw.Name && m.Signature.ParameterTypes.Length == arity);
}
// Why an unpaired method has no counterpart, naming what Mathcad has under that name so the differing part of the
// signature shows (a parameter type that did not map, a different return type). Null where there is nothing to name.
string? PairingMiss(Artifact artifact, RawMethod raw, TypeModel? type, MethodModel? method)
{
    Artifact mathcad;
    string owner, mine;
    List<string> sameName;
    if (type == null)
    {
        if (raw.Owner != "<Module>" || ModuleOriginal(artifact) is not { } module) return null;
        (mathcad, owner) = (module, raw.Owner);
        mine = Signatures.Method(raw.Name, raw.Signature.GenericParameterCount, raw.Signature.ParameterTypes.Select(Map),
            Map(raw.Signature.ReturnType), raw.Static);
        sameName = [.. Owned(module)[owner].Where(m => m.Name == raw.Name).Select(m => Signatures.Method(m.Name,
            m.Signature.GenericParameterCount, m.Signature.ParameterTypes.Select(Corlib), Corlib(m.Signature.ReturnType), m.Static))];
    }
    else
    {
        if (method == null) return null;
        if (!typeNames.TryGetValue((artifact.Name, type.FullName), out var fields)) return $"{type.FullName} is not bound to a Mathcad type";
        if (!originals.TryGetValue(fields[1].Trim(), out var bound)) return null;
        (mathcad, owner) = (bound, fields[0].Trim());
        mine = ComparisonKey(method, true, type);
        string name = KeyName(mine);
        sameName = [.. Owned(bound)[owner].Select(m => OriginalKey(bound, m)).Where(k => KeyName(k) == name)];
    }
    // An explicit implementation also pairs by the interface member it implements (the original's methods are obfuscated).
    if (type != null && method is { Access: Access.Private, Implements.Length: 1 })
    {
        string member = KeyName(mine);
        var implementers = Owned(mathcad)[owner].Select(m => (Raw: m, Implemented: mathcad.Implemented(m, Corlib)))
            .Where(m => m.Implemented.Contains(member)).ToList();
        if (implementers.Count == 0) return $"{mathcad.Name} {owner} has no method implementing {member}";
        if (implementers.Any(m => m.Implemented.Length > 1))
            return $"{mathcad.Name} {owner} implements {member} in a method with several MethodImpls: "
                + string.Join(", ", implementers.Select(m => $"0x{m.Raw.Token:x8}"));
        if (implementers.Count > 1)
            return $"{implementers.Count} methods of {mathcad.Name} {owner} implement {member}: "
                + string.Join(", ", implementers.Select(m => $"0x{m.Raw.Token:x8}"));
    }
    return sameName.Count == 0 ? $"{mathcad.Name} {owner} has no member named {KeyName(mine)}"
        : $"this member is {mine}; {mathcad.Name} {owner} has {string.Join(" | ", sameName.Take(3))}"
            + (sameName.Count > 3 ? $" and {sameName.Count - 3} more" : "");
}
foreach (var (artifact, raw, type, method, original, paired, pairing) in matched)
{
    // A method that cannot be paired, keyed or read fails its own row, as one without a counterpart, with the reason.
    var (counterpart, problem) = (paired, pairing);
    var (identity, keyProblem) = ids[(artifact, raw.Token)];
    problem ??= keyProblem;
    bool wanted = diffs != null && diffs.Any(d => d == raw.Owner || d == $"{raw.Owner}::{raw.Name}"
        || d == $"{raw.Owner}::{raw.Key}" || method != null && d == $"{raw.Owner}::{Canonical.MethodName(method)}" || d == $"{raw.Owner}::{identity}");
    if (diffs != null && !wanted) continue;
    StructureReader.BodyFacts? body = null;
    try { body = raw.BodyRva == 0 || raw.NativeCode ? null : bodies[artifact].Body(MetadataTokens.MethodDefinitionHandle(raw.Token)); }
    catch (Exception e) { problem ??= $"IL unreadable: {e.Message}"; }
    List<string>? differences = null, diff = null;
    bool exact = false;
    string? firstDifference = null;
    if (problem != null)
    {
        counterpart = null;
        differences = [problem];
    }
    else if (counterpart is { BodyRva: not 0, NativeCode: false } && raw.BodyRva != 0 && !raw.NativeCode)
    {
        try
        {
            var mine = Reader(artifact, true).Read(MetadataTokens.MethodDefinitionHandle(raw.Token));
            var theirs = Reader(original!, false).Read(MetadataTokens.MethodDefinitionHandle(counterpart.Token));
            differences = mine.Compare(theirs);
            exact = differences.Count == 0 && mine.Exact(theirs);
            firstDifference = mine.FirstDifference(theirs);
            if (wanted) diff = mine.Diff(theirs, 3, offset => artifact.Line(raw.Token, offset) is { } line ? Path.GetRelativePath(repo, line) : null);
        }
        catch (Exception e)
        {
            differences = [$"IL unreadable: {e.Message}"];
        }
    }
    // A P/Invoke has no IL body: its metadata is the whole member. Its name and parameter types already paired it.
    else if (counterpart != null && (raw.Import != null || counterpart.Import != null))
    {
        differences = raw.Import == null || counterpart.Import == null
            ? [$"P/Invoke in {(raw.Import == null ? "Mathcad" : "Quire")} only"]
            : [.. raw.Import.Differences(counterpart.Import)];
        if (raw.Modifiers != counterpart.Modifiers) differences.Add($"custom modifiers {raw.Modifiers} vs {counterpart.Modifiers}");
        exact = differences.Count == 0;
    }
    if (wanted)
    {
        shown++;
        Console.WriteLine($"{raw.Owner}::{raw.Key}" + (counterpart == null ? "" : $" (Mathcad {original!.Name} 0x{counterpart.Token:x8})") + ": "
            + (differences == null ? "not compared: " + (counterpart == null ? "no Mathcad counterpart" : "no IL body")
               : exact ? "exact" : differences.Count == 0 ? "structure matches; instructions differ" : string.Join("; ", differences)));
        foreach (var line in diff ?? []) Console.WriteLine("  " + line);
        continue;
    }
    rows.Add(new {
        // Stable across explicit-interface source qualifiers; retain the literal metadata
        // signature separately so a spelling change does not look like a removed method.
        id = artifact.Name + "::" + raw.Owner + "::" + identity, project = artifact.Name,
        type = raw.Owner, signature = identity, declared_signature = raw.Key,
        token = raw.Token, token_hex = $"0x{raw.Token:x8}",
        is_static = raw.Static, is_constructor = method?.IsConstructor == true, access = method?.Access.ToString() ?? raw.Access,
        quire_sha256 = artifact.Hash, quire_mvid = artifact.Mvid,
        original = counterpart == null ? null : new { assembly = original!.Name, sha256 = original.Hash, mvid = original.Mvid,
            version = original.Version, token = counterpart.Token, token_hex = $"0x{counterpart.Token:x8}", type = counterpart.Owner, signature = counterpart.Key,
            native_code = counterpart.NativeCode },
        // D19: a C++/CLI candidate; the gate classifies its compiler-support and native-vs-native rows.
        mixed_mode = !artifact.IlOnly,
        original_name_taken = OriginalNameTaken(artifact, raw, type, original, counterpart),
        // D10: utl-mgd is a mixed-mode engine boundary. Matched bodies with a 0-7 original
        // maxstack and emitted bodies lacking a managed signature match are native routines.
        // An IL-only port cannot reproduce those bodies; a mixed-mode (C++/CLI) candidate can, so it gets no exemption.
        engine_native = artifact.IlOnly && type != null && typeNames.TryGetValue((artifact.Name, type.FullName), out var nativeBinding)
            && nativeBinding[1].Equals("utl-mgd", StringComparison.OrdinalIgnoreCase)
            && raw.BodyRva != 0
            && (counterpart == null || original?.Name.Equals("utl-mgd", StringComparison.OrdinalIgnoreCase) == true
                && counterpart.MaxStack is >= 0 and <= 7),
        declaration_only = counterpart is { BodyRva: 0 } && raw.BodyRva == 0
            && (raw.Abstract && counterpart.Abstract || type?.Kind == TypeKind.Delegate
                // A COM coclass member: the runtime supplies the body, so its implementation flags are the member. TlbImp
                // marks it runtime, which C# cannot write (CS0591); Roslyn emits managed, so the code type is left out (D22).
                || raw.RuntimeProvided is { } quireFlags && counterpart.RuntimeProvided is { } mathcadFlags
                    && (quireFlags & ~System.Reflection.MethodImplAttributes.CodeTypeMask) == (mathcadFlags & ~System.Reflection.MethodImplAttributes.CodeTypeMask)),
        shape_matches = counterpart != null && (method?.Access.ToString() ?? raw.Access) == counterpart.Access && raw.Modifiers == counterpart.Modifiers,
        // The parts of a declaration shape_matches compares that differ, each with both sides; empty when it matches.
        declaration_differences = counterpart == null ? []
            : DeclarationDifferences(method?.Access.ToString() ?? raw.Access, raw.Modifiers, counterpart).ToArray(),
        // The first differing instruction of a paired body, both sides; null when exact or not compared.
        first_difference = firstDifference,
        // Why no counterpart was paired, with Mathcad's members of that name; null for a paired or unreadable method.
        pairing_miss = counterpart == null && problem == null ? PairingMiss(artifact, raw, type, method) : null,
        structure_matches = differences == null ? (bool?)null : differences.Count == 0,
        structure_differences = differences ?? [],
        // Same instructions in the same order (Structure.Exact); null where the structure is not compared.
        exact_match = differences == null ? (bool?)null : exact,
        unsupported = raw.NativeCode ? "native code body has no IL to compare"
            : type == null && raw.Owner != "<Module>" ? problem
            : type == null && original == null ? "global <Module> method has no reviewed Mathcad binding" : null,
        source = raw.BodyRva == 0 ? null : artifact.Source(raw.Token),
        body_sha256 = body?.Hash,
        // A MirrorStub throw: unfinished, whichever file it records.
        stub_body = body?.Stub == true,
        // Generated: [MirrorStub] on the method, or on the property or event it is an accessor of.
        mirror_stub = method != null && type != null && (method.Stub
            || type.Properties.Any(p => p.Stub && (Same(p.Getter, method) || Same(p.Setter, method)))
            || type.Events.Any(e => e.Stub && (Same(e.Adder, method) || Same(e.Remover, method))))
    });
}
// The name of a method key (Signatures.Method): what precedes its arity and parameter list.
static string KeyName(string key)
{
    int parameters = key.IndexOf('(');
    return parameters < 0 ? key : key[..Math.Max(0, key.LastIndexOf('`', parameters))];
}
// RawMethod.Modifiers holds the custom modifiers of the return type, then of each parameter, separated by ';'.
static IEnumerable<string> DeclarationDifferences(string access, string modifiers, RawMethod counterpart)
{
    if (access != counterpart.Access) yield return $"access: Quire {access}, Mathcad {counterpart.Access}";
    string[] quire = modifiers.Split(';'), mathcad = counterpart.Modifiers.Split(';');
    for (int i = 0; i < Math.Max(quire.Length, mathcad.Length); i++)
    {
        string mine = i < quire.Length ? quire[i] : "", theirs = i < mathcad.Length ? mathcad[i] : "";
        if (mine != theirs)
            yield return $"custom modifiers of {(i == 0 ? "the return type" : $"parameter {i}")}: "
                + $"Quire {(mine.Length > 0 ? mine : "none")}, Mathcad {(theirs.Length > 0 ? theirs : "none")}";
    }
}
static bool Same(MethodModel? accessor, MethodModel method) =>
    accessor != null && accessor.Name == method.Name && accessor.Params.Length == method.Params.Length
    && accessor.Params.Zip(method.Params).All(p => p.First.Type.ToString() == p.Second.Type.ToString());


if (output == null)
{
    if (shown == 0) Console.Error.WriteLine($"No method matches {string.Join(", ", diffs!)}");
    foreach (var error in errors) Console.Error.WriteLine(error);
    return shown > 0 && errors.Count == 0 ? 0 : 1;
}
// The inventory may be a temporary file its reader deletes; the errors that fail the run must outlive it.
foreach (var error in errors) Console.Error.WriteLine(error);
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
File.WriteAllText(output, JsonSerializer.Serialize(new { schema = 2, projects, errors, methods = rows, missing }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine($"Method inventory: {rows.Count} declarations, {errors.Count} inspection errors; {output}");
return errors.Count == 0 && rows.Count > 0 ? 0 : 1;
