#nullable disable
using System;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;
using Quire.Wpf;

namespace Quire.EquationEditor;

public partial class RedefinitionWarning
{
    [MirrorName("a")]
    private EngineRedefInfo a_;

    [MirrorName("b")]
    private string b_;

    private IdLabels? c;

    private EngineDefType d;

    private string e;

    private bool f;

    private WarningsTypesToShow? g;

    private string h;

    public EngineRedefInfo Original
    {
        get => a_;
        private set => a_ = value;
    }

    public string Id
    {
        get => b_;
        private set => b_ = value;
    }

    public IdLabels? Label
    {
        get => c;
        private set => c = value;
    }

    public EngineDefType OldType
    {
        get => d;
        private set => d = value;
    }

    public string MsgCode
    {
        get => e;
        private set => e = value;
    }

    public string MessageText => h ?? (h = a(MsgCode));

    public bool IsUserDefined
    {
        get => f;
        private set => f = value;
    }

    public WarningsTypesToShow WarningType
    {
        get
        {
            WarningsTypesToShow valueOrDefault = g.GetValueOrDefault();
            if (!g.HasValue)
            {
                valueOrDefault = (!IsUserDefined) ? b() : a();
                g = valueOrDefault;
            }
            return g.Value;
        }
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad's object initializer calls the obfuscated private setters a to f, which Quire's property setters (set_X) do not pair with")]
    public static RedefinitionWarning CreateMathNodeWarning(EngineRedefInfo redefInfo) => throw MirrorStub.NotImplemented();

    private static bool a(string A_0, out (string identifierName, IdLabels? label) A_1)
    {
        string name = null;
        IdLabels? label = null;
        string[] parts = A_0.Split('#');
        if (DebugTools.DevAssert(parts.Length == 2, null).Passed)
        {
            name = MathNodeToRlTransformer.c(parts[0]);
            label = IdLabelToStringConverter.ConvertBack(parts[1], false);
        }
        A_1 = (identifierName: name, label: label);
        return name.IsNotEmpty();
    }

    private static string a(bool A_0, EngineDefType A_1, IdLabels? A_2)
    {
        string code;
        if (!A_0)
        {
            code = a(A_1);
            if (code == null && A_1 == EngineDefType.Value)
            {
                code = a(A_2);
            }
        }
        else
        {
            code = b(A_1);
        }
        if (DebugTools.AssertNotNull(code, null).Failed)
        {
            code = "RedefinesGeneric";
        }
        return code;
    }

    private static string a(string A_0)
    {
        RedefinitionWarningsDictionary instance = ResourceProvider<RedefinitionWarningsDictionary>.Instance;
        if (!instance.Contains(A_0))
        {
            return null;
        }
        return ((ResourceString)instance[A_0]).Value;
    }

    private static string b(EngineDefType A_0)
    {
        switch (A_0)
        {
            case EngineDefType.Function:
                return "RedefinesUserValue_Function";
            case EngineDefType.Matrix:
                return "RedefinesUserValue_Matrix";
            case EngineDefType.Value:
                return "RedefinesUserValue_Variable";
            default:
                DebugTools.FailAssertion(null, Array.Empty<object>());
                return null;
        }
    }

    private static string a(IdLabels? A_0)
    {
        switch (A_0)
        {
            case IdLabels.Unit:
                return "RedefinesBuiltIn_Unit";
            case IdLabels.Variable:
                return "RedefinesBuiltIn_Variable";
            case IdLabels.Constant:
                return "RedefinesBuiltIn_Constant";
            case IdLabels.System:
                return "RedefinesBuiltIn_SysVariable";
            default:
                DebugTools.FailAssertion(null, Array.Empty<object>());
                return null;
        }
    }

    private static string a(EngineDefType A_0)
    {
        switch (A_0)
        {
            case EngineDefType.Function:
                return "RedefinesBuiltIn_Function";
            case EngineDefType.Matrix:
                return "RedefinesBuiltIn_Matrix";
            case EngineDefType.Value:
                return null;
            default:
                DebugTools.FailAssertion(null, Array.Empty<object>());
                return null;
        }
    }

    private WarningsTypesToShow b()
    {
        switch (Label)
        {
            case IdLabels.Function:
                return WarningsTypesToShow.SystemFunc;
            case IdLabels.Unit:
                return WarningsTypesToShow.SystemUnits;
            case IdLabels.Constant:
            case IdLabels.Keyword:
                return WarningsTypesToShow.SystemConst;
            case IdLabels.Variable:
            case IdLabels.System:
                return WarningsTypesToShow.SystemVar;
            default:
                DebugTools.FailAssertion(null, Array.Empty<object>());
                return WarningsTypesToShow.None;
        }
    }

    private WarningsTypesToShow a()
    {
        switch (OldType)
        {
            case EngineDefType.Function:
                return WarningsTypesToShow.UserFunc;
            case EngineDefType.Value:
                return WarningsTypesToShow.UserScalar;
            case EngineDefType.Matrix:
                return WarningsTypesToShow.UserVector;
            default:
                DebugTools.FailAssertion(null, Array.Empty<object>());
                return WarningsTypesToShow.None;
        }
    }
}
