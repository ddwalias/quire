using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using Quire.Tools.MirrorGen;

/// <summary><paramref name="Modifiers"/>: the custom modifiers of the return type and each parameter, which the key leaves
/// out (see ModifierProvider). <paramref name="Import"/>: the P/Invoke metadata of a pinvokeimpl method, which has no
/// IL body to compare. <paramref name="NativeCode"/>: the RVA holds machine code (C++/CLI), not an IL body.
/// <paramref name="Signature"/>: the decoded signature, from which a global (<c>&lt;Module&gt;</c>) function, which has
/// no type model, is keyed with its types mapped. <paramref name="RuntimeProvided"/>: the implementation flags of a
/// concrete method without a body that the runtime supplies (a COM coclass constructor), else null.</summary>
sealed record RawMethod(string Owner, string Name, string Key, int Token, string Access, bool Abstract, int BodyRva,
    string Modifiers = "", int? MaxStack = null, PInvoke? Import = null, bool NativeCode = false,
    MethodSignature<TypeSig> Signature = default, bool Static = false, MethodImplAttributes? RuntimeProvided = null);
/// <summary>What metadata records of a P/Invoke beside its name and parameter types: the method and implementation
/// flags, the signature calling convention, the ImplMap module, entry point and import attributes, and
/// <paramref name="Parameters"/>: the attributes (in, out, optional...) and marshalling descriptor of the return value
/// (#0) and each parameter, which decide what the marshaller passes; names are left out.</summary>
sealed record PInvoke(MethodAttributes Attributes, MethodImplAttributes ImplAttributes, SignatureHeader Header,
    string Module, string EntryPoint, MethodImportAttributes ImportAttributes, string Parameters = "")
{
    /// <summary><see cref="Parameters"/> of a method: rows with neither attributes nor a descriptor say nothing, so a
    /// compiler that writes such a row (for a name) and one that does not agree.</summary>
    public static string Marshalling(MetadataReader md, MethodDefinition method) => string.Join(";", method.GetParameters()
        .Select(md.GetParameter)
        .Select(p => (p.SequenceNumber, Attributes: p.Attributes & ~ParameterAttributes.HasDefault,
            Descriptor: p.GetMarshallingDescriptor() is { IsNil: false } blob ? Convert.ToHexString(md.GetBlobBytes(blob)) : ""))
        .Where(p => p.Attributes != 0 || p.Descriptor.Length > 0)
        .OrderBy(p => p.SequenceNumber).Select(p => $"#{p.SequenceNumber} {p.Attributes} {p.Descriptor}".TrimEnd()));

    public IEnumerable<string> Differences(PInvoke other)
    {
        if (Attributes != other.Attributes) yield return $"method flags {Attributes} vs {other.Attributes}";
        if (ImplAttributes != other.ImplAttributes) yield return $"implementation flags {ImplAttributes} vs {other.ImplAttributes}";
        if (Header != other.Header) yield return $"signature header {Header} vs {other.Header}";
        if (Module != other.Module) yield return $"module {Module} vs {other.Module}";
        if (EntryPoint != other.EntryPoint) yield return $"entry point {EntryPoint} vs {other.EntryPoint}";
        if (ImportAttributes != other.ImportAttributes) yield return $"import attributes {ImportAttributes} vs {other.ImportAttributes}";
        if (Parameters != other.Parameters) yield return $"parameter marshalling {Parameters} vs {other.Parameters}";
    }
}
sealed class Artifact
{
    private readonly Dictionary<int, MethodModel[]> methodModels = [];
    public Dictionary<int, string> MethodNames { get; } = [];
    private ILookup<string, TypeModel>? typesByName;

    // PEReader.GetMethodBody rejects mixed-mode native entry points in C++/CLI images.
    // Read only the ECMA-335 header prefix and leave native/unknown headers unclassified.
    private static int? ReadMaxStack(PEReader pe, int rva)
    {
        if (rva == 0) return null;
        try
        {
            var header = pe.GetSectionData(rva).GetContent(0, 4);
            byte format = (byte)(header[0] & 0x3);
            if (format == 0x2) return 8; // tiny headers have a fixed maxstack of 8
            if (format == 0x3) return System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(header.AsSpan(2, 2));
        }
        catch (ArgumentOutOfRangeException) { }
        catch (BadImageFormatException) { }
        return null;
    }

    /// <summary>Use MethodImpl metadata to identify explicit implementations independently
    /// of the compiler's spelling of their interface prefix.</summary>
    public string ComparisonKey(RawMethod raw, Func<TypeSig, TypeSig>? map = null)
    {
        var type = (typesByName ??= Model.Types.ToLookup(t => t.FullName))[raw.Owner].Single();
        var models = Models(raw, type);
        var keys = models.Select(m => Signatures.Method(MethodNames.GetValueOrDefault(raw.Token, Canonical.MethodName(m, map, type)), m.GenericParams.Length,
            m.Params.Select(p => map == null ? p.Type : map(p.Type)), map == null ? m.Return : map(m.Return), m.Static))
            .Distinct().ToArray();
        // C++/CLI overloads may share a key but differ in custom modifiers. Their common
        // identity stays intact; callers still resolve the tie using RawMethod.Modifiers.
        return keys.Length == 1 ? keys[0] : throw new BadImageFormatException($"Ambiguous method metadata: {raw.Owner}::{raw.Key}");
    }

    public MethodModel? MethodFor(RawMethod raw)
    {
        var type = (typesByName ??= Model.Types.ToLookup(t => t.FullName))[raw.Owner].Single();
        var models = Models(raw, type);
        if (models.Length == 1) return models[0];
        int ordinal = Methods.Where(m => m.Owner == raw.Owner && m.Key == raw.Key).TakeWhile(m => m.Token != raw.Token).Count();
        return ordinal < models.Length ? models[ordinal] : null;
    }

    private MethodModel[] Models(RawMethod raw, TypeModel type)
    {
        if (!methodModels.TryGetValue(raw.Token, out var models))
        {
            models = [.. type.Methods.Concat(type.Properties.SelectMany(p => new[] { p.Getter, p.Setter }))
                .Concat(type.Events.SelectMany(e => new[] { e.Adder, e.Remover })).OfType<MethodModel>()
                .Where(m => Signatures.Method(m.Name, m.GenericParams.Length, m.Params.Select(p => p.Type), m.Return, m.Static) == raw.Key)];
            methodModels[raw.Token] = models;
        }
        return models;
    }

    /// <summary>The key of a private method that implements exactly one interface member, named by that member through its
    /// MethodImpl whatever the method itself is called (Mathcad's obfuscated d, g, ...); null for any other method.</summary>
    public string? ImplementationKey(RawMethod raw, Func<TypeSig, TypeSig>? map = null)
    {
        var type = (typesByName ??= Model.Types.ToLookup(t => t.FullName))[raw.Owner].Single();
        var keys = type.Methods.Concat(type.Properties.SelectMany(p => new[] { p.Getter, p.Setter }))
            .Concat(type.Events.SelectMany(e => new[] { e.Adder, e.Remover })).OfType<MethodModel>()
            .Where(m => Signatures.Method(m.Name, m.GenericParams.Length, m.Params.Select(p => p.Type), m.Return, m.Static) == raw.Key)
            .Where(m => m.Access == Access.Private && m.Implements.Length == 1)
            .Select(m => Signatures.Method(Canonical.MethodName(m, map, type, byImplementation: true), m.GenericParams.Length,
                m.Params.Select(p => map == null ? p.Type : map(p.Type)), map == null ? m.Return : map(m.Return), m.Static))
            .Distinct().ToArray();
        return keys.Length == 1 ? keys[0] : null;
    }

    /// <summary>The interface members a method implements through MethodImpl entries, as "Interface.member" (any access).</summary>
    public string[] Implemented(RawMethod raw, Func<TypeSig, TypeSig>? map = null)
    {
        var type = (typesByName ??= Model.Types.ToLookup(t => t.FullName))[raw.Owner].Single();
        return [.. type.Methods.Concat(type.Properties.SelectMany(p => new[] { p.Getter, p.Setter }))
            .Concat(type.Events.SelectMany(e => new[] { e.Adder, e.Remover })).OfType<MethodModel>()
            .Where(m => Signatures.Method(m.Name, m.GenericParams.Length, m.Params.Select(p => p.Type), m.Return, m.Static) == raw.Key)
            .SelectMany(m => m.Implements).Select(i => $"{Canonical.Write(map == null ? i.Interface : map(i.Interface))}.{i.Method}").Distinct()];
    }

    public AssemblyModel Model { get; }
    public string Name => Model.Name;
    public string Hash { get; }
    public string Mvid { get; }
    public string Version { get; }
    public bool OptimizationsDisabled { get; }
    /// <summary>False for mixed-mode (C++/CLI) images, which carry native code beside their IL.</summary>
    public bool IlOnly => (Pe.PEHeaders.CorHeader!.Flags & CorFlags.ILOnly) != 0;
    public List<RawMethod> Methods { get; } = [];
    public PEReader Pe { get; }
    private readonly MetadataReader? _debug;

    /// <summary>Statement lines of a method per source file, from its portable PDB, with the checksum the compiler
    /// recorded for the file it read; null without one.</summary>
    public object? Source(int token)
    {
        if (_debug == null) return null;
        var points = _debug.GetMethodDebugInformation(MetadataTokens.MethodDefinitionHandle(token).ToDebugInformationHandle())
            .GetSequencePoints().Where(p => !p.IsHidden).ToList();
        if (points.Count == 0) return null;
        // Constructors can span documents (field initializers in another partial file).
        return points.GroupBy(p => p.Document).Select(g =>
        {
            var document = _debug.GetDocument(g.Key);
            return new
            {
                file = _debug.GetString(document.Name),
                lines = g.Select(p => p.StartLine).Distinct().Order().ToArray(),
                checksum = new { algorithm = HashAlgorithmName(_debug.GetGuid(document.HashAlgorithm)),
                                 hash = Convert.ToHexString(_debug.GetBlobBytes(document.Hash)).ToLowerInvariant() },
            };
        }).ToArray();
    }

    /// <summary>True when the method's portable PDB sequence points to a generated source file.</summary>
    public bool GeneratedSource(int token) => _debug != null
        && _debug.GetMethodDebugInformation(MetadataTokens.MethodDefinitionHandle(token).ToDebugInformationHandle())
            .GetSequencePoints().Any(p => !p.IsHidden
                && _debug.GetString(_debug.GetDocument(p.Document).Name).Replace('\\', '/').Split('/').Contains("Generated"));

    /// <summary>`file:line` of the statement holding the instruction at IL <paramref name="offset"/> of a method, from
    /// the last visible sequence point at or before it; null without a PDB or such a point.</summary>
    public string? Line(int token, int offset)
    {
        var point = _debug?.GetMethodDebugInformation(MetadataTokens.MethodDefinitionHandle(token).ToDebugInformationHandle())
            .GetSequencePoints().Where(p => !p.IsHidden && p.Offset <= offset).Select(p => (SequencePoint?)p).LastOrDefault();
        return point is { } p ? $"{_debug!.GetString(_debug.GetDocument(p.Document).Name)}:{p.StartLine}" : null;
    }

    /// <summary>The hashlib name of a portable PDB document checksum algorithm; the GUID itself when unknown.</summary>
    static string HashAlgorithmName(Guid id) => id.ToString() switch
    {
        "8829d00f-11b8-4213-878b-770e8597ac16" => "sha256",
        "ff1816ec-aa5e-4d10-87f7-6f4963833460" => "sha1",
        var other => other,
    };
    public MetadataReader Metadata { get; }

    /// <summary>Compiler-generated local types constructed or targeted by a method, in IL encounter order.</summary>
    public List<string> GeneratedTypesUsedBy(int token)
    {
        var handle = MetadataTokens.MethodDefinitionHandle(token);
        var method = Metadata.GetMethodDefinition(handle);
        if (method.RelativeVirtualAddress == 0) return [];
        var il = Pe.GetMethodBody(method.RelativeVirtualAddress).GetILBytes() ?? [];
        var found = new List<string>();
        TypeDefinitionHandle LocalType(EntityHandle parent)
        {
            if (parent.Kind == HandleKind.TypeDefinition) return (TypeDefinitionHandle)parent;
            if (parent.Kind != HandleKind.TypeReference) return default;
            var reference = Metadata.GetTypeReference((TypeReferenceHandle)parent);
            string name = Metadata.GetString(reference.Name);
            string fullName;
            if (reference.ResolutionScope.Kind == HandleKind.TypeReference)
            {
                var declaring = LocalType(reference.ResolutionScope);
                if (declaring.IsNil) return default;
                fullName = FieldProvenance.FullName(Metadata, declaring) + "+" + name;
            }
            else
            {
                string scope = reference.ResolutionScope.Kind == HandleKind.AssemblyReference
                    ? Metadata.GetString(Metadata.GetAssemblyReference((AssemblyReferenceHandle)reference.ResolutionScope).Name) : Name;
                if (!string.Equals(scope, Name, StringComparison.OrdinalIgnoreCase)) return default;
                string ns = Metadata.GetString(reference.Namespace);
                fullName = ns.Length == 0 ? name : ns + "." + name;
            }
            return Metadata.TypeDefinitions.FirstOrDefault(h => FieldProvenance.FullName(Metadata, h) == fullName);
        }
        for (int at = 0; at < il.Length;)
        {
            byte first = il[at++];
            ushort value = first == 0xfe ? (ushort)(0xfe00 | il[at++]) : first;
            if (!StructureReader.Codes.TryGetValue(value, out var op)) break;
            int size = op.OperandType switch
            {
                System.Reflection.Emit.OperandType.InlineNone => 0,
                System.Reflection.Emit.OperandType.ShortInlineBrTarget or System.Reflection.Emit.OperandType.ShortInlineI
                    or System.Reflection.Emit.OperandType.ShortInlineVar => 1,
                System.Reflection.Emit.OperandType.InlineVar => 2,
                System.Reflection.Emit.OperandType.InlineI8 or System.Reflection.Emit.OperandType.InlineR => 8,
                System.Reflection.Emit.OperandType.InlineSwitch => at + 4 <= il.Length ? 4 + 4 * BitConverter.ToInt32(il, at) : il.Length - at,
                _ => 4,
            };
            if (at + size > il.Length) break;
            if (op.OperandType == System.Reflection.Emit.OperandType.InlineMethod && size == 4)
            {
                int methodToken = BitConverter.ToInt32(il, at);
                EntityHandle member = MetadataTokens.EntityHandle(methodToken);
                if (member.Kind == HandleKind.MethodSpecification)
                    member = Metadata.GetMethodSpecification((MethodSpecificationHandle)member).Method;
                EntityHandle parent = member.Kind switch
                {
                    HandleKind.MethodDefinition => Metadata.GetMethodDefinition((MethodDefinitionHandle)member).GetDeclaringType(),
                    HandleKind.MemberReference => Metadata.GetMemberReference((MemberReferenceHandle)member).Parent,
                    _ => default,
                };
                TypeDefinitionHandle owner = LocalType(parent);
                if (!owner.IsNil)
                {
                    var type = Metadata.GetTypeDefinition(owner);
                    if (!type.GetDeclaringType().IsNil)
                        found.Add(FieldProvenance.FullName(Metadata, owner));
                }
            }
            at += size;
        }
        return found.Distinct().ToList();
    }
    public Artifact(string path)
    {
        Model = MetadataLoader.Load(path) ?? throw new BadImageFormatException(path);
        byte[] image = File.ReadAllBytes(path);
        Hash = Convert.ToHexString(SHA256.HashData(image)).ToLowerInvariant();
        Pe = new PEReader(new MemoryStream(image));
        var md = Metadata = Pe.GetMetadataReader();
        string pdb = Path.ChangeExtension(path, ".pdb");
        // MSVC writes Windows PDBs, which carry no portable sequence points; only a portable PDB ("BSJB") is read.
        if (File.Exists(pdb) && File.ReadAllBytes(pdb) is [0x42, 0x53, 0x4A, 0x42, ..])
            _debug = MetadataReaderProvider.FromPortablePdbStream(new MemoryStream(File.ReadAllBytes(pdb))).GetMetadataReader();
        Mvid = md.GetGuid(md.GetModuleDefinition().Mvid).ToString();
        Version = md.GetAssemblyDefinition().Version.ToString();
        foreach (var handle in md.GetAssemblyDefinition().GetCustomAttributes())
        {
            var attribute = md.GetCustomAttribute(handle);
            if (attribute.Constructor.Kind != HandleKind.MemberReference) continue;
            var parent = md.GetMemberReference((MemberReferenceHandle)attribute.Constructor).Parent;
            if (parent.Kind != HandleKind.TypeReference) continue;
            var name = md.GetTypeReference((TypeReferenceHandle)parent);
            if (md.GetString(name.Namespace) != "System.Diagnostics" || md.GetString(name.Name) != "DebuggableAttribute") continue;
            var value = md.GetBlobBytes(attribute.Value);
            // DebuggingModes enum, or the older (tracking, optimizerDisabled) constructor.
            OptimizationsDisabled = value.Length >= 8 ? (BitConverter.ToInt32(value, 2) & 0x100) != 0
                : value.Length == 6 && value[3] != 0;
        }
        var decoder = new SigProvider(Name);
        foreach (var th in md.TypeDefinitions)
        {
            string owner = SigProvider.FullName(md, th);
            foreach (var mh in md.GetTypeDefinition(th).GetMethods())
            {
                var m = md.GetMethodDefinition(mh);
                var sig = m.DecodeSignature(decoder, null);
                string name = md.GetString(m.Name);
                bool isStatic = (m.Attributes & MethodAttributes.Static) != 0;
                string access = (m.Attributes & MethodAttributes.MemberAccessMask) switch {
                    MethodAttributes.Public => "Public", MethodAttributes.Private => "Private",
                    MethodAttributes.Assembly => "Internal", MethodAttributes.Family => "Protected",
                    MethodAttributes.FamANDAssem => "PrivateProtected", MethodAttributes.FamORAssem => "ProtectedInternal", _ => "Private" };
                string key = Signatures.Method(name, sig.GenericParameterCount, sig.ParameterTypes, sig.ReturnType, isStatic);
                var modified = m.DecodeSignature(new ModifierProvider(), null);
                string modifiers = string.Join(";", new[] { modified.ReturnType }.Concat(modified.ParameterTypes)
                    .Select(t => string.Join(" ", ModifierProvider.Modifier.Matches(t).Select(x => x.Value))));
                int? maxStack = ReadMaxStack(Pe, m.RelativeVirtualAddress);
                PInvoke? import = null;
                if ((m.Attributes & MethodAttributes.PinvokeImpl) != 0 && m.GetImport() is { Module.IsNil: false } map)
                    import = new(m.Attributes, m.ImplAttributes, sig.Header, md.GetString(md.GetModuleReference(map.Module).Name),
                        md.GetString(map.Name), map.Attributes, PInvoke.Marshalling(md, m));
                bool native = m.RelativeVirtualAddress != 0 && ((m.ImplAttributes & MethodImplAttributes.CodeTypeMask) != MethodImplAttributes.IL
                    || (m.ImplAttributes & MethodImplAttributes.Unmanaged) != 0);
                bool runtime = m.RelativeVirtualAddress == 0 && (m.Attributes & (MethodAttributes.Abstract | MethodAttributes.PinvokeImpl)) == 0
                    && ((m.ImplAttributes & MethodImplAttributes.CodeTypeMask) == MethodImplAttributes.Runtime
                        || (m.ImplAttributes & MethodImplAttributes.InternalCall) != 0);
                Methods.Add(new(owner, name, key, MetadataTokens.GetToken(mh), access,
                    (m.Attributes & MethodAttributes.Abstract) != 0, m.RelativeVirtualAddress, modifiers, maxStack, import, native, sig, isStatic,
                    runtime ? m.ImplAttributes : null));
            }
        }
    }
}

static class Signatures
{
    public static string Method(string name, int arity, IEnumerable<TypeSig> parameters, TypeSig result, bool isStatic) =>
        $"{name}`{arity}({string.Join(",", parameters.Select(Type))})->{Type(result)}|{isStatic}";
    private static string Type(TypeSig signature) => signature switch
    {
        NamedSig n => $"[{n.Assembly}]{n.Name}" + (n.Args.IsEmpty ? "" : "<" + string.Join(",", n.Args.Select(Type)) + ">"),
        ArraySig a => Type(a.Element) + "[" + new string(',', Math.Max(0, a.Rank - 1)) + "]",
        ByRefSig b => Type(b.Element) + (b.ReadOnly ? "&in" : "&"),
        PointerSig p => Type(p.Element) + "*",
        _ => signature.ToString()
    };
}

/// <summary>A signature type written out with its custom modifiers, from which RawMethod.Modifiers takes them.</summary>
sealed class ModifierProvider : ISignatureTypeProvider<string, object?>
{
    public static readonly System.Text.RegularExpressions.Regex Modifier = new(@"mod(?:opt|req)\([^()]*\)");
    public string GetModifiedType(string modifier, string unmodifiedType, bool isRequired) =>
        $"{unmodifiedType} {(isRequired ? "modreq" : "modopt")}({modifier})";
    public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode.ToString();
    public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind) =>
        SigProvider.FullName(reader, handle);
    public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
    {
        var reference = reader.GetTypeReference(handle);
        string ns = reader.GetString(reference.Namespace);
        return (ns.Length > 0 ? ns + "." : "") + reader.GetString(reference.Name);
    }
    public string GetTypeFromSpecification(MetadataReader reader, object? context, TypeSpecificationHandle handle, byte rawTypeKind) =>
        reader.GetTypeSpecification(handle).DecodeSignature(this, context);
    public string GetSZArrayType(string elementType) => elementType + "[]";
    public string GetArrayType(string elementType, ArrayShape shape) => elementType + "[" + new string(',', shape.Rank - 1) + "]";
    public string GetByReferenceType(string elementType) => elementType + "&";
    public string GetPointerType(string elementType) => elementType + "*";
    public string GetPinnedType(string elementType) => elementType;
    public string GetGenericInstantiation(string genericType, System.Collections.Immutable.ImmutableArray<string> typeArguments) =>
        genericType + "<" + string.Join(",", typeArguments) + ">";
    public string GetGenericMethodParameter(object? context, int index) => "!!" + index;
    public string GetGenericTypeParameter(object? context, int index) => "!" + index;
    public string GetFunctionPointerType(MethodSignature<string> signature) => "method";
}
