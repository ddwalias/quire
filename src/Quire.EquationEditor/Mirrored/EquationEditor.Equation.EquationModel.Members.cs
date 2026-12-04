#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Xml;
using Quire.Calculation.Core;
using Quire.Mirror;
using Quire.Calculation.Core.Support;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.Matrices;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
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

    public MathNode EvaluationRoot
    {
        [System.Runtime.CompilerServices.SkipLocalsInit]
        get
        {
            if (EquationRoot.IsEvaluation)
            {
                return EquationRoot;
            }
            bool isDefinition = EquationRoot.DescriptorName == "DEFINITION" || EquationRoot.DescriptorName == "GLOBAL_DEFINITION";
            if (isDefinition && EquationRoot[1].IsEvaluation)
            {
                return EquationRoot[1];
            }
            return null;
        }
    }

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

    internal EquationModel(global::Quire.Native.PtcEquationEditor.r root)
        : this(root, global::Quire.Native.PtcEquationEditor.ax.a__)
    {
    }

    [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this constructor with .initlocals off
    internal EquationModel(global::Quire.Native.PtcEquationEditor.r root, global::Quire.Native.PtcEquationEditor.ax identifierLabelSettings, global::Quire.Calculation.Core.IResultConverter resultConverter, global::Quire.Native.PtcEquationEditor.ak warningsSource, global::Quire.EquationEditor.Tree.Transform.IResultTreeFormatter resultTreeFormatter)
    {
        ReplaceDirectionForMultiKeyOp = Direction.Indeterminate;
        h__ = root ?? global::Quire.Native.PtcEquationEditor.r.a_;
        i__ = identifierLabelSettings ?? global::Quire.Native.PtcEquationEditor.ax.a__;
        g__ = warningsSource ?? new ak();
        j__ = resultConverter ?? a__;
        k__ = resultTreeFormatter ?? new ah();
        ab();
    }

    private void a(object sender, RequestRestoreInsertionPointEventArgs e)
    {
        RequestRestoreInsertionPoint?.Invoke(this, e);
    }

    private EquationModel(EquationModel source)
    {
        using (new CommandScope(new CompoundCommand()))
        {
            ReplaceDirectionForMultiKeyOp = source.ReplaceDirectionForMultiKeyOp;
            h__ = global::Quire.Native.PtcEquationEditor.r.a_;
            i__ = global::Quire.Native.PtcEquationEditor.ax.a__;
            j__ = a__;
            k__ = (IResultTreeFormatter)source.k__.Clone();
            aw = source.CalculatingStatus;
            ab();
            Root.Descriptor = source.Root.Descriptor;
            Root[0] = source.Root[0].Clone();
            HookupDescendantsMatrixFormatChanged();
            global::Quire.Native.PtcEquationEditor.s currentNode = new global::Quire.Native.PtcEquationEditor.s(source.q.Current);
            q = source.q.ChangeCurrent(currentNode.b(Root));
            if (source.p != null)
            {
                p = source.p.CloneForNewTree(Root);
            }
            g__ = source.g__.c(Root);
            if (source.o == source.m__)
            {
                o = m__;
            }
            else if (source.o == source.n)
            {
                o = n;
            }
            r__ = source.r__;
            u__ = source.u__;
            CalculationError = source.CalculationError;
            if (source.x__ != null)
            {
                global::Quire.Native.PtcEquationEditor.s errorNode = new global::Quire.Native.PtcEquationEditor.s(source.x__);
                x__ = errorNode.b(Root);
            }
            a(source.bd?.Select(a).ToList());
            if (source.v__ != null)
            {
                v__ = source.v__.Clone();
            }
            w__ = source.w__;
            if (source.ab__ != null)
            {
                ab__ = source.ab__.Clone();
            }
            ac__ = source.ac__;
            ad__ = source.ad__;
            bf = source.VisibleLhsOfDefinition;
        }
    }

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

    [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
    public void SetRedefinitionWarnings(IList<EngineRedefInfo> warnings)
    {
        EngineWarnings = warnings;
        if (warnings.IsNullOrEmpty())
        {
            a((List<(RedefinitionWarning, MathNode)>)null);
            return;
        }

        a(warnings.Select(a)
            .Where(f_.d ?? (f_.d = f_.a_.a))
            .ToList());
    }

    private (RedefinitionWarning, MathNode) a(EngineRedefInfo info)
    {
        RedefinitionWarning redefinitionWarning = RedefinitionWarning.CreateMathNodeWarning(info);
        List<MathNode> list = a_.a((redefinitionWarning.Id, redefinitionWarning.Label), EquationRoot);
        MathNode item = list.IsNotEmpty() ? list.Last() : null;
        return (redefinitionWarning, item);
    }

    private (RedefinitionWarning parsedWarning, MathNode) a((RedefinitionWarning parsedWarning, MathNode warningNode) warning)
    {
        return (parsedWarning: warning.parsedWarning, new global::Quire.Native.PtcEquationEditor.s(warning.warningNode).b(Root));
    }

    private bool a(IDictionary<ResolvedId, string[]> idLabelMap)
    {
        k_ closure = new k_();
        bool result = false;
        closure.a_ = new IdLabelToStringConverter();
        foreach (KeyValuePair<ResolvedId, string[]> item in idLabelMap)
        {
            MathNode mathNode = FindChildWithMatchingId((uint)item.Key.Tag);
            IdentifierNodeInfo identifierNodeInfo = mathNode != null ? mathNode.NodeInfo as IdentifierNodeInfo : null;
            bool flag = ResolvedLabelOverridesIdLabel(mathNode);
            if (identifierNodeInfo == null || !(identifierNodeInfo.HasNoLabel | flag))
            {
                continue;
            }

            IdLabels? idLabels = item.Value.Select(closure.b ?? (closure.b = closure.a)).Where(f_.e ?? (f_.e = f_.a_.a)).FirstOrDefault();
            if (!idLabels.HasValue || identifierNodeInfo.ResolvedIdLabel == idLabels.Value)
            {
                continue;
            }

            using (new CommandScope(new CompoundCommand()))
            {
                if (flag && !identifierNodeInfo.HasNoLabel)
                {
                    identifierNodeInfo.IdLabel = IdLabels.None;
                }

                identifierNodeInfo.ResolvedIdLabel = idLabels.Value;
                result = true;
            }
        }

        return result;
    }

    public int GetRlIndexForNumericResult()
    {
        MathNode evaluationRoot = EvaluationRoot;
        if (evaluationRoot?.DescriptorName != "EVALUATION"
            || (EquationRoot.Children?.Count > 0 && EquationRoot[1].NodeInfo is IInputScriptableWithInputNodeInfo { IsInputsExists: true }))
        {
            return -1;
        }

        return MathNodeToRlTransformer.GetRlIndexForEvaluationNode(evaluationRoot);
    }

    public virtual void SetResult(int rlIndex, IResultNode resultValue)
    {
        try
        {
            a(rlIndex, resultValue);
        }
        catch (Exception ex)
        {
            DebugTools.FailAssertion(ex.Message);
            a(rlIndex, new u());
            HandleError(new EngineError
            {
                Message = ex.Message
            }, rlIndex);
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad branch layout around the IsExpressionValueModified test differs from Roslyn")]
    private void a(int rlIndex, IResultNode resultValue) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void b(IResultNode resultValue)
    {
        if (!IsScriptableControl && (EvaluationRoot == null || !EvaluationRoot.IsEvaluation))
        {
            throw new InvalidOperationException("Attempting to set a numeric result on a node other than a numeric evaluation.");
        }
        u__ = (t)j__.Convert(resultValue);
        a(resultValue);
        if (IsScriptableControl)
        {
            return;
        }
        using (new CommandScope(new CompoundCommand()))
        {
            o.ad();
        }
        o.t();
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad branch polarity of the imaginary-symbol null test differs from Roslyn")]
    private void a(XmlDocument document, XmlNamespaceManager namespaces) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void a(ref MathNode node, ref int steps)
    {
        if (steps > 0 && ((node.CarriesValue && node.Parent.DescriptorName == "ARGUMENT_SEPARATOR") || node.Parent.DescriptorName == "SYMBOLIC_KEYWORD_STACK"))
        {
            for (int step = 0; step < steps; step++)
            {
                node = b(node);
            }
            steps = 0;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad Children accessor sequence differs (IMathNodeList count call shape)")]
    private MathNode b(MathNode node) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public bool ResolvedLabelOverridesIdLabel(MathNode curNode)
    {
        if (curNode == null)
        {
            return false;
        }
        if (DebugTools.IsDebug)
        {
            DebugTools.DevAssert(curNode.NodeInfo is IdentifierNodeInfo == (curNode.DescriptorName == "IDENTIFIER"), null);
        }
        if (!OverrideIdLabelByResolvedForDefinitionLhs || curNode.DescriptorName != "IDENTIFIER")
        {
            return false;
        }
        MathNode lhs = ((EquationRoot.DescriptorName == "DEFINITION") ? EquationRoot.Children[0] : EquationRoot);
        if (lhs != curNode)
        {
            if (lhs.DescriptorName == "MATRIX_INDEX")
            {
                return lhs.Children[0] == curNode;
            }
            return false;
        }
        return true;
    }

    private void a(MathNode node, IResultNode resultValue)
    {
        if (node == null || node.DescriptorName != "SYMBOLIC_EVALUATION")
        {
            throw new InvalidOperationException("Attempting to set a symbolic result on a node other than a symbolic evaluation.");
        }
        EngineError engineError = null;
        using (new CommandScope(new CompoundCommand()))
        {
            NavigatorState navigatorState = q;
            string xml = "";
            if (resultValue is ISymbolicResultNode symbolicResultNode)
            {
                xml = symbolicResultNode.Xml;
            }
            MathNode value;
            try
            {
                value = c(xml);
            }
            catch (EquationXmlParseErrorException ex)
            {
                value = h__.a(h__.a(node.DescriptorName, 2), Array.Empty<MathNode>());
                if (ex.ErrorCode == EquationXmlParseErrorException.ErrorCodes.MaxRecursionDepthExceeded)
                {
                    engineError = new EngineError
                    {
                        Message = "EquationControl.Error.XmlParsing.MaxRecursionDepthExceeded",
                        NodeHandle = (uint)node.RLID,
                        Argument = 3u
                    };
                }
            }
            node[2] = value;
            i__.a(EquationRoot, (aq)null);
            FireEquationChanged();
            if (navigatorState.Current == null)
            {
                q = bq.c(Direction.Right, node[2]).f();
            }
            else
            {
                q = ((navigatorState.Current.EquationRootNode == EquationRoot) ? navigatorState : bq.c(Direction.Right, node[2]).f());
            }
        }
        o.t();
        if (engineError != null)
        {
            HandleError(engineError, MathNodeToRlTransformer.GetRlIndexForEvaluationNode(node));
        }
    }

    private MathNode c(string xml)
    {
        if (string.IsNullOrEmpty(xml))
        {
            return global::Quire.Native.PtcEquationEditor.r.a_.a("RESULT", Array.Empty<MathNode>());
        }
        XmlDocument document = new XmlDocument();
        XmlNamespaceManager namespaces = new XmlNamespaceManager(document.NameTable);
        namespaces.AddNamespace("ml", "http://schemas.mathsoft.com/math50");
        namespaces.AddNamespace("u", "http://schemas.mathsoft.com/units10");
        XmlParserContext context = new XmlParserContext(null, namespaces, "en", XmlSpace.None);
        using (XmlTextReader reader = new XmlTextReader(xml, XmlNodeType.Element, context))
        {
            document.Load(reader);
        }
        a(document, namespaces);
        MathNode result;
        try
        {
            result = XmlNodeToMathNodeTransform.Default.TransformToEditable(document.FirstChild, new WorksheetXmlTransformArgs(namespaces, null), -10);
            result = i__.b(result);
            if (result == null)
            {
                throw new NotImplementedException("Symbolic result is an invalid Prime expression");
            }
        }
        catch (NotImplementedException ex)
        {
            string message = "Error parsing symbolic result";
            if (ex.Data.Contains("ElementName"))
            {
                message = string.Format("Symbolic result uses unsupported {0} operator", ex.Data["ElementName"]);
            }
            else if (!string.IsNullOrEmpty(ex.Message))
            {
                message = ex.Message;
            }
            result = h__.a(message);
        }
        if (!result.IsRoot)
        {
            return result;
        }
        return result[0];
    }

    public virtual void HandleError(EngineError error, int rlIndex = 0)
    {
        ax = error;
        if (rlIndex == 0 && error != null && error.NodeHandle == 65535)
        {
            return;
        }
        if (rlIndex == 0)
        {
            rlIndex = MathNodeToRlTransformer.GetRlCount(EquationRoot);
        }
        if (rlIndex > y__ && CalculationError != null && (IsScriptableControl || EvaluationRoot?.DescriptorName == "SYMBOLIC_EVALUATION" || CalculationError.ErrorSource is ISimpleCalculatable { Error: not null }))
        {
            return;
        }
        y__ = rlIndex;
        CalculationError = error;
        ErrorNode = null;
        if (CalculationError != null)
        {
            MathNode errorNode = FindChildWithErrorMatchingId(CalculationError.NodeHandle);
            if (errorNode == null)
            {
                errorNode = EquationRoot;
            }
            int argument = (int)CalculationError.Argument;
            a(ref errorNode, ref argument);
            if (argument == -1 && errorNode.DescriptorName == "SYMBOLIC_EVALUATION")
            {
                argument = 1;
            }
            if (errorNode.IsEvaluation && argument == 1 && errorNode[0].DescriptorName == "SYMBOLIC_EVALUATION")
            {
                errorNode = errorNode[0];
                argument = 3;
            }
            if (argument > 0 && errorNode.Children.Count >= argument)
            {
                errorNode = errorNode[argument - 1];
            }
            MathNode parent = errorNode.Parent;
            if (parent.DescriptorName == "APPLY" && errorNode.IndexInParent == 0)
            {
                if (argument < 0)
                {
                    errorNode = parent;
                }
                else if (argument > 0)
                {
                    MathNode argumentNode = MathNode.Utilities.a(parent, argument - 1);
                    if (argumentNode != null)
                    {
                        errorNode = argumentNode;
                    }
                }
            }
            ErrorNode = errorNode;
        }
        EvaluationErrorOccurred?.Invoke();
    }

    public void SetAutoSelectAlgorithm(IDictionary<int, string> autoAlgorithmMap)
    {
        foreach (KeyValuePair<int, string> entry in autoAlgorithmMap)
        {
            MathNode mathNode = FindChildWithMatchingId((uint)entry.Key);
            if (mathNode != null)
            {
                mathNode.Algorithm = ae[entry.Value];
            }
        }
    }

    public void SetIdentifierLabels(IDictionary<ResolvedId, string[]> idLabelMap)
    {
        if (a(idLabelMap))
        {
            IMemento memento = g__.d();
            TypeoverState typeoverState = p;
            NavigatorState navigatorState = q;
            b_ navigator = o;
            FireEquationChanged(!IsScriptableControl);
            g__.a(memento);
            p = typeoverState;
            q = navigatorState;
            o = navigator;
            if (!IsScriptableControl)
            {
                o.t();
            }
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad calls the private IsSimpleComboBoxDefinition getter as method x, which collides with the ErrorNode field x in C#")]
    public bool CanToggleVisibleLhsOfDefinition() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad calls the private IsSimpleComboBoxDefinition getter as method x, which collides with the ErrorNode field x in C#")]
    internal void y() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public bool CanPerformReplace(FindReplaceQuery findReplaceQuery)
    {
        if (o.a3(findReplaceQuery))
        {
            return !IsReadonly;
        }
        return false;
    }

    private bool w()
    {
        MathNode current = q.Current;
        int? caretPosition = q.CaretPosition;
        MathNode range = current.GetNearestAncestor("RANGE");
        MathNode stepRange = h__.a("STEPRANGE", Array.Empty<MathNode>());
        MathNode target = range[1];
        if (caretPosition.HasValue)
        {
            if (caretPosition == 0)
            {
                stepRange[0] = h__.c();
                stepRange[1] = range[0].Clone();
                target = stepRange[0];
            }
            else if (caretPosition == current.NodeInfoValueLength)
            {
                stepRange[0] = range[0].Clone();
                stepRange[1] = h__.c();
                target = stepRange[1];
            }
            else
            {
                stepRange[0] = MathNode.Utilities.a(current, 0, caretPosition.Value, h__);
                stepRange[1] = MathNode.Utilities.a(current, caretPosition.Value, current.NodeInfoValueLength - caretPosition.Value, h__);
                target = stepRange[1];
            }
        }
        else
        {
            stepRange[0] = h__.c();
            stepRange[1] = range[0].Clone();
            target = stepRange[0];
        }
        stepRange[2] = range[1].Clone();
        MathNode.Utilities.ReplaceNode(range, stepRange);
        NavigatorState navigatorState = new NavigatorState(target);
        FireExpressionValueChanged(navigatorState);
        q = navigatorState;
        o.t();
        return true;
    }

    private MathNode v()
    {
        if (IsReadonly)
        {
            return null;
        }
        MathNode current = q.Current;
        if (current == null || current.SplitOposite == null)
        {
            return null;
        }
        return current;
    }

    public bool CanToggleLineBreakOperator(out bool isToggled)
    {
        MathNode node = v();
        bool canToggle = node != null && !MathNode.Utilities.IsMiddleOfSubscript(node);
        isToggled = canToggle && node.IsLineSplit;
        return canToggle;
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad switch over the nullable control type compiles to a different temp/branch layout")]
    public void CanInsertInputControl(ref bool canInsert, InputControlTypes? inputControlType) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private bool u()
    {
        if (IsReadonly)
        {
            return false;
        }
        return t();
    }

    private bool t()
    {
        if (CurrentModeNavigatorState.Equals(NavigatorState.Empty))
        {
            return false;
        }
        if (CurrentModeNavigatorState.Current.GetNearestAncestor("MATRIX") == null)
        {
            return CurrentModeNavigatorState.Current.GetNearestAncestor("ScriptableControl") != null;
        }
        return true;
    }

    private void a(DelegateFunction0<bool> command, string name, MathNode node)
    {
        new e_(this, command, name, node).a();
    }

    public void Replace(FindReplaceQuery findReplaceQuery)
    {
        new e_(this, () => o.a4(findReplaceQuery), "Replace").a();
    }

    public void InsertMatrix(TableSize? matrixSize)
    {
        s_ closure = new s_();
        closure.a_ = this;
        if (!e("MATRIX"))
        {
            return;
        }
        if (!matrixSize.HasValue)
        {
            InsertOperator("MATRIX");
            return;
        }
        closure.b_ = matrixSize.Value.Rows;
        closure.c = matrixSize.Value.Columns;
        new e_(this, closure.b, string.Format("insert {0}x{1} matrix", closure.b_, closure.c)).a();
    }

    public void InsertModifier(string sExpression)
    {
        if (sExpression.IsNullOrEmpty())
        {
            return;
        }
        MathNode modifier = SExpressionToMathNodeTransform.Default.Transform(sExpression);
        new e_(this, () => o.ac(modifier), "insert modifier").a();
    }

    public void InsertUnitMonomial(IEnumerable<Unit> unitMonomial)
    {
        if (unitMonomial.IsNullOrEmpty())
        {
            return;
        }
        MathNode monomial = k__.FormatUnitMonomial(unitMonomial);
        new e_(this, () => o.w(monomial), "insert unit monomial").a();
    }

    public void InsertRow(Direction direction)
    {
        new e_(this, () => o.a(direction), "insert row").a();
    }

    public void InsertColumn(Direction direction)
    {
        new e_(this, () => o.bg(direction), "insert matrix row").a();
    }

    public void DeleteRow()
    {
        new e_(this, i, "delete row").a();
    }

    public void DeleteColumn()
    {
        new e_(this, h, "delete matrix column").a();
    }

    public void DeleteContents(MathNode mathNode)
    {
        new e_(this, g, "delete matrix contents", mathNode).a();
    }

    public void ClearCells()
    {
        new e_(this, f, "clear matrix cells").a();
    }

    public void SplitLinearNaryLine()
    {
        new e_(this, e, "split linear nary line").a();
    }

    private bool s()
    {
        if (CurrentModeNavigatorState.Equals(NavigatorState.Empty))
        {
            return false;
        }
        return CurrentModeNavigatorState.Current.GetNearestAncestor(OperatorFamily.Program) != null;
    }

    private bool r()
    {
        if (IsReadonly)
        {
            return false;
        }
        if (CurrentModeNavigatorState.Current == null && IsScriptableControl)
        {
            return false;
        }
        if (CurrentModeNavigatorState.Current.GetNearestAncestor("ScriptableControl") != null)
        {
            return false;
        }
        if (CurrentModeNavigatorState.Equals(NavigatorState.Empty))
        {
            return false;
        }
        return CurrentModeNavigatorState.Current.GetNearestNaryAncestor() != null;
    }

    private void a(FormattedString text)
    {
        if (IsReadonly)
        {
            return;
        }
        new e_(this, () => o.x(text), "insert value").a();
    }

    public void InsertId(FormattedString name, IdLabels? label)
    {
        if (IsReadonly)
        {
            return;
        }
        new e_(this, () => o.a(name, label), "insert ID").a();
    }

    public void InsertKeyword(string sExpression)
    {
        if (!CanInsertKeyword())
        {
            return;
        }
        if (sExpression.IsNullOrEmpty())
        {
            return;
        }
        MathNode keyword = SExpressionToMathNodeTransform.Default.Transform(sExpression);
        new e_(this, () => o.ab(keyword), "insert keyword").a();
    }

    public void InsertSymbolicEvaluation()
    {
        if (AllowExpressionsOnly)
        {
            return;
        }
        DelegateFunction0<bool> insert = c;
        new e_(this, insert, "Insert symbolic evaluation.").a();
    }

    public void ClearContent()
    {
        new e_(this, b, "clear content").a();
    }

    public void SetIdLabel(IdLabels label)
    {
        new e_(this, () => o.@as(label), "Set ID Label").a();
    }

    public void UnsetIdLabel()
    {
        new e_(this, a, "Unset ID Label").a();
    }

    public double GetRealResult()
    {
        if (u__ != null && u__ is w realResult)
        {
            return realResult.Value;
        }
        return double.NaN;
    }

    private static MathNode b(string sExpression)
    {
        if (string.IsNullOrEmpty(sExpression))
        {
            return null;
        }
        try
        {
            using (new CommandScope(new CompoundCommand()))
            {
                return SExpressionToMathNodeTransform.Default.Transform(sExpression);
            }
        }
        catch (InvalidSExpression)
        {
            return global::Quire.Native.PtcEquationEditor.r.a_.a(sExpression);
        }
    }

    private bool d()
    {
        bool inserted = o.a(DefaultDescriptorTable.Default["EVALUATION"]);
        if (inserted && RequestEvaluation != null)
        {
            RequestEvaluation(this);
        }
        return inserted;
    }

    private bool c()
    {
        bool inserted = o.be();
        if (inserted && RequestEvaluation != null)
        {
            RequestEvaluation(this);
        }
        return inserted;
    }

    private bool b()
    {
        MathNode placeholder = h__.c();
        MathNode.Utilities.ReplaceNode(EquationRoot, placeholder);
        NavigatorState navigatorState = new NavigatorState(placeholder);
        FireExpressionValueChanged(navigatorState);
        NavigatorState = navigatorState;
        return true;
    }

    private bool a(Direction direction)
    {
        ae_ closure = new ae_();
        closure.a_ = this;
        closure.b = direction;
        if (t())
        {
            new e_(this, closure.a, "Traverse").a();
            return true;
        }
        return false;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
    public void CanInsertFunction(ref bool canInsertFunction)
    {
        canInsertFunction = !IsReadonly && o is global::Quire.Native.PtcEquationEditor.l && (q.Current.ChildCount <= 0 || q.CaretSide != Direction.Indeterminate);
    }

    public void InsertFunction(FormattedString functionName, int numberOfArguments, IdLabels? label)
    {
        ag_ closure = new ag_();
        closure.a_ = this;
        closure.b = functionName;
        closure.c = numberOfArguments;
        closure.d = label;
        new e_(this, closure.a, string.Format("insert function {0}({1} arguments)", closure.b, closure.c)).a();
    }

    public void InsertFunctionWithArgs(FormattedString functionName, int numArgs, IdLabels? label, string[] args)
    {
        ah_ closure = new ah_();
        closure.a_ = this;
        closure.b = functionName;
        closure.c = numArgs;
        closure.d = label;
        closure.e = args;
        new e_(this, closure.a, string.Format("insert function {0} ({1} arguments", closure.b, closure.c)).a();
    }

    private bool a(ref string mathNodeName)
    {
        if (Mode == EquationEditModeEnum.Scope)
        {
            if (EquationSExpression == ScopedSExpression && !EquationRoot.IsEvaluatable)
            {
                return false;
            }
            mathNodeName = "ARGUMENT_SEPARATOR";
            return false;
        }
        if (Mode == EquationEditModeEnum.Typeover)
        {
            return false;
        }
        MathNode current = CurrentModeNavigatorState.Current;
        int? caretPosition = CurrentModeNavigatorState.CaretPosition;
        if (current.GetNearestAncestor("ARGUMENT_LIST") != null || current.GetNearestAncestor("GROUPING") != null || current.GetNearestAncestor("MATRIX_INDEX") != null || current.GetNearestAncestor("SYMBOLIC_KEYWORD_STACK") != null || (current.GetNearestAncestor("GRADIENT") != null && current.IndexInParent == 0) || current.Parent.DescriptorName == "ARGUMENT_SEPARATOR")
        {
            mathNodeName = "ARGUMENT_SEPARATOR";
            return false;
        }
        if (current.GetNearestAncestor("RANGE") != null && (caretPosition.HasValue || (current.Parent.DescriptorName == "RANGE" && current.IsPlaceholder && current.IndexInParent == 0)))
        {
            new e_(this, w, "insert StepRange").a();
            return true;
        }
        return false;
    }

    public void ProcessEqualsKey()
    {
        int undoDepth = CommandBuffer.UndoStackDepth;
        InsertOperator("LOCAL_RANGE_VAR_DEF");
        if (undoDepth < CommandBuffer.UndoStackDepth)
        {
            return;
        }
        int undoDepthAfterOperator = CommandBuffer.UndoStackDepth;
        bool isEvaluation = EvaluationRoot != null && EvaluationRoot.DescriptorName == "EVALUATION";
        if (!AllowExpressionsOnly && !isEvaluation)
        {
            DelegateFunction0<bool> insert = d;
            new e_(this, insert, "Insert Evaluation").a();
        }
        if (((undoDepthAfterOperator >= CommandBuffer.UndoStackDepth) | isEvaluation) && RequestEvaluation != null)
        {
            RequestEvaluation(this);
        }
    }

    public void ToggleVisibleLhsOfDefinition(Visibility paramVisibility)
    {
        m_ closure = new m_();
        closure.a_ = this;
        closure.b_ = paramVisibility;
        Delegate0 undoMethod = closure.b;
        CommandBuffer.Execute(new UndoableCommand("toggle visible lhs of definition", closure.a, undoMethod));
    }

    private sealed partial class s_
    {
        [MirrorName("a")]
        public EquationModel a_;

        [MirrorName("b")]
        public int b_;

        public int c;

        internal bool b()
        {
            return a_.o.v(a);
        }

        internal MathNode a()
        {
            return a_.h__.a(b_, c);
        }
    }

    public void CanPerformClearCellsOperation(ref bool canPerformClearCellsOperation)
    {
        if (o == l__)
        {
            canPerformClearCellsOperation = IsMatrixCellClearable(l__.f().Current);
        }
        if (o == n)
        {
            foreach (MathNode cell in n.bb())
            {
                canPerformClearCellsOperation = IsMatrixCellClearable(cell);
                if (canPerformClearCellsOperation)
                {
                    return;
                }
            }
        }
        if (o == m__)
        {
            MathNode firstScopedNode = m__.az().GetFirstScopedNode;
            if (firstScopedNode != null && firstScopedNode.DescriptorName == "MATRIX" && firstScopedNode.Parent != null && firstScopedNode.Parent.DescriptorName == "ROOT")
            {
                canPerformClearCellsOperation = false;
                return;
            }
            MathNode clearable = m__.az().FirstOrDefault(IsMatrixCellClearable);
            canPerformClearCellsOperation = clearable != null;
        }
    }

    [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
    public bool IsMatrixCellClearable(MathNode cell)
    {
        if (IsReadonly)
        {
            return false;
        }
        if ((q.Current == null && IsScriptableControl) || ((!(cell.Parent?.DescriptorName == "MATRIX") || !(cell.DescriptorName == "PLACEHOLDER")) && cell.GetNearestAncestor("MATRIX") != null))
        {
            return true;
        }
        return false;
    }

    public void DragIntoMatrixHiddenPart(MathNode matrix, int rowShift, int columnShift)
    {
        if (matrix.DescriptorName != "MATRIX")
        {
            return;
        }
        MathNode current = o.f().Current;
        if (!current.IsDescendentOf(matrix))
        {
            return;
        }
        MatrixNodeInfo matrixNodeInfo = matrix.NodeInfo as MatrixNodeInfo;
        int matrixCellIndex = current.GetMatrixCellIndex(matrix);
        int cellRow = MatrixHelper.RowOf(matrixCellIndex, matrixNodeInfo.FullSize.Columns);
        int cellColumn = MatrixHelper.ColumnOf(matrixCellIndex, matrixNodeInfo.FullSize.Columns);
        int viewportRows = matrixNodeInfo.ViewportSize.Rows;
        int viewportColumns = matrixNodeInfo.ViewportSize.Columns;
        int offsetRow = matrixNodeInfo.ViewportOffset.Row;
        int offsetColumn = matrixNodeInfo.ViewportOffset.Column;
        if (rowShift > 0)
        {
            offsetRow++;
            if (offsetRow >= cellRow)
            {
                offsetRow = cellRow;
                viewportRows++;
            }
        }
        else if (rowShift < 0)
        {
            offsetRow--;
            if (offsetRow + viewportRows <= cellRow)
            {
                viewportRows = cellRow - offsetRow + 1;
            }
        }
        if (columnShift > 0)
        {
            offsetColumn++;
            if (offsetColumn >= cellColumn)
            {
                offsetColumn = cellColumn;
                viewportColumns++;
            }
        }
        else if (columnShift < 0)
        {
            offsetColumn--;
            if (offsetColumn + viewportColumns <= cellColumn)
            {
                viewportColumns = cellColumn - offsetColumn + 1;
            }
        }
        if (viewportRows != matrixNodeInfo.ViewportSize.Rows || viewportColumns != matrixNodeInfo.ViewportSize.Columns)
        {
            matrixNodeInfo.ViewportSize = new TableSize(viewportRows, viewportColumns);
        }
        if (offsetRow != matrixNodeInfo.ViewportOffset.Row || offsetColumn != matrixNodeInfo.ViewportOffset.Column)
        {
            matrixNodeInfo.ViewportOffset = new TableCoordinate(offsetRow, offsetColumn);
        }
    }

    public void ToggleUnitIdLabel()
    {
        if (!z())
        {
            return;
        }

        IdentifierNodeInfo identifier = CurrentModeNavigatorState.Current.NodeInfo as IdentifierNodeInfo;
        if (identifier != null)
        {
            IdLabels? label = identifier.IdLabel;
            if (label.GetValueOrDefault() == IdLabels.Unit)
            {
                SetIdLabel(IdLabels.Variable);
                return;
            }
        }

        SetIdLabel(IdLabels.Unit);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad evaluates the enum array element before the identifier label property test")]
    public void ToggleIdLabel() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public IList<string> GetDefinedIdentifierSExpressions(bool includeFunctions = false)
    {
        MathNode definition = null;
        if (EquationRoot.DescriptorName == "DEFINITION" || EquationRoot.DescriptorName == "GLOBAL_DEFINITION")
        {
            definition = EquationRoot[0];
        }
        else if (AllowExpressionsOnly)
        {
            definition = EquationRoot;
        }
        return a_.a(definition, includeFunctions);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad reads the ClipBoard property through accessor method o, which collides with field o in C#")]
    internal static MathNode m() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void a(NavigatorState navigatorState)
    {
        if (navigatorState.Equals(NavigatorState.Empty))
        {
            return;
        }
        MathNode current = navigatorState.Current;
        MathNode scaleNode = current.GetNearestAncestor("RSCALE");
        if (scaleNode != null && (current == scaleNode[1] || current.IsDescendentOf(scaleNode[1])))
        {
            ResultScalingModified = true;
        }
    }

    [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
    private void l()
    {
        if (ScopeChanged != null)
        {
            ScopeChanged(new ScopeStateChangeEventArgs(g__.v(), g__.n()));
        }
        if (!g__.r())
        {
            FireNavigatorStateChanged();
        }
    }

    private void k()
    {
        if (TypeoverChanged != null)
        {
            TypeoverChanged(new TypeoverChangeEventArgs(p));
        }
    }

    private void a(IResultNode result)
    {
        if (NumericResultChanged != null)
        {
            NumericResultChanged(result);
        }
    }

    [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
    public MathNode FindChildWithErrorMatchingId(uint rlid)
    {
        if (IsScriptError && Root.Children[0].Children.Count > 1)
        {
            rlid = 3u;
        }
        if (IsScriptError && Root.Children[0].Children.Count == 1)
        {
            rlid = 1u;
        }
        return FindChildWithMatchingId(rlid);
    }

    public MathNode FindChildWithMatchingId(uint rlid)
    {
        MathNode node = MathNode.Utilities.b(Root, (int)rlid);
        if (node != Root)
        {
            return node;
        }
        return null;
    }

    private static List<MathNode> a(MathNode node)
    {
        List<MathNode> slots = new List<MathNode>();
        if (node.IsInContainerSlot)
        {
            slots.Add(node);
        }
        foreach (MathNode child in node.Children)
        {
            slots.AddRange(a(child));
        }
        return slots;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
    private void j()
    {
        if (aa__.Count > 0 && a(aa__[0]))
        {
            aa__[0] = Root.SExpression;
        }
        else
        {
            aa__.Insert(0, Root.SExpression);
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad materializes the (IsReadonly && index == last) test as a bool before branching")]
    public void OnCanTraverseForward(ref bool canTraverse) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public void OnCanTraverseBackward(ref bool canTraverse)
    {
        canTraverse = false;
        if (t())
        {
            MathNode current = CurrentModeNavigatorState.Current;
            MathNode matrix = current.GetNearestAncestor("MATRIX");
            if (current.GetMatrixCellIndex(matrix) != 0)
            {
                canTraverse = true;
            }
        }
    }

    public void EditNode(MathNode node, Direction caretSide, Direction nodeSide)
    {
        if (node == null)
        {
            throw new ArgumentNullException("node");
        }
        NavigatorState navigatorState = new NavigatorState(node, caretSide, nodeSide);
        NavigatorState = navigatorState;
    }

    public void HookupDescendantsMatrixFormatChanged(MathNode node)
    {
        foreach (MathNode descendant in (System.Collections.IEnumerable)node.WalkSubTree())
        {
            HookupMatrixFormatChanged(descendant);
        }
    }

    private NavigatorState a(NavigatorState navigatorState, MathNode matrix)
    {
        MathNode current = navigatorState.Current;
        if (!current.IsDescendentOf(matrix))
        {
            return navigatorState;
        }
        MatrixNodeInfo matrixNodeInfo = (MatrixNodeInfo)matrix.NodeInfo;
        int columns = matrixNodeInfo.FullSize.Columns;
        int matrixCellIndex = current.GetMatrixCellIndex(matrix);
        int cellRow = MatrixHelper.RowOf(matrixCellIndex, columns);
        int cellColumn = MatrixHelper.ColumnOf(matrixCellIndex, columns);
        int firstRow = matrixNodeInfo.ViewportOffset.Row;
        int firstColumn = matrixNodeInfo.ViewportOffset.Column;
        int lastRow = matrixNodeInfo.ViewportOffset.Row + matrixNodeInfo.ViewportSize.Rows - 1;
        int lastColumn = matrixNodeInfo.ViewportOffset.Column + matrixNodeInfo.ViewportSize.Columns - 1;
        if (cellRow >= firstRow && cellRow <= lastRow && cellColumn >= firstColumn && cellColumn <= lastColumn)
        {
            return navigatorState;
        }
        if (cellRow < firstRow)
        {
            cellRow = firstRow;
        }
        else if (cellRow > lastRow)
        {
            cellRow = lastRow;
        }
        if (cellColumn < firstColumn)
        {
            cellColumn = firstColumn;
        }
        else if (cellColumn > lastColumn)
        {
            cellColumn = lastColumn;
        }
        int cellIndex = MatrixHelper.IndexOf(cellRow, cellColumn, columns);
        if (!DebugTools.DevAssert(cellIndex != -1, null).Failed)
        {
            return bq.c(Direction.Left, matrix[cellIndex]).f();
        }
        return navigatorState;
    }

    private bool a(string sExpression)
    {
        if (Root.SExpression == sExpression)
        {
            return true;
        }
        using (new CommandScope(new CompoundCommand()))
        {
            MathNode parsed = b__.Transform(sExpression);
            return a(EquationRoot, parsed);
        }
    }

    private bool a(MathNode first, MathNode second)
    {
        if (first.DescriptorName == second.DescriptorName)
        {
            bool same = true;
            if (first.ChildCount != second.ChildCount)
            {
                return false;
            }
            for (int index = 0; index < first.ChildCount; index++)
            {
                same = same && a(first[index], second[index]);
            }
            return same;
        }
        return false;
    }

    private partial class d_
    {
        [MirrorName("a")]
        private EquationModel a_;

        private b_ b;

        private TypeoverState c;

        private NavigatorState d;

        private readonly IMemento e;

        [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
        public d_(EquationModel model)
        {
            a_ = model;
            b = a_.o;
            c = a_.p;
            d = a_.q;
            e = a_.g__.d();
        }

        [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
        public void a()
        {
            a_.o = b;
            a_.p = c;
            a_.q = d;
            a_.g__.a(e);
        }
    }

    private sealed partial class l_
    {
        [MirrorName("a")]
        public EquationModel a_;

        [MirrorName("b")]
        public CompoundCommand b_;

        public bool c;

        [MirrorStub]
        [MirrorBlocked("Mathcad calls non-virtual EquationModel members with call on the closure model field; Roslyn emits callvirt")]
        internal bool b() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        internal void a()
        {
            b_.Undo();
            if (a_.EquationChanged != null)
            {
                a_.EquationChanged(obj: true);
            }
        }
    }

    private sealed partial class af_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public int b;

        [MirrorStub]
        [MirrorBlocked("Mathcad calls non-virtual EquationModel members with call on the closure model field; Roslyn emits callvirt")]
        internal bool a() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

    private sealed partial class ai_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public MathNode b;

        [MirrorStub]
        [MirrorBlocked("Mathcad calls non-virtual EquationModel members with call on the closure model field; Roslyn emits callvirt")]
        internal void a(string propertyName, object value) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

    public void Clear(bool attachToCurrentUndo)
    {
        l_ closure = new l_();
        closure.a_ = this;
        closure.c = attachToCurrentUndo;
        if (!IsEvaluatable)
        {
            return;
        }
        closure.b_ = new CompoundCommand();
        DelegateFunction0<bool> clear = closure.b;
        Delegate0 undo = closure.a;
        if (closure.c)
        {
            clear();
        }
        else
        {
            CommandBuffer.Execute("clear", clear, undo);
        }
    }

    private DelegateFunction0<bool> a(int historyIndex)
    {
        af_ closure = new af_();
        closure.a_ = this;
        closure.b = historyIndex;
        return closure.a;
    }

    public void RestoreFromHistory(int historyIndex)
    {
        e_ command = new e_(this, a(historyIndex), "RestoreFromHistory");
        command.a(true);
        command.a();
    }

    public void HookupMatrixFormatChanged(MathNode matrix)
    {
        ai_ closure = new ai_();
        closure.a_ = this;
        closure.b = matrix;
        if ((closure.b.DescriptorName != "MATRIX" && closure.b.DescriptorName != "ScriptableControl") || closure.b.IsInNumericPartOfEvaluationResult)
        {
            return;
        }
        ((MatrixNodeInfo)closure.b.NodeInfo).MatrixFormat.FormatChanged += closure.a;
    }

    internal abstract partial class b_
    {
        [MirrorName("a")]
        protected readonly EquationModel a_;

        protected b_(EquationModel model)
        {
            a_ = model;
        }

        protected virtual b_ av()
        {
            return a_.o;
        }

        protected b_ @as()
        {
            return a_.l__;
        }

        protected b_ ar()
        {
            return a_.m__;
        }

        protected b_ aq()
        {
            return a_.n;
        }

        public virtual global::Quire.Native.PtcEquationEditor.r a3()
        {
            return a_.h__;
        }

        internal global::Quire.Native.PtcEquationEditor.ax al()
        {
            return a_.i__;
        }

        public NavigatorState ag()
        {
            return a_.q;
        }

        public void c(NavigatorState navigatorState)
        {
            a_.q = navigatorState;
        }

        protected TypeoverState ab()
        {
            return a_.p;
        }

        protected void a(TypeoverState typeoverState)
        {
            a_.p = typeoverState;
        }

        internal ak aa()
        {
            return a_.g__;
        }

        public virtual ScopedNodes az()
        {
            return new ScopedNodes(new List<IList<MathNode>>());
        }

        public virtual IList<MathNode> bb()
        {
            return new MathNode[0];
        }

        [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
        public virtual bool a0()
        {
            if (f().Current != null && f().Current.NodeInfo is IdentifierNodeInfo)
            {
                return !a_.ResolvedLabelOverridesIdLabel(f().Current);
            }
            return false;
        }

        public virtual void a1()
        {
            a_.o = @as();
        }

        public virtual void h()
        {
            a_.o = ar();
        }

        public virtual void i()
        {
            a_.o = aq();
        }

        private void ac()
        {
            NavigatorState navigatorState = a_.q;
            b(a_.q);
            c(navigatorState);
            a1();
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad branch polarity of the matrix null test differs from Roslyn")]
        public bool b(Direction direction) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        [MirrorStub]
        [MirrorBlocked("Mathcad pattern-match temp layout for the identifier label test differs from Roslyn")]
        public virtual bool a(FormattedString name, IdLabels? label) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
        public virtual bool a(MathNodeDescriptor descriptor)
        {
            if (!descriptor.IsEvaluation)
            {
                throw new InvalidOperationException("Logic error: Attempting to insert an invalid evaluation.");
            }
            if (descriptor.DescriptorName == "EVALUATION")
            {
                return bd();
            }
            if (descriptor.DescriptorName == "SYMBOLIC_EVALUATION")
            {
                return be();
            }
            return false;
        }

        public virtual bool bd()
        {
            NavigatorState navigatorState = p();
            if (navigatorState.Equals(NavigatorState.Empty))
            {
                return false;
            }
            b(navigatorState);
            a_.NavigatorState = navigatorState;
            return true;
        }

        protected NavigatorState p()
        {
            MathNode lastNode = bq.c(Direction.Right, a_.EquationRoot).e();
            if (al().a(Direction.Right, lastNode, "EVALUATION").Equals(NavigatorState.Empty))
            {
                return NavigatorState.Empty;
            }
            return bq.c(Direction.Right, a_.EquationRoot).f();
        }

        public virtual bool be()
        {
            NavigatorState navigatorState = k();
            if (navigatorState.Equals(NavigatorState.Empty))
            {
                return false;
            }
            b(navigatorState);
            a_.NavigatorState = navigatorState;
            return true;
        }

        protected NavigatorState k()
        {
            MathNode root = a_.EquationRoot;
            MathNode current = f().Current;
            MathNode evaluationAncestor = current.GetNearestEvaluationAncestor();
            bool isLeftBranch = false;
            if (evaluationAncestor != null)
            {
                root = evaluationAncestor;
                if (current.GetBranchIndexInAncestor(evaluationAncestor) == 0)
                {
                    root = root[0];
                    isLeftBranch = true;
                }
            }
            root = bq.c(Direction.Right, root).e();
            NavigatorState result = al().a(Direction.Right, root, "SYMBOLIC_EVALUATION");
            if (result.Equals(NavigatorState.Empty))
            {
                return result;
            }
            MathNode definition = a_.EvaluationRoot;
            if (evaluationAncestor != null)
            {
                definition = (isLeftBranch ? evaluationAncestor[0] : evaluationAncestor.Parent);
            }
            MathNode target = ((definition[0].DescriptorName == a3().a(definition.DescriptorName, 0)) ? definition[0] : definition[1]);
            return bq.c(Direction.Right, target).f();
        }

        public virtual NavigatorState c(Direction direction)
        {
            if (g() == null)
            {
                throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
            }
            MathNode naryAncestor = g().GetNearestLinearNaryAncestor();
            if (naryAncestor == null)
            {
                return NavigatorState.Empty;
            }
            MathNode child = naryAncestor[g().PathFromAncestor(naryAncestor)[0]];
            int offset = 1;
            if ((direction == Direction.Indeterminate && aq(direction, naryAncestor)) || direction == Direction.Up)
            {
                offset = 0;
            }
            int index = child.IndexInParent + offset;
            naryAncestor.InsertChildren(index, a3().c());
            return new NavigatorState(naryAncestor.Children[index]);
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad branch layout for the nested ternary in the neighbour lookup differs from Roslyn")]
        public virtual bool bf() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        public bool a(Direction direction)
        {
            if (g() == null)
            {
                throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
            }
            MathNode naryAncestor = g().GetNearestNaryAncestor();
            if (naryAncestor == null)
            {
                return false;
            }
            if (naryAncestor.IsLinearNary)
            {
                NavigatorState navigatorState = c(direction);
                if (navigatorState.Equals(NavigatorState.Empty))
                {
                    return false;
                }
                b(navigatorState);
                a_.NavigatorState = navigatorState;
                return true;
            }
            return bf(direction, true);
        }

        public bool j()
        {
            if (g() == null)
            {
                throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
            }
            MathNode naryAncestor = g().GetNearestNaryAncestor();
            if (naryAncestor == null)
            {
                return false;
            }
            if (naryAncestor.IsLinearNary)
            {
                return bf();
            }
            return bh();
        }

        public bool d()
        {
            MathNode pasted;
            return av(out pasted);
        }

        protected virtual bool av(out MathNode pasted)
        {
            pasted = null;
            try
            {
                if (a_.IsReadonly)
                {
                    return false;
                }
                pasted = EquationModel.m();
                if (pasted == null)
                {
                    return false;
                }
                if (pasted.DescriptorName == "ScriptableControl" || (pasted.ChildCount == 2 && pasted.Children[1].DescriptorName == "ScriptableControl"))
                {
                    return false;
                }
                if (a_.AllowExpressionsOnly && pasted.IsEvaluatable)
                {
                    return false;
                }
                if (a_.ProhibitComboBox && pasted.ContainsOrIsComboBox)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        protected void b(NavigatorState navigatorState)
        {
            a_.FireExpressionValueChanged(navigatorState);
        }

        protected void c()
        {
            a_.l();
        }

        protected void b()
        {
            a_.FireNavigatorStateChanged();
        }

        public virtual bool bf(Direction direction, bool keepColumn)
        {
            if (g() == null)
            {
                throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
            }
            MathNode matrix = g().GetNearestAncestor("MATRIX");
            if (matrix == null)
            {
                return false;
            }
            MatrixNodeInfo matrixNodeInfo = (MatrixNodeInfo)matrix.NodeInfo;
            MathNode cell = matrix[g().PathFromAncestor(matrix)[0]];
            int offset = 1;
            if ((direction == Direction.Indeterminate && aq(direction, matrix)) || direction == Direction.Up)
            {
                offset = 0;
            }
            int rows = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Rows;
            int columns = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns;
            int newRow = MatrixHelper.RowOf(cell.IndexInParent, columns) + offset;
            int column = (keepColumn ? MatrixHelper.ColumnOf(cell.IndexInParent, columns) : 0);
            MathNode[] children = MatrixHelper.AddRow(newRow, rows, columns, matrix.Children.ToArray(), a3().c);
            MathNode newMatrix = a3().a(rows + 1, columns, children);
            if (matrixNodeInfo.IsResized)
            {
                MatrixNodeInfo newInfo = (MatrixNodeInfo)newMatrix.NodeInfo;
                newInfo.ViewportSize = matrixNodeInfo.ViewportSize;
                newInfo.ViewportOffset = new TableCoordinate((newRow >= matrixNodeInfo.ViewportOffset.Row + matrixNodeInfo.ViewportSize.Rows) ? (matrixNodeInfo.ViewportOffset.Row + 1) : matrixNodeInfo.ViewportOffset.Row, matrixNodeInfo.ViewportOffset.Column);
            }
            matrix.Parent[matrix.IndexInParent] = newMatrix;
            NavigatorState navigatorState = new NavigatorState(newMatrix[MatrixHelper.IndexOf(newRow, column, ((MatrixNodeInfo)newMatrix.NodeInfo).FullSize.Columns)]);
            b(navigatorState);
            a_.NavigatorState = navigatorState;
            a_.HookupMatrixFormatChanged(newMatrix);
            return true;
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad branch layout of the matrix-versus-scriptable-control ternary differs from Roslyn")]
        public virtual bool bg(Direction direction) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        public virtual bool bh()
        {
            if (g() == null)
            {
                throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
            }
            MathNode matrix = g().GetNearestAncestor("MATRIX");
            if (matrix == null)
            {
                return false;
            }
            MathNode cell = matrix[g().PathFromAncestor(matrix)[0]];
            int row = MatrixHelper.RowOf(cell.IndexInParent, ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns);
            int column = MatrixHelper.ColumnOf(cell.IndexInParent, ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns);
            NavigatorState navigatorState = b(matrix, column, row);
            b(navigatorState);
            c(navigatorState);
            a1();
            av().t();
            return true;
        }

        public virtual bool bi()
        {
            if (g() == null)
            {
                throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
            }
            MathNode matrix = g().GetNearestAncestor("MATRIX") ?? g().GetNearestAncestor("ScriptableControl");
            if (matrix == null)
            {
                return false;
            }
            MathNode cell = matrix[g().PathFromAncestor(matrix)[0]];
            int column = MatrixHelper.ColumnOf(cell.IndexInParent, ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns);
            int row = MatrixHelper.RowOf(cell.IndexInParent, ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns);
            NavigatorState navigatorState = a(matrix, row, column);
            b(navigatorState);
            c(navigatorState);
            a1();
            av().t();
            return true;
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad branch layout of the matrix-versus-scriptable-control ternary differs from Roslyn")]
        public virtual bool a4() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        public virtual bool bj()
        {
            if (g() == null)
            {
                throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
            }
            MathNode matrix = g().GetNearestAncestor("MATRIX");
            if (matrix == null)
            {
                return false;
            }
            int cellIndex = g().PathFromAncestor(matrix)[0];
            a(matrix, new int[1] { cellIndex });
            NavigatorState navigatorState = new NavigatorState(matrix[cellIndex]);
            b(navigatorState);
            c(navigatorState);
            a1();
            av().t();
            return true;
        }

        protected NavigatorState b(MathNode matrix, int column, params int[] rowIndexes)
        {
            MatrixNodeInfo matrixNodeInfo = (MatrixNodeInfo)matrix.NodeInfo;
            int rows = matrixNodeInfo.FullSize.Rows;
            int columns = matrixNodeInfo.FullSize.Columns;
            if (column >= columns)
            {
                throw new InvalidOperationException("Logic Error: requested active cell column after deleting rows is greater than the number of columns");
            }
            int deleted = rowIndexes.Length;
            int remainingRows = rows - deleted;
            MathNode[] kept = new MathNode[remainingRows * columns];
            int keptCount = 0;
            ArrayList deletedRows = new ArrayList(rowIndexes);
            for (int row = 0; row < rows; row++)
            {
                if (!deletedRows.Contains(row))
                {
                    int firstCell = MatrixHelper.IndexOf(row, 0, columns);
                    for (int offset = 0; offset < columns; offset++)
                    {
                        kept[keptCount++] = matrix[firstCell + offset];
                    }
                }
            }
            int newColumns = columns;
            if (remainingRows == 0)
            {
                remainingRows = 1;
                newColumns = 1;
                column = 0;
            }
            MathNode newMatrix = a3().a(remainingRows, newColumns, kept);
            if (matrixNodeInfo.IsResized)
            {
                MatrixNodeInfo newInfo = (MatrixNodeInfo)newMatrix.NodeInfo;
                int viewportRows = matrixNodeInfo.ViewportSize.Rows - deleted;
                if (viewportRows < 1)
                {
                    viewportRows = 1;
                }
                int offsetRow = matrixNodeInfo.ViewportOffset.Row;
                if (viewportRows + offsetRow > remainingRows)
                {
                    offsetRow = remainingRows - viewportRows;
                }
                int viewportColumns = matrixNodeInfo.ViewportSize.Columns;
                if (viewportColumns > newColumns)
                {
                    viewportColumns = newColumns;
                }
                int offsetColumn = matrixNodeInfo.ViewportOffset.Column;
                if (viewportColumns + offsetColumn > newColumns)
                {
                    offsetColumn = newColumns - viewportColumns;
                }
                newInfo.ViewportSize = new TableSize(viewportRows, viewportColumns);
                newInfo.ViewportOffset = new TableCoordinate(offsetRow, offsetColumn);
            }
            MathNode.Utilities.ReplaceNode(matrix, newMatrix);
            int newRowCount = ((MatrixNodeInfo)newMatrix.NodeInfo).FullSize.Rows;
            int newColumnCount = ((MatrixNodeInfo)newMatrix.NodeInfo).FullSize.Columns;
            int activeRow = rowIndexes[0];
            if (activeRow >= newRowCount)
            {
                activeRow = newRowCount - 1;
            }
            int index = MatrixHelper.IndexOf(activeRow, column, newColumnCount);
            NavigatorState result = bq.c(Direction.Left, newMatrix[index]).f();
            a_.HookupMatrixFormatChanged(newMatrix);
            return result;
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad branch layout of the matrix-versus-scriptable-control ternary differs from Roslyn")]
        protected NavigatorState a(MathNode matrix, int row, params int[] columnIndexes) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        [MirrorStub]
        [MirrorBlocked("Mathcad reads the private PreserveExistingScalingWhenFormattingResults auto-property through a renamed accessor method")]
        public virtual void ad() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        protected void a(MathNode matrix, params int[] cellIndexes)
        {
            foreach (int index in cellIndexes)
            {
                MathNode placeholder = a3().c();
                MathNode.Utilities.ReplaceNode(matrix[index], placeholder);
            }
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad pattern-match temp and branch layout for the identifier label test differ from Roslyn")]
        public virtual bool @as(IdLabels label) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        public virtual bool at()
        {
            if (f().Current.NodeInfo is IdentifierNodeInfo { HasNoLabel: false } identifierNodeInfo)
            {
                identifierNodeInfo.IdLabel = IdLabels.None;
                return true;
            }
            return false;
        }

        protected void a()
        {
            a_.k();
        }

        [System.Runtime.CompilerServices.SkipLocalsInit] // Mathcad emits this method with .initlocals off
        protected void a(NavigatorState navigatorState)
        {
            if (!a_.IsReplacingPreviouseOperator && a_.CurrentOperatorMayBeReplaced)
            {
                if (a_.ReplaceDirectionForMultiKeyOp == Direction.Indeterminate)
                {
                    a_.FireNodeMayBeReplaced(navigatorState);
                }
                else
                {
                    a_.FireNodeMayBeReplaced(new bq(navigatorState).b(a_.ReplaceDirectionForMultiKeyOp));
                }
            }
        }
    }
}