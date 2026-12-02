using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;
using MplAssemblyBuilder = System.Reflection.Emit.Quire.Mpl.AssemblyBuilder;
using MplModuleBuilder = System.Reflection.Emit.Quire.Mpl.ModuleBuilder;
using MplILGenerator = System.Reflection.Emit.Quire.Mpl.ILGenerator;
using MplFieldBuilder = System.Reflection.Emit.Quire.Mpl.FieldBuilder;

if (args.Length is 5 or 6 && args[0] == "--interface")
{
    CompileInterfaceModule(Path.GetFullPath(args[1]), Path.GetFullPath(args[2]),
        Path.GetFullPath(args[3]), args[4], args.Length == 6 ? args[5] : args[4]);
    return 0;
}

if (args.Length == 5 && args[0] == "--thin")
{
    CompileThinModule(Path.GetFullPath(args[1]), Path.GetFullPath(args[2]),
        Path.GetFullPath(args[3]), args[4]);
    return 0;
}

if (args.Length == 5 && args[0] == "--mpl")
{
    CompileMplModule(Path.GetFullPath(args[1]), Path.GetFullPath(args[2]),
        Path.GetFullPath(args[3]), args[4]);
    return 0;
}

if (args.Length != 3)
{
    Console.Error.WriteLine("usage: Quire.Mpl.Compiler <source.mpl> <output.dll> <Mathcad install>\n"
        + "   or: Quire.Mpl.Compiler --interface <source.mpl> <output.dll> <Mathcad install> <Quire project>");
    return 2;
}

var sourcePath = Path.GetFullPath(args[0]);
var outputPath = Path.GetFullPath(args[1]);
var install = Path.GetFullPath(args[2]);
var source = File.ReadAllText(sourcePath);
var program = MplSubsetParser.Parse(source);
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

switch (program.Module)
{
    case "Hashtable":
        CompileHashtable(program, outputPath, install);
        break;
    case "McdUnitSystemUS":
        CompileUnitSystemUs(program, outputPath, install);
        break;
    default:
        throw new NotSupportedException($"Prototype compiler does not support module {program.Module}.");
}
return 0;

static void CompileInterfaceModule(string sourcePath, string outputPath, string install, string project,
    string typeNamespace)
{
    if (!project.StartsWith("Quire.", StringComparison.Ordinal))
        throw new ArgumentException("Interface output project names start with Quire.", nameof(project));
    var source = File.ReadAllText(sourcePath, Encoding.UTF8).Replace("\r\n", "\n", StringComparison.Ordinal)
        .Replace('\r', '\n');
    const string authoredComment = "-- Interface-only module source: exported declarations define this module contract.\n";
    if (!source.StartsWith(authoredComment, StringComparison.Ordinal))
        throw new InvalidDataException("Expected the interface-only source header comment.");
    var interfaceText = source[authoredComment.Length..];
    if (!interfaceText.EndsWith('\n'))
        throw new InvalidDataException("Interface source must end with one file newline.");
    interfaceText = interfaceText[..^1];
    var moduleName = ParseInterfaceModuleName(interfaceText);
    var originalType = moduleName + ".values";
    var outputType = typeNamespace + ".values";

    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var moduleTextCtor = runtime.GetType("Mpl.Run.ModuleTextAttribute", throwOnError: true)!
        .GetConstructor([typeof(string)]) ?? throw new MissingMethodException("ModuleTextAttribute..ctor(string)");
    var moduleInterfaceCtor = runtime.GetType("Mpl.Run.ModuleInterfaceAttribute", throwOnError: true)!
        .GetConstructor([typeof(string)]) ?? throw new MissingMethodException("ModuleInterfaceAttribute..ctor(string)");

    var assembly = CreateAssembly(project);
    var module = assembly.DefineDynamicModule(Path.GetFileName(outputPath));
    var values = module.DefineType(outputType, TypeAttributes.Public | TypeAttributes.Class);
    SetStringAttribute(values, moduleTextCtor, "");
    SetStringAttribute(values, moduleInterfaceCtor, interfaceText);
    AddMirrorOf(values, originalType + ", " + moduleName);

    var update = values.DefineMethod("Update", MethodAttributes.Public | MethodAttributes.Static,
        typeof(void), Type.EmptyTypes);
    update.GetILGenerator().Emit(OpCodes.Ret);

    var initializer = values.DefineConstructor(MethodAttributes.Public | MethodAttributes.Static,
        CallingConventions.Standard, Type.EmptyTypes);
    var initializerIl = initializer.GetILGenerator();
    initializerIl.Emit(OpCodes.Call, update);
    initializerIl.Emit(OpCodes.Ret);

    // TypeBuilder appends the object constructor from CreateType after Update and .cctor, matching Mpl order.
    values.CreateType();
    foreach (var constructor in ParseDataConstructors(interfaceText))
        DefineDataConstructorType(module, typeNamespace, moduleName, constructor, install);
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    assembly.Save(outputPath);
}

static IReadOnlyList<MplDataConstructor> ParseDataConstructors(string interfaceText)
{
    var constructors = new List<MplDataConstructor>();
    foreach (var line in interfaceText.Split('\n').Select(line => line.Trim()))
    {
        var declaration = Regex.Match(line, @"\Adata\s+([A-Za-z_][A-Za-z0-9_]*)\s*(?:[a-z][A-Za-z0-9_ ]*)?=\s*(.+);\z",
            RegexOptions.CultureInvariant);
        if (!declaration.Success) continue;
        foreach (var variant in declaration.Groups[2].Value.Split('|').Select(part => part.Trim()))
        {
            var (name, argumentText) = ReadConstructor(variant);
            if (declaration.Groups[1].Value == "Bool" && name == "True" && argumentText.Length == 0)
                constructors.Add(new MplDataConstructor("True", name, [], Singleton: true, UnitAware: false));
            else if (declaration.Groups[1].Value == "List" && name == ":")
                constructors.Add(new MplDataConstructor("_colon", name, [typeof(object), typeof(object)],
                    Singleton: false, UnitAware: false));
            else if (declaration.Groups[1].Value == "Value" && name == "Str"
                && argumentText.StartsWith("Mpl.String", StringComparison.Ordinal))
                constructors.Add(new MplDataConstructor("Str", name, [typeof(object)],
                    Singleton: false, UnitAware: false));
            else if (declaration.Groups[1].Value == "Range" && name == "Range")
            {
                var arguments = ParseTypeArguments(argumentText);
                constructors.Add(new MplDataConstructor("Range", name,
                    arguments.Select(MapMplType).ToArray(), Singleton: false,
                    UnitAware: arguments.Any(argument => argument.StartsWith("Mpl.F8", StringComparison.Ordinal))));
            }
        }
    }
    return constructors;
}

static IReadOnlyList<MplDataConstructor> ParseDeclaredDataConstructors(string interfaceText)
{
    var constructors = new List<MplDataConstructor>();
    foreach (var line in interfaceText.Split('\n').Select(line => line.Trim()))
    {
        var declaration = Regex.Match(line,
            @"\Adata\s+([A-Za-z_][A-Za-z0-9_]*)\s*(?:[a-z][A-Za-z0-9_ ]*)?=\s*(.+);\z",
            RegexOptions.CultureInvariant);
        if (!declaration.Success) continue;
        var variants = declaration.Groups[2].Value.Split('|').Select(part => part.Trim()).ToArray();
        for (var ordinal = 0; ordinal < variants.Length; ordinal++)
        {
            var (name, argumentText) = ReadConstructor(variants[ordinal]);
            if (name is "[]" or "") continue;
            var argumentTypes = ParseTypeArguments(argumentText).Select(MapMplType).ToArray();
            var recordFields = ReadRecordFieldNames(variants[ordinal]);
            constructors.Add(new MplDataConstructor(name == ":" ? "_colon" : name, name,
                argumentTypes, Singleton: argumentTypes.Length == 0,
                UnitAware: argumentText.Contains("Mpl.F8", StringComparison.Ordinal),
                Tagged: variants.Length > 2, TagValue: ordinal,
                TagGroupName: declaration.Groups[1].Value, FieldNames: recordFields));
        }
    }
    return constructors;
}

static (string Name, string Arguments) ReadConstructor(string text)
{
    var recordStart = text.IndexOf('{');
    if (recordStart > 0 && text.EndsWith('}'))
    {
        var fields = SplitTopLevel(text[(recordStart + 1)..^1], ',');
        var arguments = fields.Select(field =>
        {
            var separator = field.IndexOf("::", StringComparison.Ordinal);
            if (separator < 1) throw new InvalidDataException($"Malformed Mpl record field: {field}");
            return "(" + field[(separator + 2)..].Trim() + ")";
        });
        return (text[..recordStart].Trim(), string.Join(' ', arguments));
    }
    if (text.StartsWith('('))
    {
        var end = text.IndexOf(')');
        if (end < 0) throw new InvalidDataException($"Malformed Mpl data constructor: {text}");
        return (text[1..end], text[(end + 1)..].Trim());
    }
    var space = text.IndexOf(' ');
    return space < 0 ? (text.TrimEnd(';'), "") : (text[..space], text[(space + 1)..].Trim());
}

static IReadOnlyList<string> ReadRecordFieldNames(string text)
{
    var recordStart = text.IndexOf('{');
    if (recordStart < 0 || !text.EndsWith('}')) return [];
    return SplitTopLevel(text[(recordStart + 1)..^1], ',').Select(field =>
    {
        var separator = field.IndexOf("::", StringComparison.Ordinal);
        if (separator < 1) throw new InvalidDataException($"Malformed Mpl record field: {field}");
        return field[..separator].Trim();
    }).ToArray();
}

static IReadOnlyList<string> SplitTopLevel(string text, char separator)
{
    var parts = new List<string>();
    var start = 0;
    var parens = 0;
    var brackets = 0;
    var braces = 0;
    for (var index = 0; index < text.Length; index++)
    {
        switch (text[index])
        {
            case '(': parens++; break;
            case ')': parens--; break;
            case '[': brackets++; break;
            case ']': brackets--; break;
            case '{': braces++; break;
            case '}': braces--; break;
            default:
                if (text[index] == separator && parens == 0 && brackets == 0 && braces == 0)
                {
                    parts.Add(text[start..index].Trim());
                    start = index + 1;
                }
                break;
        }
        if (parens < 0 || brackets < 0 || braces < 0)
            throw new InvalidDataException($"Unbalanced Mpl declaration: {text}");
    }
    if (parens != 0 || brackets != 0 || braces != 0)
        throw new InvalidDataException($"Unbalanced Mpl declaration: {text}");
    if (start < text.Length) parts.Add(text[start..].Trim());
    return parts;
}

static IReadOnlyList<string> ParseTypeArguments(string text)
{
    var result = new List<string>();
    for (var position = 0; position < text.Length;)
    {
        while (position < text.Length && char.IsWhiteSpace(text[position])) position++;
        if (position == text.Length) break;
        var start = position;
        if (text[position] == '(')
        {
            var depth = 0;
            do
            {
                if (text[position] == '(') depth++;
                else if (text[position] == ')') depth--;
                position++;
            } while (position < text.Length && depth > 0);
            if (depth != 0) throw new InvalidDataException($"Unbalanced Mpl type: {text}");
            result.Add(text[(start + 1)..(position - 1)].Trim());
        }
        else
        {
            while (position < text.Length && !char.IsWhiteSpace(text[position])) position++;
            result.Add(text[start..position]);
        }
    }
    return result;
}

static Type MapMplType(string type) => type.StartsWith("Mpl.F8", StringComparison.Ordinal) ? typeof(double)
    : type == "Mpl.I4" ? typeof(int) : type == "Mpl.U4" ? typeof(uint) : typeof(object);

static Type DefineDataConstructorType(MplModuleBuilder module, string typeNamespace, string moduleName,
    MplDataConstructor constructor, string install)
{
    var fullName = typeNamespace + "." + constructor.TypeName;
    var tagType = constructor.Tagged
        ? Assembly.LoadFrom(Path.Combine(install, "mplrun.dll")).GetType("Mpl.Run.Tag", throwOnError: true)
        : null;
    var type = tagType is null
        ? module.DefineType(fullName, TypeAttributes.Public | TypeAttributes.Class)
        : module.DefineType(fullName, TypeAttributes.Public | TypeAttributes.Class, tagType);
    var originalName = moduleName == "Mpl"
        ? "Mpl." + constructor.TypeName.Replace("_colon", ":", StringComparison.Ordinal)
        : moduleName + "." + constructor.TypeName;
    AddMirrorOf(type, originalName + ", " + moduleName);
    var fields = constructor.ArgumentTypes.Select((fieldType, index) => type.DefineField(
        "Field" + (index + 1), fieldType, FieldAttributes.Public)).ToArray();
    MplFieldBuilder? singleton = null;
    if (constructor.Singleton)
        singleton = type.DefineField("singleton", type, FieldAttributes.Public | FieldAttributes.Static);
    var instanceConstructor = type.DefineConstructor(MethodAttributes.Public | MethodAttributes.HideBySig
        | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, CallingConventions.Standard,
        constructor.ArgumentTypes.ToArray());
    MplCompilerContext.Constructors[constructor.TypeName] = instanceConstructor;
    var constructorIl = instanceConstructor.GetILGenerator();
    constructorIl.Emit(OpCodes.Ldarg_0);
    if (constructor.Tagged)
    {
        var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
        constructorIl.Emit(OpCodes.Ldc_I4, constructor.TagValue);
        constructorIl.Emit(OpCodes.Call, tagType!.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic
            | BindingFlags.Instance, binder: null, [typeof(int)], modifiers: null)
            ?? throw new MissingMethodException(tagType.FullName, ".ctor(int32)"));
    }
    else constructorIl.Emit(OpCodes.Call, typeof(object).GetConstructor(Type.EmptyTypes)!);
    for (var index = 0; index < fields.Length; index++)
    {
        constructorIl.Emit(OpCodes.Ldarg_0);
        switch (index + 1)
        {
            case 1: constructorIl.Emit(OpCodes.Ldarg_1); break;
            case 2: constructorIl.Emit(OpCodes.Ldarg_2); break;
            case 3: constructorIl.Emit(OpCodes.Ldarg_3); break;
            default: constructorIl.Emit(OpCodes.Ldarg_S, (byte)(index + 1)); break;
        }
        constructorIl.Emit(OpCodes.Stfld, fields[index]);
    }
    constructorIl.Emit(OpCodes.Ret);

    var toString = type.DefineMethod("ToString", MethodAttributes.Public | MethodAttributes.Virtual,
        typeof(string), Type.EmptyTypes);
    var displayIl = toString.GetILGenerator();
    if (fields.Length == 0)
    {
        displayIl.Emit(OpCodes.Ldstr, constructor.DisplayName);
    }
    else
    {
        displayIl.Emit(OpCodes.Ldstr, "(" + constructor.DisplayName + " ");
        var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
        var dynamicType = runtime.GetType("Mpl.Run.DynamicType", throwOnError: true)!;
        var concat3 = dynamicType.GetMethod("MplConcat3", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
            binder: null, [typeof(object), typeof(object), typeof(object)], modifiers: null)
            ?? throw new MissingMethodException(dynamicType.FullName, "MplConcat3");
        var concat2 = typeof(string).GetMethod("Concat", BindingFlags.Public | BindingFlags.Static,
            binder: null, [typeof(object), typeof(object)], modifiers: null)
            ?? throw new MissingMethodException(typeof(string).FullName, "Concat(object, object)");
        for (var index = 0; index < fields.Length; index++)
        {
            displayIl.Emit(OpCodes.Ldarg_0);
            displayIl.Emit(OpCodes.Ldfld, fields[index]);
            if (constructor.UnitAware && fields[index].FieldType.IsValueType)
            {
                displayIl.Emit(OpCodes.Box, fields[index].FieldType);
                displayIl.Emit(OpCodes.Ldstr, "$");
                displayIl.Emit(OpCodes.Call, concat2);
            }
            displayIl.Emit(OpCodes.Ldstr, index == fields.Length - 1 ? ")" : " ");
            displayIl.Emit(OpCodes.Call, concat3);
        }
    }
    displayIl.Emit(OpCodes.Ret);

    if (constructor.Singleton)
    {
        var initializer = type.DefineConstructor(MethodAttributes.Public | MethodAttributes.Static,
            CallingConventions.Standard, Type.EmptyTypes);
        var initializerIl = initializer.GetILGenerator();
        initializerIl.Emit(OpCodes.Newobj, instanceConstructor);
        initializerIl.Emit(OpCodes.Stsfld, singleton!);
        initializerIl.Emit(OpCodes.Ret);
    }
    return type.CreateType();
}

static void CompileThinModule(string sourcePath, string outputPath, string install, string project)
{
    var source = File.ReadAllText(sourcePath, Encoding.UTF8).Replace("\r\n", "\n", StringComparison.Ordinal)
        .Replace('\r', '\n');
    const string marker = "\n-- implementation\n";
    var parts = source.Split(marker, 2, StringSplitOptions.None);
    if (parts.Length != 2)
        throw new InvalidDataException("Thin-module source needs an -- implementation section after its interface.");
    var interfaceText = parts[0].TrimStart('\uFEFF');
    var commentEnd = interfaceText.IndexOf('\n');
    if (commentEnd < 0 || !interfaceText[..commentEnd].StartsWith("-- ", StringComparison.Ordinal))
        throw new InvalidDataException("Thin-module source needs one authored comment before its interface.");
    interfaceText = interfaceText[(commentEnd + 1)..].TrimEnd('\r', '\n');
    var moduleName = ParseInterfaceModuleName(interfaceText);
    if (project != "Quire." + moduleName)
        throw new InvalidDataException($"Source module {moduleName} does not map to output project {project}.");
    MplCompilerContext.CurrentModuleName = moduleName;
    MplCompilerContext.InstallDirectory = install;

    var bindings = new List<(string Name, string[] Args, string Expression)>();
    foreach (var raw in parts[1].Split('\n'))
    {
        var line = raw.Trim();
        if (line.Length == 0 || line.StartsWith("--", StringComparison.Ordinal)) continue;
        var separator = line.IndexOf(" = ", StringComparison.Ordinal);
        if (separator < 1) throw new InvalidDataException($"Unsupported thin Mpl definition: {line}");
        var head = line[..separator].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bindings.Add((head[0], head.Skip(1).ToArray(), line[(separator + 3)..]));
    }

    var globalBindings = bindings.Where(binding => binding.Args.Length == 0).ToArray();
    var functions = bindings.Where(binding => binding.Args.Length > 0).ToArray();
    if (moduleName == "MplPrimitives")
    {
        CompilePrimitiveModule(interfaceText, functions, outputPath, install, project);
        return;
    }
    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var moduleTextCtor = runtime.GetType("Mpl.Run.ModuleTextAttribute", throwOnError: true)!
        .GetConstructor([typeof(string)]) ?? throw new MissingMethodException("ModuleTextAttribute..ctor(string)");
    var moduleInterfaceCtor = runtime.GetType("Mpl.Run.ModuleInterfaceAttribute", throwOnError: true)!
        .GetConstructor([typeof(string)]) ?? throw new MissingMethodException("ModuleInterfaceAttribute..ctor(string)");
    var assembly = CreateAssembly(project);
    var module = assembly.DefineDynamicModule(Path.GetFileName(outputPath));
    var values = module.DefineType(project + ".values", TypeAttributes.Public | TypeAttributes.Class);
    SetStringAttribute(values, moduleTextCtor, "");
    SetStringAttribute(values, moduleInterfaceCtor, interfaceText);
    AddMirrorOf(values, moduleName + ".values, " + moduleName);
    var fields = globalBindings.ToDictionary(binding => binding.Name,
        binding => values.DefineField(binding.Name, typeof(object), FieldAttributes.Public | FieldAttributes.Static),
        StringComparer.Ordinal);

    var update = values.DefineMethod("Update", MethodAttributes.Public | MethodAttributes.Static,
        typeof(void), Type.EmptyTypes);
    var updateIl = update.GetILGenerator();
    foreach (var binding in globalBindings)
    {
        if (double.TryParse(binding.Expression, NumberStyles.Float, CultureInfo.InvariantCulture, out var real))
        {
            updateIl.Emit(OpCodes.Ldc_R8, real);
            updateIl.Emit(OpCodes.Box, typeof(double));
        }
        else
            EmitExternalStaticField(updateIl, binding.Expression, install);
        updateIl.Emit(OpCodes.Stsfld, fields[binding.Name]);
    }
    updateIl.Emit(OpCodes.Ret);

    foreach (var function in functions)
    {
        var method = values.DefineMethod(function.Name, MethodAttributes.Public | MethodAttributes.Static,
            typeof(object), Enumerable.Repeat(typeof(object), function.Args.Length).ToArray());
        var expression = function.Expression.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (expression.Length < 2 || !expression[0].Contains('.', StringComparison.Ordinal))
            throw new InvalidDataException($"Expected a qualified function application: {function.Expression}");
        var arguments = expression.Skip(1).ToArray();
        var il = method.GetILGenerator();
        foreach (var argument in arguments)
        {
            var argumentIndex = Array.IndexOf(function.Args, argument);
            if (argumentIndex >= 0)
            {
                switch (argumentIndex)
                {
                    case 0: il.Emit(OpCodes.Ldarg_0); break;
                    case 1: il.Emit(OpCodes.Ldarg_1); break;
                    case 2: il.Emit(OpCodes.Ldarg_2); break;
                    case 3: il.Emit(OpCodes.Ldarg_3); break;
                    default: il.Emit(OpCodes.Ldarg, (short)argumentIndex); break;
                }
            }
            else
                EmitExternalStaticField(il, argument, install);
        }
        il.Emit(OpCodes.Tailcall);
        il.Emit(OpCodes.Call, ResolveExternalMethod(expression[0], arguments.Length, install));
        il.Emit(OpCodes.Ret);
    }

    var initializer = values.DefineConstructor(MethodAttributes.Public | MethodAttributes.Static,
        CallingConventions.Standard, Type.EmptyTypes);
    var initializerIl = initializer.GetILGenerator();
    initializerIl.Emit(OpCodes.Call, update);
    initializerIl.Emit(OpCodes.Ret);
    values.CreateType();
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    assembly.Save(outputPath);
}

static void CompileMplModule(string sourcePath, string outputPath, string install, string project)
{
    var source = File.ReadAllText(sourcePath, Encoding.UTF8).Replace("\r\n", "\n", StringComparison.Ordinal)
        .Replace('\r', '\n');
    const string marker = "\n-- implementation\n";
    var parts = source.Split(marker, 2, StringSplitOptions.None);
    if (parts.Length != 2)
        throw new InvalidDataException("Mpl module source needs an -- implementation section after its interface.");
    var interfaceText = parts[0].TrimStart('\uFEFF');
    var commentEnd = interfaceText.IndexOf('\n');
    if (commentEnd < 0 || !interfaceText[..commentEnd].StartsWith("-- ", StringComparison.Ordinal))
        throw new InvalidDataException("Mpl module source needs one authored comment before its interface.");
    interfaceText = interfaceText[(commentEnd + 1)..];
    var moduleName = ParseInterfaceModuleName(interfaceText);
    if (project != "Quire." + moduleName)
        throw new InvalidDataException($"Source module {moduleName} does not map to output project {project}.");
    MplCompilerContext.CurrentModuleName = moduleName;
    MplCompilerContext.InstallDirectory = install;

    var signatures = ParseMplSignatures(interfaceText);
    var sourceSignatures = ParseMplSourceSignatures(interfaceText);
    MplCompilerContext.SourceTypeAliases.Clear();
    foreach (Match alias in Regex.Matches(interfaceText,
        @"(?m)^\s*type\s+([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.+);\s*$"))
        MplCompilerContext.SourceTypeAliases[alias.Groups[1].Value] = alias.Groups[2].Value.Trim();
    foreach (Match representation in Regex.Matches(parts[1],
        @"(?m)^\s*representation\s+([A-Za-z_][A-Za-z0-9_]*)\s*=\s*([A-Za-z_][A-Za-z0-9_.]*)\s*;\s*$"))
        MplCompilerContext.SourceTypeAliases[representation.Groups[1].Value] = representation.Groups[2].Value;
    MplCompilerContext.ImportedFunctionSignatures.Clear();
    MplCompilerContext.SourceTypeNameHints = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var line in interfaceText.Split('\n'))
    {
        var separator = line.IndexOf(" :: ", StringComparison.Ordinal);
        var target = Regex.Match(line, """@ "(?:\[[^]]+\])?[A-Za-z_][A-Za-z0-9_.]*::([A-Za-z_$][A-Za-z0-9_.$]*)""");
        if (separator >= 0 && target.Success)
        {
            var exported = line[..separator].Trim().Trim('(', ')');
            var targetMethod = target.Groups[1].Value;
            if (signatures.TryGetValue(exported, out var signature))
                MplCompilerContext.ImportedFunctionSignatures[targetMethod] = signature;
        }
    }
    MplCompilerContext.ImportedTypes = Regex.Matches(interfaceText,
            """@ "(?:virtual)?\[([^]]+)\]([A-Za-z_][A-Za-z0-9_.]*)::""")
        .Select(match => (TypeName: match.Groups[2].Value, AssemblyName: match.Groups[1].Value))
        .Distinct().ToDictionary(pair => pair.TypeName, pair => pair.AssemblyName, StringComparer.Ordinal);
    foreach (Match instanceImport in Regex.Matches(interfaceText,
        """@ "instance\[([^]]+)\]([A-Za-z_][A-Za-z0-9_.]*)::"""))
    {
        var importedType = instanceImport.Groups[2].Value;
        MplCompilerContext.ImportedTypes.TryAdd(importedType, instanceImport.Groups[1].Value);
        MplCompilerContext.SourceTypeAliases.TryAdd(importedType[(importedType.LastIndexOf('.') + 1)..], importedType);
    }
    var dataConstructors = ParseDeclaredDataConstructors(interfaceText);
    MplCompilerContext.DataConstructorTags.Clear();
    MplCompilerContext.DataConstructorTypes.Clear();
    MplCompilerContext.DataConstructorGroups.Clear();
    MplCompilerContext.DataConstructorArgumentTypes.Clear();
    MplCompilerContext.Constructors.Clear();
    MplCompilerContext.GeneratedTypes.Clear();
    MplCompilerContext.RecordFieldAliases.Clear();
    MplCompilerContext.FieldAliases.Clear();
    MplCompilerContext.FieldAliasTypeHints.Clear();
    foreach (var constructor in dataConstructors.Where(constructor => constructor.Tagged))
    {
        MplCompilerContext.DataConstructorTags[constructor.DisplayName] = constructor.TagValue;
        MplCompilerContext.DataConstructorTypes[constructor.DisplayName] =
            moduleName + "." + constructor.TypeName;
        MplCompilerContext.DataConstructorGroups[constructor.DisplayName] =
            moduleName + "." + constructor.TagGroupName;
    }
    foreach (Match import in Regex.Matches(interfaceText, @"(?m)^\s*import\s+([A-Za-z_][A-Za-z0-9_.]*);"))
    {
        var importedModule = import.Groups[1].Value;
        var moduleAssembly = importedModule.ToLowerInvariant();
        if (File.Exists(Path.Combine(install, moduleAssembly + ".dll")))
            MplCompilerContext.ImportedTypes.TryAdd(importedModule + ".values", moduleAssembly);
    }
    MplCompilerContext.ImportedTypes[moduleName + ".values"] = moduleName;
    MplCompilerContext.ImportedSourceReturnTypes.Clear();
    var moduleInterfaceAttributeType = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"))
        .GetType("Mpl.Run.ModuleInterfaceAttribute", throwOnError: true)!;
    foreach (var (importedType, assemblyName) in MplCompilerContext.ImportedTypes.ToArray())
    {
        if (!importedType.EndsWith(".values", StringComparison.Ordinal)) continue;
        var importedAssembly = Assembly.LoadFrom(Path.Combine(install, assemblyName + ".dll"));
        var type = importedAssembly.GetType(importedType, throwOnError: false);
        var moduleInterface = type?.GetCustomAttributes(moduleInterfaceAttributeType, inherit: false)
            .FirstOrDefault();
        var payload = moduleInterface?.GetType().GetProperty("Interface")?.GetValue(moduleInterface) as string;
        if (payload is null) continue;
        foreach (var constructor in ParseDeclaredDataConstructors(payload)
            .Where(constructor => constructor.Tagged))
        {
            var runtimeAssembly = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
            var runtimeConstructorTypeName = ResolveImportedDataConstructorType(
                constructor.DisplayName, install);
            var runtimeConstructorType = runtimeAssembly.GetType(
                runtimeConstructorTypeName, throwOnError: false);
            var importedConstructorType = importedAssembly.GetType(
                importedType[..^".values".Length] + "." + constructor.DisplayName,
                throwOnError: false);
            var constructorTypeName = runtimeConstructorType?.FullName
                ?? importedConstructorType?.FullName
                ?? runtimeConstructorTypeName;
            MplCompilerContext.DataConstructorTags.TryAdd(constructor.DisplayName, constructor.TagValue);
            MplCompilerContext.DataConstructorTypes.TryAdd(constructor.DisplayName,
                constructorTypeName);
            MplCompilerContext.DataConstructorGroups.TryAdd(constructor.DisplayName,
                importedType[..^7] + "." + constructor.TagGroupName);
            var qualifiedConstructor = importedType[..importedType.LastIndexOf('.')]
                + "." + constructor.DisplayName;
            MplCompilerContext.DataConstructorTags.TryAdd(qualifiedConstructor, constructor.TagValue);
            MplCompilerContext.DataConstructorTypes.TryAdd(qualifiedConstructor,
                constructorTypeName);
            MplCompilerContext.DataConstructorGroups.TryAdd(qualifiedConstructor,
                importedType[..importedType.LastIndexOf('.')] + "." + constructor.TagGroupName);
            var resolvedConstructorType = runtimeConstructorType ?? importedConstructorType;
            if (resolvedConstructorType is null) continue;
            var runtimeConstructors = resolvedConstructorType
                .GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(candidate => candidate.GetParameters().Length == constructor.ArgumentTypes.Count)
                .ToArray();
            var runtimeArguments = runtimeConstructors.Length == 1
                ? runtimeConstructors[0].GetParameters().Select(parameter => parameter.ParameterType).ToArray()
                : constructor.ArgumentTypes.ToArray();
            MplCompilerContext.DataConstructorArgumentTypes.TryAdd(qualifiedConstructor, runtimeArguments);
        }
        foreach (var declaration in payload.Split('\n'))
        {
            var separator = declaration.IndexOf(" :: ", StringComparison.Ordinal);
            var target = Regex.Match(declaration, "@ \"" + Regex.Escape(importedType[..^7])
                + "\\.([A-Za-z_$][A-Za-z0-9_.$]*)\"");
            if (separator < 0 || !target.Success) continue;
            var signature = declaration[(separator + 4)..];
            var foreign = signature.IndexOf(" @ ", StringComparison.Ordinal);
            if (foreign >= 0) signature = signature[..foreign];
            var returnType = SplitMplArrowType(signature.TrimEnd(';').Trim())
                .LastOrDefault();
            if (returnType is not null)
                MplCompilerContext.ImportedSourceReturnTypes[importedType[..^7] + "." + target.Groups[1].Value] = returnType;
        }
    }
    foreach (var typeName in new[] { "Mcd.DimVal", "Mcd.MatVal", "Mcd.NumVal", "Mpl.Run.Function", "Mpl.Run.DelegateFunction", "Mpl.Run.Cons", "Mpl.Run.Nul", "Mpl.Run.VecBuilder", "Mpl.Run.RuntimeOptions", "Mpl.Run.Primitive" })
        MplCompilerContext.ImportedTypes.TryAdd(typeName, "mplrun");
    MplCompilerContext.TypeMapImportedTypes.Clear();
    var sourceDirectory = new DirectoryInfo(Path.GetDirectoryName(sourcePath)!);
    var repoTypeMap = FindRepoTypeMap(sourceDirectory);
    if (repoTypeMap is not null)
    {
        foreach (var row in File.ReadLines(repoTypeMap).Skip(1))
        {
            var columns = row.Split(',');
            if (columns.Length < 2) continue;
            var assemblyName = Path.GetFileNameWithoutExtension(columns[0].Trim());
            var importedType = columns[1].Trim();
            if (assemblyName.Length > 0 && importedType.Contains('.', StringComparison.Ordinal)
                && File.Exists(Path.Combine(install, assemblyName + ".dll")))
                MplCompilerContext.TypeMapImportedTypes.TryAdd(importedType, assemblyName);
        }
    }
    var functions = new List<(string Name, string[] Args, string Body)>();
    var globals = new List<(string Name, string? TypeName, bool Static, string Expression)>();
    var declaredFields = new List<string>();
    MplExpr? updateBody = null;
    var cctorBeforeFunctions = false;
    var implementationLines = parts[1].Split('\n');
    for (var lineIndex = 0; lineIndex < implementationLines.Length; lineIndex++)
    {
        var line = implementationLines[lineIndex].Trim();
        if (line.Length == 0 || line.StartsWith("--", StringComparison.Ordinal)) continue;
        if (Regex.IsMatch(line,
            @"\Arepresentation\s+[A-Za-z_][A-Za-z0-9_]*\s*=\s*[A-Za-z_][A-Za-z0-9_.]*;\z",
            RegexOptions.CultureInvariant)) continue;
        if (line == "cctor-before-functions")
        {
            cctorBeforeFunctions = true;
            continue;
        }
        if (line.StartsWith("field ", StringComparison.Ordinal))
        {
            var fieldName = line[6..].Trim();
            if (fieldName.Length == 0 || fieldName.Any(char.IsWhiteSpace))
                throw new InvalidDataException($"Malformed Mpl field declaration: {line}");
            if (declaredFields.Contains(fieldName, StringComparer.Ordinal))
                throw new InvalidDataException($"Duplicate Mpl field declaration: {fieldName}");
            declaredFields.Add(fieldName);
            continue;
        }
        if (line.Contains(" :: ", StringComparison.Ordinal) && !line.Contains(" = ", StringComparison.Ordinal))
        {
            var split = line.IndexOf(" :: ", StringComparison.Ordinal);
            var methodName = line[..split].Trim();
            var sourceSignature = line[(split + 4)..].TrimEnd(';').Trim();
            var foreignTarget = Regex.Match(sourceSignature,
                "@ \\\"(?:\\[([^]]+)\\])?([A-Za-z_][A-Za-z0-9_.]*)::([A-Za-z_$][A-Za-z0-9_.$]*)\\\"$");
            if (methodName.StartsWith("imported ", StringComparison.Ordinal))
            {
                methodName = methodName[9..].Trim();
                if (!foreignTarget.Success)
                    throw new InvalidDataException($"Imported source signature for {methodName} requires an @ target.");
                sourceSignature = sourceSignature[..foreignTarget.Index].Trim();
            }
            var sourceTypes = SplitMplArrowType(sourceSignature);
            sourceSignatures[methodName] = sourceTypes.ToArray();
            signatures[methodName] = sourceTypes
                .Select(MapPrimitiveMplType).ToArray();
            if (foreignTarget.Success)
                MplCompilerContext.ImportedFunctionSignatures[foreignTarget.Groups[3].Value] =
                    sourceTypes.Select(MapPrimitiveMplType).ToArray();
            continue;
        }
        var separator = line.IndexOf(" = ", StringComparison.Ordinal);
        if (separator < 1 && line.EndsWith(" =", StringComparison.Ordinal))
            separator = line.Length - 2;
        if (separator < 1) throw new InvalidDataException($"Unsupported Mpl definition: {line}");
        var declaration = line[..separator].Trim();
        if (declaration == "update")
        {
            if (updateBody is not null) throw new InvalidDataException("Mpl source has more than one update body.");
            var expression = new StringBuilder(line[(separator + 3)..]);
            while (lineIndex + 1 < implementationLines.Length)
            {
                var next = implementationLines[lineIndex + 1].Trim();
                if (next.Length == 0 || next.StartsWith("--", StringComparison.Ordinal))
                {
                    lineIndex++;
                    continue;
                }
                if (next.StartsWith("field ", StringComparison.Ordinal)
                    || next.StartsWith("static ", StringComparison.Ordinal)
                    || (next.Contains(" :: ", StringComparison.Ordinal) && !next.Contains(" = ", StringComparison.Ordinal))
                    || (next.Contains(" = ", StringComparison.Ordinal)
                        && signatures.ContainsKey(next[..next.IndexOf(" = ", StringComparison.Ordinal)]
                            .Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "")))
                    break;
                expression.Append('\n').Append(next);
                lineIndex++;
            }
            updateBody = MplExpressionParser.Parse(expression.ToString());
            continue;
        }
        var isStatic = declaration.StartsWith("static ", StringComparison.Ordinal);
        if (isStatic) declaration = declaration[7..].TrimStart();
        var typeSeparator = declaration.IndexOf(" : ", StringComparison.Ordinal);
        if (typeSeparator >= 0)
        {
            globals.Add((declaration[..typeSeparator].Trim(), declaration[(typeSeparator + 3)..].Trim(), isStatic,
                line[(separator + 3)..]));
            continue;
        }
        var head = declaration.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (head.Length == 1)
        {
            globals.Add((head[0], null, isStatic, line[(separator + 3)..]));
            continue;
        }
        if (isStatic) throw new InvalidDataException("Static initializer declarations must name one field.");
        if (!signatures.TryGetValue(head[0], out var signature))
            throw new InvalidDataException($"No ModuleInterface signature for {head[0]} in: {line}");
        var arguments = head.Skip(1).ToArray();
        // Mpl exports can describe a curried value while this body implements only its first CLR-arity prefix.
        if (arguments.Length > signature.Length - 1)
            throw new InvalidDataException($"{head[0]} has {arguments.Length} source arguments but its interface has {signature.Length - 1}.");
        var functionBody = new StringBuilder(line.EndsWith(" =", StringComparison.Ordinal)
            ? "" : line[(separator + 3)..]);
        while (lineIndex + 1 < implementationLines.Length)
        {
            var next = implementationLines[lineIndex + 1].Trim();
            if (next.Length == 0 || next.StartsWith("--", StringComparison.Ordinal))
            {
                lineIndex++;
                continue;
            }
            if (next.StartsWith("field ", StringComparison.Ordinal)
                || next.StartsWith("static ", StringComparison.Ordinal)
                || (next.Contains(" :: ", StringComparison.Ordinal) && !next.Contains(" = ", StringComparison.Ordinal))
                || (next.EndsWith(" =", StringComparison.Ordinal)
                    || (next.Contains(" = ", StringComparison.Ordinal)
                        && signatures.ContainsKey(next[..next.IndexOf(" = ", StringComparison.Ordinal)]
                            .Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? ""))))
                break;
            functionBody.Append('\n').Append(next);
            lineIndex++;
        }
        functions.Add((head[0], arguments, functionBody.ToString()));
    }

    var functionNames = functions.Select(function => function.Name).ToHashSet(StringComparer.Ordinal);
    foreach (Match partialApplication in Regex.Matches(parts[1],
        Regex.Escape(moduleName) + @"\.values\.([A-Za-z_$][A-Za-z0-9_$]*?)([0-9]+)\b"))
    {
        var fieldName = partialApplication.Groups[1].Value + partialApplication.Groups[2].Value;
        var functionName = partialApplication.Groups[1].Value;
        if (functionNames.Contains(functionName)
            && !globals.Any(global => global.Name == fieldName)
            && !declaredFields.Contains(fieldName, StringComparer.Ordinal))
            globals.Add((fieldName, "Mpl.Object", true, "delegate " + functionName));
    }

    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var moduleTextCtor = runtime.GetType("Mpl.Run.ModuleTextAttribute", throwOnError: true)!
        .GetConstructor([typeof(string)]) ?? throw new MissingMethodException("ModuleTextAttribute..ctor(string)");
    var moduleInterfaceCtor = runtime.GetType("Mpl.Run.ModuleInterfaceAttribute", throwOnError: true)!
        .GetConstructor([typeof(string)]) ?? throw new MissingMethodException("ModuleInterfaceAttribute..ctor(string)");
    var assembly = CreateAssembly(project);
    var module = assembly.DefineDynamicModule(Path.GetFileName(outputPath));
    var values = module.DefineType(project + ".values", TypeAttributes.Public | TypeAttributes.Class);
    SetStringAttribute(values, moduleTextCtor, "");
    SetStringAttribute(values, moduleInterfaceCtor, interfaceText);
    AddMirrorOf(values, moduleName + ".values, " + moduleName);

    var fieldNames = declaredFields.Concat(globals.Select(global => global.Name))
        .Distinct(StringComparer.Ordinal).ToArray();
    var fields = fieldNames.ToDictionary(name => name,
        name =>
        {
            var declaration = globals.FirstOrDefault(global => global.Name == name);
            var fieldType = declaration.Name is not null
                ? MapGlobalFieldType(declaration.TypeName, install) : typeof(object);
            return values.DefineField(name, fieldType, FieldAttributes.Public | FieldAttributes.Static);
        }, StringComparer.Ordinal);
    MplCompilerContext.Fields.Clear();
    foreach (var (name, field) in fields) MplCompilerContext.Fields.Add(name, field);

    var update = values.DefineMethod("Update", MethodAttributes.Public | MethodAttributes.Static,
        typeof(void), Type.EmptyTypes);
    var initializer = cctorBeforeFunctions
        ? values.DefineConstructor(MethodAttributes.Public | MethodAttributes.Static,
            CallingConventions.Standard, Type.EmptyTypes)
        : null;
    var initializerIl = initializer?.GetILGenerator();
    var methods = new Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder>(StringComparer.Ordinal);
    foreach (var function in functions)
    {
        var signature = signatures[function.Name];
        methods.Add(function.Name, values.DefineMethod(function.Name, MethodAttributes.Public | MethodAttributes.Static,
            signature[^1], signature[..function.Args.Length]));
    }
    var updateIl = update.GetILGenerator();
    var noLocals = new Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder>(StringComparer.Ordinal);
    var noAliases = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        ["ObjectArray"] = typeof(object[]),
    };
    var declaredOriginalTypes = FindOriginalModuleTypes(sourcePath, moduleName);
    foreach (var constructor in dataConstructors.Where(constructor =>
        declaredOriginalTypes.Contains(moduleName + "." + constructor.TypeName)))
    {
        var generatedType = DefineDataConstructorType(module, "Quire." + moduleName, moduleName,
            constructor, install);
        MplCompilerContext.GeneratedTypes[constructor.TypeName] = generatedType;
        noAliases[constructor.TypeName] = generatedType;
        if (constructor.FieldNames is { Count: > 0 } recordFields)
            MplCompilerContext.RecordFieldAliases[constructor.TypeName] = recordFields
                .Select((fieldName, index) => (fieldName, MemberName: "Field" + (index + 1)))
                .ToDictionary(pair => pair.fieldName, pair => pair.MemberName, StringComparer.Ordinal);
    }
    if (updateBody is not null)
        EmitUpdateStatements(updateBody, updateIl, noLocals, methods, noAliases, install);
    else foreach (var global in globals.Where(global => !global.Static))
    {
        var expression = MplExpressionParser.Parse(global.Expression);
        EmitValue(expression, updateIl, noLocals, [],
            new Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder>(StringComparer.Ordinal),
            noAliases, install);
        BoxValueIfNeeded(expression, updateIl, noLocals, noAliases);
        updateIl.Emit(OpCodes.Stsfld, fields[global.Name]);
    }
    updateIl.Emit(OpCodes.Ret);
    foreach (var function in functions)
    {
        var signature = signatures[function.Name];
        var method = methods[function.Name];
        MplCompilerContext.SourceTypeNameHints = function.Args.Select((name, index) =>
                (name, TypeName: sourceSignatures[function.Name][index]))
            .ToDictionary(pair => pair.name, pair => pair.TypeName, StringComparer.Ordinal);
        MplCompilerContext.SourceTypeHints = function.Args.Select((name, index) =>
                (name, Type: MapMplCompileTimeType(sourceSignatures[function.Name][index], install)))
            .ToDictionary(pair => pair.name, pair => pair.Type, StringComparer.Ordinal);
        var il = method.GetILGenerator();
        var body = MplExpressionParser.Parse(function.Body);
        var sharedCaseReturnName = function.Args.FirstOrDefault(argument => CaseReturnCount(body, argument) > 1);
        if (sharedCaseReturnName is not null)
        {
            var entry = il.DefineLabel();
            var sharedReturn = il.DefineLabel();
            var sharedValue = il.DeclareLocal(typeof(object));
            il.Emit(OpCodes.Br, entry);
            il.MarkLabel(sharedReturn);
            il.Emit(OpCodes.Ldloc, sharedValue);
            il.Emit(OpCodes.Ret);
            il.MarkLabel(entry);
            MplCompilerContext.SharedCaseDefaultReturn = sharedCaseReturnName;
            MplCompilerContext.SharedCaseDefaultReturnLabel = sharedReturn;
            MplCompilerContext.SharedCaseDefaultReturnLocal = sharedValue;
        }
        var sharedArgumentReturn = signature[^1] == typeof(object)
            && CaseReturnCount(body, function.Args.FirstOrDefault() ?? "") > 1
            && CaseTailCalls(body).Any(call => call.Function is MplVariable target && target.Name == function.Name)
            ? function.Args[0] : null;
        if (sharedArgumentReturn is not null)
        {
            var entry = il.DefineLabel();
            var sharedReturn = il.DefineLabel();
            il.Emit(OpCodes.Br, entry);
            il.MarkLabel(sharedReturn);
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ret);
            il.MarkLabel(entry);
            MplCompilerContext.SharedArgumentReturnSlot = il.DeclareLocal(typeof(object));
            MplCompilerContext.SharedArgumentReturn = sharedArgumentReturn;
            MplCompilerContext.SharedArgumentReturnLabel = sharedReturn;
        }
        var repeatedTail = FindRepeatedTailCall(body);
        if (repeatedTail is { } shared)
        {
            var entry = il.DefineLabel();
            var returnSlot = il.DeclareLocal(typeof(object));
            var sharedLabel = il.DefineLabel();
            il.Emit(OpCodes.Br, entry);
            MplCompilerContext.SharedTailCall = new(shared.Key, shared.Call, sharedLabel, returnSlot);
            il.MarkLabel(sharedLabel);
            EmitCall(shared.Call, il, new(StringComparer.Ordinal), function.Args, methods, noAliases, install, tail: true);
            il.Emit(OpCodes.Ret);
            il.MarkLabel(entry);
            MplCompilerContext.SharedTailCall = new(shared.Key, shared.Call, sharedLabel, returnSlot);
        }
        var repeatedCaseTail = HasLocalSharedCaseTailCall(body, methods)
            ? null : FindRepeatedCaseTailCall(body, methods);
        if (repeatedCaseTail is { } sharedJoin)
        {
            var entry = il.DefineLabel();
            var joinLabel = il.DefineLabel();
            il.Emit(OpCodes.Br, entry);
            il.MarkLabel(joinLabel);
            var joinParameters = sharedJoin.Method.GetParameters();
            var joinArguments = joinParameters.Select(parameter => il.DeclareLocal(parameter.ParameterType)).ToArray();
            for (var index = joinArguments.Length - 1; index >= 0; index--)
                il.Emit(OpCodes.Stloc, joinArguments[index]);
            foreach (var joinArgument in joinArguments) il.Emit(OpCodes.Ldloc, joinArgument);
            il.Emit(OpCodes.Tailcall);
            il.Emit(sharedJoin.Method.IsStatic ? OpCodes.Call : OpCodes.Callvirt, sharedJoin.Method);
            il.Emit(OpCodes.Ret);
            il.MarkLabel(entry);
            MplCompilerContext.SharedTailJoin = new(sharedJoin.Call, sharedJoin.Method, joinLabel, FallThrough: false);
        }
        var shareNullExit = (body is MplCaseTag outerCase && outerCase.Default is MplNull
            && outerCase.Arms.Any(arm => arm.Body is MplCaseTag { Default: MplNull }))
            || (CountNullReturns(body) > 1 && IsNullBooleanTree(body));
        var hasSelfTailCall = CaseTailCalls(body).Any(call => call.Function is MplVariable target
            && target.Name == function.Name);
        var useNullSlotForCaseTree = shareNullExit && !IsNullBooleanTree(body) && hasSelfTailCall;
        if (shareNullExit)
        {
            var entry = il.DefineLabel();
            var nullReturn = il.DefineLabel();
            var nullReturnSlot = IsNullBooleanTree(body) || useNullSlotForCaseTree
                ? il.DeclareLocal(typeof(object)) : null;
            il.Emit(OpCodes.Br, entry);
            il.MarkLabel(nullReturn);
            il.Emit(OpCodes.Ldnull);
            il.Emit(OpCodes.Ret);
            il.MarkLabel(entry);
            MplCompilerContext.SharedNullReturn = nullReturn;
            MplCompilerContext.SharedNullReturnSlot = nullReturnSlot;
            MplCompilerContext.SharedNullReturnUsesSlotForCases = useNullSlotForCaseTree;
        }
        EmitReturningExpression(body, il,
            new Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder>(StringComparer.Ordinal),
            function.Args, methods,
            new Dictionary<string, Type>(StringComparer.Ordinal), install, function.Name, signature[^1]);
        MplCompilerContext.SharedNullReturn = null;
        MplCompilerContext.SharedNullReturnSlot = null;
        MplCompilerContext.SharedNullReturnUsesSlotForCases = false;
        MplCompilerContext.SharedArgumentReturn = null;
        MplCompilerContext.SharedArgumentReturnLabel = null;
        MplCompilerContext.SharedArgumentReturnSlot = null;
        MplCompilerContext.SharedTailCall = null;
        MplCompilerContext.SharedTailJoin = null;
        MplCompilerContext.SharedCaseDefaultReturn = null;
        MplCompilerContext.SharedCaseDefaultReturnLabel = null;
        MplCompilerContext.SharedCaseDefaultReturnLocal = null;
    }
    initializer ??= values.DefineConstructor(MethodAttributes.Public | MethodAttributes.Static,
        CallingConventions.Standard, Type.EmptyTypes);
    initializerIl ??= initializer.GetILGenerator();
    foreach (var global in globals.Where(global => global.Static))
    {
        var expression = MplExpressionParser.Parse(global.Expression);
        MplCompilerContext.EmitRawDelegate = fields[global.Name].FieldType == typeof(Delegate);
        EmitValue(expression, initializerIl, noLocals, [], methods, noAliases, install);
        MplCompilerContext.EmitRawDelegate = false;
        BoxValueIfNeeded(expression, initializerIl, noLocals, noAliases);
        initializerIl.Emit(OpCodes.Stsfld, fields[global.Name]);
    }
    initializerIl.Emit(OpCodes.Call, update);
    initializerIl.Emit(OpCodes.Ret);
    values.CreateType();
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    assembly.Save(outputPath);
}

static string? FindRepoTypeMap(DirectoryInfo? directory)
{
    for (; directory is not null; directory = directory.Parent)
    {
        var candidate = Path.Combine(directory.FullName, "docs", "mirror", "type-map.csv");
        if (File.Exists(candidate)) return candidate;
    }
    return null;
}

static HashSet<string> FindOriginalModuleTypes(string sourcePath, string moduleName)
{
    var typeMap = FindRepoTypeMap(new DirectoryInfo(Path.GetDirectoryName(sourcePath)!));
    if (typeMap is null) return new(StringComparer.Ordinal);
    var assemblyName = moduleName.ToLowerInvariant() + ".dll";
    return File.ReadLines(typeMap).Skip(1)
        .Select(line => line.Split(','))
        .Where(columns => columns.Length > 1
            && Path.GetFileName(columns[0].Trim()).Equals(assemblyName, StringComparison.OrdinalIgnoreCase))
        .Select(columns => columns[1].Trim())
        .ToHashSet(StringComparer.Ordinal);
}

static Type MapGlobalFieldType(string? sourceType, string install)
{
    if (sourceType == "System.Delegate") return typeof(Delegate);
    if (sourceType is null or "Mpl.Object" or "System.Object") return typeof(object);
    if (sourceType is "Mcd.NumVal" or "Mcd.DimVal" or "Mcd.MatVal")
        return Assembly.LoadFrom(Path.Combine(install, "mplrun.dll")).GetType(sourceType, throwOnError: true)!;
    return MapPrimitiveMplType(sourceType);
}

static Type ResolveImportedType(string typeName, string install) => ResolveImportedTypes(typeName, install)
    .Distinct().SingleOrDefault() ?? throw new TypeLoadException($"Imported type {typeName} did not match an @-mapped import.");

static MethodInfo ResolveUnqualifiedImportedFunction(string methodName, int argumentCount, string install)
{
    var candidates = MplCompilerContext.ImportedTypes
        .Where(pair => pair.Key.EndsWith(".values", StringComparison.Ordinal))
        .Select(pair => Assembly.LoadFrom(Path.Combine(install, pair.Value + ".dll"))
            .GetType(pair.Key, throwOnError: false))
        .Where(type => type is not null)
        .SelectMany(type => type!.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
        .Where(method => method.Name == methodName && method.GetParameters().Length == argumentCount)
        .ToArray();
    return candidates.Length == 1 ? candidates[0]
        : throw new MissingMethodException($"Unqualified imported Mpl function {methodName}/{argumentCount} resolved to {candidates.Length} candidates: {string.Join("; ", candidates.Select(candidate => candidate.ToString()))}");
}

static string ResolveImportedDataConstructorType(string constructorName, string install)
{
    var runtimeName = constructorName switch
    {
        "Cons" => "SCons",
        "IntCon" => "int_constant",
        "RealCon" => "real_constant",
        "StrCon" => "str_constant",
        "CharCon" => "char_constant",
        "Key" => "Keyword",
        _ => constructorName,
    };
    return "Mpl.Run." + runtimeName;
}

static Dictionary<string, Type[]> ParseMplSignatures(string interfaceText)
{
    var result = new Dictionary<string, Type[]>(StringComparer.Ordinal);
    foreach (var raw in interfaceText.Split('\n'))
    {
        var line = raw.Trim();
        var separator = line.IndexOf(" :: ", StringComparison.Ordinal);
        if (separator < 0) continue;
        var name = line[..separator].Trim().Trim('(', ')');
        var signature = line[(separator + 4)..];
        var foreign = signature.IndexOf(" @ ", StringComparison.Ordinal);
        if (foreign >= 0) signature = signature[..foreign];
        signature = signature.TrimEnd(';').Trim();
        var pieces = SplitMplArrowType(signature);
        result[name] = pieces.Select(MapPrimitiveMplType).ToArray();
    }
    return result;
}

static Dictionary<string, string[]> ParseMplSourceSignatures(string interfaceText)
{
    var result = new Dictionary<string, string[]>(StringComparer.Ordinal);
    foreach (var raw in interfaceText.Split('\n'))
    {
        var line = raw.Trim();
        var separator = line.IndexOf(" :: ", StringComparison.Ordinal);
        if (separator < 0) continue;
        var name = line[..separator].Trim().Trim('(', ')');
        var signature = line[(separator + 4)..];
        var foreign = signature.IndexOf(" @ ", StringComparison.Ordinal);
        if (foreign >= 0) signature = signature[..foreign];
        result[name] = SplitMplArrowType(signature.TrimEnd(';').Trim()).ToArray();
    }
    return result;
}

static Type MapMplCompileTimeType(string sourceType, string install)
{
    var aliasName = sourceType[(sourceType.LastIndexOf('.') + 1)..];
    if (MplCompilerContext.GeneratedTypes.TryGetValue(aliasName, out var generatedType))
        return generatedType;
    if (MplCompilerContext.SourceTypeAliases.TryGetValue(aliasName, out var alias) && alias != sourceType)
        return MapMplCompileTimeType(alias, install);
    if (sourceType is "Mcd.MatVal" or "Mcd.NumVal" or "Mcd.DimVal")
        return Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"))
            .GetType(sourceType, throwOnError: true)!;
    if (sourceType == "Mpl.String") return typeof(string);
    if (sourceType.Contains("->", StringComparison.Ordinal)
        || sourceType == "Mpl.Run.Function")
        return Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"))
            .GetType("Mpl.Run.Function", throwOnError: true)!;
    var imported = ResolveImportedTypes(sourceType, install);
    if (imported.Length == 1) return imported[0];
    return MapPrimitiveMplType(sourceType);
}

static bool IsMplValueType(Type type) =>
    type is not System.Reflection.Emit.Quire.Mpl.TypeBuilder && type.IsValueType;

static Type ResolveMplLocalType(string sourceType, IReadOnlyDictionary<string, Type> aliases, string install)
{
    if (aliases.TryGetValue(sourceType, out var alias)) return alias;
    if (sourceType is "Mpl.String" or "System.String") return typeof(string);
    if (sourceType == "Mpl.U4") return typeof(uint);
    if (sourceType is "Mpl.String[]" or "System.String[]") return typeof(string[]);
    if (sourceType is "Mcd.MatVal" or "Mcd.NumVal" or "Mcd.DimVal")
        return Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"))
            .GetType(sourceType, throwOnError: true)!;
    if (sourceType is "Function" or "Mpl.Run.Function")
        return Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"))
            .GetType("Mpl.Run.Function", throwOnError: true)!;
    var shortName = sourceType[(sourceType.LastIndexOf('.') + 1)..];
    if (MplCompilerContext.GeneratedTypes.TryGetValue(shortName, out var generatedType))
        return generatedType;
    if (MplCompilerContext.SourceTypeAliases.TryGetValue(shortName, out var sourceAlias)
        && sourceAlias != sourceType)
        return MapMplCompileTimeType(sourceAlias, install);
    var importedTypes = ResolveImportedTypes(sourceType, install);
    if (importedTypes.Length == 1) return importedTypes[0];
    return MapPrimitiveMplType(sourceType);
}

static IReadOnlyList<string> SplitMplArrowType(string signature)
{
    var pieces = new List<string>();
    var start = 0;
    var depth = 0;
    for (var i = 0; i < signature.Length - 1; i++)
    {
        if (signature[i] == '(') depth++;
        else if (signature[i] == ')') depth--;
        else if (depth == 0 && signature[i] == '-' && signature[i + 1] == '>')
        {
            pieces.Add(signature[start..i].Trim().Trim('(', ')'));
            start = i + 2;
            i++;
        }
    }
    pieces.Add(signature[start..].Trim().Trim('(', ')'));
    return pieces;
}

static void CompilePrimitiveModule(string interfaceText,
    IReadOnlyList<(string Name, string[] Args, string Expression)> functions,
    string outputPath, string install, string project)
{
    var signatures = new Dictionary<string, Type[]>(StringComparer.Ordinal);
    foreach (var line in interfaceText.Split('\n').Select(line => line.Trim()))
    {
        var split = line.IndexOf(" :: ", StringComparison.Ordinal);
        if (split < 0) continue;
        var name = line[..split].Trim().Trim('(', ')');
        var body = line[(split + 4)..];
        var foreign = body.IndexOf(" @ ", StringComparison.Ordinal);
        if (foreign >= 0) body = body[..foreign];
        var pieces = body.TrimEnd(';').Split("->", StringSplitOptions.TrimEntries);
        signatures[name] = pieces.Select(MapPrimitiveMplType).ToArray();
    }

    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var moduleTextCtor = runtime.GetType("Mpl.Run.ModuleTextAttribute", throwOnError: true)!
        .GetConstructor([typeof(string)]) ?? throw new MissingMethodException("ModuleTextAttribute..ctor(string)");
    var moduleInterfaceCtor = runtime.GetType("Mpl.Run.ModuleInterfaceAttribute", throwOnError: true)!
        .GetConstructor([typeof(string)]) ?? throw new MissingMethodException("ModuleInterfaceAttribute..ctor(string)");
    var assembly = CreateAssembly(project);
    var module = assembly.DefineDynamicModule(Path.GetFileName(outputPath));
    var values = module.DefineType(project + ".values", TypeAttributes.Public | TypeAttributes.Class);
    SetStringAttribute(values, moduleTextCtor, "");
    SetStringAttribute(values, moduleInterfaceCtor, interfaceText);
    AddMirrorOf(values, "MplPrimitives.values, MplPrimitives");

    var update = values.DefineMethod("Update", MethodAttributes.Public | MethodAttributes.Static,
        typeof(void), Type.EmptyTypes);
    update.GetILGenerator().Emit(OpCodes.Ret);
    foreach (var function in functions)
    {
        if (!signatures.TryGetValue(function.Name, out var types) || types.Length != function.Args.Length + 1)
            throw new InvalidDataException($"No matching Mpl signature for {function.Name}.");
        var parameters = types[..^1];
        var method = values.DefineMethod(function.Name, MethodAttributes.Public | MethodAttributes.Static,
            types[^1], parameters);
        var aliases = new Dictionary<string, Type>(StringComparer.Ordinal);
        for (var index = 0; index < function.Args.Length; index++) aliases.Add(function.Args[index], parameters[index]);
        var expression = MplExpressionParser.Parse(function.Expression);
        EmitReturningExpression(expression, method.GetILGenerator(),
            new Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder>(StringComparer.Ordinal),
            function.Args, new Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder>(StringComparer.Ordinal),
            aliases, install, function.Name, types[^1]);
    }
    var initializer = values.DefineConstructor(MethodAttributes.Public | MethodAttributes.Static,
        CallingConventions.Standard, Type.EmptyTypes);
    var initializerIl = initializer.GetILGenerator();
    initializerIl.Emit(OpCodes.Call, update);
    initializerIl.Emit(OpCodes.Ret);
    values.CreateType();
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    assembly.Save(outputPath);
}

static Type MapPrimitiveMplType(string sourceType)
{
    if (sourceType.Contains("->", StringComparison.Ordinal)) return typeof(object);
    var typeName = Regex.Match(sourceType, @"\A[A-Za-z_][A-Za-z0-9_.]*", RegexOptions.CultureInvariant).Value;
    return typeName switch
    {
        "Mpl.I4" => typeof(int),
        "Mpl.U4" => typeof(uint),
        "Mpl.ObjectArray" => typeof(object[]),
        "Mpl.F8" => typeof(double),
        "McdRun.I" => typeof(int),
        "McdRun.T" => typeof(double),
        "McdRun.O" => typeof(int),
        _ when sourceType.Contains("Mpl.I4", StringComparison.Ordinal) => typeof(int),
        _ when sourceType.Contains("Mpl.F8", StringComparison.Ordinal) => typeof(double),
        _ => typeof(object),
    };
}

static void EmitExternalStaticField(MplILGenerator il, string qualifiedName, string install)
{
    var field = ResolveExternalField(qualifiedName, install);
    il.Emit(OpCodes.Ldsfld, field);
}

static FieldInfo ResolveExternalField(string qualifiedName, string install)
{
    var split = qualifiedName.LastIndexOf('.');
    if (split < 1) throw new InvalidDataException($"Expected module.field: {qualifiedName}");
    var typeName = qualifiedName[..split];
    var fieldName = qualifiedName[(split + 1)..];
    if (typeName == MplCompilerContext.CurrentModuleName + ".values"
        && MplCompilerContext.Fields.TryGetValue(fieldName, out var localField))
        return localField;
    var types = ResolveImportedTypes(typeName, install);
    if (types.Length == 0)
    {
        var assembly = Assembly.LoadFrom(Path.Combine(install, typeName + ".dll"));
        types = [assembly.GetType(typeName + ".values", throwOnError: true)!];
    }
    var type = types.Single();
    return type.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new MissingFieldException($"{type.FullName}.{fieldName} (UTF-16: {string.Join("-", fieldName.Select(character => ((int)character).ToString("X4")))}); similar fields: "
            + string.Join(", ", type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                .Where(candidate => candidate.Name.StartsWith("mc_", StringComparison.Ordinal)).Select(candidate => candidate.Name).Take(12)));
}

static MethodInfo ResolveExternalMethod(string qualifiedName, int parameterCount, string install)
{
    var parts = qualifiedName.Split('.', 2);
    if (parts.Length != 2) throw new InvalidDataException($"Expected module.method: {qualifiedName}");
    var assembly = Assembly.LoadFrom(Path.Combine(install, parts[0] + ".dll"));
    var type = assembly.GetType(parts[0] + ".values", throwOnError: true)!;
    var method = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
        .SingleOrDefault(candidate => candidate.Name == parts[1]
            && candidate.GetParameters().Length == parameterCount
            && candidate.GetParameters().All(parameter => parameter.ParameterType == typeof(object)));
    return method ?? throw new MissingMethodException(type.FullName, parts[1]);
}

static void SetStringAttribute(System.Reflection.Emit.Quire.Mpl.TypeBuilder type,
    ConstructorInfo constructor, string value)
{
    var bytes = Encoding.UTF8.GetBytes(value);
    using var blob = new MemoryStream();
    blob.WriteByte(1);
    blob.WriteByte(0);
    if (bytes.Length < 0x80)
    {
        blob.WriteByte((byte)bytes.Length);
    }
    else if (bytes.Length < 0x4000)
    {
        blob.WriteByte((byte)((bytes.Length >> 8) | 0x80));
        blob.WriteByte((byte)bytes.Length);
    }
    else if (bytes.Length <= 0x1fffffff)
    {
        blob.WriteByte((byte)((bytes.Length >> 24) | 0xc0));
        blob.WriteByte((byte)(bytes.Length >> 16));
        blob.WriteByte((byte)(bytes.Length >> 8));
        blob.WriteByte((byte)bytes.Length);
    }
    else
    {
        throw new InvalidDataException("Custom-attribute string exceeds the CLI length limit.");
    }
    blob.Write(bytes);
    type.SetCustomAttribute(constructor, blob.ToArray());
}

static string ParseInterfaceModuleName(string interfaceText)
{
    var match = Regex.Match(interfaceText, "\\Amodule ([A-Za-z_][A-Za-z0-9_]*) \\(", RegexOptions.CultureInvariant);
    if (!match.Success || !interfaceText.Contains(" where\n{\n", StringComparison.Ordinal)
        || !interfaceText.EndsWith("\n}", StringComparison.Ordinal))
        throw new InvalidDataException("Expected a brace-bodied Mpl module interface.");
    var declarations = interfaceText.Split('\n').Skip(2).SkipLast(1)
        .Select(line => line.Trim()).Where(line => line.Length > 0).ToList();
    var inlineBodyDepth = 0;
    foreach (var line in declarations)
    {
        if (inlineBodyDepth > 0)
        {
            inlineBodyDepth += line.Count(character => character == '(') - line.Count(character => character == ')');
            continue;
        }
        var bodyMarker = line.IndexOf(" = ", StringComparison.Ordinal);
        if (line.Contains(" :: ", StringComparison.Ordinal) && bodyMarker >= 0)
        {
            inlineBodyDepth = line[(bodyMarker + 3)..].Count(character => character == '(')
                - line[(bodyMarker + 3)..].Count(character => character == ')');
            continue;
        }
        if (!line.StartsWith("import ", StringComparison.Ordinal)
            && !line.StartsWith("data ", StringComparison.Ordinal)
            && !line.StartsWith("type ", StringComparison.Ordinal)
            && !line.StartsWith("dimension ", StringComparison.Ordinal)
            && !Regex.IsMatch(line, @"\A(?:infix(?:l|r)?|inline|suffix)\s+[0-9]+\s+.+;\z", RegexOptions.CultureInvariant)
            && !line.StartsWith("|", StringComparison.Ordinal)
            && !line.Contains(" :: ", StringComparison.Ordinal))
            throw new InvalidDataException("Interface-only sources support imports, data declarations, and signatures only.");
    }
    if (declarations.Any(line => line.Contains(" = ", StringComparison.Ordinal)
        && !line.StartsWith("data ", StringComparison.Ordinal)
        && !line.StartsWith("type ", StringComparison.Ordinal)
        && !line.Contains(" :: ", StringComparison.Ordinal)))
        throw new InvalidDataException("Interface-only modules cannot contain value definitions.");
    return match.Groups[1].Value;
}

static void CompileHashtable(MplModule program, string output, string install)
{
    Require(program, "Update", "() = ()");
    Require(program, "mlookupInv", "table key = hlookup (Map.Field2 table) key");
    var assembly = CreateAssembly("Quire.Mpl.Modules");
    var module = assembly.DefineDynamicModule("Quire.Mpl.Modules.dll");
    var values = module.DefineType("Quire.Hashtable.values", TypeAttributes.Public | TypeAttributes.Class);
    AddMirrorOf(values, "Hashtable.values, Hashtable");
    var mapHashSet = values.DefineField("$$5d_64c00f80", typeof(object), FieldAttributes.Public | FieldAttributes.Static);
    MplCompilerContext.Fields["$$5d_64c00f80"] = mapHashSet;
    var dAllowType = module.DefineType("Quire.Hashtable.DAllow", TypeAttributes.Public | TypeAttributes.Class);
    AddMirrorOf(dAllowType, "Hashtable.DAllow, Hashtable");
    var dAllowSingleton = dAllowType.DefineField("singleton", dAllowType, FieldAttributes.Public | FieldAttributes.Static);
    var dAllowCtor = dAllowType.DefineConstructor(MethodAttributes.Public | MethodAttributes.HideBySig
        | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, CallingConventions.Standard, Type.EmptyTypes);
    dAllowCtor.GetILGenerator().Emit(OpCodes.Ldarg_0);
    dAllowCtor.GetILGenerator().Emit(OpCodes.Call, typeof(object).GetConstructor(Type.EmptyTypes)!);
    dAllowCtor.GetILGenerator().Emit(OpCodes.Ret);
    var dAllowInitializer = dAllowType.DefineConstructor(MethodAttributes.Public | MethodAttributes.Static,
        CallingConventions.Standard, Type.EmptyTypes);
    dAllowInitializer.GetILGenerator().Emit(OpCodes.Newobj, dAllowCtor);
    dAllowInitializer.GetILGenerator().Emit(OpCodes.Stsfld, dAllowSingleton);
    dAllowInitializer.GetILGenerator().Emit(OpCodes.Ret);
    var mapType = module.DefineType("Quire.Hashtable.Map", TypeAttributes.Public | TypeAttributes.Class);
    var field1 = mapType.DefineField("Field1", typeof(object), FieldAttributes.Public);
    var field2 = mapType.DefineField("Field2", typeof(object), FieldAttributes.Public);
    var mapCtor = mapType.DefineConstructor(MethodAttributes.Public | MethodAttributes.HideBySig
        | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, CallingConventions.Standard,
        [typeof(object), typeof(object)]);
    MplCompilerContext.Constructors["Map"] = mapCtor;
    var mapCtorIl = mapCtor.GetILGenerator();
    mapCtorIl.Emit(OpCodes.Ldarg_0);
    mapCtorIl.Emit(OpCodes.Call, typeof(object).GetConstructor(Type.EmptyTypes)!);
    mapCtorIl.Emit(OpCodes.Ldarg_0);
    mapCtorIl.Emit(OpCodes.Ldarg_1);
    mapCtorIl.Emit(OpCodes.Stfld, field1);
    mapCtorIl.Emit(OpCodes.Ldarg_0);
    mapCtorIl.Emit(OpCodes.Ldarg_2);
    mapCtorIl.Emit(OpCodes.Stfld, field2);
    mapCtorIl.Emit(OpCodes.Ret);
    AddMirrorOf(mapType, "Hashtable.Map, Hashtable");
    var update = values.DefineMethod("Update", MethodAttributes.Public | MethodAttributes.Static,
        typeof(void), Type.EmptyTypes);
    update.GetILGenerator().Emit(OpCodes.Ret);
    var hlookup = values.DefineMethod("hlookup", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object)]);
    CompileExpressionBody(program, "hlookup", hlookup, install);
    var mlookupInv = values.DefineMethod("mlookupInv", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object)]);
    var il = mlookupInv.GetILGenerator();
    var valueLocal = il.DeclareLocal(typeof(object));
    var mapLocal = il.DeclareLocal(mapType);
    il.Emit(OpCodes.Ldarg_0);
    il.Emit(OpCodes.Stloc, valueLocal);
    il.Emit(OpCodes.Ldloc, valueLocal);
    il.Emit(OpCodes.Stloc, mapLocal);
    il.Emit(OpCodes.Ldloc, mapLocal);
    il.Emit(OpCodes.Ldfld, field2);
    il.Emit(OpCodes.Ldarg_1);
    il.Emit(OpCodes.Tailcall);
    il.Emit(OpCodes.Call, hlookup);
    il.Emit(OpCodes.Ret);
    var mlookup = values.DefineMethod("mlookup", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object)]);
    var blookupInv = values.DefineMethod("blookupInv", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object)]);
    var blookup = values.DefineMethod("blookup", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object)]);
    var safeAdd = values.DefineMethod("safe_add", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object), typeof(object)]);
    var addWithCheck = values.DefineMethod("add_with_check", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object), typeof(object), typeof(object)]);
    var localMethods = new Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder>(StringComparer.Ordinal)
    {
        ["hlookup"] = hlookup,
        ["safe_add"] = safeAdd,
        ["add_with_check"] = addWithCheck,
    };
    CompileExpressionBody(program, "safe_add", safeAdd, install, localMethods);
    CompileExpressionBody(program, "add_with_check", addWithCheck, install, localMethods);
    var addEntries = values.DefineMethod("add_entries", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object), typeof(object)]);
    var makeMap = values.DefineMethod("make_map", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object)]);
    var makeManyToOne = values.DefineMethod("make_many_to_one_map", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object)]);
    var makeBijective = values.DefineMethod("make_bijective_map", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object)]);
    localMethods["add_entries"] = addEntries;
    localMethods["make_map"] = makeMap;
    var aliases = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        ["array"] = typeof(object[]),
        ["Map"] = mapType,
        ["int"] = typeof(int),
        ["Hashtable"] = typeof(System.Collections.Hashtable),
        ["DAllow"] = dAllowType,
    };
    CompileExpressionBody(program, "mlookup", mlookup, install, localMethods, aliases);
    CompileExpressionBody(program, "blookupInv", blookupInv, install, localMethods, aliases);
    CompileExpressionBody(program, "blookup", blookup, install, localMethods, aliases);
    CompileExpressionBody(program, "add_entries", addEntries, install, localMethods, aliases);
    CompileExpressionBody(program, "make_map", makeMap, install, localMethods, aliases);
    CompileExpressionBody(program, "make_many_to_one_map", makeManyToOne, install, localMethods, aliases);
    CompileExpressionBody(program, "make_bijective_map", makeBijective, install, localMethods, aliases);
    var hashSetContains = values.DefineMethod("hash_set_contains", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object), typeof(object)]);
    CompileExpressionBody(program, "hash_set_contains", hashSetContains, install, localMethods);
    var makeHashMap = values.DefineMethod("make_hash_map", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object)]);
    CompileExpressionBody(program, "make_hash_map", makeHashMap, install, localMethods, aliases);
    var makeHashSet = values.DefineMethod("make_hash_set", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object)]);
    localMethods["make_hash_map"] = makeHashMap;
    CompileExpressionBody(program, "make_hash_set", makeHashSet, install, localMethods, aliases);
    var mapHashSetAdapter = values.DefineMethod("$$5d_64c00f8", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object)]);
    CompileExpressionBody(program, "$$5d_64c00f8", mapHashSetAdapter, install, localMethods, aliases);
    var initializer = values.DefineConstructor(MethodAttributes.Public | MethodAttributes.Static,
        CallingConventions.Standard, Type.EmptyTypes);
    var initializerIl = initializer.GetILGenerator();
    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var genericDelegate = runtime.GetType("Mpl.Run.F`2", throwOnError: true)!.MakeGenericType(typeof(object), typeof(object));
    var delegateCtor = genericDelegate.GetConstructor([typeof(object), typeof(IntPtr)])
        ?? throw new MissingMethodException(genericDelegate.FullName, ".ctor(object, IntPtr)");
    var makeDelegate = runtime.GetType("Mpl.Run.DelegateFunction", throwOnError: true)!
        .GetMethod("make", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
            binder: null, [typeof(Delegate), typeof(int)], modifiers: null)
        ?? throw new MissingMethodException("Mpl.Run.DelegateFunction.make(Delegate, int)");
    initializerIl.Emit(OpCodes.Ldnull);
    initializerIl.Emit(OpCodes.Ldftn, mapHashSetAdapter);
    initializerIl.Emit(OpCodes.Newobj, delegateCtor);
    initializerIl.Emit(OpCodes.Ldc_I4_1);
    initializerIl.Emit(OpCodes.Call, makeDelegate);
    initializerIl.Emit(OpCodes.Stsfld, mapHashSet);
    initializerIl.Emit(OpCodes.Call, update);
    initializerIl.Emit(OpCodes.Ret);
    mapType.CreateType();
    values.CreateType();
    assembly.Save(output);
}

static void CompileUnitSystemUs(MplModule program, string output, string install)
{
    Require(program, "op_L", "value = McdRun.times_unit value McdUnitSystemSI.mc_ft");
    var si = Assembly.LoadFrom(Path.Combine(install, "mcdunitsystemsi.dll"));
    var mcdRun = Assembly.LoadFrom(Path.Combine(install, "mcdrun.dll"));
    var siValues = si.GetType("McdUnitSystemSI.values", throwOnError: true)!;
    var runValues = mcdRun.GetType("McdRun.values", throwOnError: true)!;
    var feet = siValues.GetField("mc_ft", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new MissingFieldException(siValues.FullName, "mc_ft");
    var timesUnit = runValues.GetMethod("times_unit", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
        binder: null, [typeof(object), typeof(object)], modifiers: null)
        ?? throw new MissingMethodException(runValues.FullName, "times_unit");
    var assembly = CreateAssembly("Quire.McdUnitSystemUS");
    var module = assembly.DefineDynamicModule("Quire.McdUnitSystemUS.dll");
    var values = module.DefineType("Quire.McdUnitSystemUS.values", TypeAttributes.Public | TypeAttributes.Class);
    AddMirrorOf(values, "McdUnitSystemUS.values, McdUnitSystemUS");
    var opL = values.DefineMethod("op_L", MethodAttributes.Public | MethodAttributes.Static,
        typeof(object), [typeof(object)]);
    var il = opL.GetILGenerator();
    il.Emit(OpCodes.Ldarg_0);
    il.Emit(OpCodes.Ldsfld, feet);
    il.Emit(OpCodes.Tailcall);
    il.Emit(OpCodes.Call, timesUnit);
    il.Emit(OpCodes.Ret);
    values.CreateType();
    assembly.Save(output);
}

static MplAssemblyBuilder CreateAssembly(string name) =>
    MplAssemblyBuilder.DefineDynamicAssembly(new AssemblyName(name), (AssemblyBuilderAccess)0);

static void AddMirrorOf(System.Reflection.Emit.Quire.Mpl.TypeBuilder type, string originalType)
{
    var mirrorAssembly = Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, "Quire.Mirror.dll"));
    var attributeType = mirrorAssembly.GetType("Quire.Mirror.MirrorOfAttribute", throwOnError: true)!;
    var constructor = attributeType.GetConstructor([typeof(string)])
        ?? throw new MissingMethodException(attributeType.FullName, ".ctor(string)");
    var text = Encoding.UTF8.GetBytes(originalType);
    if (text.Length >= 0x80) throw new InvalidOperationException(
        $"prototype MirrorOf string is too long ({text.Length} UTF-8 bytes): {originalType}");
    var blob = new byte[text.Length + 5];
    blob[0] = 1;
    blob[2] = (byte)text.Length;
    text.CopyTo(blob, 3);
    type.SetCustomAttribute(constructor, blob);
}

static void Require(MplModule program, string name, string body)
{
    if (!program.Functions.TryGetValue(name, out var actual) || actual != body)
        throw new InvalidDataException($"{program.Module}.{name} must have body: {body}");
}

static void CompileExpressionBody(MplModule program, string name,
    System.Reflection.Emit.Quire.Mpl.MethodBuilder method, string install,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder>? methods = null,
    IReadOnlyDictionary<string, Type>? typeAliases = null)
{
    if (!program.Functions.TryGetValue(name, out var body))
        throw new InvalidDataException($"Missing Mpl definition {name}.");
    var bodyStart = body.IndexOf(" = ", StringComparison.Ordinal);
    if (bodyStart < 0) throw new InvalidDataException($"Missing function arguments in definition {name}.");
    var arguments = body[..bodyStart].Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var expression = MplExpressionParser.Parse(body[(bodyStart + 3)..]);
    var il = method.GetILGenerator();
    var locals = new Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder>(StringComparer.Ordinal);
    EmitReturningExpression(expression, il, locals, arguments,
        methods ?? new Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder>(StringComparer.Ordinal),
        typeAliases ?? new Dictionary<string, Type>(StringComparer.Ordinal), install, name);
}

static void EmitReturningExpression(MplExpr expression,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install, string methodName, Type? returnType = null)
{
    if (expression is MplVariable { Name: var returnName }
        && MplCompilerContext.SharedCaseDefaultReturn == returnName
        && MplCompilerContext.SharedCaseDefaultReturnLabel is { } sharedReturn
        && MplCompilerContext.SharedCaseDefaultReturnLocal is { } sharedValue)
    {
        if (locals.TryGetValue(returnName, out var valueLocal)) il.Emit(OpCodes.Ldloc, valueLocal);
        else if (Array.IndexOf(arguments, returnName) is var argumentIndex && argumentIndex >= 0)
            EmitLoadArgument(il, argumentIndex);
        else throw new KeyNotFoundException($"No local or argument named {returnName}.");
        il.Emit(OpCodes.Stloc, sharedValue);
        il.Emit(OpCodes.Br, sharedReturn);
        return;
    }
    switch (expression)
    {
        case MplMatchFailure failure:
            if (failure.Value is not null)
                EmitValue(failure.Value, il, locals, arguments, methods, typeAliases, install);
            EmitPatternMatchException(il, install);
            return;
        case MplCaseTag tagCase:
            EmitDataConstructorSwitch(tagCase, il, locals, arguments, methods, typeAliases, install, methodName);
            return;
        case MplCaseType typeCase when typeCase.TypeName.Contains('.', StringComparison.Ordinal):
        {
            var type = typeAliases.TryGetValue(typeCase.TypeName, out var aliasedType)
                ? aliasedType : ResolveImportedType(typeCase.TypeName, install);
            var typeLabel = il.DefineLabel();
            var typeValue = il.DeclareLocal(typeof(object));
            EmitValue(typeCase.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Isinst, type);
            il.Emit(OpCodes.Dup);
            il.Emit(OpCodes.Brtrue, typeLabel);
            il.Emit(OpCodes.Pop);
            EmitReturningExpression(typeCase.WhenOther, il, locals, arguments, methods,
                typeAliases, install, methodName, returnType);
            il.MarkLabel(typeLabel);
            il.Emit(OpCodes.Stloc, typeValue);
            locals[typeCase.BoundName] = typeValue;
            EmitReturningExpression(typeCase.WhenType, il, locals, arguments, methods,
                typeAliases, install, methodName, returnType);
            locals.Remove(typeCase.BoundName);
            return;
        }
        case MplCaseType typeCase when ReturnsByTailCall(typeCase.WhenType)
            && ReturnsByTailCall(typeCase.WhenOther):
            EmitValue(typeCase, il, locals, arguments, methods, typeAliases, install);
            return;
        case MplLet let:
            EmitValue(let.Value, il, locals, arguments, methods, typeAliases, install);
            var localType = let.TypeName is not null
                ? ResolveMplLocalType(let.TypeName, typeAliases, install)
                : InferCallArgumentType(let.Value, locals, typeAliases, install);
            var local = il.DeclareLocal(localType);
            locals.Add(let.Name, local);
            if (localType == typeof(object)) BoxValueIfNeeded(let.Value, il, locals, typeAliases);
            il.Emit(OpCodes.Stloc, local);
            EmitReturningExpression(let.Body, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            locals.Remove(let.Name);
            return;
        case MplIfNull conditional:
            var argument = Array.IndexOf(arguments, conditional.Value);
            if (locals.TryGetValue(conditional.Value, out var nullLocal))
                il.Emit(OpCodes.Ldloc, nullLocal);
            else if (argument >= 0)
                EmitLoadArgument(il, argument);
            else if (conditional.Value.Contains('.', StringComparison.Ordinal))
                EmitExternalStaticField(il, conditional.Value, install);
            else throw new KeyNotFoundException($"No local or argument named {conditional.Value}.");
            var retainConditionalValue = UsesVariable(conditional.WhenNull, conditional.Value)
                || UsesVariable(conditional.WhenNonNull, conditional.Value);
            if (retainConditionalValue) il.Emit(OpCodes.Dup);
            if (conditional.NonNullFirst)
            {
                var nullLabel = il.DefineLabel();
                il.Emit(OpCodes.Brfalse, nullLabel);
                if (retainConditionalValue) il.Emit(OpCodes.Pop);
                EmitTailValue(conditional.WhenNonNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
                il.MarkLabel(nullLabel);
                if (retainConditionalValue) il.Emit(OpCodes.Pop);
                EmitTailValue(conditional.WhenNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
                return;
            }
            var elseLabel = il.DefineLabel();
            il.Emit(OpCodes.Brtrue, elseLabel);
            if (retainConditionalValue) il.Emit(OpCodes.Pop);
            EmitTailValue(conditional.WhenNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            il.MarkLabel(elseLabel);
            if (retainConditionalValue && argument >= 0 && !locals.ContainsKey(conditional.Value)
                && UsesVariable(conditional.WhenNonNull, conditional.Value))
            {
                var value = il.DeclareLocal(typeof(object));
                il.Emit(OpCodes.Stloc, value);
                locals.Add(conditional.Value, value);
                EmitTailValue(conditional.WhenNonNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
                locals.Remove(conditional.Value);
            }
            else if (retainConditionalValue)
            {
                il.Emit(OpCodes.Pop);
                EmitTailValue(conditional.WhenNonNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            }
            else EmitTailValue(conditional.WhenNonNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            return;
        case MplIfNullExpr conditional:
        {
            var alternate = il.DefineLabel();
            EmitValue(conditional.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(conditional.NonNullFirst ? OpCodes.Brfalse : OpCodes.Brtrue, alternate);
            EmitReturningExpression(conditional.WhenNonNull, il, locals, arguments, methods,
                typeAliases, install, methodName, returnType);
            il.MarkLabel(alternate);
            EmitReturningExpression(conditional.WhenNull, il, locals, arguments, methods,
                typeAliases, install, methodName, returnType);
            return;
        }
        case MplIfTruthy conditional:
        {
            if (InferCallArgumentType(conditional.Condition, locals, typeAliases, install) == typeof(object)
                && ReturnsByTailCall(conditional.WhenTrue) && !ReturnsByTailCall(conditional.WhenFalse)
                && TailCallUsesArgument(conditional.WhenTrue, conditional.Condition))
            {
                var trueBranch = il.DefineLabel();
                EmitValue(conditional.Condition, il, locals, arguments, methods, typeAliases, install);
                il.Emit(OpCodes.Dup);
                il.Emit(OpCodes.Brtrue, trueBranch);
                il.Emit(OpCodes.Pop);
                EmitReturningExpression(conditional.WhenFalse, il, locals, arguments, methods,
                    typeAliases, install, methodName, returnType);
                il.MarkLabel(trueBranch);
                il.Emit(OpCodes.Pop);
                EmitReturningExpression(conditional.WhenTrue, il, locals, arguments, methods,
                    typeAliases, install, methodName, returnType);
                return;
            }
            if (conditional.WhenFalse is MplNull)
            {
                var trueBranch = il.DefineLabel();
                EmitValue(conditional.Condition, il, locals, arguments, methods, typeAliases, install);
                il.Emit(OpCodes.Dup);
                il.Emit(OpCodes.Brtrue, trueBranch);
                il.Emit(OpCodes.Pop);
                il.Emit(OpCodes.Ldnull);
                il.Emit(OpCodes.Ret);
                il.MarkLabel(trueBranch);
                il.Emit(OpCodes.Pop);
                EmitReturningExpression(conditional.WhenTrue, il, locals, arguments, methods,
                    typeAliases, install, methodName, returnType);
                return;
            }
            var falseBranch = il.DefineLabel();
            EmitValue(conditional.Condition, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Brfalse, falseBranch);
            EmitReturningExpression(conditional.WhenTrue, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            il.MarkLabel(falseBranch);
            EmitReturningExpression(conditional.WhenFalse, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            return;
        }
        case MplFoldVector fold:
            EmitFoldVectorAndReturn(fold, il, locals, arguments, methods, typeAliases, install);
            return;
        case MplSequence sequence:
            foreach (var item in sequence.Expressions.Take(sequence.Expressions.Count - 1))
                EmitStatement(item, il, locals, arguments, methods, typeAliases, install);
            EmitReturningExpression(sequence.Expressions[^1], il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            return;
        case MplCaseCons pattern:
        {
            var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
            var consType = runtime.GetType("Mpl.Run.Cons", throwOnError: true)!;
            var consLabel = il.DefineLabel();
            var emptyLabel = il.DefineLabel();
            EmitValue(pattern.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Dup);
            il.Emit(pattern.EmptyFirst ? OpCodes.Brfalse : OpCodes.Brtrue,
                pattern.EmptyFirst ? emptyLabel : consLabel);
            if (!pattern.EmptyFirst)
            {
                il.Emit(OpCodes.Pop);
                if (!EmitSharedArgumentReturn(pattern.WhenEmpty, il))
                    EmitReturningExpression(pattern.WhenEmpty, il, locals, arguments, methods, typeAliases, install,
                        methodName, returnType);
            }
            if (!pattern.EmptyFirst) il.MarkLabel(consLabel);
            if (pattern.Name == "_")
            {
                il.Emit(OpCodes.Pop);
            }
            else
            {
                var consLocal = il.DeclareLocal(consType);
                il.Emit(OpCodes.Stloc, consLocal);
                locals.Add(pattern.Name, consLocal);
            }
            if (EmitSharedArgumentReturn(pattern.WhenCons, il))
            {
            }
            else if (MplCompilerContext.SharedNullReturnUsesSlotForCases && pattern.WhenCons is MplNull)
                EmitTailValue(pattern.WhenCons, il, locals, arguments, methods, typeAliases, install,
                    methodName, returnType);
            else
                EmitReturningExpression(pattern.WhenCons, il, locals, arguments, methods, typeAliases, install,
                    methodName, returnType);
            if (pattern.Name != "_") locals.Remove(pattern.Name);
            if (pattern.EmptyFirst)
            {
                il.MarkLabel(emptyLabel);
                il.Emit(OpCodes.Pop);
                if (EmitSharedArgumentReturn(pattern.WhenEmpty, il))
                {
                }
                else if (MplCompilerContext.SharedNullReturnUsesSlotForCases && pattern.WhenEmpty is MplNull)
                    EmitTailValue(pattern.WhenEmpty, il, locals, arguments, methods, typeAliases, install,
                        methodName, returnType);
                else
                    EmitReturningExpression(pattern.WhenEmpty, il, locals, arguments, methods, typeAliases, install,
                        methodName, returnType);
            }
            return;
        }
        case MplCaseJust pattern:
        {
            var justType = typeAliases.TryGetValue("MplPrelude.Just", out var aliasedJust)
                ? aliasedJust : ResolveImportedType("MplPrelude.Just", install);
            var nothingLabel = il.DefineLabel();
            var just = il.DeclareLocal(justType);
            var payloadType = typeof(object);
            if (pattern.Value is MplVariable { Name: var maybeName }
                && MplCompilerContext.SourceTypeNameHints.TryGetValue(maybeName, out var maybeSourceType)
                && maybeSourceType.StartsWith("MplPrelude.Maybe ", StringComparison.Ordinal))
                payloadType = MapMplCompileTimeType(maybeSourceType["MplPrelude.Maybe ".Length..], install);
            EmitValue(pattern.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Dup);
            il.Emit(pattern.NullFirst ? OpCodes.Brtrue : OpCodes.Brfalse, nothingLabel);
            if (pattern.NullFirst)
            {
                il.Emit(OpCodes.Pop);
                EmitReturningExpression(pattern.WhenNothing, il, locals, arguments, methods, typeAliases, install,
                    methodName, returnType);
                il.MarkLabel(nothingLabel);
            }
            il.Emit(OpCodes.Stloc, just);
            var field = justType.GetField("Field1", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                ?? throw new MissingFieldException(justType.FullName, "Field1");
            if (pattern.NullFirst && pattern.WhenJust is MplField
                {
                    Receiver: MplVariable { Name: var justReceiver },
                    Name: "Field1",
                } && justReceiver == pattern.Name)
            {
                il.Emit(OpCodes.Ldloc, just);
                il.Emit(OpCodes.Ldfld, field);
                il.Emit(OpCodes.Ret);
                return;
            }
            var tailReceiver = pattern.WhenJust is MplTail
                {
                    Expression: MplCall
                    {
                        Function: MplField { Receiver: MplVariable { Name: var receiverName } },
                    },
                } && receiverName == pattern.Name;
            var capturedFunctionName = pattern.WhenJust is MplTail
                {
                    Expression: MplCall
                    {
                        Function: MplField { Receiver: MplVariable { Name: var functionName } },
                        Arguments: [MplVariable { Name: var valueName }],
                    },
                } && valueName == pattern.Name && arguments.Contains(functionName, StringComparer.Ordinal)
                    && !locals.ContainsKey(functionName)
                ? functionName : null;
            if (capturedFunctionName is not null)
            {
                EmitValue(new MplVariable(capturedFunctionName), il, locals, arguments, methods, typeAliases, install);
                var capturedFunction = il.DeclareLocal(typeof(object));
                il.Emit(OpCodes.Stloc, capturedFunction);
                locals[capturedFunctionName] = capturedFunction;
            }
            var deferredField = capturedFunctionName is not null;
            if (tailReceiver || deferredField || payloadType != typeof(object))
            {
                MplCompilerContext.FieldAliases[pattern.Name] = (just, field);
                MplCompilerContext.FieldAliasTypeHints[pattern.Name] = payloadType;
            }
            else
            {
                il.Emit(OpCodes.Ldloc, just);
                il.Emit(OpCodes.Ldfld, field);
                var function = il.DeclareLocal(payloadType);
                il.Emit(OpCodes.Stloc, function);
                locals[pattern.Name] = function;
            }
            EmitReturningExpression(pattern.WhenJust, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            if (tailReceiver || deferredField || payloadType != typeof(object))
            {
                MplCompilerContext.FieldAliases.Remove(pattern.Name);
                MplCompilerContext.FieldAliasTypeHints.Remove(pattern.Name);
            }
            else locals.Remove(pattern.Name);
            if (capturedFunctionName is not null) locals.Remove(capturedFunctionName);
            if (!pattern.NullFirst)
            {
                il.MarkLabel(nothingLabel);
                il.Emit(OpCodes.Pop);
                EmitReturningExpression(pattern.WhenNothing, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            }
            return;
        }
        case MplCaseZero pattern:
        {
            var other = il.DefineLabel();
            EmitValue(pattern.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Dup);
            if (ExpressionType(pattern.Value, locals, typeAliases) == typeof(double))
            {
                il.Emit(OpCodes.Ldc_R8, 0.0);
                il.Emit(OpCodes.Bne_Un, other);
            }
            else
                il.Emit(OpCodes.Brtrue, other);
            il.Emit(OpCodes.Pop);
            EmitTailValue(pattern.WhenZero, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            il.MarkLabel(other);
            il.Emit(OpCodes.Pop);
            EmitTailValue(pattern.WhenOther, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            return;
        }
        case MplCaseNull pattern:
        {
            var other = il.DefineLabel();
            EmitValue(pattern.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Dup);
            il.Emit(OpCodes.Brtrue, other);
            il.Emit(OpCodes.Pop);
            EmitTailValue(pattern.WhenNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            il.MarkLabel(other);
            il.Emit(OpCodes.Pop);
            EmitTailValue(pattern.WhenOther, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            return;
        }
        case MplCaseNonNull pattern:
        {
            var isNull = il.DefineLabel();
            var value = il.DeclareLocal(typeof(object));
            EmitValue(pattern.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Dup);
            il.Emit(OpCodes.Brfalse, isNull);
            il.Emit(OpCodes.Stloc, value);
            locals.Add(pattern.BoundName, value);
            il.Emit(OpCodes.Ldloc, value);
            il.Emit(OpCodes.Ret);
            locals.Remove(pattern.BoundName);
            il.MarkLabel(isNull);
            il.Emit(OpCodes.Pop);
            EmitTailValue(pattern.WhenNull, il, locals, arguments, methods, typeAliases, install, methodName);
            return;
        }
        case MplForList loop:
            EmitForList(loop, il, locals, arguments, methods, typeAliases, install);
            return;
        default:
            if (expression is MplCall or MplTail or MplDirectTail)
            {
            EmitTailValue(expression, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
                return;
            }
            EmitValue(expression, il, locals, arguments, methods, typeAliases, install);
            var valueType = InferCallArgumentType(expression, locals, typeAliases, install);
            if (IsMplValueType(valueType) && valueType != returnType) il.Emit(OpCodes.Box, valueType);
            il.Emit(OpCodes.Ret);
            return;
    }
}

static void EmitDataConstructorSwitch(MplCaseTag expression,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install, string methodName,
    bool valueOnStack = false)
{
    var sharedTailCall = MplCompilerContext.SharedTailJoin is null
        ? FindSharedCaseTailCall(expression, methods)
        : null;
    var ownsTailJoin = sharedTailCall is not null;
    if (sharedTailCall is not null)
        MplCompilerContext.SharedTailJoin = new(sharedTailCall.Value.Call,
            sharedTailCall.Value.Method, il.DefineLabel());
    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var tagType = runtime.GetType("Mpl.Run.Tag", throwOnError: true)!;
    var tagField = tagType.GetField("m_tag", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new MissingFieldException(tagType.FullName, "m_tag");
    var defaultLabel = il.DefineLabel();
    var groupName = MplCompilerContext.DataConstructorGroups[expression.Arms[0].Constructor];
    var groupTags = MplCompilerContext.DataConstructorTags
        .Where(pair => MplCompilerContext.DataConstructorGroups[pair.Key] == groupName)
        .Select(pair => pair.Value).ToArray();
    var exhaustive = groupTags.All(tag => expression.Arms.Any(arm =>
        MplCompilerContext.DataConstructorTags[arm.Constructor] == tag));
    var omitExhaustiveMatchFailure = exhaustive && expression.Default is MplMatchFailure;
    var defaultAfterArms = expression.Default is MplNull or MplMatchFailure or MplVariable
        || expression.Default is MplTail && !expression.Arms.Any(arm => arm.AlternativeGroup != 0);
    var alternativeLabels = new Dictionary<int, System.Reflection.Emit.Label>();
    var labelsByTag = expression.Arms.ToDictionary(
        arm => MplCompilerContext.DataConstructorTags[arm.Constructor],
        arm => arm.AlternativeGroup != 0
            ? alternativeLabels.TryGetValue(arm.AlternativeGroup, out var alternativeLabel)
                ? alternativeLabel
                : alternativeLabels[arm.AlternativeGroup] = il.DefineLabel()
            : il.DefineLabel());
    var maxTag = groupTags.DefaultIfEmpty(0).Max();
    var switchLabels = Enumerable.Range(0, maxTag + 1)
        .Select(tag => labelsByTag.TryGetValue(tag, out var label) ? label : defaultLabel).ToArray();
    exhaustive = groupTags.All(tag => labelsByTag.ContainsKey(tag));
    var simpleStaticResultSwitch = expression.Default is MplMatchFailure
        && expression.Arms.All(arm => !arm.BoundFields.Any(binder => binder is not null)
            && arm.Body is MplVariable or MplField);
    var keepScrutinee = !simpleStaticResultSwitch
        && (!expression.Arms.Any(arm => arm.AlternativeGroup != 0)
            || expression.Arms.Any(arm => arm.BoundFields.Any(binder => binder is not null)));

    if (!valueOnStack) EmitValue(expression.Value, il, locals, arguments, methods, typeAliases, install);
    if (keepScrutinee) il.Emit(OpCodes.Dup);
    il.Emit(OpCodes.Ldfld, tagField);
    il.Emit(OpCodes.Switch, switchLabels);
    if (!defaultAfterArms && !omitExhaustiveMatchFailure)
    {
        il.MarkLabel(defaultLabel);
        if (keepScrutinee) il.Emit(OpCodes.Pop);
        EmitReturningExpression(expression.Default, il, locals, arguments, methods, typeAliases, install, methodName);
    }

    var emittedArmLabels = new HashSet<System.Reflection.Emit.Label>();
    for (var armIndex = 0; armIndex < expression.Arms.Count; armIndex++)
    {
        var arm = expression.Arms[armIndex];
        var armLabel = labelsByTag[MplCompilerContext.DataConstructorTags[arm.Constructor]];
        if (!emittedArmLabels.Add(armLabel)) continue;
        if (ownsTailJoin)
            MplCompilerContext.SharedTailJoin = MplCompilerContext.SharedTailJoin! with
            {
                FallThrough = omitExhaustiveMatchFailure && armIndex == expression.Arms.Count - 1,
            };
        il.MarkLabel(armLabel);
        if (arm.BoundFields.Any(binder => binder is not null))
        {
            var constructorTypeName = arm.Constructor.StartsWith("EfiSymbolicsParser.", StringComparison.Ordinal)
                ? arm.Constructor
                : MplCompilerContext.DataConstructorTypes.GetValueOrDefault(arm.Constructor,
                    MplCompilerContext.CurrentModuleName + "." + arm.Constructor);
            var constructorType = ResolveImportedType(constructorTypeName, install);
            var constructorLocal = il.DeclareLocal(constructorType);
            il.Emit(OpCodes.Stloc, constructorLocal);
            if (arm.Body is MplField
                {
                    Receiver: MplVariable { Name: var receiverName },
                    Name: var memberName,
                } && arm.BoundFields.Any(binder => binder == receiverName))
            {
                var member = constructorType.GetField(memberName, BindingFlags.Public | BindingFlags.NonPublic
                    | BindingFlags.Instance) ?? throw new MissingFieldException(constructorType.FullName, memberName);
                il.Emit(OpCodes.Ldloc, constructorLocal);
                il.Emit(OpCodes.Ldfld, member);
                il.Emit(OpCodes.Ret);
                continue;
            }
            var nestedBinderIndex = Enumerable.Range(0, arm.BoundFields.Count).FirstOrDefault(index =>
                arm.BoundFields[index] is { } binder
                && arm.Body is MplCaseTag nestedCase
                && nestedCase.Value is MplVariable nestedValue && nestedValue.Name == binder, -1);
            if (nestedBinderIndex >= 0)
            {
                var nestedCase = (MplCaseTag)arm.Body;
                var field = constructorType.GetField($"Field{nestedBinderIndex + 1}", BindingFlags.Public
                    | BindingFlags.NonPublic | BindingFlags.Instance)
                    ?? throw new MissingFieldException(constructorType.FullName, $"Field{nestedBinderIndex + 1}");
                var nestedAliases = new List<string>();
                for (var index = 0; index < arm.BoundFields.Count; index++)
                {
                    if (index == nestedBinderIndex || arm.BoundFields[index] is not { } binder) continue;
                    var boundField = constructorType.GetField($"Field{index + 1}", BindingFlags.Public
                        | BindingFlags.NonPublic | BindingFlags.Instance)
                        ?? throw new MissingFieldException(constructorType.FullName, $"Field{index + 1}");
                    MplCompilerContext.FieldAliases[binder] = (constructorLocal, boundField);
                    nestedAliases.Add(binder);
                }
                il.Emit(OpCodes.Ldloc, constructorLocal);
                il.Emit(OpCodes.Ldfld, field);
                EmitDataConstructorSwitch(nestedCase, il, locals, arguments, methods,
                    typeAliases, install, methodName, valueOnStack: true);
                foreach (var binder in nestedAliases) MplCompilerContext.FieldAliases.Remove(binder);
                continue;
            }
            var aliases = new List<string>();
            for (var index = 0; index < arm.BoundFields.Count; index++)
            {
                if (arm.BoundFields[index] is not { } binder) continue;
                var field = constructorType.GetField($"Field{index + 1}", BindingFlags.Public
                    | BindingFlags.NonPublic | BindingFlags.Instance)
                    ?? throw new MissingFieldException(constructorType.FullName, $"Field{index + 1}");
                MplCompilerContext.FieldAliases[binder] = (constructorLocal, field);
                aliases.Add(binder);
            }
            EmitReturningExpression(arm.Body, il, locals, arguments, methods, typeAliases, install, methodName);
            foreach (var binder in aliases) MplCompilerContext.FieldAliases.Remove(binder);
            continue;
        }
        if (keepScrutinee) il.Emit(OpCodes.Pop);
        EmitReturningExpression(arm.Body, il, locals, arguments, methods, typeAliases, install, methodName);
    }
    if (defaultAfterArms && !omitExhaustiveMatchFailure)
    {
        il.MarkLabel(defaultLabel);
        if (keepScrutinee) il.Emit(OpCodes.Pop);
        if (expression.Default is MplMatchFailure)
            EmitPatternMatchException(il, install);
        else if (MplCompilerContext.SharedNullReturn is { } nullReturn)
        {
            if (MplCompilerContext.SharedNullReturnUsesSlotForCases
                && MplCompilerContext.SharedNullReturnSlot is { } nullReturnSlot)
            {
                il.Emit(OpCodes.Ldnull);
                il.Emit(OpCodes.Stloc, nullReturnSlot);
            }
            il.Emit(OpCodes.Br, nullReturn);
        }
        else if (expression.Default is MplVariable { Name: var defaultReturnName }
            && MplCompilerContext.SharedArgumentReturn == defaultReturnName
            && MplCompilerContext.SharedArgumentReturnLabel is { } sharedArgumentReturn
            && MplCompilerContext.SharedArgumentReturnSlot is { } sharedArgumentReturnSlot)
        {
            il.Emit(OpCodes.Ldnull);
            il.Emit(OpCodes.Stloc, sharedArgumentReturnSlot);
            il.Emit(OpCodes.Br, sharedArgumentReturn);
        }
        else
            EmitReturningExpression(expression.Default, il, locals, arguments, methods,
                typeAliases, install, methodName);
    }
    if (ownsTailJoin)
    {
        var join = MplCompilerContext.SharedTailJoin!;
        il.MarkLabel(join.Label);
        var parameters = join.Method.GetParameters();
        var argumentLocals = parameters.Select(parameter => il.DeclareLocal(parameter.ParameterType)).ToArray();
        for (var index = argumentLocals.Length - 1; index >= 0; index--)
            il.Emit(OpCodes.Stloc, argumentLocals[index]);
        foreach (var argumentLocal in argumentLocals) il.Emit(OpCodes.Ldloc, argumentLocal);
        il.Emit(OpCodes.Tailcall);
        il.Emit(join.Method.IsStatic ? OpCodes.Call : OpCodes.Callvirt, join.Method);
        il.Emit(OpCodes.Ret);
        MplCompilerContext.SharedTailJoin = null;
    }
}

static (MplCall Call, MethodInfo Method)? FindSharedCaseTailCall(MplCaseTag expression,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods)
{
    var alternativeGroups = new HashSet<int>();
    var emittedArms = expression.Arms.Where(arm => arm.AlternativeGroup == 0
        || alternativeGroups.Add(arm.AlternativeGroup));
    var calls = emittedArms.Select(arm => TailCallAtEnd(arm.Body)).ToArray();
    if (calls.Length < 2 || calls.Any(call => call is null))
        return null;
    var first = calls[0]!;
    if (calls.Any(call => !SameTailTarget(first, call!))) return null;
    if (first.Function is not MplVariable function || !methods.TryGetValue(function.Name, out var method))
        return null;
    return (first, method);
}

static bool HasLocalSharedCaseTailCall(MplExpr expression,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods) => expression switch
{
    MplCaseTag tagged => FindSharedCaseTailCall(tagged, methods) is not null
        || tagged.Arms.Any(arm => HasLocalSharedCaseTailCall(arm.Body, methods))
        || HasLocalSharedCaseTailCall(tagged.Default, methods),
    MplLet let => HasLocalSharedCaseTailCall(let.Value, methods)
        || HasLocalSharedCaseTailCall(let.Body, methods),
    MplCaseType typed => HasLocalSharedCaseTailCall(typed.WhenType, methods)
        || HasLocalSharedCaseTailCall(typed.WhenOther, methods),
    MplCaseCons cons => HasLocalSharedCaseTailCall(cons.WhenCons, methods)
        || HasLocalSharedCaseTailCall(cons.WhenEmpty, methods),
    MplIfNull conditional => HasLocalSharedCaseTailCall(conditional.WhenNull, methods)
        || HasLocalSharedCaseTailCall(conditional.WhenNonNull, methods),
    MplIfTruthy conditional => HasLocalSharedCaseTailCall(conditional.WhenTrue, methods)
        || HasLocalSharedCaseTailCall(conditional.WhenFalse, methods),
    _ => false,
};

static MplCall? TailCallAtEnd(MplExpr expression) => expression switch
{
    MplTail { Expression: MplCall call } => call,
    MplLet let => TailCallAtEnd(let.Body),
    _ => null,
};

static bool SameTailTarget(MplCall left, MplCall right) => left.Function is MplVariable leftFunction
    && right.Function is MplVariable rightFunction
    && leftFunction.Name == rightFunction.Name && left.Arguments.Count == right.Arguments.Count;

static void EmitPatternMatchException(System.Reflection.Emit.Quire.Mpl.ILGenerator il, string install)
{
    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var exceptionType = runtime.GetType("Mpl.Run.AppException", throwOnError: true)!;
    var constructor = exceptionType.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic
        | BindingFlags.Instance, binder: null, [typeof(string)], modifiers: null)
        ?? throw new MissingMethodException(exceptionType.FullName, ".ctor(string)");
    il.Emit(OpCodes.Ldstr, "pattern match exception");
    il.Emit(OpCodes.Newobj, constructor);
    il.Emit(OpCodes.Throw);
}

static bool EmitSharedArgumentReturn(MplExpr expression,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il)
{
    if (expression is not MplVariable { Name: var returnName }
        || MplCompilerContext.SharedArgumentReturn != returnName
        || MplCompilerContext.SharedArgumentReturnLabel is not { } sharedArgumentReturn
        || MplCompilerContext.SharedArgumentReturnSlot is not { } sharedArgumentReturnSlot)
        return false;
    il.Emit(OpCodes.Ldnull);
    il.Emit(OpCodes.Stloc, sharedArgumentReturnSlot);
    il.Emit(OpCodes.Br, sharedArgumentReturn);
    return true;
}

static void EmitFoldVectorAndReturn(MplFoldVector fold,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    var asFunction = ResolveImportedMethod("DimVal", "asFunctionN", 3, install);
    EmitValue(fold.Function, il, locals, arguments, methods, typeAliases, install);
    il.Emit(OpCodes.Ldc_I4_2);
    il.Emit(OpCodes.Ldc_I4_1);
    il.Emit(asFunction.IsVirtual ? OpCodes.Callvirt : OpCodes.Call, asFunction);
    var function = il.DeclareLocal(typeof(object));
    il.Emit(OpCodes.Stloc, function);

    var getSize = ResolveImportedMethod("DimVal", "get_Isize", 1, install);
    EmitValue(fold.Vector, il, locals, arguments, methods, typeAliases, install);
    il.Emit(getSize.IsVirtual ? OpCodes.Callvirt : OpCodes.Call, getSize);
    var size = il.DeclareLocal(typeof(int));
    il.Emit(OpCodes.Stloc, size);
    var accumulator = il.DeclareLocal(typeof(object));
    var index = il.DeclareLocal(typeof(int));
    var currentFunction = il.DeclareLocal(typeof(object));

    var loop = il.DefineLabel();
    var end = il.DefineLabel();
    var initialize = il.DefineLabel();
    il.Emit(OpCodes.Br, initialize);
    il.MarkLabel(loop);
    il.Emit(OpCodes.Ldloc, index);
    il.Emit(OpCodes.Ldloc, size);
    il.Emit(OpCodes.Clt);
    il.Emit(OpCodes.Brfalse, end);
    il.Emit(OpCodes.Ldloc, function);
    il.Emit(OpCodes.Stloc, currentFunction);
    il.Emit(OpCodes.Ldloc, currentFunction);
    il.Emit(OpCodes.Ldloc, accumulator);
    EmitValue(fold.Vector, il, locals, arguments, methods, typeAliases, install);
    il.Emit(OpCodes.Ldloc, index);
    var iteratorGet = ResolveImportedMethod("DimVal", "iterator_get", 2, install);
    il.Emit(iteratorGet.IsVirtual ? OpCodes.Callvirt : OpCodes.Call, iteratorGet);
    var call = ResolveImportedMethod("Mpl.Run.Function", "Call_2", 3, install);
    il.Emit(OpCodes.Callvirt, call);
    il.Emit(OpCodes.Ldloc, index);
    il.Emit(OpCodes.Ldc_I4_1);
    il.Emit(OpCodes.Add);
    il.Emit(OpCodes.Stloc, index);
    il.Emit(OpCodes.Stloc, accumulator);
    il.Emit(OpCodes.Br, loop);
    il.MarkLabel(end);
    il.Emit(OpCodes.Ldloc, accumulator);
    il.Emit(OpCodes.Ret);
    il.MarkLabel(initialize);
    EmitValue(fold.Seed, il, locals, arguments, methods, typeAliases, install);
    il.Emit(OpCodes.Ldc_I4_0);
    il.Emit(OpCodes.Stloc, index);
    il.Emit(OpCodes.Stloc, accumulator);
    il.Emit(OpCodes.Br, loop);
}

static void EmitForList(MplForList loop,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var consType = runtime.GetType("Mpl.Run.Cons", throwOnError: true)!;
    var collectionLocal = il.DeclareLocal(typeof(object));
    var resultLocal = il.DeclareLocal(typeof(object));
    var consLocal = il.DeclareLocal(consType);
    var elementLocal = il.DeclareLocal(typeof(object[]));
    var capacityLocal = il.DeclareLocal(typeof(int));
    locals.Add(loop.CollectionName, collectionLocal);
    locals.Add(loop.ResultName, resultLocal);
    locals.Add(loop.ElementName, elementLocal);

    var initialize = il.DefineLabel();
    var head = il.DefineLabel();
    var exitLoop = il.DefineLabel();
    il.Emit(OpCodes.Br, initialize);
    il.MarkLabel(head);
    il.Emit(OpCodes.Ldloc, collectionLocal);
    il.Emit(OpCodes.Dup);
    il.Emit(OpCodes.Brfalse, exitLoop);
    il.Emit(OpCodes.Stloc, consLocal);
    var consField = consType.GetField("Field1", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new MissingFieldException(consType.FullName, "Field1");
    il.Emit(OpCodes.Ldloc, consLocal);
    il.Emit(OpCodes.Ldfld, consField);
    il.Emit(OpCodes.Stloc, elementLocal);
    EmitStatement(loop.Action, il, locals, arguments, methods, typeAliases, install);
    var tailField = consType.GetField("Field2", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new MissingFieldException(consType.FullName, "Field2");
    il.Emit(OpCodes.Ldloc, consLocal);
    il.Emit(OpCodes.Ldfld, tailField);
    il.Emit(OpCodes.Ldloc, resultLocal);
    il.Emit(OpCodes.Stloc, resultLocal);
    il.Emit(OpCodes.Stloc, collectionLocal);
    il.Emit(OpCodes.Br, head);

    il.MarkLabel(exitLoop);
    il.Emit(OpCodes.Pop);
    il.Emit(OpCodes.Ldloc, resultLocal);
    il.Emit(OpCodes.Ret);

    il.MarkLabel(initialize);
    locals.Remove(loop.CollectionName);
    locals.Remove(loop.ResultName);
    locals.Remove(loop.ElementName);
    EmitValue(loop.Capacity, il, locals, arguments, methods, typeAliases, install);
    il.Emit(OpCodes.Stloc, capacityLocal);
    EmitValue(loop.Collection, il, locals, arguments, methods, typeAliases, install);
    var hashtableType = typeof(System.Collections.Hashtable);
    var hashtableCtor = hashtableType.GetConstructor([typeof(int)])
        ?? throw new MissingMethodException(hashtableType.FullName, ".ctor(int)");
    il.Emit(OpCodes.Ldloc, capacityLocal);
    il.Emit(OpCodes.Newobj, hashtableCtor);
    il.Emit(OpCodes.Stloc, resultLocal);
    il.Emit(OpCodes.Stloc, collectionLocal);
    il.Emit(OpCodes.Br, head);
    locals.Add(loop.CollectionName, collectionLocal);
    locals.Add(loop.ResultName, resultLocal);
    locals.Add(loop.ElementName, elementLocal);
}

static void EmitTailValue(MplExpr expression,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install, string methodName, Type? returnType = null)
{
    if (expression is MplNull && MplCompilerContext.SharedNullReturn is { } sharedNullReturn)
    {
        if (MplCompilerContext.SharedNullReturnSlot is { } nullReturnSlot)
        {
            il.Emit(OpCodes.Ldnull);
            il.Emit(OpCodes.Stloc, nullReturnSlot);
        }
        il.Emit(OpCodes.Br, sharedNullReturn);
        return;
    }
    if (expression is MplVariable { Name: var returnName }
        && MplCompilerContext.SharedCaseDefaultReturn == returnName
        && MplCompilerContext.SharedCaseDefaultReturnLabel is { } sharedCaseReturn
        && MplCompilerContext.SharedCaseDefaultReturnLocal is { } sharedCaseValue)
    {
        if (locals.TryGetValue(returnName, out var valueLocal)) il.Emit(OpCodes.Ldloc, valueLocal);
        else if (Array.IndexOf(arguments, returnName) is var argumentIndex && argumentIndex >= 0)
            EmitLoadArgument(il, argumentIndex);
        else throw new KeyNotFoundException($"No local or argument named {returnName}.");
        il.Emit(OpCodes.Stloc, sharedCaseValue);
        il.Emit(OpCodes.Br, sharedCaseReturn);
        return;
    }
    if (expression is MplDirectTail { Expression: MplCall directCall })
    {
        EmitCall(directCall, il, locals, arguments, methods, typeAliases, install, tail: true);
        il.Emit(OpCodes.Ret);
        return;
    }
    if (expression is MplTail { Expression: MplCall joinCall }
        && MplCompilerContext.SharedTailJoin is { } tailJoin
        && SameTailTarget(joinCall, tailJoin.Call))
    {
        var parameters = tailJoin.Method.GetParameters();
        for (var index = 0; index < joinCall.Arguments.Count; index++)
        {
            var argument = joinCall.Arguments[index];
            EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
            if (parameters[index].ParameterType == typeof(object))
                BoxValueIfNeeded(argument, il, locals, typeAliases);
        }
        if (!tailJoin.FallThrough) il.Emit(OpCodes.Br, tailJoin.Label);
        return;
    }
    if (expression is MplTail { Expression: MplCall sharedCall }
        && MplCompilerContext.SharedTailCall is { } shared
        && TailCallKey(sharedCall) == shared.Key)
    {
        il.Emit(OpCodes.Ldnull);
        il.Emit(OpCodes.Stloc, shared.ReturnSlot);
        il.Emit(OpCodes.Br, shared.Label);
        return;
    }
    if (expression is MplLet let)
    {
        EmitValue(let.Value, il, locals, arguments, methods, typeAliases, install);
        var localType = let.TypeName is not null
            ? ResolveMplLocalType(let.TypeName, typeAliases, install)
            : InferCallArgumentType(let.Value, locals, typeAliases, install);
        var local = il.DeclareLocal(localType);
        locals.Add(let.Name, local);
        il.Emit(OpCodes.Stloc, local);
        EmitTailValue(let.Body, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
        locals.Remove(let.Name);
        return;
    }
    if (expression is MplCaseTag taggedCase)
    {
        EmitDataConstructorSwitch(taggedCase, il, locals, arguments, methods, typeAliases, install, methodName);
        return;
    }
    if (expression is MplMatchFailure failure)
    {
        if (failure.Value is not null)
            EmitValue(failure.Value, il, locals, arguments, methods, typeAliases, install);
        EmitPatternMatchException(il, install);
        return;
    }
    if (expression is MplIfTruthy conditional)
    {
        var elseLabel = il.DefineLabel();
        EmitValue(conditional.Condition, il, locals, arguments, methods, typeAliases, install);
        il.Emit(OpCodes.Brfalse, elseLabel);
        EmitTailValue(conditional.WhenTrue, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
        il.MarkLabel(elseLabel);
        EmitTailValue(conditional.WhenFalse, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
        return;
    }
    if (expression is MplCaseNull nullCase)
    {
        var otherLabel = il.DefineLabel();
        EmitValue(nullCase.Value, il, locals, arguments, methods, typeAliases, install);
        il.Emit(OpCodes.Dup);
        il.Emit(OpCodes.Brtrue, otherLabel);
        il.Emit(OpCodes.Pop);
        EmitTailValue(nullCase.WhenNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
        il.MarkLabel(otherLabel);
        il.Emit(OpCodes.Pop);
        EmitTailValue(nullCase.WhenOther, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
        return;
    }
    if (expression is MplIfNull conditionalNull)
    {
        var argument = Array.IndexOf(arguments, conditionalNull.Value);
        if (locals.TryGetValue(conditionalNull.Value, out var existingLocal))
            il.Emit(OpCodes.Ldloc, existingLocal);
        else if (argument >= 0)
            EmitLoadArgument(il, argument);
        else if (conditionalNull.Value.Contains('.', StringComparison.Ordinal))
            EmitExternalStaticField(il, conditionalNull.Value, install);
        else throw new KeyNotFoundException($"No local or argument named {conditionalNull.Value}.");
        var retainValue = UsesVariable(conditionalNull.WhenNull, conditionalNull.Value)
            || UsesVariable(conditionalNull.WhenNonNull, conditionalNull.Value)
            || !IsNullBooleanTree(conditionalNull.WhenNull) || !IsNullBooleanTree(conditionalNull.WhenNonNull);
        if (retainValue) il.Emit(OpCodes.Dup);
        if (conditionalNull.NonNullFirst)
        {
            var nullLabel = il.DefineLabel();
            il.Emit(OpCodes.Brfalse, nullLabel);
            if (retainValue) il.Emit(OpCodes.Pop);
            EmitTailValue(conditionalNull.WhenNonNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            il.MarkLabel(nullLabel);
            if (retainValue) il.Emit(OpCodes.Pop);
            EmitTailValue(conditionalNull.WhenNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            return;
        }
        if (IsSharedTailCall(conditionalNull.WhenNull))
        {
            var nullLabel = il.DefineLabel();
            il.Emit(OpCodes.Brfalse, nullLabel);
            var bindNonNull = argument >= 0 && !locals.ContainsKey(conditionalNull.Value)
                && UsesVariable(conditionalNull.WhenNonNull, conditionalNull.Value);
            System.Reflection.Emit.Quire.Mpl.LocalBuilder? nonNullValue = null;
            if (bindNonNull)
            {
                nonNullValue = il.DeclareLocal(typeof(object));
                il.Emit(OpCodes.Stloc, nonNullValue);
                locals.Add(conditionalNull.Value, nonNullValue);
            }
            else if (retainValue) il.Emit(OpCodes.Pop);
            EmitTailValue(conditionalNull.WhenNonNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            if (nonNullValue is not null) locals.Remove(conditionalNull.Value);
            il.MarkLabel(nullLabel);
            if (retainValue) il.Emit(OpCodes.Pop);
            EmitTailValue(conditionalNull.WhenNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            return;
        }
        var nonNullLabel = il.DefineLabel();
        il.Emit(OpCodes.Brtrue, nonNullLabel);
        if (retainValue) il.Emit(OpCodes.Pop);
        EmitTailValue(conditionalNull.WhenNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
        il.MarkLabel(nonNullLabel);
        if (retainValue && argument >= 0 && !locals.ContainsKey(conditionalNull.Value)
            && UsesVariable(conditionalNull.WhenNonNull, conditionalNull.Value))
        {
            var value = il.DeclareLocal(typeof(object));
            il.Emit(OpCodes.Stloc, value);
            locals.Add(conditionalNull.Value, value);
            EmitTailValue(conditionalNull.WhenNonNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
            locals.Remove(conditionalNull.Value);
        }
        else if (retainValue)
        {
            il.Emit(OpCodes.Pop);
            EmitTailValue(conditionalNull.WhenNonNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
        }
        else EmitTailValue(conditionalNull.WhenNonNull, il, locals, arguments, methods, typeAliases, install, methodName, returnType);
        return;
    }
    if (expression is MplTail tailExpression)
    {
        if (tailExpression.Expression is not MplCall explicitCall)
            throw new InvalidDataException("tail applies to a function application.");
        EmitCall(explicitCall, il, locals, arguments, methods, typeAliases, install, tail: true);
        il.Emit(OpCodes.Ret);
        return;
    }
    if (expression is MplCall call && call.Function is MplVariable { Name: "Just" })
    {
        EmitValue(expression, il, locals, arguments, methods, typeAliases, install);
        il.Emit(OpCodes.Ret);
        return;
    }
    if (expression is MplCall tailCall)
    {
        EmitCall(tailCall, il, locals, arguments, methods, typeAliases, install, tail: false);
        var callType = tailCall.Function is MplVariable function && methods.TryGetValue(function.Name, out var localMethod)
            ? localMethod.ReturnType : InferCallArgumentType(expression, locals, typeAliases, install);
        if (IsMplValueType(callType) && (returnType is null || returnType == typeof(object)))
            il.Emit(OpCodes.Box, callType);
        il.Emit(OpCodes.Ret);
        return;
    }
    EmitValue(expression, il, locals, arguments, methods, typeAliases, install);
    var valueType = expression is MplCall { Function: MplVariable fallbackFunction }
        && methods.TryGetValue(fallbackFunction.Name, out var fallbackMethod)
        ? fallbackMethod.ReturnType : InferCallArgumentType(expression, locals, typeAliases, install);
    if (IsMplValueType(valueType) && (returnType is null || returnType == typeof(object)))
        il.Emit(OpCodes.Box, valueType);
    il.Emit(OpCodes.Ret);
}

static bool IsSharedTailCall(MplExpr expression) => expression is MplTail { Expression: MplCall call }
    && MplCompilerContext.SharedTailCall is { } shared
    && TailCallKey(call) == shared.Key;

static bool ReturnsByTailCall(MplExpr expression) => expression switch
{
    MplTail => true,
    MplLet let => ReturnsByTailCall(let.Body),
    _ => false,
};

static bool TailCallUsesArgument(MplExpr expression, MplExpr argument) => expression switch
{
    MplTail { Expression: MplCall call } => call.Arguments.Contains(argument),
    MplLet let => TailCallUsesArgument(let.Body, argument),
    _ => false,
};

static int CountNullReturns(MplExpr expression) => expression switch
{
    MplNull => 1,
    MplLet let => CountNullReturns(let.Body),
    MplCaseTag tagged => tagged.Arms.Sum(arm => CountNullReturns(arm.Body))
        + CountNullReturns(tagged.Default),
    MplCaseType typed => CountNullReturns(typed.WhenType) + CountNullReturns(typed.WhenOther),
    MplCaseCons cons => CountNullReturns(cons.WhenCons) + CountNullReturns(cons.WhenEmpty),
    MplCaseJust just => CountNullReturns(just.WhenJust) + CountNullReturns(just.WhenNothing),
    MplCaseZero zero => CountNullReturns(zero.WhenZero) + CountNullReturns(zero.WhenOther),
    MplCaseNull nullable => CountNullReturns(nullable.WhenNull) + CountNullReturns(nullable.WhenOther),
    MplIfNull conditional => CountNullReturns(conditional.WhenNull) + CountNullReturns(conditional.WhenNonNull),
    MplIfTruthy conditional => CountNullReturns(conditional.WhenTrue) + CountNullReturns(conditional.WhenFalse),
    MplTryCatch caught => CountNullReturns(caught.Body) + CountNullReturns(caught.Handler),
    _ => 0,
};

static int CaseReturnCount(MplExpr expression, string returnName) => expression switch
{
    MplVariable { Name: var name } when name == returnName => 1,
    MplLet let => CaseReturnCount(let.Body, returnName),
    MplCaseTag tagged => tagged.Arms.Sum(arm => CaseReturnCount(arm.Body, returnName))
        + CaseReturnCount(tagged.Default, returnName),
    MplCaseType typed => CaseReturnCount(typed.WhenType, returnName)
        + CaseReturnCount(typed.WhenOther, returnName),
    MplCaseCons cons => CaseReturnCount(cons.WhenCons, returnName)
        + CaseReturnCount(cons.WhenEmpty, returnName),
    MplCaseJust just => CaseReturnCount(just.WhenJust, returnName)
        + CaseReturnCount(just.WhenNothing, returnName),
    MplCaseZero zero => CaseReturnCount(zero.WhenZero, returnName)
        + CaseReturnCount(zero.WhenOther, returnName),
    MplCaseNull nullable => CaseReturnCount(nullable.WhenNull, returnName)
        + CaseReturnCount(nullable.WhenOther, returnName),
    MplIfNull conditional => CaseReturnCount(conditional.WhenNull, returnName)
        + CaseReturnCount(conditional.WhenNonNull, returnName),
    MplIfTruthy conditional => CaseReturnCount(conditional.WhenTrue, returnName)
        + CaseReturnCount(conditional.WhenFalse, returnName),
    MplTryCatch caught => CaseReturnCount(caught.Body, returnName)
        + CaseReturnCount(caught.Handler, returnName),
    _ => 0,
};

static (string Key, MplCall Call)? FindRepeatedTailCall(MplExpr expression)
{
    var calls = TailCalls(expression).GroupBy(TailCallKey, StringComparer.Ordinal)
        .FirstOrDefault(group => group.Count() > 1
            && (group.First().Function is MplVariable { Name: var name } && name.Contains('.', StringComparison.Ordinal)
                || group.First().Function is MplField { Receiver: MplVariable { Name: var receiver } }
                    && receiver.Contains('.', StringComparison.Ordinal))
            && group.First().Arguments.All(argument => argument is MplString or MplInteger or MplReal));
    return calls is null ? null : (calls.Key, calls.First());
}

static (MplCall Call, MethodInfo Method)? FindRepeatedCaseTailCall(MplExpr expression,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods)
{
    var candidates = CaseTailCalls(expression).GroupBy(TailCallKey, StringComparer.Ordinal)
        .Where(group => group.Count() > 1)
        .Select(group => group.First())
        .FirstOrDefault(call => call.Function is MplVariable function && methods.ContainsKey(function.Name));
    if (candidates?.Function is not MplVariable target || !methods.TryGetValue(target.Name, out var method))
        return null;
    return (candidates, method);
}

static IEnumerable<MplCall> CaseTailCalls(MplExpr expression)
{
    switch (expression)
    {
        case MplTail { Expression: MplCall call }:
            yield return call;
            foreach (var nested in CaseTailCalls(call)) yield return nested;
            break;
        case MplLet let:
            foreach (var nested in CaseTailCalls(let.Value)) yield return nested;
            foreach (var nested in CaseTailCalls(let.Body)) yield return nested;
            break;
        case MplCaseTag tagged:
            var alternativeGroups = new HashSet<int>();
            foreach (var arm in tagged.Arms.Where(arm => arm.AlternativeGroup == 0
                || alternativeGroups.Add(arm.AlternativeGroup)))
                foreach (var nested in CaseTailCalls(arm.Body)) yield return nested;
            foreach (var nested in CaseTailCalls(tagged.Default)) yield return nested;
            break;
        case MplCaseType typed:
            foreach (var nested in CaseTailCalls(typed.WhenType)) yield return nested;
            foreach (var nested in CaseTailCalls(typed.WhenOther)) yield return nested;
            break;
        case MplCaseCons cons:
            foreach (var nested in CaseTailCalls(cons.WhenCons)) yield return nested;
            foreach (var nested in CaseTailCalls(cons.WhenEmpty)) yield return nested;
            break;
        case MplCaseNull nullable:
            foreach (var nested in CaseTailCalls(nullable.WhenNull)) yield return nested;
            foreach (var nested in CaseTailCalls(nullable.WhenOther)) yield return nested;
            break;
        case MplIfNull conditional:
            foreach (var nested in CaseTailCalls(conditional.WhenNull)) yield return nested;
            foreach (var nested in CaseTailCalls(conditional.WhenNonNull)) yield return nested;
            break;
        case MplIfTruthy conditional:
            foreach (var nested in CaseTailCalls(conditional.WhenTrue)) yield return nested;
            foreach (var nested in CaseTailCalls(conditional.WhenFalse)) yield return nested;
            break;
        case MplTryCatch caught:
            foreach (var nested in CaseTailCalls(caught.Body)) yield return nested;
            foreach (var nested in CaseTailCalls(caught.Handler)) yield return nested;
            break;
        case MplCall nestedCall:
            foreach (var argument in nestedCall.Arguments)
                foreach (var nested in CaseTailCalls(argument)) yield return nested;
            break;
        case MplArray array:
            foreach (var item in array.Items)
                foreach (var nested in CaseTailCalls(item)) yield return nested;
            break;
        case MplNew creation:
            foreach (var argument in creation.Arguments)
                foreach (var nested in CaseTailCalls(argument)) yield return nested;
            break;
    }
}

static IEnumerable<MplCall> TailCalls(MplExpr expression)
{
    switch (expression)
    {
        case MplTail { Expression: MplCall call }:
            yield return call;
            foreach (var nested in TailCalls(call)) yield return nested;
            break;
        case MplLet let:
            foreach (var nested in TailCalls(let.Value)) yield return nested;
            foreach (var nested in TailCalls(let.Body)) yield return nested;
            break;
        case MplCaseTag tagged:
            var alternativeGroups = new HashSet<int>();
            foreach (var arm in tagged.Arms.Where(arm => arm.AlternativeGroup == 0
                || alternativeGroups.Add(arm.AlternativeGroup)))
                foreach (var nested in TailCalls(arm.Body)) yield return nested;
            foreach (var nested in TailCalls(tagged.Default)) yield return nested;
            break;
        case MplCaseCons cons:
            foreach (var nested in TailCalls(cons.WhenCons)) yield return nested;
            foreach (var nested in TailCalls(cons.WhenEmpty)) yield return nested;
            break;
        case MplCaseNull nullable:
            foreach (var nested in TailCalls(nullable.WhenNull)) yield return nested;
            foreach (var nested in TailCalls(nullable.WhenOther)) yield return nested;
            break;
        case MplCaseJust just:
            foreach (var nested in TailCalls(just.WhenJust)) yield return nested;
            foreach (var nested in TailCalls(just.WhenNothing)) yield return nested;
            break;
        case MplCaseType typed:
            foreach (var nested in TailCalls(typed.WhenType)) yield return nested;
            foreach (var nested in TailCalls(typed.WhenOther)) yield return nested;
            break;
        case MplCaseZero zero:
            foreach (var nested in TailCalls(zero.WhenZero)) yield return nested;
            foreach (var nested in TailCalls(zero.WhenOther)) yield return nested;
            break;
        case MplIfNull conditional:
            foreach (var nested in TailCalls(conditional.WhenNull)) yield return nested;
            foreach (var nested in TailCalls(conditional.WhenNonNull)) yield return nested;
            break;
        case MplIfTruthy conditional:
            foreach (var nested in TailCalls(conditional.Condition)) yield return nested;
            foreach (var nested in TailCalls(conditional.WhenTrue)) yield return nested;
            foreach (var nested in TailCalls(conditional.WhenFalse)) yield return nested;
            break;
        case MplCall call:
            foreach (var argument in call.Arguments)
                foreach (var nested in TailCalls(argument)) yield return nested;
            break;
        case MplArray array:
            foreach (var item in array.Items)
                foreach (var nested in TailCalls(item)) yield return nested;
            break;
        case MplNew creation:
            foreach (var argument in creation.Arguments)
                foreach (var nested in TailCalls(argument)) yield return nested;
            break;
    }
}

static string TailCallKey(MplCall call) => call.Function switch
{
    MplVariable function => function.Name + "(" + string.Join(",", call.Arguments.Select(ExpressionKey)) + ")",
    _ => call.ToString(),
};

static string ExpressionKey(MplExpr expression) => expression switch
{
    MplVariable variable => "v:" + variable.Name,
    MplString value => "s:" + value.Value,
    MplInteger value => "i:" + value.Value + ":" + value.Unsigned,
    MplReal value => "r:" + value.Value.ToString("R", CultureInfo.InvariantCulture),
    MplNull => "null",
    _ => expression.ToString() ?? "",
};

static bool UsesVariable(MplExpr expression, string name) => expression switch
{
    MplVariable variable => variable.Name == name,
    MplField field => UsesVariable(field.Receiver, name),
    MplIndex index => UsesVariable(index.Table, name) || UsesVariable(index.Key, name),
    MplLet let => UsesVariable(let.Value, name) || (let.Name != name && UsesVariable(let.Body, name)),
    MplIfNull conditional => conditional.Value == name
        || UsesVariable(conditional.WhenNull, name) || UsesVariable(conditional.WhenNonNull, name),
    MplIfTruthy conditional => UsesVariable(conditional.Condition, name)
        || UsesVariable(conditional.WhenTrue, name) || UsesVariable(conditional.WhenFalse, name),
    MplCall call => UsesVariable(call.Function, name) || call.Arguments.Any(argument => UsesVariable(argument, name)),
    MplAsType cast => UsesVariable(cast.Value, name),
    MplCaseTag tagCase => UsesVariable(tagCase.Value, name)
        || tagCase.Arms.Any(arm => arm.BoundFields.All(binder => binder != name)
            && UsesVariable(arm.Body, name))
        || UsesVariable(tagCase.Default, name),
    MplArray array => array.Items.Any(item => UsesVariable(item, name)),
    MplNew creation => creation.Arguments.Any(argument => UsesVariable(argument, name)),
    MplTail tail => UsesVariable(tail.Expression, name),
    MplSetField set => UsesVariable(set.Value, name),
    MplSetIndex set => UsesVariable(set.Table, name) || UsesVariable(set.Key, name)
        || UsesVariable(set.Value, name),
    MplSequence sequence => sequence.Expressions.Any(item => UsesVariable(item, name)),
    _ => false,
};

static bool IsNullBooleanTree(MplExpr expression) => expression switch
{
    MplNull => true,
    MplVariable { Name: "True.singleton" } => true,
    MplIfNull conditional => IsNullBooleanTree(conditional.WhenNull)
        && IsNullBooleanTree(conditional.WhenNonNull),
    MplIfTruthy conditional => IsNullBooleanTree(conditional.WhenTrue)
        && IsNullBooleanTree(conditional.WhenFalse),
    _ => false,
};

static void EmitStatement(MplExpr expression,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    if (expression is MplSetField setField)
    {
        if (!MplCompilerContext.Fields.TryGetValue(setField.Name, out var field))
            throw new MissingFieldException("Mpl module values", setField.Name);
        EmitValue(setField.Value, il, locals, arguments, methods, typeAliases, install);
        if (field.FieldType == typeof(object))
            BoxValueIfNeeded(setField.Value, il, locals, typeAliases);
        il.Emit(OpCodes.Stsfld, field);
        return;
    }
    if (expression is MplSetIndex set)
    {
        EmitValue(set.Table, il, locals, arguments, methods, typeAliases, install);
        EmitValue(set.Key, il, locals, arguments, methods, typeAliases, install);
        EmitValue(set.Value, il, locals, arguments, methods, typeAliases, install);
        var setItem = typeof(System.Collections.Hashtable).GetMethod("set_Item",
            BindingFlags.Public | BindingFlags.Instance, binder: null, [typeof(object), typeof(object)], modifiers: null)
            ?? throw new MissingMethodException("System.Collections.Hashtable.set_Item");
        il.Emit(OpCodes.Call, setItem);
        return;
    }
    if (expression is MplCall call)
    {
        EmitCall(call, il, locals, arguments, methods, typeAliases, install, tail: false);
        if (CallReturnType(call, locals, typeAliases, methods, install) != typeof(void)) il.Emit(OpCodes.Pop);
        return;
    }
    throw new NotSupportedException($"Statement lowering is not implemented for {expression}.");
}

static void EmitUpdateStatements(MplExpr expression,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    if (expression is MplLet let)
    {
        EmitValue(let.Value, il, locals, [], methods, typeAliases, install);
        var localType = let.TypeName is not null
            ? ResolveMplLocalType(let.TypeName, typeAliases, install)
            : InferCallArgumentType(let.Value, locals, typeAliases, install);
        var local = il.DeclareLocal(localType);
        locals.Add(let.Name, local);
        il.Emit(OpCodes.Stloc, local);
        EmitUpdateStatements(let.Body, il, locals, methods, typeAliases, install);
        locals.Remove(let.Name);
        return;
    }
    if (expression is MplSequence sequence)
    {
        foreach (var item in sequence.Expressions)
            EmitUpdateStatements(item, il, locals, methods, typeAliases, install);
        return;
    }
    EmitStatement(expression, il, locals, [], methods, typeAliases, install);
}

static Type CallReturnType(MplCall call,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals,
    IReadOnlyDictionary<string, Type> typeAliases,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods, string install)
{
    if (call.Function is MplVariable { Name: "Just" }) return typeof(object);
    if (call.Function is MplVariable local && methods.TryGetValue(local.Name, out var method)) return method.ReturnType;
    if (call.Function is MplVariable operation && IsMplOperator(operation.Name))
        return ResolvePreludeOperator(operation.Name, call.Arguments, locals, typeAliases, install).ReturnType;
    if (call.Function is MplField instanceMethod)
    {
        var receiverType = InferCallArgumentType(instanceMethod.Receiver, locals, typeAliases, install);
        if (receiverType == typeof(object) && instanceMethod.Name.StartsWith("Call_", StringComparison.Ordinal))
            receiverType = ResolveImportedType("Mpl.Run.Function", install);
        var target = ResolveInstanceMethod(receiverType, instanceMethod.Name, call.Arguments.Count,
            call.Arguments.Select(argument => InferCallArgumentType(argument, locals, typeAliases, install)).ToArray());
        return target.ReturnType;
    }
    var name = ((MplVariable)call.Function).Name;
    if (!name.Contains('.', StringComparison.Ordinal))
        return ResolveUnqualifiedImportedFunction(name, call.Arguments.Count, install).ReturnType;
    var dot = name.LastIndexOf('.');
    var assemblyName = name[..dot];
    var methodName = name[(dot + 1)..];
    var assembly = Assembly.LoadFrom(Path.Combine(install, assemblyName + ".dll"));
    var type = assembly.GetType(assemblyName + ".values", throwOnError: true)!;
    var external = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
        .Single(candidate => candidate.Name == methodName && candidate.GetParameters().Length == call.Arguments.Count);
    return external.ReturnType;
}

static void EmitCall(MplCall call,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install, bool tail)
{
    if (call.Function is MplField instanceMethod)
    {
        var receiverType = InferCallArgumentType(instanceMethod.Receiver, locals, typeAliases, install);
        if (receiverType == typeof(object) && instanceMethod.Name.StartsWith("Call_", StringComparison.Ordinal))
            receiverType = ResolveImportedType("Mpl.Run.Function", install);
        var argumentTypes = call.Arguments.Select(argument => InferCallArgumentType(argument, locals, typeAliases, install)).ToArray();
        var method = ResolveInstanceMethod(receiverType, instanceMethod.Name, call.Arguments.Count, argumentTypes);
        EmitValue(instanceMethod.Receiver, il, locals, arguments, methods, typeAliases, install);
        for (var index = 0; index < call.Arguments.Count; index++)
        {
            var argument = call.Arguments[index];
            EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
            if (method.GetParameters()[index].ParameterType == typeof(object))
                BoxValueIfNeeded(argument, il, locals, typeAliases);
        }
        if (tail) il.Emit(OpCodes.Tailcall);
        il.Emit(method.IsVirtual || method.DeclaringType?.FullName == "Mpl.Run.Function"
            ? OpCodes.Callvirt : OpCodes.Call, method);
        return;
    }
    if (call.Function is not MplVariable function)
        throw new NotSupportedException($"Function values are not supported yet: {call.Function} in {call}.");
    if (function.Name == "mpl_bool" && call.Arguments.Count == 1)
    {
        EmitValue(call.Arguments[0], il, locals, arguments, methods, typeAliases, install);
        EmitMplBooleanFromI4(il, install);
        return;
    }
    if (function.Name is "mul" or "div" or "*." or "/." or "+." or "-." or "==." or "!=." or ">." or "<." or ">=." or "<=."
        or "==" or "!=" or ">" or "<" or ">=" or "<=")
    {
        if (call.Arguments.Count == 2
            && call.Arguments.All(argument => InferCallArgumentType(argument, locals, typeAliases, install) == typeof(int))
            && TryGetInt32Operator(function.Name, out var int32Operator, out var returnsBoolean))
        {
            foreach (var argument in call.Arguments)
                EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
            il.Emit(int32Operator);
            if (returnsBoolean) EmitMplBooleanFromI4(il, install);
            return;
        }
        var method = ResolvePreludeOperator(function.Name, call.Arguments, locals, typeAliases, install);
        foreach (var argument in call.Arguments)
        {
            EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
            BoxValueIfNeeded(argument, il, locals, typeAliases);
        }
        if (tail) il.Emit(OpCodes.Tailcall);
        il.Emit(OpCodes.Call, method);
        return;
    }
    if (function.Name is "i4_array" or "object_array")
    {
        if (call.Arguments.Count != 1) throw new InvalidDataException($"{function.Name} takes one source argument.");
        EmitValue(call.Arguments[0], il, locals, arguments, methods, typeAliases, install);
        return;
    }
    if (function.Name == "Complex" && call.Arguments.Count == 2
        && TryEmitPooledComplex(call.Arguments, il))
        return;
    if (function.Name == "Just")
    {
        foreach (var argument in call.Arguments) EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
        var prelude = Assembly.LoadFrom(Path.Combine(install, "MplPrelude.dll"));
        var justCtor = prelude.GetType("MplPrelude.Just", throwOnError: true)!
            .GetConstructor([typeof(object)]) ?? throw new MissingMethodException("MplPrelude.Just..ctor(object)");
        il.Emit(OpCodes.Newobj, justCtor);
        return;
    }
    if (methods.TryGetValue(function.Name, out var localMethod))
    {
        for (var index = 0; index < call.Arguments.Count; index++)
        {
            var argument = call.Arguments[index];
            EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
            if (localMethod.GetParameters()[index].ParameterType == typeof(object))
                BoxValueIfNeeded(argument, il, locals, typeAliases);
        }
        if (tail) il.Emit(OpCodes.Tailcall);
        il.Emit(OpCodes.Call, localMethod);
        return;
    }
    if (!function.Name.Contains('.', StringComparison.Ordinal) && function.Name != "length")
    {
        var imported = ResolveUnqualifiedImportedFunction(function.Name, call.Arguments.Count, install);
        EmitImportedArguments(imported, call.Arguments, il, locals, arguments, methods, typeAliases, install);
        if (tail) il.Emit(OpCodes.Tailcall);
        il.Emit(OpCodes.Call, imported);
        return;
    }
    if (function.Name == "length")
    {
        foreach (var argument in call.Arguments) EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
        var prelude = Assembly.LoadFrom(Path.Combine(install, "MplPrelude.dll"));
        var values = prelude.GetType("MplPrelude.values", throwOnError: true)!;
        var length = values.GetMethod("length", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
            binder: null, [typeof(object)], modifiers: null)
            ?? throw new MissingMethodException(values.FullName, "length");
        if (tail) il.Emit(OpCodes.Tailcall);
        il.Emit(OpCodes.Call, length);
        il.Emit(OpCodes.Unbox, typeof(int));
        il.Emit(OpCodes.Ldobj, typeof(int));
        return;
    }
    if (function.Name == "AppException.Raise")
    {
        if (call.Arguments.Count is < 1 or > 2)
            throw new InvalidDataException("AppException.Raise supports one or two source arguments.");
        foreach (var argument in call.Arguments) EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
        var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
        var appException = runtime.GetType("Mpl.Run.AppException", throwOnError: true)!;
        var raise = appException.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
            .First(candidate => candidate.Name == "Raise" && candidate.GetParameters().Length == call.Arguments.Count
                && candidate.GetParameters()[0].ParameterType == typeof(string)
                && (call.Arguments.Count == 1 || candidate.GetParameters()[1].ParameterType == typeof(uint)));
        if (tail) il.Emit(OpCodes.Tailcall);
        il.Emit(OpCodes.Call, raise);
        return;
    }
    if (function.Name.Contains('.', StringComparison.Ordinal))
    {
        var dot = function.Name.LastIndexOf('.');
        var assemblyName = function.Name[..dot];
        var memberName = function.Name[(dot + 1)..];
        MethodInfo external;
        if (!File.Exists(Path.Combine(install, assemblyName + ".dll")))
        {
            external = ResolveImportedMethod(assemblyName, memberName, call.Arguments.Count, install,
                call.Arguments.Select(argument => InferCallArgumentType(argument, locals, typeAliases, install)).ToArray());
            if (memberName == "closure" && external.IsGenericMethod
                && external.DeclaringType?.FullName == "Mpl.Run.Function")
                external = external.GetGenericMethodDefinition().MakeGenericMethod(
                    call.Arguments.Count > 1
                        ? InferCallArgumentType(call.Arguments[1], locals, typeAliases, install)
                        : typeof(object));
        }
        else
        {
            var assembly = Assembly.LoadFrom(Path.Combine(install, assemblyName + ".dll"));
            var type = assembly.GetType(assemblyName + ".values", throwOnError: true)!;
            var candidates = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).ToArray();
            var argumentTypes = call.Arguments.Select(argument => ExpressionType(argument, locals, typeAliases)).ToArray();
            var matching = candidates
                .Where(candidate => candidate.Name == memberName
                    && candidate.GetParameters().Length == call.Arguments.Count
                    && candidate.GetParameters().Select((parameter, index) => parameter.ParameterType.IsAssignableFrom(argumentTypes[index])).All(matches => matches))
                .ToArray();
            external = matching.Length == 1 ? matching[0]
                : throw new MissingMethodException($"{type.FullName}.{memberName}({string.Join(",", argumentTypes.Select(argument => argument.FullName))}); candidates: {string.Join("; ", candidates.Where(candidate => candidate.Name == memberName).Select(candidate => candidate.ToString()))}");
        }
        EmitImportedArguments(external, call.Arguments, il, locals, arguments, methods, typeAliases, install);
        if (tail) il.Emit(OpCodes.Tailcall);
        var usesVirtualCall = !external.IsStatic && (external.IsVirtual
            || external.DeclaringType?.FullName == "Mpl.Run.Function");
        il.Emit(usesVirtualCall ? OpCodes.Callvirt : OpCodes.Call, external);
        return;
    }
    foreach (var argument in call.Arguments) EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
    throw new NotSupportedException($"Call target {function.Name} has not been lowered.");
}

static bool TryGetInt32Operator(string name, out OpCode operation, out bool returnsBoolean)
{
    (operation, returnsBoolean) = name switch
    {
        "+." or "+" => (OpCodes.Add, false),
        "-." or "-" => (OpCodes.Sub, false),
        "*." or "*" => (OpCodes.Mul, false),
        "/." or "/" => (OpCodes.Div, false),
        "==." or "==" => (OpCodes.Ceq, true),
        "!=." or "!=" => (OpCodes.Ceq, true),
        ">." or ">" => (OpCodes.Cgt, true),
        "<." or "<" => (OpCodes.Clt, true),
        ">=." or ">=" => (OpCodes.Clt, true),
        "<=." or "<=" => (OpCodes.Cgt, true),
        _ => (default, false),
    };
    return name is "+." or "+" or "-." or "-" or "*." or "*" or "/." or "/" or "==." or "=="
        or "!=." or "!=" or ">." or ">" or "<." or "<" or ">=." or ">=" or "<=." or "<=";
}

static void EmitMplBooleanFromI4(System.Reflection.Emit.Quire.Mpl.ILGenerator il, string install)
{
    var truthLabel = il.DefineLabel();
    var endLabel = il.DefineLabel();
    il.Emit(OpCodes.Dup);
    il.Emit(OpCodes.Brtrue, truthLabel);
    il.Emit(OpCodes.Pop);
    il.Emit(OpCodes.Ldnull);
    il.Emit(OpCodes.Br, endLabel);
    il.MarkLabel(truthLabel);
    il.Emit(OpCodes.Pop);
    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var truth = runtime.GetType("Mpl.Run.True", throwOnError: true)!
        .GetField("singleton", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new MissingFieldException("Mpl.Run.True", "singleton");
    il.Emit(OpCodes.Ldsfld, truth);
    il.MarkLabel(endLabel);
}

static bool TryEmitPooledComplex(IReadOnlyList<MplExpr> arguments,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il)
{
    static double? NumericValue(MplExpr expression) => expression switch
    {
        MplInteger integer => integer.Value,
        MplReal real => real.Value,
        _ => null,
    };

    var real = NumericValue(arguments[0]);
    var imaginary = NumericValue(arguments[1]);
    if (real is null || imaginary is null) return false;
    foreach (var (name, field) in MplCompilerContext.Fields)
    {
        var match = Regex.Match(name, @"\AComplex\(([^,]+),([^)]+)\)\z",
            RegexOptions.CultureInvariant);
        if (!match.Success
            || !double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var candidateReal)
            || !double.TryParse(match.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var candidateImaginary)
            || candidateReal != real.Value || candidateImaginary != imaginary.Value)
            continue;
        il.Emit(OpCodes.Ldsfld, field);
        return true;
    }
    return false;
}

static MethodInfo ResolveInstanceMethod(Type receiverType, string methodName, int parameterCount,
    IReadOnlyList<Type>? argumentTypes)
{
    var methods = receiverType.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        .Where(candidate => candidate.Name == methodName && candidate.GetParameters().Length == parameterCount)
        .ToList();
    if (argumentTypes is not null && methods.Count > 1)
    {
        var scored = methods.Select(method => (Method: method, Score: InstanceCallArgumentsScore(method, argumentTypes)))
            .Where(candidate => candidate.Score >= 0).ToArray();
        var maxScore = scored.Select(candidate => candidate.Score).DefaultIfEmpty(-1).Max();
        methods = scored.Where(candidate => candidate.Score == maxScore).Select(candidate => candidate.Method).ToList();
    }
    var result = methods.Count switch
    {
        1 => methods[0],
        0 => throw new MissingMethodException($"Instance method {receiverType.FullName}.{methodName}/{parameterCount} was not found."),
        _ => throw new AmbiguousMatchException($"Instance method {receiverType.FullName}.{methodName}/{parameterCount} is ambiguous."),
    };
    if (!result.IsGenericMethodDefinition) return result;
    var genericArguments = methodName == "Call_4" && result.GetGenericArguments().Length == parameterCount + 1
        && argumentTypes is not null
        ? new[] { typeof(object) }.Concat(argumentTypes).ToArray()
        : Enumerable.Repeat(typeof(object), result.GetGenericArguments().Length).ToArray();
    return result.MakeGenericMethod(genericArguments);
}

static int InstanceCallArgumentsScore(MethodInfo method, IReadOnlyList<Type> argumentTypes)
{
    var parameters = method.GetParameters();
    if (argumentTypes.Count != parameters.Length) return -1;
    var score = 0;
    for (var index = 0; index < argumentTypes.Count; index++)
    {
        var expected = parameters[index].ParameterType;
        var actual = argumentTypes[index];
        if (actual == expected) { score += 4; continue; }
        if (expected == typeof(object)) continue;
        if (expected.IsAssignableFrom(actual)) { score += 2; continue; }
        if (actual == typeof(object) && !expected.IsValueType) continue;
        return -1;
    }
    return score;
}

static void EmitImportedArguments(MethodInfo method, IReadOnlyList<MplExpr> callArguments,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    var offset = method.IsStatic ? 0 : 1;
    if (callArguments.Count != method.GetParameters().Length + offset)
        throw new InvalidDataException($"{method.DeclaringType?.FullName}.{method.Name} expects "
            + $"{method.GetParameters().Length + offset} source arguments, received {callArguments.Count}.");
    for (var index = 0; index < callArguments.Count; index++)
    {
        var argument = callArguments[index];
        var parameterIndex = index - offset;
        var parameterType = parameterIndex >= 0
            ? method.GetParameters()[parameterIndex].ParameterType
            : null;
        var previousRawDelegate = MplCompilerContext.EmitRawDelegate;
        if (parameterType == typeof(Delegate)) MplCompilerContext.EmitRawDelegate = true;
        try
        {
            EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
        }
        finally
        {
            MplCompilerContext.EmitRawDelegate = previousRawDelegate;
        }
        if (parameterType == typeof(object))
            BoxValueIfNeeded(argument, il, locals, typeAliases);
    }
}

static Type InferCallArgumentType(MplExpr expression,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    if (expression is MplVariable { Name: "True.singleton" })
        return Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"))
            .GetType("Mpl.Run.True", throwOnError: true)!;
    if (expression is MplVariable { Name: var staticFieldName } && staticFieldName.Contains('.', StringComparison.Ordinal))
        return ResolveExternalField(staticFieldName, install).FieldType;
    if (expression is MplCall { Function: MplVariable operation } operatorCall && IsMplOperator(operation.Name))
    {
        var argumentTypes = operatorCall.Arguments
            .Select(argument => InferCallArgumentType(argument, locals, typeAliases, install)).ToArray();
        if (argumentTypes.Length == 2 && argumentTypes.All(type => type == typeof(int))
            && TryGetInt32Operator(operation.Name, out _, out var returnsBoolean))
            return returnsBoolean ? typeof(object) : typeof(int);
        return ResolvePreludeOperator(operation.Name, operatorCall.Arguments, locals, typeAliases, install).ReturnType;
    }
    if (expression is MplAsType cast)
        return ResolveMplLocalType(cast.TypeName, typeAliases, install);
    if (expression is MplCall { Function: MplVariable function } call && function.Name.Contains('.', StringComparison.Ordinal))
    {
        var dot = function.Name.LastIndexOf('.');
        var method = ResolveImportedMethod(function.Name[..dot], function.Name[(dot + 1)..], call.Arguments.Count,
            install, call.Arguments.Select(argument => InferCallArgumentType(argument, locals, typeAliases, install)).ToArray());
        return ImportedSourceReturnType(function.Name, method.ReturnType, install);
    }
    if (expression is MplCall { Function: MplField field } instanceCall)
    {
        var receiverType = InferCallArgumentType(field.Receiver, locals, typeAliases, install);
        if (receiverType == typeof(object) && field.Name.StartsWith("Call_", StringComparison.Ordinal))
            receiverType = ResolveImportedType("Mpl.Run.Function", install);
        var argumentTypes = instanceCall.Arguments
            .Select(argument => InferCallArgumentType(argument, locals, typeAliases, install)).ToArray();
        return ResolveInstanceMethod(receiverType, field.Name, instanceCall.Arguments.Count, argumentTypes).ReturnType;
    }
    return ExpressionType(expression, locals, typeAliases);
}

static bool IsMplOperator(string name) => name is "mul" or "div" or "*." or "/." or "+." or "-."
    or "+" or "-" or "*" or "/"
    or "==." or "!=." or ">." or "<." or ">=." or "<=." or "==" or "!=" or ">" or "<" or ">=" or "<=";

static MethodInfo ResolvePreludeOperator(string sourceName, IReadOnlyList<MplExpr> arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    var name = sourceName switch { "mul" => "*.", "div" => "/.", _ => sourceName };
    var type = Assembly.LoadFrom(Path.Combine(install, "MplPrelude.dll"))
        .GetType("MplPrelude.values", throwOnError: true)!;
    var candidates = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
        .Where(candidate => candidate.Name == name && candidate.GetParameters().Length == arguments.Count)
        .ToArray();
    var argumentTypes = arguments.Select(argument => InferCallArgumentType(argument, locals, typeAliases, install)).ToArray();
    var scored = candidates.Select(candidate => (Method: candidate, Score: CallArgumentsScore(candidate, argumentTypes)))
        .Where(candidate => candidate.Score >= 0).ToArray();
    var maxScore = scored.Select(candidate => candidate.Score).DefaultIfEmpty(-1).Max();
    var selected = scored.Where(candidate => candidate.Score == maxScore).Select(candidate => candidate.Method).ToArray();
    return selected.Length switch
    {
        1 => selected[0],
        0 => throw new MissingMethodException($"MplPrelude.values.{name}/{arguments.Count} was not found for source argument types {string.Join(",", argumentTypes.Select(type => type.FullName))}."),
        _ => throw new AmbiguousMatchException($"MplPrelude.values.{name}/{arguments.Count} is ambiguous for source argument types {string.Join(",", argumentTypes.Select(type => type.FullName))}."),
    };
}

static Type ImportedSourceReturnType(string qualifiedName, Type reflectedReturnType, string install)
{
    if (!MplCompilerContext.ImportedSourceReturnTypes.TryGetValue(qualifiedName, out var sourceType))
        return reflectedReturnType;
    var simple = Regex.Match(sourceType, @"\A[A-Za-z_][A-Za-z0-9_.]*").Value;
    var runtimeType = simple switch
    {
        "Mpl.String" => "System.String",
        "Mpl.MatVal" => "Mcd.MatVal",
        "Mpl.NumVal" => "Mcd.NumVal",
        "Mpl.DimVal" => "Mcd.DimVal",
        _ => null,
    };
    if (runtimeType is null) return reflectedReturnType;
    if (runtimeType == "System.String") return typeof(string);
    return Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"))
        .GetType(runtimeType, throwOnError: true)!;
}

static void BoxValueIfNeeded(MplExpr expression,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals,
    IReadOnlyDictionary<string, Type> typeAliases)
{
    var type = ExpressionType(expression, locals, typeAliases);
    if (IsMplValueType(type)) il.Emit(OpCodes.Box, type);
}

static MethodInfo ResolveImportedMethod(string typeName, string methodName, int parameterCount, string install,
    IReadOnlyList<Type>? argumentTypes = null)
{
    var types = ResolveImportedTypes(typeName, install);
    var methods = new List<MethodInfo>();
    foreach (var type in types)
        methods.AddRange(type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance)
            .Where(candidate => candidate.Name == methodName
                && candidate.GetParameters().Length + (candidate.IsStatic ? 0 : 1) == parameterCount));
    if (argumentTypes is not null && methods.Count > 1)
    {
        var scored = methods.Select(method => (Method: method, Score: CallArgumentsScore(method, argumentTypes)))
            .Where(candidate => candidate.Score >= 0).ToArray();
        var maxScore = scored.Select(candidate => candidate.Score).DefaultIfEmpty(-1).Max();
        methods = scored.Where(candidate => candidate.Score == maxScore).Select(candidate => candidate.Method).ToList();
    }
    var result = methods.Count switch
    {
        1 => methods[0],
        0 => throw new MissingMethodException($"Imported method {typeName}.{methodName}/{parameterCount} did not match an @-mapped import."),
        _ => throw new AmbiguousMatchException($"Imported method {typeName}.{methodName}/{parameterCount} matched {methods.Count} methods."),
    };
    return result.IsGenericMethodDefinition ? CloseImportedGenericMethod(result, argumentTypes) : result;
}

static MethodInfo CloseImportedGenericMethod(MethodInfo method, IReadOnlyList<Type>? argumentTypes)
{
    var genericParameters = method.GetGenericArguments();
    var genericTypes = Enumerable.Repeat(typeof(object), genericParameters.Length).ToArray();
    if (argumentTypes is not null)
    {
        var offset = method.IsStatic ? 0 : 1;
        var parameters = method.GetParameters();
        for (var genericIndex = 0; genericIndex < genericParameters.Length; genericIndex++)
        {
            var parameterIndex = Array.FindIndex(parameters, parameter => parameter.ParameterType == genericParameters[genericIndex]);
            if (parameterIndex >= 0 && argumentTypes.Count > parameterIndex + offset)
                genericTypes[genericIndex] = argumentTypes[parameterIndex + offset];
        }
    }
    return method.MakeGenericMethod(genericTypes);
}

static int CallArgumentsScore(MethodInfo method, IReadOnlyList<Type> argumentTypes)
{
    if (argumentTypes.Count != method.GetParameters().Length + (method.IsStatic ? 0 : 1)) return -1;
    var score = 0;
    var offset = method.IsStatic ? 0 : 1;
    for (var index = 0; index < argumentTypes.Count; index++)
    {
        var expected = index == 0 && !method.IsStatic ? method.DeclaringType! : method.GetParameters()[index - offset].ParameterType;
        var actual = argumentTypes[index];
        if (actual == expected) { score += 4; continue; }
        if (expected == typeof(object)) continue;
        if (expected.IsAssignableFrom(actual)) { score += 2; continue; }
        if (actual == typeof(object) && !expected.IsValueType) continue;
        return -1;
    }
    return score;
}

static Type[] ResolveImportedTypes(string typeName, string install)
{
    if (MplCompilerContext.ImportedTypes.TryGetValue(typeName + ".values", out var moduleAssembly))
    {
        var module = Assembly.LoadFrom(Path.Combine(install, moduleAssembly + ".dll"));
        var values = module.GetType(typeName + ".values", throwOnError: false);
        if (values is not null) return [values];
    }
    var known = MplCompilerContext.ImportedTypes.ToArray();
    if (typeName.Contains('.', StringComparison.Ordinal)
        && !known.Any(pair => pair.Key == typeName)
        && MplCompilerContext.TypeMapImportedTypes.TryGetValue(typeName, out var mappedAssembly))
        known = known.Append(new KeyValuePair<string, string>(typeName, mappedAssembly)).ToArray();
    var fullTypeNames = typeName.Contains('.', StringComparison.Ordinal)
        ? known.Select(pair => (FullName: typeName, pair.Value)).Distinct().ToArray()
        : known.Select(pair => (FullName: pair.Key[..(pair.Key.LastIndexOf('.') + 1)] + typeName, pair.Value))
            .Distinct().ToArray();
    var types = new List<Type>();
    foreach (var (fullName, assemblyName) in fullTypeNames)
    {
        if (assemblyName != "mscorlib" && assemblyName.StartsWith("System.", StringComparison.Ordinal)
            && !File.Exists(Path.Combine(install, assemblyName + ".dll")))
            continue;
        var assembly = assemblyName == "mscorlib"
            ? typeof(object).Assembly
            : Assembly.LoadFrom(Path.Combine(install, assemblyName + ".dll"));
        var type = assembly.GetType(fullName, throwOnError: false);
        if (type is not null) types.Add(type);
    }
    if (types.Count == 0 && typeName.StartsWith("System.", StringComparison.Ordinal))
    {
        var type = typeName == typeof(Math).FullName ? typeof(Math)
            : typeof(object).Assembly.GetType(typeName, throwOnError: false)
            ?? Type.GetType(typeName + ", System.Runtime", throwOnError: false)
            ?? Type.GetType(typeName + ", System.Private.CoreLib", throwOnError: false);
        if (type is not null) types.Add(type);
    }
    return types.Distinct().ToArray();
}

static void EmitNullBoolean(string name,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals,
    string[] arguments, string install)
{
    var nonNull = il.DefineLabel();
    var end = il.DefineLabel();
    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var truth = runtime.GetType("Mpl.Run.True", throwOnError: true)!
        .GetField("singleton", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new MissingFieldException("Mpl.Run.True", "singleton");
    if (locals.TryGetValue(name, out var local)) il.Emit(OpCodes.Ldloc, local);
    else if (Array.IndexOf(arguments, name) is var argumentIndex && argumentIndex >= 0)
        EmitLoadArgument(il, argumentIndex);
    else if (name.Contains('.', StringComparison.Ordinal))
        EmitExternalStaticField(il, name, install);
    else throw new KeyNotFoundException($"No local or argument named {name}.");
    il.Emit(OpCodes.Dup);
    il.Emit(OpCodes.Brtrue, nonNull);
    il.Emit(OpCodes.Pop);
    il.Emit(OpCodes.Ldsfld, truth);
    il.Emit(OpCodes.Br, end);
    il.MarkLabel(nonNull);
    il.Emit(OpCodes.Pop);
    il.Emit(OpCodes.Ldnull);
    il.MarkLabel(end);
}

static void EmitDataConstructorSwitchValue(MplCaseTag expression,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    var groupName = MplCompilerContext.DataConstructorGroups[expression.Arms[0].Constructor];
    var groupTags = MplCompilerContext.DataConstructorTags
        .Where(pair => MplCompilerContext.DataConstructorGroups[pair.Key] == groupName)
        .Select(pair => pair.Value).ToArray();
    var end = il.DefineLabel();
    var defaultLabel = il.DefineLabel();
    var labels = expression.Arms.ToDictionary(
        arm => MplCompilerContext.DataConstructorTags[arm.Constructor],
        _ => il.DefineLabel());
    var maxTag = groupTags.DefaultIfEmpty(0).Max();
    var switchLabels = Enumerable.Range(0, maxTag + 1)
        .Select(tag => labels.TryGetValue(tag, out var label) ? label : defaultLabel).ToArray();
    var keepScrutinee = expression.Value is not MplIndex
        || expression.Arms.Any(arm => arm.BoundFields.Any(binder => binder is not null));

    EmitValue(expression.Value, il, locals, arguments, methods, typeAliases, install);
    if (keepScrutinee) il.Emit(OpCodes.Dup);
    var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
    var tagType = runtime.GetType("Mpl.Run.Tag", throwOnError: true)!;
    var tagField = tagType.GetField("m_tag", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new MissingFieldException(tagType.FullName, "m_tag");
    il.Emit(OpCodes.Ldfld, tagField);
    il.Emit(OpCodes.Switch, switchLabels);
    foreach (var arm in expression.Arms)
    {
        il.MarkLabel(labels[MplCompilerContext.DataConstructorTags[arm.Constructor]]);
        if (arm.BoundFields.Any(binder => binder is not null))
        {
            var constructorTypeName = arm.Constructor.StartsWith("EfiSymbolicsParser.", StringComparison.Ordinal)
                ? arm.Constructor
                : MplCompilerContext.DataConstructorTypes.GetValueOrDefault(arm.Constructor,
                    MplCompilerContext.CurrentModuleName + "." + arm.Constructor);
            var constructorType = ResolveImportedType(constructorTypeName, install);
            var constructorLocal = il.DeclareLocal(constructorType);
            il.Emit(OpCodes.Stloc, constructorLocal);
            var aliases = new List<string>();
            for (var index = 0; index < arm.BoundFields.Count; index++)
            {
                if (arm.BoundFields[index] is not { } binder) continue;
                var field = constructorType.GetField($"Field{index + 1}", BindingFlags.Public
                    | BindingFlags.NonPublic | BindingFlags.Instance)
                    ?? throw new MissingFieldException(constructorType.FullName, $"Field{index + 1}");
                MplCompilerContext.FieldAliases[binder] = (constructorLocal, field);
                aliases.Add(binder);
            }
            EmitValue(arm.Body, il, locals, arguments, methods, typeAliases, install);
            foreach (var binder in aliases) MplCompilerContext.FieldAliases.Remove(binder);
        }
        else
        {
            if (keepScrutinee) il.Emit(OpCodes.Pop);
            EmitValue(arm.Body, il, locals, arguments, methods, typeAliases, install);
        }
        BoxValueIfNeeded(arm.Body, il, locals, typeAliases);
        il.Emit(OpCodes.Br, end);
    }
    il.MarkLabel(defaultLabel);
    if (keepScrutinee) il.Emit(OpCodes.Pop);
    if (expression.Default is MplMatchFailure)
    {
        EmitPatternMatchException(il, install);
        il.MarkLabel(end);
        return;
    }
    EmitValue(expression.Default, il, locals, arguments, methods, typeAliases, install);
    BoxValueIfNeeded(expression.Default, il, locals, typeAliases);
    il.MarkLabel(end);
}

static void EmitValue(MplExpr expression,
    System.Reflection.Emit.Quire.Mpl.ILGenerator il,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.MethodBuilder> methods,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    switch (expression)
    {
        case MplTail { Expression: MplCall call }:
            EmitCall(call, il, locals, arguments, methods, typeAliases, install, tail: true);
            il.Emit(OpCodes.Ret);
            return;
        case MplLet let:
        {
            EmitValue(let.Value, il, locals, arguments, methods, typeAliases, install);
            var localType = let.TypeName is not null
                ? ResolveMplLocalType(let.TypeName, typeAliases, install)
                : InferCallArgumentType(let.Value, locals, typeAliases, install);
            var local = il.DeclareLocal(localType);
            locals.Add(let.Name, local);
            il.Emit(OpCodes.Stloc, local);
            EmitValue(let.Body, il, locals, arguments, methods, typeAliases, install);
            locals.Remove(let.Name);
            return;
        }
        case MplVariable variable when locals.TryGetValue(variable.Name, out var local):
            il.Emit(OpCodes.Ldloc, local);
            return;
        case MplVariable variable when MplCompilerContext.FieldAliases.TryGetValue(variable.Name, out var alias):
            il.Emit(OpCodes.Ldloc, alias.Receiver);
            il.Emit(OpCodes.Ldfld, alias.Field);
            return;
        case MplVariable variable when Array.IndexOf(arguments, variable.Name) is var argumentIndex && argumentIndex >= 0:
            EmitLoadArgument(il, argumentIndex);
            return;
        case MplVariable { Name: "True.singleton" }:
            var runtime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
            var truth = runtime.GetType("Mpl.Run.True", throwOnError: true)!
                .GetField("singleton", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new MissingFieldException("Mpl.Run.True", "singleton");
            il.Emit(OpCodes.Ldsfld, truth);
            return;
        case MplVariable { Name: "DAllow.singleton" }:
            il.Emit(OpCodes.Ldsfld, typeAliases["DAllow"].GetField("singleton",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new MissingFieldException("Quire.Hashtable.DAllow", "singleton"));
            return;
        case MplVariable variable when MplCompilerContext.Fields.TryGetValue(variable.Name, out var staticField):
            il.Emit(OpCodes.Ldsfld, staticField);
            return;
        case MplVariable variable when variable.Name.Contains('.', StringComparison.Ordinal):
            EmitExternalStaticField(il, variable.Name, install);
            return;
        case MplNull:
            il.Emit(OpCodes.Ldnull);
            return;
        case MplIfNull conditional:
        {
            var nonNullLabel = il.DefineLabel();
            var endLabel = il.DefineLabel();
            if (conditional.NonNullFirst)
            {
                var argument = Array.IndexOf(arguments, conditional.Value);
                if (locals.TryGetValue(conditional.Value, out var currentLocal))
                    il.Emit(OpCodes.Ldloc, currentLocal);
                else if (argument >= 0)
                    EmitLoadArgument(il, argument);
                else if (conditional.Value.Contains('.', StringComparison.Ordinal))
                    EmitExternalStaticField(il, conditional.Value, install);
                else throw new KeyNotFoundException($"No local or argument named {conditional.Value}.");
                il.Emit(OpCodes.Dup);
                il.Emit(OpCodes.Brfalse, nonNullLabel);
                var value = il.DeclareLocal(typeof(object));
                il.Emit(OpCodes.Stloc, value);
                il.Emit(OpCodes.Ldloc, value);
                il.Emit(OpCodes.Br, endLabel);
                il.MarkLabel(nonNullLabel);
                il.Emit(OpCodes.Pop);
                EmitValue(conditional.WhenNull, il, locals, arguments, methods, typeAliases, install);
                il.MarkLabel(endLabel);
            }
            else
            {
                EmitNullBoolean(conditional.Value, il, locals, arguments, install);
                il.Emit(OpCodes.Brfalse, nonNullLabel);
                EmitValue(conditional.WhenNull, il, locals, arguments, methods, typeAliases, install);
                il.Emit(OpCodes.Br, endLabel);
                il.MarkLabel(nonNullLabel);
                EmitValue(conditional.WhenNonNull, il, locals, arguments, methods, typeAliases, install);
                il.MarkLabel(endLabel);
            }
            return;
        }
        case MplIfNullExpr conditional:
        {
            var nullLabel = il.DefineLabel();
            var endLabel = il.DefineLabel();
            EmitValue(conditional.Value, il, locals, arguments, methods, typeAliases, install);
            if (conditional.NonNullFirst)
                il.Emit(OpCodes.Brfalse, nullLabel);
            else
            {
                il.Emit(OpCodes.Dup);
                il.Emit(OpCodes.Brtrue, nullLabel);
                il.Emit(OpCodes.Pop);
            }
            EmitValue(conditional.WhenNonNull, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Br, endLabel);
            il.MarkLabel(nullLabel);
            if (!conditional.NonNullFirst) il.Emit(OpCodes.Pop);
            EmitValue(conditional.WhenNull, il, locals, arguments, methods, typeAliases, install);
            il.MarkLabel(endLabel);
            return;
        }
        case MplIfTruthy conditional:
        {
            var elseLabel = il.DefineLabel();
            var endLabel = il.DefineLabel();
            EmitValue(conditional.Condition, il, locals, arguments, methods, typeAliases, install);
            if (InferCallArgumentType(conditional.Condition, locals, typeAliases, install) == typeof(bool))
            {
                var trueLabel = il.DefineLabel();
                var booleanEnd = il.DefineLabel();
                il.Emit(OpCodes.Dup);
                il.Emit(OpCodes.Brtrue, trueLabel);
                il.Emit(OpCodes.Pop);
                il.Emit(OpCodes.Ldnull);
                il.Emit(OpCodes.Br, booleanEnd);
                il.MarkLabel(trueLabel);
                il.Emit(OpCodes.Pop);
                var boolRuntime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
                var trueSingleton = boolRuntime.GetType("Mpl.Run.True", throwOnError: true)!
                    .GetField("singleton", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                    ?? throw new MissingFieldException("Mpl.Run.True", "singleton");
                il.Emit(OpCodes.Ldsfld, trueSingleton);
                il.MarkLabel(booleanEnd);
            }
            il.Emit(OpCodes.Brfalse, elseLabel);
            EmitValue(conditional.WhenTrue, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Br, endLabel);
            il.MarkLabel(elseLabel);
            EmitValue(conditional.WhenFalse, il, locals, arguments, methods, typeAliases, install);
            il.MarkLabel(endLabel);
            return;
        }
        case MplNew creation:
        {
            var explicitlyQualified = creation.TypeName.StartsWith("EfiSymbolicsParser.", StringComparison.Ordinal);
            var typeName = explicitlyQualified ? creation.TypeName
                : MplCompilerContext.DataConstructorTypes.GetValueOrDefault(creation.TypeName,
                    creation.TypeName);
            var type = MplCompilerContext.GeneratedTypes.TryGetValue(creation.TypeName, out var generatedType)
                ? generatedType
                : typeAliases.TryGetValue(typeName, out var aliasedType)
                ? aliasedType
                : MplCompilerContext.SourceTypeAliases.TryGetValue(creation.TypeName, out var sourceTypeAlias)
                    ? ResolveImportedType(sourceTypeAlias, install)
                    : ResolveImportedType(typeName, install);
            var argumentTypes = !explicitlyQualified
                ? MplCompilerContext.DataConstructorArgumentTypes.GetValueOrDefault(creation.TypeName)
                : null;
            argumentTypes ??= creation.Arguments.Select(argument =>
                InferCallArgumentType(argument, locals, typeAliases, install)).ToArray();
            var constructor = MplCompilerContext.Constructors.TryGetValue(creation.TypeName, out var emittedConstructor)
                ? emittedConstructor
                : type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .SingleOrDefault(candidate => candidate.GetParameters().Length == argumentTypes.Length
                        && candidate.GetParameters().Select(parameter => parameter.ParameterType).Zip(argumentTypes)
                        .All(pair => pair.First == pair.Second || pair.First == typeof(object)
                            || pair.First.IsAssignableFrom(pair.Second)))
                    ?? throw new MissingMethodException($"No constructor on {type.FullName} accepts source argument types {string.Join(",", argumentTypes.Select(argument => argument.FullName))}.");
            var parameters = constructor.GetParameters();
            for (var index = 0; index < creation.Arguments.Count; index++)
            {
                // A value-type argument bound to an object field is boxed, as a call to an object parameter is.
                var argument = creation.Arguments[index];
                EmitValue(argument, il, locals, arguments, methods, typeAliases, install);
                if (parameters[index].ParameterType == typeof(object))
                    BoxValueIfNeeded(argument, il, locals, typeAliases);
            }
            il.Emit(OpCodes.Newobj, constructor);
            return;
        }
        case MplIsType typeTest:
        {
            EmitValue(typeTest.Value, il, locals, arguments, methods, typeAliases, install);
            var testedType = typeAliases.TryGetValue(typeTest.TypeName, out var aliasedType)
                ? aliasedType : ResolveImportedType(typeTest.TypeName, install);
            il.Emit(OpCodes.Isinst, testedType);
            return;
        }
        case MplAsType cast:
        {
            EmitValue(cast.Value, il, locals, arguments, methods, typeAliases, install);
            var castType = ResolveMplLocalType(cast.TypeName, typeAliases, install);
            if ((cast.TypeName == "Mpl.I4" || cast.TypeName == "Mpl.F8")
                && InferCallArgumentType(cast.Value, locals, typeAliases, install) == typeof(object))
            {
                il.Emit(OpCodes.Unbox, castType);
                il.Emit(OpCodes.Ldobj, castType);
            }
            return;
        }
        case MplCaseType typeCase:
        {
            var type = typeAliases.TryGetValue(typeCase.TypeName, out var aliasedType)
                ? aliasedType : ResolveImportedType(typeCase.TypeName, install);
            var other = il.DefineLabel();
            var end = il.DefineLabel();
            var local = il.DeclareLocal(type);
            EmitValue(typeCase.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Dup);
            il.Emit(OpCodes.Isinst, type);
            il.Emit(OpCodes.Brfalse, other);
            il.Emit(OpCodes.Stloc, local);
            locals[typeCase.BoundName] = local;
            EmitValue(typeCase.WhenType, il, locals, arguments, methods, typeAliases, install);
            locals.Remove(typeCase.BoundName);
            if (!ReturnsByTailCall(typeCase.WhenType)) il.Emit(OpCodes.Br, end);
            il.MarkLabel(other);
            if (typeCase.WhenOther is MplLet { TypeName: not null } fallback
                && fallback.Value == typeCase.Value)
            {
                var fallbackType = ResolveMplLocalType(fallback.TypeName, typeAliases, install);
                var fallbackLocal = il.DeclareLocal(fallbackType);
                il.Emit(OpCodes.Stloc, fallbackLocal);
                locals.Add(fallback.Name, fallbackLocal);
                EmitValue(fallback.Body, il, locals, arguments, methods, typeAliases, install);
                locals.Remove(fallback.Name);
            }
            else
            {
                il.Emit(OpCodes.Pop);
                EmitValue(typeCase.WhenOther, il, locals, arguments, methods, typeAliases, install);
            }
            if (!ReturnsByTailCall(typeCase.WhenType)) il.MarkLabel(end);
            return;
        }
        case MplCaseTag tagCase:
            EmitDataConstructorSwitchValue(tagCase, il, locals, arguments, methods, typeAliases, install);
            return;
        case MplCaseJust pattern:
        {
            var justType = typeAliases.TryGetValue("MplPrelude.Just", out var aliasedJust)
                ? aliasedJust : ResolveImportedType("MplPrelude.Just", install);
            var justLabel = il.DefineLabel();
            var nothingLabel = il.DefineLabel();
            var end = il.DefineLabel();
            var just = il.DeclareLocal(justType);
            EmitValue(pattern.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Dup);
            il.Emit(pattern.NullFirst ? OpCodes.Brfalse : OpCodes.Brtrue,
                pattern.NullFirst ? nothingLabel : justLabel);
            if (pattern.NullFirst)
            {
                il.Emit(OpCodes.Stloc, just);
                var field = justType.GetField("Field1", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    ?? throw new MissingFieldException(justType.FullName, "Field1");
                il.Emit(OpCodes.Ldloc, just);
                il.Emit(OpCodes.Ldfld, field);
                if (pattern.WhenJust is MplVariable { Name: var returnedName } && returnedName == pattern.Name)
                {
                    // Returning the constructor field directly is the Mpl case-pattern lowering.
                }
                else
                {
                    var value = il.DeclareLocal(typeof(object));
                    il.Emit(OpCodes.Stloc, value);
                    locals[pattern.Name] = value;
                    EmitValue(pattern.WhenJust, il, locals, arguments, methods, typeAliases, install);
                    locals.Remove(pattern.Name);
                }
                il.Emit(OpCodes.Br, end);
                il.MarkLabel(nothingLabel);
                il.Emit(OpCodes.Pop);
                EmitValue(pattern.WhenNothing, il, locals, arguments, methods, typeAliases, install);
            }
            else
            {
                il.Emit(OpCodes.Pop);
                EmitValue(pattern.WhenNothing, il, locals, arguments, methods, typeAliases, install);
                il.Emit(OpCodes.Br, end);
                il.MarkLabel(justLabel);
                il.Emit(OpCodes.Stloc, just);
                var field = justType.GetField("Field1", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    ?? throw new MissingFieldException(justType.FullName, "Field1");
                il.Emit(OpCodes.Ldloc, just);
                il.Emit(OpCodes.Ldfld, field);
                if (pattern.WhenJust is MplVariable { Name: var returnedName } && returnedName == pattern.Name)
                {
                    // Returning the constructor field directly is the Mpl case-pattern lowering.
                }
                else
                {
                    var value = il.DeclareLocal(typeof(object));
                    il.Emit(OpCodes.Stloc, value);
                    locals[pattern.Name] = value;
                    EmitValue(pattern.WhenJust, il, locals, arguments, methods, typeAliases, install);
                    locals.Remove(pattern.Name);
                }
            }
            il.MarkLabel(end);
            return;
        }
        case MplCaseNull pattern:
        {
            var whenNull = il.DefineLabel();
            var end = il.DefineLabel();
            EmitValue(pattern.Value, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Brfalse, whenNull);
            EmitValue(pattern.WhenOther, il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Br, end);
            il.MarkLabel(whenNull);
            EmitValue(pattern.WhenNull, il, locals, arguments, methods, typeAliases, install);
            il.MarkLabel(end);
            return;
        }
        case MplTryCatch guarded:
        {
            var result = il.DeclareLocal(typeof(object));
            var exceptionType = guarded.ExceptionType switch
            {
                "Exception" or "System.Exception" => typeof(Exception),
                _ => ResolveImportedType(guarded.ExceptionType, install),
            };
            var end = il.BeginExceptionBlock();
            EmitValue(UnwrapTail(guarded.Body), il, locals, arguments, methods, typeAliases, install);
            il.Emit(OpCodes.Stloc, result);
            il.Emit(OpCodes.Leave, end);
            il.BeginCatchBlock(exceptionType);
            var exception = il.DeclareLocal(typeof(object));
            il.Emit(OpCodes.Stloc, exception);
            locals[guarded.ExceptionName] = exception;
            EmitValue(UnwrapTail(guarded.Handler), il, locals, arguments, methods, typeAliases, install);
            locals.Remove(guarded.ExceptionName);
            il.Emit(OpCodes.Stloc, result);
            il.Emit(OpCodes.Leave, end);
            il.EndExceptionBlock();
            il.Emit(OpCodes.Ldloc, result);
            return;
        }
        case MplInteger integer:
            EmitInteger(integer.Value, il);
            return;
        case MplReal real:
            il.Emit(OpCodes.Ldc_R8, real.Value);
            return;
        case MplField field:
            if (field.Receiver is MplVariable { Name: var aliasName }
                && MplCompilerContext.FieldAliases.TryGetValue(aliasName, out var fieldAlias))
            {
                il.Emit(OpCodes.Ldloc, fieldAlias.Receiver);
                il.Emit(OpCodes.Ldfld, fieldAlias.Field);
                return;
            }
            EmitValue(field.Receiver, il, locals, arguments, methods, typeAliases, install);
            var receiverType = InferCallArgumentType(field.Receiver, locals, typeAliases, install);
            var fieldName = MplCompilerContext.RecordFieldAliases.TryGetValue(receiverType.Name,
                out var recordAliases) && recordAliases.TryGetValue(field.Name, out var mappedField)
                ? mappedField : field.Name;
            var reflectedField = receiverType.GetField(fieldName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
            if (reflectedField is not null) il.Emit(OpCodes.Ldfld, reflectedField);
            else
            {
                var getter = receiverType.GetProperty(fieldName,
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)?.GetMethod
                    ?? throw new MissingFieldException(receiverType.FullName, fieldName);
                il.Emit(getter.IsVirtual ? OpCodes.Callvirt : OpCodes.Call, getter);
            }
            return;
        case MplIndex index:
        {
            var tableType = ExpressionType(index.Table, locals, typeAliases);
            EmitValue(index.Table, il, locals, arguments, methods, typeAliases, install);
            EmitValue(index.Key, il, locals, arguments, methods, typeAliases, install);
            if (tableType == typeof(object[]))
            {
                il.Emit(OpCodes.Ldelem_Ref);
                return;
            }
            var getItem = typeof(System.Collections.Hashtable).GetMethod("get_Item",
                BindingFlags.Public | BindingFlags.Instance, binder: null, [typeof(object)], modifiers: null)
                ?? throw new MissingMethodException("System.Collections.Hashtable.get_Item");
            il.Emit(OpCodes.Call, getItem);
            return;
        }
        case MplString value:
            il.Emit(OpCodes.Ldstr, value.Value);
            return;
        case MplDelegate expressionDelegate:
        {
            MethodInfo targetMethod;
            if (methods.TryGetValue(expressionDelegate.MethodName, out var localMethod))
                targetMethod = localMethod;
            else
            {
                var dot = expressionDelegate.MethodName.LastIndexOf('.');
                if (dot < 1) throw new InvalidDataException($"Delegate target must be a local or imported method: {expressionDelegate.MethodName}");
                var typeName = expressionDelegate.MethodName[..dot];
                var methodName = expressionDelegate.MethodName[(dot + 1)..];
                if (MplCompilerContext.ImportedFunctionSignatures.TryGetValue(methodName, out var signature))
                    targetMethod = ResolveImportedMethod(typeName, methodName, signature.Length - 1, install,
                        signature[..^1]);
                else
                {
                    var candidates = ResolveImportedTypes(typeName, install)
                        .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                        .Where(method => method.Name == methodName).ToArray();
                    targetMethod = candidates.Length == 1 ? candidates[0]
                        : throw new MissingMethodException($"Delegate target {expressionDelegate.MethodName} matched {candidates.Length} methods.");
                }
            }
            var delegateArguments = new[] { targetMethod.ReturnType }.Concat(targetMethod.GetParameters()
                .Select(parameter => parameter.ParameterType)).ToArray();
            var delegateRuntime = Assembly.LoadFrom(Path.Combine(install, "mplrun.dll"));
            var delegateType = delegateRuntime.GetType("Mpl.Run.F`" + delegateArguments.Length, throwOnError: true)!
                .MakeGenericType(delegateArguments);
            var constructor = delegateType.GetConstructor([typeof(object), typeof(IntPtr)])
                ?? throw new MissingMethodException(delegateType.FullName, ".ctor(object,IntPtr)");
            il.Emit(OpCodes.Ldnull);
            il.Emit(OpCodes.Ldftn, targetMethod);
            il.Emit(OpCodes.Newobj, constructor);
            if (MplCompilerContext.EmitRawDelegate) return;
            var delegateFunction = delegateRuntime.GetType("Mpl.Run.DelegateFunction", throwOnError: true)!;
            var makeDelegate = delegateFunction.GetMethod("make", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
                binder: null, [typeof(Delegate), typeof(int)], modifiers: null)
                ?? throw new MissingMethodException(delegateFunction.FullName, "make(Delegate,Int32)");
            EmitInteger(targetMethod.GetParameters().Length, il);
            il.Emit(OpCodes.Call, makeDelegate);
            return;
        }
        case MplArray array:
            EmitInteger(array.Items.Count, il);
            il.Emit(OpCodes.Newarr, typeof(object));
            for (var i = 0; i < array.Items.Count; i++)
            {
                il.Emit(OpCodes.Dup);
                EmitInteger(i, il);
                EmitValue(array.Items[i], il, locals, arguments, methods, typeAliases, install);
                BoxValueIfNeeded(array.Items[i], il, locals, typeAliases);
                il.Emit(OpCodes.Stelem_Ref);
            }
            return;
        case MplCall call:
            EmitCall(call, il, locals, arguments, methods, typeAliases, install, tail: false);
            return;
        default:
            throw new NotSupportedException($"Expression lowering is not implemented for {expression}.");
    }
}

static MplExpr UnwrapTail(MplExpr expression) => expression is MplTail tail ? tail.Expression : expression;

static Type ExpressionType(MplExpr expression,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals,
    IReadOnlyDictionary<string, Type> typeAliases)
{
    return expression switch
    {
        MplVariable variable when MplCompilerContext.FieldAliasTypeHints.TryGetValue(variable.Name, out var fieldHint)
            => fieldHint,
        MplVariable variable when locals.TryGetValue(variable.Name, out var local) => local.LocalType,
        MplVariable variable when MplCompilerContext.FieldAliases.TryGetValue(variable.Name, out var alias)
            => alias.Field.FieldType,
        MplVariable variable when typeAliases.TryGetValue(variable.Name, out var type) => type,
        MplVariable variable when MplCompilerContext.SourceTypeHints.TryGetValue(variable.Name, out var hint) => hint,
        MplInteger integer => integer.Unsigned ? typeof(uint) : typeof(int),
        MplReal => typeof(double),
        MplString => typeof(string),
        MplArray => typeof(object[]),
        MplAsType { TypeName: "System.String" } => typeof(string),
        MplAsType { TypeName: "Mpl.I4" } => typeof(int),
        MplAsType { TypeName: "Mpl.F8" } => typeof(double),
        MplAsType { TypeName: "Mpl.ObjectArray" or "System.Object[]" } => typeof(object[]),
        MplAsType { TypeName: "Object" or "Mpl.Object" or "System.Object" } => typeof(object),
        MplField { Name: "Length", Receiver: var receiver }
            when ExpressionType(receiver, locals, typeAliases) == typeof(string) => typeof(int),
        MplDelegate => typeof(Delegate),
        MplCall { Function: MplVariable { Name: "i4_array" } } => typeof(int[]),
        MplCall { Function: MplVariable { Name: "object_array" } } => typeof(object[]),
        MplCall { Function: MplVariable { Name: "mpl_bool" } } => typeof(object),
        MplNew creation when typeAliases.TryGetValue(creation.TypeName, out var constructedType) => constructedType,
        MplNew creation when MplCompilerContext.SourceTypeAliases.TryGetValue(creation.TypeName, out var sourceAlias)
            => ResolveImportedType(sourceAlias, MplCompilerContext.InstallDirectory),
        MplNew creation => ResolveImportedType(
            MplCompilerContext.DataConstructorTypes.GetValueOrDefault(creation.TypeName, creation.TypeName),
            MplCompilerContext.InstallDirectory),
        MplIsType typeTest when typeAliases.TryGetValue(typeTest.TypeName, out var testedType) => testedType,
        MplIndex => typeof(object),
        _ => typeof(object),
    };
}

static FieldInfo ResolveField(MplExpr receiver, string name,
    Dictionary<string, System.Reflection.Emit.Quire.Mpl.LocalBuilder> locals, string[] arguments,
    IReadOnlyDictionary<string, Type> typeAliases, string install)
{
    Type type;
    if (receiver is MplVariable variable && locals.TryGetValue(variable.Name, out var local))
        type = local.LocalType;
    else if (receiver is MplVariable alias && typeAliases.TryGetValue(alias.Name, out var aliasType))
        type = aliasType;
    else
        type = ExpressionType(receiver, locals, typeAliases);
    return type.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
        ?? throw new MissingFieldException(type.FullName, name);
}

static void EmitLoadArgument(System.Reflection.Emit.Quire.Mpl.ILGenerator il, int index)
{
    switch (index)
    {
        case 0: il.Emit(OpCodes.Ldarg_0); break;
        case 1: il.Emit(OpCodes.Ldarg_1); break;
        case 2: il.Emit(OpCodes.Ldarg_2); break;
        case 3: il.Emit(OpCodes.Ldarg_3); break;
        default: il.Emit(OpCodes.Ldarg_S, (byte)index); break;
    }
}

static void EmitInteger(int value, System.Reflection.Emit.Quire.Mpl.ILGenerator il)
{
    switch (value)
    {
        case 0: il.Emit(OpCodes.Ldc_I4_0); break;
        case 1: il.Emit(OpCodes.Ldc_I4_1); break;
        case 2: il.Emit(OpCodes.Ldc_I4_2); break;
        case 3: il.Emit(OpCodes.Ldc_I4_3); break;
        case 4: il.Emit(OpCodes.Ldc_I4_4); break;
        case 5: il.Emit(OpCodes.Ldc_I4_5); break;
        case 6: il.Emit(OpCodes.Ldc_I4_6); break;
        case 7: il.Emit(OpCodes.Ldc_I4_7); break;
        case 8: il.Emit(OpCodes.Ldc_I4_8); break;
        case -1: il.Emit(OpCodes.Ldc_I4_M1); break;
        default:
            if (value is >= sbyte.MinValue and <= sbyte.MaxValue) il.Emit(OpCodes.Ldc_I4_S, unchecked((byte)(sbyte)value));
            else il.Emit(OpCodes.Ldc_I4, value);
            break;
    }
}

internal sealed record MplModule(string Module, Dictionary<string, string> Functions);
internal sealed record MplDataConstructor(string TypeName, string DisplayName, IReadOnlyList<Type> ArgumentTypes,
    bool Singleton, bool UnitAware, bool Tagged = false, int TagValue = 0, string? TagGroupName = null,
    IReadOnlyList<string>? FieldNames = null);

internal abstract record MplExpr;
internal sealed record MplVariable(string Name) : MplExpr;
internal sealed record MplNull : MplExpr;
internal sealed record MplMatchFailure(MplExpr? Value = null) : MplExpr;
internal sealed record MplIndex(MplExpr Table, MplExpr Key) : MplExpr;
internal sealed record MplLet(string Name, string? TypeName, MplExpr Value, MplExpr Body) : MplExpr;
internal sealed record MplIfNull(string Value, MplExpr WhenNull, MplExpr WhenNonNull, bool NonNullFirst = false) : MplExpr;
internal sealed record MplIfNullExpr(MplExpr Value, MplExpr WhenNull, MplExpr WhenNonNull, bool NonNullFirst) : MplExpr;
internal sealed record MplIfTruthy(MplExpr Condition, MplExpr WhenTrue, MplExpr WhenFalse) : MplExpr;
internal sealed record MplCall(MplExpr Function, IReadOnlyList<MplExpr> Arguments) : MplExpr;
internal sealed record MplSetIndex(MplExpr Table, MplExpr Key, MplExpr Value) : MplExpr;
internal sealed record MplSetField(string Name, MplExpr Value) : MplExpr;
internal sealed record MplSequence(IReadOnlyList<MplExpr> Expressions) : MplExpr;
internal sealed record MplString(string Value) : MplExpr;
internal sealed record MplInteger(int Value, bool Unsigned = false) : MplExpr;
internal sealed record MplReal(double Value) : MplExpr;
internal sealed record MplArray(IReadOnlyList<MplExpr> Items) : MplExpr;
internal sealed record MplField(MplExpr Receiver, string Name) : MplExpr;
internal sealed record MplCaseCons(MplExpr Value, string Name, MplExpr WhenCons, MplExpr WhenEmpty,
    bool EmptyFirst = false) : MplExpr;
internal sealed record MplCaseJust(MplExpr Value, string Name, MplExpr WhenJust, MplExpr WhenNothing,
    bool NullFirst = false) : MplExpr;
internal sealed record MplCaseTag(MplExpr Value, IReadOnlyList<MplTagCaseArm> Arms, MplExpr Default) : MplExpr;
internal sealed record MplTagCaseArm(string Constructor, IReadOnlyList<string?> BoundFields, MplExpr Body,
    int AlternativeGroup = 0);
internal sealed record MplTail(MplExpr Expression) : MplExpr;
internal sealed record MplDirectTail(MplExpr Expression) : MplExpr;
internal sealed record MplNew(string TypeName, IReadOnlyList<MplExpr> Arguments) : MplExpr;
internal sealed record MplIsType(MplExpr Value, string TypeName) : MplExpr;
internal sealed record MplAsType(MplExpr Value, string TypeName) : MplExpr;
internal sealed record MplTryCatch(MplExpr Body, string ExceptionType, string ExceptionName, MplExpr Handler) : MplExpr;
internal sealed record MplCaseType(MplExpr Value, string TypeName, string BoundName, MplExpr WhenType, MplExpr WhenOther) : MplExpr;
internal sealed record MplForList(string ElementName, MplExpr Collection, string CollectionName,
    MplExpr Capacity, string ResultName, MplExpr Action) : MplExpr;
internal sealed record MplCaseZero(MplExpr Value, MplExpr WhenZero, MplExpr WhenOther) : MplExpr;
internal sealed record MplCaseNull(MplExpr Value, MplExpr WhenNull, MplExpr WhenOther) : MplExpr;
internal sealed record MplCaseNonNull(MplExpr Value, string BoundName, MplExpr WhenNonNull, MplExpr WhenNull) : MplExpr;
internal sealed record MplFoldVector(MplExpr Function, MplExpr Seed, MplExpr Vector) : MplExpr;
internal sealed record MplDelegate(string MethodName) : MplExpr;
internal sealed record MplSharedTailCall(string Key, MplCall Call,
    System.Reflection.Emit.Label Label,
    System.Reflection.Emit.Quire.Mpl.LocalBuilder ReturnSlot);
internal sealed record MplSharedTailJoin(MplCall Call, MethodInfo Method,
    System.Reflection.Emit.Label Label, bool FallThrough = false);

internal static class MplExpressionParser
{
    public static MplExpr Parse(string source) => new Parser(source).Parse();

    private sealed class Parser
    {
        private readonly string[] _tokens;
        private readonly string _source;
        private int _position;
        private int _alternativeGroup;

        public Parser(string source)
        {
            _source = source;
            _tokens = Regex.Matches(source,
                    """==\.|!=\.|>=\.|<=\.|>\.|<\.|\+\.|-\.|\*\.|/\.|>=|<=|==|!=|:=|->|\?\?|[+*/-]|[<>]|[\p{L}_$][\p{L}\p{N}\p{S}_.$#!'·'\u0086\u0087]*|[0-9]+(?:[uU])?(?:\.[0-9]+)?(?:[eE][+-]?[0-9]+)?|"(?:\\.|[^"\\])*"|\[|\]|\(|\)|,|;|\||:|\.|=""")
                .Select(match => match.Value).ToArray();
        }

        public MplExpr Parse()
        {
            var expression = ParseExpression();
            if (_position != _tokens.Length) throw new InvalidDataException($"Trailing token in Mpl expression at {_position}: {_tokens[_position]}; source: {_source}");
            return expression;
        }

        private MplExpr ParseExpression()
        {
            if (Take("try"))
            {
                var body = ParseExpression();
                Expect("catch");
                var exceptionType = ReadIdentifier();
                var exceptionName = ReadIdentifier();
                Expect("->");
                return new MplTryCatch(body, exceptionType, exceptionName, ParseExpression());
            }
            if (Take("foldr"))
                return new MplFoldVector(ParseAtom(), ParseAtom(), ParseAtom());
            if (Take("tail")) return new MplTail(ParseExpression());
            if (Take("tail_direct")) return new MplDirectTail(ParseExpression());
            if (Take("case"))
            {
                var value = ParseApplication();
                Expect("of");
                if (Take("null"))
                {
                    Expect("->");
                    var whenNull = ParseExpression();
                    Expect("|");
                    if (Take("_"))
                    {
                        Expect("->");
                        return new MplCaseNull(value, whenNull, ParseExpression());
                    }
                    if (Take("Just"))
                    {
                        var justName = ReadIdentifier();
                        Expect("->");
                        var whenJust = ParseExpression();
                        return new MplCaseJust(value, justName, whenJust, whenNull, NullFirst: true);
                    }
                    Expect("Cons");
                    var consName = ReadIdentifier();
                    Expect("->");
                    return new MplCaseCons(value, consName, ParseExpression(), whenNull, EmptyFirst: true);
                }
                if (Take("Really"))
                {
                    var boundName = ReadIdentifier();
                    Expect("->");
                    var whenNonNull = ParseExpression();
                    if (whenNonNull is not MplVariable { Name: var resultName }
                        || resultName != boundName)
                        throw new InvalidDataException("Mpl Really cases currently return their bound value.");
                    Expect("|");
                    Expect("Null");
                    Expect("->");
                    return new MplCaseNonNull(value, boundName, whenNonNull, ParseExpression());
                }
                var pattern = ParseAtom();
                if (pattern is MplInteger { Value: 0 } or MplReal { Value: 0.0 })
                {
                    Expect("->");
                    var whenZero = ParseExpression();
                    Expect("|");
                    Expect("_");
                    Expect("->");
                    return new MplCaseZero(value, whenZero, ParseExpression());
                }
                if (pattern is MplVariable { Name: "Cons" })
                {
                    var name = ReadIdentifier();
                    Expect("->");
                    var whenCons = ParseExpression();
                    Expect("|");
                    Expect("null");
                    Expect("->");
                    return new MplCaseCons(value, name, whenCons, ParseExpression());
                }
                if (pattern is MplVariable { Name: "Just" })
                {
                    var name = ReadIdentifier();
                    Expect("->");
                    var whenJust = ParseExpression();
                    Expect("|");
                    Expect("null");
                    Expect("->");
                    return new MplCaseJust(value, name, whenJust, ParseExpression());
                }
                if (pattern is MplVariable { Name: var constructorName }
                    && MplCompilerContext.DataConstructorTags.ContainsKey(constructorName))
                {
                    var arms = new List<MplTagCaseArm>();
                    var nextName = constructorName;
                    while (true)
                    {
                        var alternatives = new List<string> { nextName };
                        while (_position + 2 < _tokens.Length && _tokens[_position] == "|"
                            && MplCompilerContext.DataConstructorTags.ContainsKey(_tokens[_position + 1])
                            && _tokens[_position + 2] is "|" or "->")
                        {
                            _position++;
                            alternatives.Add(ReadIdentifier());
                        }
                        var alternativeGroup = alternatives.Count > 1 ? ++_alternativeGroup : 0;
                        var boundFields = ParseConstructorBinders();
                        Expect("->");
                        var body = ParseExpression();
                        foreach (var alternative in alternatives)
                            arms.Add(new MplTagCaseArm(alternative, boundFields, body, alternativeGroup));
                        Expect("|");
                        var next = ReadIdentifier();
                        if (next == "_")
                        {
                            Expect("->");
                            return new MplCaseTag(value, arms, ParseExpression());
                        }
                        if (!MplCompilerContext.DataConstructorTags.ContainsKey(next))
                            throw new InvalidDataException($"Unknown data constructor in Mpl case: {next}");
                        nextName = next;
                    }
                }
                if (pattern is MplVariable { Name: var typeName } && typeName != "_")
                {
                    var boundName = ReadIdentifier();
                    Expect("->");
                    var whenType = ParseExpression();
                    Expect("|");
                    Expect("_");
                    Expect("->");
                    return new MplCaseType(value, typeName, boundName, whenType, ParseExpression());
                }
                throw new InvalidDataException("Unsupported Mpl case pattern.");
            }
            if (Take("let"))
            {
                var name = ReadIdentifier();
                string? typeName = null;
                if (Take(":")) typeName = ReadIdentifier();
                Expect("=");
                var value = ParseExpression();
                Expect("in");
                return new MplLet(name, typeName, value, ParseExpression());
            }
            if (Take("if"))
            {
                var condition = ParseApplication();
                if (Take("==") || Take("!=") || Take("<=") || Take(">=") || Take("<") || Take(">"))
                {
                    var operation = _tokens[_position - 1];
                    var right = ParseApplication();
                    Expect("then");
                    var nullTestWhenTrue = ParseExpression();
                    Expect("else");
                    var nullTestWhenFalse = ParseExpression();
                    return right is MplNull && operation is "==" or "!="
                        ? operation == "!="
                            ? condition is MplVariable notNullVariable
                                ? new MplIfNull(notNullVariable.Name, nullTestWhenFalse, nullTestWhenTrue, NonNullFirst: true)
                                : new MplIfNullExpr(condition, nullTestWhenFalse, nullTestWhenTrue, NonNullFirst: true)
                            : condition is MplVariable nullVariable
                                ? new MplIfNull(nullVariable.Name, nullTestWhenTrue, nullTestWhenFalse)
                                : new MplIfNullExpr(condition, nullTestWhenTrue, nullTestWhenFalse, NonNullFirst: false)
                        : new MplIfTruthy(new MplCall(new MplVariable(operation), [condition, right]),
                            nullTestWhenTrue, nullTestWhenFalse);
                }
                if (_position < _tokens.Length && _tokens[_position] is "==." or "!=." or ">." or "<." or ">=." or "<=.")
                {
                    var operation = _tokens[_position++];
                    var right = ParseApplication();
                    condition = new MplCall(new MplVariable(operation), [condition, right]);
                }
                Expect("then");
                var whenTrue = ParseExpression();
                Expect("else");
                return new MplIfTruthy(condition, whenTrue, ParseExpression());
            }
            if (Take("for"))
            {
                var elementName = ReadIdentifier();
                Expect("in");
                var collection = ParseApplication();
                Expect("using");
                var capacity = ParseApplication();
                Expect("into");
                var resultName = ReadIdentifier();
                Expect("do");
                return new MplForList(elementName, collection, RequireVariable(collection), capacity,
                    resultName, ParseExpression());
            }
            var expressions = new List<MplExpr> { ParseBinary() };
            while (Take(";")) expressions.Add(ParseBinary());
            return expressions.Count == 1 ? expressions[0] : new MplSequence(expressions);
        }

        private MplExpr ParseBinary()
        {
            var expression = ParseApplication();
            while (_position < _tokens.Length && _tokens[_position] is "*." or "/." or "+." or "-."
                or "==." or "!=." or ">." or "<." or ">=." or "<=." or "+" or "-" or "*" or "/"
                or "==" or "!=" or ">" or "<" or ">=" or "<=")
            {
                var operation = _tokens[_position++];
                var right = ParseApplication();
                expression = new MplCall(new MplVariable(operation),
                    [expression, right]);
            }
            return expression;
        }

        private MplExpr ParseApplication()
        {
            var function = ParseAtom();
            if (Take("is")) return new MplIsType(function, ReadIdentifier());
            if (function is MplVariable && HasTopLevelCallComma() && Take("("))
            {
                var callArguments = new List<MplExpr>();
                if (!Take(")"))
                {
                    do callArguments.Add(ParseExpression()); while (Take(","));
                    Expect(")");
                }
                MplExpr call = callArguments.Count == 0 ? function : new MplCall(function, callArguments);
                return Take("as") ? new MplAsType(call, ReadTypeName()) : call;
            }
            if (Take(":="))
            {
                if (function is MplIndex index) return new MplSetIndex(index.Table, index.Key, ParseBinary());
                if (function is MplVariable variable) return new MplSetField(variable.Name, ParseBinary());
                throw new InvalidDataException("Assignment target must be a field or indexed map.");
            }
            if (function is MplVariable or MplField
                && (HasTopLevelCallComma() || IsEmptyCall() || !HasApplicationArgumentAfterGroup())
                && Take("("))
            {
                var callArguments = new List<MplExpr>();
                if (!Take(")"))
                {
                    do callArguments.Add(ParseExpression()); while (Take(","));
                    Expect(")");
                }
                MplExpr call = new MplCall(function, callArguments);
                return Take("as") ? new MplAsType(call, ReadTypeName()) : call;
            }
            var arguments = new List<MplExpr>();
            while (_position < _tokens.Length && _tokens[_position] is not ("in" or "of" or "then" or "else" or "==" or "!=" or "*." or "/."
                or "+." or "-." or "==." or "!=." or ">." or "<." or ">=." or "<=."
                or ">=" or "<=" or ">" or "<" or "+" or "-" or "*" or "/"
                or "using" or "into" or "do" or "catch" or "as" or ")" or "]" or "," or ";" or "|"))
                arguments.Add(ParseAtom());
            MplExpr result = arguments.Count == 0 ? function : new MplCall(function, arguments);
            if (Take("as")) result = new MplAsType(result, ReadTypeName());
            return result;
        }

        private bool HasTopLevelCallComma()
        {
            if (_position >= _tokens.Length || _tokens[_position] != "(") return false;
            var depth = 0;
            var brackets = 0;
            for (var index = _position; index < _tokens.Length; index++)
            {
                var token = _tokens[index];
                if (token == "(") depth++;
                else if (token == ")" && --depth == 0) return false;
                else if (token == "[") brackets++;
                else if (token == "]") brackets--;
                else if (token == "," && depth == 1 && brackets == 0) return true;
            }
            return false;
        }

        private bool IsEmptyCall() => _position + 1 < _tokens.Length
            && _tokens[_position] == "(" && _tokens[_position + 1] == ")";

        private bool HasApplicationArgumentAfterGroup()
        {
            if (_position >= _tokens.Length || _tokens[_position] != "(") return false;
            var depth = 0;
            for (var index = _position; index < _tokens.Length; index++)
            {
                if (_tokens[index] == "(") depth++;
                else if (_tokens[index] == ")" && --depth == 0)
                {
                    var next = index + 1;
                    return next < _tokens.Length && _tokens[next] is not ("in" or "of" or "then" or "else"
                        or "==" or "!=" or "*." or "/." or "+." or "-." or "==." or "!=." or ">." or "<."
                        or ">=." or "<=." or "using" or "into" or "do" or "catch" or "as" or ")" or "]"
                        or "," or ";" or "|" or ":=");
                }
            }
            return false;
        }

        private MplExpr ParseAtom()
        {
            if (Take("delegate")) return new MplDelegate(ReadIdentifier());
            if (Take("new"))
            {
                var typeName = ReadIdentifier();
                Expect("(");
                var constructorArguments = new List<MplExpr>();
                if (!Take(")"))
                {
                    do constructorArguments.Add(ParseExpression()); while (Take(","));
                    Expect(")");
                }
                return ParsePostfix(new MplNew(typeName, constructorArguments));
            }
            if (Take("("))
            {
                var expression = ParseExpression();
                Expect(")");
                return ParsePostfix(expression);
            }
            if (Take("["))
            {
                var items = new List<MplExpr> { ParseExpression() };
                while (Take(",")) items.Add(ParseExpression());
                Expect("]");
                return new MplArray(items);
            }
            if (Take("null")) return new MplNull();
            if (Take("match_failure"))
            {
                if (!Take("(")) return new MplMatchFailure();
                var value = ParseExpression();
                Expect(")");
                return new MplMatchFailure(value);
            }
            if (_position < _tokens.Length && _tokens[_position].StartsWith('"'))
                return new MplString(_tokens[_position++][1..^1]
                    .Replace("\\t", "\t", StringComparison.Ordinal)
                    .Replace("\\n", "\n", StringComparison.Ordinal)
                    .Replace("\\r", "\r", StringComparison.Ordinal)
                    .Replace("\\\"", "\"", StringComparison.Ordinal)
                    .Replace("\\\\", "\\", StringComparison.Ordinal));
            if (_position < _tokens.Length && int.TryParse(_tokens[_position].TrimEnd('u', 'U'), out var integer))
            {
                var unsigned = _tokens[_position].EndsWith('u') || _tokens[_position].EndsWith('U');
                _position++;
                return new MplInteger(integer, unsigned);
            }
            if (_position < _tokens.Length && double.TryParse(_tokens[_position], NumberStyles.Float,
                CultureInfo.InvariantCulture, out var real))
            {
                _position++;
                return new MplReal(real);
            }
            var name = ReadIdentifier();
            MplExpr variable = name.Contains('.', StringComparison.Ordinal) && char.IsLower(name[0])
                ? new MplField(new MplVariable(name[..name.IndexOf('.')]), name[(name.IndexOf('.') + 1)..])
                : new MplVariable(name);
            if (Take("["))
            {
                var key = ParseAtom();
                Expect("]");
                return new MplIndex(variable, key);
            }
            return variable;
        }

        private MplExpr ParsePostfix(MplExpr expression)
        {
            while (true)
            {
                if (Take("."))
                {
                    var member = new MplField(expression, ReadIdentifier());
                    if (Take("("))
                    {
                        var arguments = new List<MplExpr>();
                        if (!Take(")"))
                        {
                            do arguments.Add(ParseExpression()); while (Take(","));
                            Expect(")");
                        }
                        expression = new MplCall(member, arguments);
                    }
                    else expression = member;
                    continue;
                }
                if (Take("["))
                {
                    var key = ParseExpression();
                    Expect("]");
                    expression = new MplIndex(expression, key);
                    continue;
                }
                break;
            }
            return expression;
        }

        private IReadOnlyList<string?> ParseConstructorBinders()
        {
            var binders = new List<string?>();
            if (Take("("))
            {
                if (!Take(")"))
                {
                    do
                    {
                        var binder = ReadIdentifier();
                        binders.Add(binder == "_" ? null : binder);
                    } while (Take(","));
                    Expect(")");
                }
            }
            else if (!Peek("->"))
            {
                var binder = ReadIdentifier();
                binders.Add(binder == "_" ? null : binder);
            }
            return binders;
        }

        private static string RequireVariable(MplExpr expression) => expression is MplVariable variable
            ? variable.Name : throw new InvalidDataException("Null comparison currently requires a variable.");

        private string ReadIdentifier()
        {
            if (_position >= _tokens.Length || !Regex.IsMatch(_tokens[_position], @"\A[\p{L}_$][\p{L}\p{N}\p{S}_.$#!'·'\u0086\u0087]*\z"))
                throw new InvalidDataException($"Expected an identifier in Mpl expression at token {_position}: "
                    + (_position < _tokens.Length ? _tokens[_position] : "<end>") + "; tokens: "
                    + string.Join(" | ", _tokens) + "; source: " + _source);
            return _tokens[_position++];
        }

        private string ReadTypeName()
        {
            var name = ReadIdentifier();
            if (!Take("[")) return name;
            Expect("]");
            return name + "[]";
        }

        private bool Take(string token)
        {
            if (_position >= _tokens.Length || _tokens[_position] != token) return false;
            _position++;
            return true;
        }

        private bool Peek(string token) => _position < _tokens.Length && _tokens[_position] == token;

        private void Expect(string token)
        {
            if (!Take(token)) throw new InvalidDataException($"Expected '{token}' in Mpl expression at token {_position}: "
                + (_position < _tokens.Length ? _tokens[_position] : "<end>") + "; source: " + _source);
        }
    }
}

internal static class MplCompilerContext
{
    public static string CurrentModuleName { get; set; } = "";
    public static string InstallDirectory { get; set; } = "";
    public static Dictionary<string, ConstructorInfo> Constructors { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, System.Reflection.Emit.Quire.Mpl.FieldBuilder> Fields { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, string> ImportedTypes { get; set; } =
        new Dictionary<string, string>(StringComparer.Ordinal);
    public static Dictionary<string, string> TypeMapImportedTypes { get; } =
        new Dictionary<string, string>(StringComparer.Ordinal);
    public static Dictionary<string, Type[]> ImportedFunctionSignatures { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, string> ImportedSourceReturnTypes { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, string> SourceTypeAliases { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, Type> GeneratedTypes { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, Dictionary<string, string>> RecordFieldAliases { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, int> DataConstructorTags { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, string> DataConstructorTypes { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, string> DataConstructorGroups { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, Type[]> DataConstructorArgumentTypes { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, (System.Reflection.Emit.Quire.Mpl.LocalBuilder Receiver, FieldInfo Field)> FieldAliases { get; } = new(StringComparer.Ordinal);
    public static Dictionary<string, Type> FieldAliasTypeHints { get; } = new(StringComparer.Ordinal);
    public static IReadOnlyDictionary<string, Type> SourceTypeHints { get; set; } =
        new Dictionary<string, Type>(StringComparer.Ordinal);
    public static IReadOnlyDictionary<string, string> SourceTypeNameHints { get; set; } =
        new Dictionary<string, string>(StringComparer.Ordinal);
    public static MplSharedTailCall? SharedTailCall { get; set; }
    public static MplSharedTailJoin? SharedTailJoin { get; set; }
    public static System.Reflection.Emit.Label? SharedNullReturn { get; set; }
    public static System.Reflection.Emit.Quire.Mpl.LocalBuilder? SharedNullReturnSlot { get; set; }
    public static bool SharedNullReturnUsesSlotForCases { get; set; }
    public static string? SharedArgumentReturn { get; set; }
    public static System.Reflection.Emit.Label? SharedArgumentReturnLabel { get; set; }
    public static System.Reflection.Emit.Quire.Mpl.LocalBuilder? SharedArgumentReturnSlot { get; set; }
    public static string? SharedCaseDefaultReturn { get; set; }
    public static System.Reflection.Emit.Label? SharedCaseDefaultReturnLabel { get; set; }
    public static System.Reflection.Emit.Quire.Mpl.LocalBuilder? SharedCaseDefaultReturnLocal { get; set; }
    public static bool EmitRawDelegate { get; set; }
}

internal static class MplSubsetParser
{
    public static MplModule Parse(string source)
    {
        string? module = null;
        var functions = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var raw in source.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("--", StringComparison.Ordinal)) continue;
            if (line.StartsWith("module ", StringComparison.Ordinal))
            {
                if (module != null) throw new InvalidDataException("A prototype source has exactly one module.");
                var header = line[7..].Trim();
                if (header.EndsWith(" where", StringComparison.Ordinal)) header = header[..^6].TrimEnd();
                var exports = header.IndexOf('(');
                if (exports >= 0) header = header[..exports].TrimEnd();
                module = header;
                continue;
            }
            var separator = line.IndexOf(" = ", StringComparison.Ordinal);
            if (separator < 1) throw new InvalidDataException($"Unsupported Mpl declaration: {line}");
            var head = line[..separator].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (head.Length < 2) throw new InvalidDataException($"Expected a function name and arguments: {line}");
            var name = head[0];
            var arguments = string.Join(' ', head.Skip(1));
            var body = line[(separator + 3)..];
            if (!functions.TryAdd(name, $"{arguments} = {body}"))
                throw new InvalidDataException($"Duplicate function declaration {name}.");
        }
        return new MplModule(module ?? throw new InvalidDataException("Missing module declaration."), functions);
    }
}
