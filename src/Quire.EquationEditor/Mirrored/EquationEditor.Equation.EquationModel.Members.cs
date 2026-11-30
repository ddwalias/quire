#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Xml;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Scoping;
using Quire.EquationEditor.Tree.Transform;
using Quire.EquationEditor.View;
using Quire.Native.PtcEquationEditor;
using Quire.Undo;
using Quire.Xml;
using Quire.Wpf;

namespace Quire.EquationEditor.Equation;

public partial class EquationModel
{
    public XmlNode EquationXmlNode
    {
        get
        {
            EquationRoot.MakeReadOnly();
            try
            {
                return d__.Transform(EquationRoot, v__);
            }
            finally
            {
                EquationRoot.MakeEditable();
            }
        }
        set
        {
            switch (value.NamespaceURI)
            {
                case "http://schemas.mathsoft.com/math30":
                    a(value, new WorksheetXmlTransformArgs(XmlWorksheetData.Mathcad14NameSpaceManager, null));
                    break;
                case "http://schemas.mathsoft.com/math50":
                    a(value, new WorksheetXmlTransformArgs(XmlWorksheetData.McdxNameSpaceManager, null));
                    break;
                default:
                    throw new ArgumentException("should be of math30 or math50 schema.", "value");
            }
        }
    }

    public string EquationSExpressionWithResolvedLabels => new MathNodeToSExpressionTransform
    {
        ShowResolvedIdLabels = true
    }.Transform(EquationRoot);

    public string CurrentSExpression => o.f().Current.SExpression;

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad materializes (A||B)&&C as a bool before branching")]
    public MathNode EvaluationRoot => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public bool IsScriptableControl
    {
        [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this accessor with .initlocals off
        get
        {
            if (!(EquationRoot.DescriptorName == "ScriptableControl"))
            {
                if (EquationRoot.Children?.Count > 1)
                {
                    return EquationRoot.Children[1].DescriptorName == "ScriptableControl";
                }
                return false;
            }
            return true;
        }
    }

    public IDataExchangeModel DataExchangeModel
    {
        get
        {
            return a3;
        }
    }

    private void a(IDataExchangeModel model)
    {
        a3 = model;
    }

    public List<(RedefinitionWarning, MathNode)> Warnings
    {
        get
        {
            return bd;
        }
    }

    public bool HasNumericEvaluation
    {
        get
        {
            MathNode evaluationRoot = EvaluationRoot;
            if (evaluationRoot == null || !(evaluationRoot.DescriptorName == "EVALUATION"))
            {
                if (EquationRoot.Children?.Count > 1 && EquationRoot[1].NodeInfo is IInputScriptableWithInputNodeInfo inputScriptableWithInputNodeInfo)
                {
                    return inputScriptableWithInputNodeInfo.IsInputsExists;
                }
                return false;
            }
            return true;
        }
    }

    public bool IsReadonly
    {
        get
        {
            if (IsRestrictedReadOnly)
            {
                return true;
            }
            switch (Mode)
            {
                case EquationEditModeEnum.Scope:
                    return !aa();
                case EquationEditModeEnum.Typeover:
                    return false;
                default:
                    if (q.Current == null)
                    {
                        if (IsScriptableControl)
                        {
                            return false;
                        }
                        throw new NullReferenceException("Current node cannot be null.");
                    }
                    return q.Current.IsReadonly;
            }
        }
    }

    public NavigatorState NavigatorState
    {
        get
        {
            return o.ag();
        }
        set
        {
            if (o.e() == EquationEditModeEnum.Normal && o.ag().Equals(value))
            {
                return;
            }
            if (value.Current == null)
            {
                throw new ArgumentException("Invalid NavigatorState -- current node is null", "value");
            }
            if (Root != value.Current.RootNode)
            {
                throw new ArgumentException("Invalid NavigatorState -- current node is not in this equation", "value");
            }
            o.a1();
            o.c(value);
            o.t();
        }
    }

    public NavigatorState CurrentModeNavigatorState
    {
        get
        {
            switch (Mode)
            {
                case EquationEditModeEnum.Normal:
                    return NavigatorState;
                case EquationEditModeEnum.Typeover:
                    return CurrentTypeoverState.NavState;
                case EquationEditModeEnum.Scope:
                    return g__.q();
                default:
                    return NavigatorState.Empty;
            }
        }
    }

    public EquationTypes EquationType
    {
        get
        {
            if (EquationRoot.DescriptorName == "DEFINITION" || EquationRoot.DescriptorName == "GLOBAL_DEFINITION")
            {
                if (EquationRoot[1].DescriptorName == "EVALUATION")
                {
                    return EquationTypes.DefinitionToEvaluatedResult;
                }
                return EquationTypes.Definition;
            }
            if (EquationRoot.DescriptorName == "EVALUATION")
            {
                return EquationTypes.Evaluation;
            }
            if (EquationRoot.DescriptorName == "APPLY")
            {
                MathNode mathNode = EquationRoot[0];
                if (mathNode.DescriptorName == "IDENTIFIER" && (mathNode.NodeInfoValueAsString == "clear" || mathNode.NodeInfoValueAsString == DefaultDescriptorTable.ClearSymbolicFunctionOperator.ToString()))
                {
                    return EquationTypes.Definition;
                }
            }
            return EquationTypes.Expression;
        }
    }

    public bool ProhibitInputControl
    {
        get
        {
            if (!ProhibitComboBox)
            {
                return a9;
            }
            return true;
        }
        set
        {
            a9 = value;
        }
    }

    private bool IsSimpleComboBoxDefinition
    {
        get
        {
            if (EquationRoot.DescriptorName == "DEFINITION")
            {
                if (!(EquationRoot.Children.Last().DescriptorName == "ComboBoxControl"))
                {
                    return EquationRoot.Children.Last().DescriptorName == "ScriptableControl";
                }
                return true;
            }
            return false;
        }
    }

    public Visibility VisibleLhsOfDefinition
    {
        get
        {
            return bf;
        }
        private set
        {
            if (VisibleLhsOfDefinition != Visibility.Collapsed && value == Visibility.Collapsed)
            {
                bf = Visibility.Collapsed;
            }
            else
            {
                bf = VisibleLhsOfDefinition switch
                {
                    Visibility.Collapsed => (value == Visibility.Hidden) ? Visibility.Hidden : Visibility.Visible,
                    Visibility.Visible => Visibility.Hidden,
                    Visibility.Hidden => Visibility.Visible,
                    _ => throw new ArgumentOutOfRangeException("VisibleLhsOfDefinition property does not defined "),
                };
            }
            VisibleLhsOfDefinitionChanged?.Invoke(value);
        }
    }

    private MathNode GetFirstScopedNode => ScopedNodesByLines.GetFirstScopedNode;

    private MathNode GetLastScopedNode => ScopedNodesByLines.GetLastScopedNode;

    private static IClipboard ClipBoard => WpfClipboard.Current;

    public bool IsExpressionValueModified
    {
        get
        {
            return ac__;
        }
        set
        {
            ac__ = value;
            if (!ac__)
            {
                MathNode evaluationRoot = EvaluationRoot;
                if (evaluationRoot != null)
                {
                    d_ memento = new d_(this);
                    FireEquationChanged(!evaluationRoot.IsSkipGenerateVisual);
                    memento.a();
                    o.t();
                    if ((w__ || v__ == null) && evaluationRoot.DescriptorName == "EVALUATION")
                    {
                        MathNode mathNode = evaluationRoot[1];
                        v__ = mathNode[1].Clone();
                    }
                }
            }
        }
    }

    private bool PreserveExistingScalingWhenFormattingResults
    {
        get
        {
            return bg;
        }
    }

    static EquationModel()
    {
        a__ = new ResultConverter(new ae());
    }

    public EquationModel(string rootMathNodeName)
        : this()
    {
        Root.Descriptor = DefaultDescriptorTable.Default[rootMathNodeName];
    }

    [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this constructor with .initlocals off
    public EquationModel()
    {
        ReplaceDirectionForMultiKeyOp = Direction.Indeterminate;
        h__ = global::Quire.Native.PtcEquationEditor.r.a_;
        i__ = global::Quire.Native.PtcEquationEditor.ax.a__;
        g__ = new ak();
        j__ = a__;
        k__ = new ah();
        ab();
    }

    private void a(object sender, RequestRestoreInsertionPointEventArgs e)
    {
        RequestRestoreInsertionPoint?.Invoke(this, e);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad calls e::a() with callvirt on a newobj receiver")]
    private void a(DelegateFunction0<bool> command, string name, MathNode node) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Warnings lambda <.ctor>b__ ordinal binds to an unfinished closure; wait for ctor-ordinal binding")]
    private EquationModel(EquationModel source) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
    private void ab()
    {
        m__ = new m(this);
        n = new n(this);
        l__ = new l(this);
        o = l__;
        q = new NavigatorState(s__[0]);
        a(false);
        ExpressionValueChanged += ClearError;
        EquationChanged += b;
        s__.MatrixDescendantAdded += HookupMatrixFormatChanged;
        s__.SubTreeNodeValueChanged += ac;
        s__.RequestUndoableCommandExecution += a;
        s__.RequestRestoreInsertionPoint += a;
    }

    object ICloneable.Clone()
    {
        return Clone();
    }

    private void b(bool regenerate)
    {
        if (!regenerate)
        {
            return;
        }
        g__.i();
        p = null;
        q = NavigatorState.Empty;
        o = l__;
    }

    public bool AtEdge(Direction dir)
    {
        NavigatorState navigatorState = NavigatorState.Empty;
        NavigatorState edgeState = bq.c(dir, EquationRoot).f();
        if (Mode == EquationEditModeEnum.Normal)
        {
            navigatorState = NavigatorState;
        }
        else if (Mode == EquationEditModeEnum.Scope)
        {
            navigatorState = g__.a();
        }
        if (!navigatorState.Equals(NavigatorState.Empty))
        {
            if (navigatorState.Current == edgeState.Current && navigatorState.CaretPosition == edgeState.CaretPosition && navigatorState.CaretSide == edgeState.CaretSide)
            {
                return navigatorState.NodeSide == edgeState.NodeSide;
            }
            return false;
        }
        return false;
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad calls e::a() with callvirt on a newobj receiver")]
    private bool a(string sExpression, bool allowLabelNone) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private MathNode b(MathNode node, aq options)
    {
        MathNode root = new RootMathNode(node);
        if (s__.Descriptor.DescriptorName != "ROOT")
        {
            root.Descriptor = DefaultDescriptorTable.Default[s__.Descriptor.DescriptorName];
        }
        if (!i__.b(ref root, options))
        {
            return null;
        }
        return root.Children[0];
    }

    private MathNode a(MathNode node, aq options)
    {
        if (!s__.Descriptor.IsNonLabeledIdDescendantAllowed(0))
        {
            node.ForceUnlabeledIdDescendantsToHaveLabelNone();
        }
        else
        {
            node.AllowIdDescendantsLabelNoneBasedOnContext();
        }
        return i__.b(node, options);
    }

    private void a(XmlNode xmlNode, WorksheetXmlTransformArgs args)
    {
        MathNode mathNode = c__.TransformToEditable(xmlNode, args);
        RootMathNode rootMathNode = new RootMathNode();
        if (s__.Descriptor.DescriptorName != "ROOT")
        {
            rootMathNode.Descriptor = DefaultDescriptorTable.Default[s__.Descriptor.DescriptorName];
        }
        rootMathNode.Children[0] = mathNode;
        if (!rootMathNode.Descriptor.IsNonLabeledIdDescendantAllowed(0))
        {
            mathNode.ForceUnlabeledIdDescendantsToHaveLabelNone();
        }
        else
        {
            mathNode.AllowIdDescendantsLabelNoneBasedOnContext();
        }
        MathNode mathNode2 = i__.b(mathNode);
        if (mathNode2 == null)
        {
            throw new NullReferenceException(string.Format("Failed to normalize or validate math tree {0}", mathNode.SExpression));
        }
        EquationRoot = mathNode2;
        MoveToRegionStart();
        FireNavigatorStateChanged();
    }

    public void SetDataExchangeModel(IMathNodeToVisualNodeMap nodeMap)
    {
        foreach (IVisualInputControlNode inputControl in nodeMap.AllVisualNodesOfType<IVisualInputControlNode>())
        {
            a(inputControl.DataExchangeModel);
            if (DataExchangeModel is IDataExchangeScriptingModel dataExchangeScriptingModel && EngineResultForSerialization != null)
            {
                dataExchangeScriptingModel.PushResult(EngineResultForSerialization);
            }
            return;
        }
        a((IDataExchangeModel)null);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad reads GetFirstScopedNode through accessor method q() and closure class f field b; accessor naming not mirrored yet")]
    private bool aa() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("closure class f static lambda field binding (f::c) not mirrored yet")]
    private bool e(string descriptorName) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public bool SetDefinitionValue(string sExpr, string valueSExpr, string scalingSExpr)
    {
        string sExpression = (scalingSExpr.IsNullOrEmpty() ? valueSExpr : string.Format(MathNodeToSExpressionTransform.ScaleSexpFormat, valueSExpr, scalingSExpr));
        MathNode mathNode;
        try
        {
            mathNode = b__.Transform(sExpression);
            if (mathNode.DescriptorName == "EVALUATION")
            {
                return false;
            }
        }
        catch (Exception)
        {
            return false;
        }
        return a(sExpr, mathNode);
    }

    public bool IsSuitableForInputTagging()
    {
        if (!a(out MathNode definitionNode, out MathNode valueNode))
        {
            return false;
        }
        if (VisibleLhsOfDefinition == Visibility.Visible)
        {
            if (!MathNode.Utilities.a(definitionNode))
            {
                return a_.a(definitionNode, valueNode);
            }
            return true;
        }
        return false;
    }

    public void ScopeNode(MathNode nodeToScope, Direction direction = Direction.Left)
    {
        if (nodeToScope == null)
        {
            return;
        }
        string scoped;
        EnterNode(direction, nodeToScope);
        string previous = "";
        string sExpression = nodeToScope.SExpression;
        do
        {
            ExpandScope();
            scoped = previous;
            previous = ScopedSExpression;
        }
        while (previous != sExpression && scoped != previous && previous.Contains(scoped));
        DebugTools.DevAssert(previous == sExpression, null);
    }

    public string GetEvaluationSExp(bool getDefineForDefineEval)
    {
        MathNode evaluation;
        MathNode definition = null;
        switch (EquationRoot.DescriptorName)
        {
            case "EVALUATION":
                evaluation = EquationRoot;
                break;
            case "GLOBAL_DEFINITION":
            case "DEFINITION":
                definition = EquationRoot;
                evaluation = ((EquationRoot[1].DescriptorName == "EVALUATION") ? EquationRoot[1] : null);
                break;
            default:
                evaluation = null;
                break;
        }
        if (evaluation == null)
        {
            return null;
        }
        if (!getDefineForDefineEval || definition == null)
        {
            return evaluation.Children[0].SExpression;
        }
        return definition.Children[0].SExpression;
    }

    private bool a(out MathNode definitionNode, out MathNode valueNode)
    {
        return a_.a(out definitionNode, out valueNode, EquationRoot);
    }

    private bool a(string sExpression, MathNode value)
    {
        MathNode mathNode = new RootMathNode(s__).Children[0];
        List<MathNode> list = a_.a(sExpression, mathNode);
        if (list.IsNullOrEmpty())
        {
            return false;
        }
        bool result = false;
        foreach (MathNode item in list)
        {
            MathNode.Utilities.ReplaceNode(item, value.Clone());
        }
        MathNode mathNode2;
        try
        {
            mathNode2 = i__.b(mathNode, new aq
            {
                e = false
            });
        }
        catch (Exception)
        {
            mathNode2 = null;
        }
        if (mathNode2 != null)
        {
            EquationRoot = mathNode;
            NavigatorState navigatorState = bq.c(Direction.Left, mathNode).f();
            FireExpressionValueChanged(navigatorState);
            q = navigatorState;
            FireNavigatorStateChanged();
            result = true;
        }
        return result;
    }

    private List<MathNode> d(string sExpression)
    {
        return a_.a(sExpression, EquationRoot);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad branch layout of the nullable Count test differs from Roslyn")]
    public int GetRlIndexForNumericResult() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
