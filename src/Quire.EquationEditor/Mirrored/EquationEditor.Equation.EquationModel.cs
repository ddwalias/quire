#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.Mirror;
using Quire.Services;
using Quire.Wpf;
using System.Windows;
using System.Windows.Input;
using Quire.EquationEditor.Tree.Transform;
using Quire.Native.PtcEquationEditor;
using Quire.Undo;

namespace Quire.EquationEditor.Equation;

public partial class EquationModel
{
    [MirrorName("a")]
    private static readonly IResultConverter a__;

    [MirrorName("b")]
    private readonly SExpressionToMathNodeTransform b__ = SExpressionToMathNodeTransform.Default;

    [MirrorName("c")]
    private readonly XmlNodeToMathNodeTransform c__ = XmlNodeToMathNodeTransform.Default;

    [MirrorName("d")]
    private readonly MathNodeToXmlTransform d__ = MathNodeToXmlTransform.Default;

    [MirrorName("e")]
    private const int e__ = 3;

    [MirrorName("f")]
    private const int f__ = 1;

    [MirrorName("g")]
    internal readonly ak g__;

    [MirrorName("h")]
    private readonly r h__;

    [MirrorName("i")]
    private readonly ax i__;

    [MirrorName("j")]
    private readonly IResultConverter j__;

    [MirrorName("k")]
    private readonly IResultTreeFormatter k__;

    [MirrorName("l")]
    internal b_ l__;

    [MirrorName("m")]
    private b_ m__;

    internal b_ n;

    [MirrorName("r")]
    private IEquationEditorSettings r__;

    [MirrorName("s")]
    private readonly RootMathNode s__ = new RootMathNode();

    [MirrorName("t")]
    private ScriptingError t__;

    [MirrorName("u")]
    private t u__;

    [MirrorName("v")]
    private MathNode v__;

    [MirrorName("w")]
    private bool w__;

    [MirrorName("x")]
    private MathNode x__;

    [MirrorName("y")]
    private int y__ = int.MaxValue;

    [MirrorName("z")]
    private EngineError z__;

    [MirrorName("aa")]
    private List<string> aa__ = new List<string>();

    [MirrorName("ab")]
    private MathNode ab__;

    [MirrorName("ac")]
    private bool ac__;

    [MirrorName("ad")]
    private bool ad__;

    private Dictionary<string, string> ae = new Dictionary<string, string>
    {
        { "Adaptive integral", "autoSelect-adaptive" },
        { "Infinite integral", "autoSelect-infiniteLimit" },
        { "Linear solver", "autoSelect-linear" },
        { "LevMar solver", "autoSelect-nonlinearLevenbergMarquardt" },
        { "Conjugate gradient solver", "autoSelect-nonlinearConjugateGradient" },
        { "Inter point solver", "autoSelect-nonlinearInteriorPoint" },
        { "Active set solver", "autoSelect-nonlinearActiveSet" }
    };

    private volatile CalculatingStatus aw = CalculatingStatus.Idle;

    private IDataExchangeModel a3;

    private bool a6;

    private bool a9;

    private bool ba = true;

    private bool bb;

    private List<(RedefinitionWarning, MathNode)> bd;

    private Visibility bf;

    private bool bg;

    [MirrorVerified("Release IL")]
    public event Action<bool> EquationChanged;

    [MirrorVerified("Release IL")]
    public event Action ExpressionValueChanged;

    [MirrorVerified("Release IL")]
    public event Action<bool> AlgorithmChanged;

    [MirrorVerified("Release IL")]
    public event Action EvaluationErrorOccurred;

    [MirrorVerified("Release IL")]
    public event Action WarningsOccurred;

    [MirrorVerified("Release IL")]
    public event Action InCustomInitializationChanged;

    [MirrorVerified("Release IL")]
    public event Action ContentChanged;

    [MirrorVerified("Release IL")]
    public event Action<PropertyChangedEventArgs<EngineError>> CalculationErrorChanged;

    [MirrorVerified("Release IL")]
    public event Action<ScopeStateChangeEventArgs> ScopeChanged;

    [MirrorVerified("Release IL")]
    public event Action<NavigatorStateChangeEventArgs> NavigatorStateChanged;

    [MirrorVerified("Release IL")]
    public event Action<TypeoverChangeEventArgs> TypeoverChanged;

    [MirrorVerified("Release IL")]
    public event Action<IResultNode> NumericResultChanged;

    [MirrorVerified("Release IL")]
    public event Action<NavigatorState> NodeMayBeReplaced;

    [MirrorVerified("Release IL")]
    public event Action<Direction> RequestRemoveEquation;

    [MirrorVerified("Release IL")]
    public event Action<IEquationModel> RequestEvaluation;

    [MirrorVerified("Release IL")]
    public event Action<IEquationModel> RequestFocus;

    [MirrorVerified("Release IL")]
    public event EventHandler<RequestRestoreInsertionPointEventArgs> RequestRestoreInsertionPoint;

    [MirrorVerified("Release IL")]
    public event Action<bool> RestrictedReadonlyChanged;

    [MirrorVerified("Release IL")]
    public event Action<Visibility> VisibleLhsOfDefinitionChanged;

    [MirrorVerified("Release IL")]
    public CalculatingStatus CalculatingStatus { get => aw; set => aw = value; }

    [MirrorVerified("Release IL")]
    public IEquationEditorSettings Settings { get => r__; set => r__ = value; }

    [MirrorVerified("Release IL")]
    public RootMathNode Root => s__;

    [MirrorVerified("Release IL")]
    public ScriptingError ScriptingError { get => t__; set => t__ = value; }

    [MirrorVerified("Release IL")]
    public bool IsScriptError => ScriptingError != null;

    [MirrorVerified("Release IL")]
    public bool IsEvaluatable => EquationRoot.IsEvaluatable;

    [MirrorVerified("Release IL")]
    public string EquationSExpression => Root.SExpression;

    [MirrorVerified("Release IL")]
    public string SerializedContent => Root.SExpression;

    [MirrorVerified("Release IL")]
    public bool HasVisualHistoryItems => aa__.Count > 1;

    [MirrorVerified("Release IL")]
    public bool IsEmpty => EquationRoot.IsPlaceholder;

    [MirrorVerified("Release IL")]
    public bool IsRestrictedReadOnly
    {
        get => a6;
        set
        {
            if (value == a6)
            {
                return;
            }

            a6 = value;
            if (RestrictedReadonlyChanged != null)
            {
                RestrictedReadonlyChanged(IsRestrictedReadOnly);
            }
        }
    }

    [MirrorVerified("Release IL")]
    public bool InCustomInitialization
    {
        get => bb;
        set
        {
            if (value != bb)
            {
                bb = value;
                if (InCustomInitializationChanged != null)
                {
                    InCustomInitializationChanged();
                }
            }
        }
    }

    [MirrorVerified("Release IL")]
    public MathNode ResultScalingFactor { get => v__; set => v__ = value; }

    [MirrorVerified("Release IL")]
    public bool ResultScalingModified { get => w__; set => w__ = value; }

    [MirrorVerified("Release IL")]
    public string ResultScalingSExpression
    {
        get
        {
            if (v__ == null)
            {
                return string.Empty;
            }

            return v__.SExpression;
        }

        set => v__ = b__.Transform(value);
    }

    [MirrorVerified("Release IL")]
    public bool AllowExpressionsOnly
    {
        get => ad__;
        set
        {
            if (IsEvaluatable)
            {
                return;
            }

            ad__ = value;
        }
    }

    [MirrorVerified("Release IL")]
    public void CanPerformIdLabelOperations(ref bool canPerformIdLabelOperations) => canPerformIdLabelOperations = z();

    [MirrorVerified("Release IL")]
    public void CanPerformColumnOperations(ref bool canPerformColumnOperation) => canPerformColumnOperation = u();

    [MirrorVerified("Release IL")]
    public void CanPerformLinearNaryOperations(ref bool canPerformLinearNaryOperations) => canPerformLinearNaryOperations = s();

    [MirrorVerified("Release IL")]
    public void CanPerformRowOperations(ref bool canPerformRowOperations) => canPerformRowOperations = r();

    [MirrorVerified("Release IL")]
    public void CanCopy(ref bool canCopy) => canCopy = CanCopy();

    [MirrorVerified("Release IL")]
    public void CanCut(ref bool canCut) => canCut = CanCut();

    [MirrorVerified("Release IL")]
    public void CanPaste(ref bool canPaste) => canPaste = CanPaste();

    [MirrorVerified("Release IL")]
    public void ClearError()
    {
        ErrorNode = null;
        CalculationError = null;
    }

    [MirrorVerified("Release IL")]
    public bool SetIsReplacingPreviouseOperator(bool isReplacingPreviouseOperator)
    {
        // Mathcad combines the two bools with a non-short-circuit `and`, so this is `&`, not `&&`.
        if (PrevStepForMultiKeyOpFailed & isReplacingPreviouseOperator)
        {
            return false;
        }

        IsReplacingPreviouseOperator = isReplacingPreviouseOperator;
        return true;
    }

    [MirrorVerified("Release IL")]
    public string GetDefinitionSExpression(string idSExpr)
    {
        MathNode definition = d(idSExpr).LastOrDefault();
        if (definition != null)
        {
            return definition.SExpression;
        }

        return null;
    }

    [MirrorVerified("Release IL")]
    public void EnterNode(Direction direction, MathNode nodeToEnter) => NavigatorState = bq.c(direction, nodeToEnter).f();

    [MirrorVerified("Release IL")]
    public virtual void HandleScriptingEngineError(string error)
    {
        if (error == null)
        {
            t__ = null;
        }
        else
        {
            t__ = new ScriptingError(error);
        }

        EvaluationErrorOccurred?.Invoke();
    }

    [MirrorVerified("Release IL")]
    public NavigatorState GetNavigatorStateFromScoperCaretSide() => g__.a();

    [MirrorVerified("Release IL")]
    public void FireAlgorithmChanged()
    {
        IsExpressionValueModified = true;
        AlgorithmChanged(true);
        FireNavigatorStateChanged();
    }

    [MirrorVerified("Release IL")]
    public bool CanInsertKeyword()
    {
        if (Mode != 0)
        {
            return false;
        }

        if (AllowExpressionsOnly)
        {
            return false;
        }

        return true;
    }

    [MirrorVerified("Release IL")]
    public void FireRequestFocus()
    {
        if (RequestFocus != null)
        {
            RequestFocus(this);
        }
    }

    [MirrorVerified("Release IL")]
    public void FireExpressionValueChanged(NavigatorState navigatorState, bool shouldRegenerate = true)
    {
        IsExpressionValueModified = true;
        ExpressionValueChanged?.Invoke();
        FireEquationChanged(shouldRegenerate);
        a(navigatorState);
    }

    [MirrorVerified("Release IL")]
    public void FireEquationChanged(bool shouldRegenerate = true)
    {
        IsModified = true;
        EquationChanged?.Invoke(shouldRegenerate);
        FireContentChanged();
    }

    [MirrorVerified("Release IL")]
    public void FireContentChanged()
    {
        if (ContentChanged != null)
        {
            ContentChanged();
        }
    }

    [MirrorVerified("Release IL")]
    public void FireNavigatorStateChanged()
    {
        if (NavigatorStateChanged != null)
        {
            NavigatorStateChanged(new NavigatorStateChangeEventArgs(NavigatorState));
        }
    }

    [MirrorVerified("Release IL")]
    public void FireNodeMayBeReplaced(NavigatorState navigatorState)
    {
        if (NodeMayBeReplaced != null)
        {
            NodeMayBeReplaced(navigatorState);
        }
    }

    [MirrorVerified("Release IL")]
    public void HookupDescendantsMatrixFormatChanged() => HookupDescendantsMatrixFormatChanged(EquationRoot);

    [MirrorVerified("Release IL")]
    public void MoveToRegionExtreme(Direction direction)
    {
        switch (direction)
        {
            case Direction.Left:
                MoveToRegionStart();
                break;
            case Direction.Right:
                MoveToRegionEnd();
                break;
        }
    }

    [MirrorVerified("Release IL")]
    public bool SetEquationSExpressionWithAutoLabeling(string sExpression) => sExpression == Root.SExpression || a(sExpression, true);

    [MirrorVerified("Release IL")]
    public void SwitchLineBreakOperator()
    {
        MathNode node = v();
        if (node != null)
        {
            InsertOperator(node.SplitOposite);
        }
    }

    [MirrorVerified("Release IL")]
    public void CanNavigateToOppositeOfScope(ref bool canNavigateToOppositeOfScope)
    {
        if (Mode == EquationEditModeEnum.Scope)
        {
            canNavigateToOppositeOfScope = true;
        }
        else
        {
            canNavigateToOppositeOfScope = false;
        }
    }

    [MirrorVerified("Release IL")]
    public void InsertValue(string valueToInsert)
    {
        FormattedString formatted;
        if (Mode == EquationEditModeEnum.Normal && NavigatorState.CaretInsertionType == CaretInsertionTypes.Subscript)
        {
            formatted = FormattedString.CreateEditable();
            formatted.Insert(0, valueToInsert, 1);
        }
        else
        {
            formatted = FormattedString.CreateEditable(valueToInsert);
        }

        a(formatted);
    }

    [MirrorVerified("Release IL")]
    public void EditNode(MathNode node, int position)
    {
        if (node == null)
        {
            throw new ArgumentNullException("node");
        }

        NavigatorState state = new NavigatorState(node, position);
        NavigatorState = state;
    }

    [MirrorVerified("Release IL")]
    public void OnTraverseForward(ref bool handled) => handled = a(Direction.Right);

    [MirrorVerified("Release IL")]
    public void OnTraverseBackward(ref bool handled) => handled = a(Direction.Left);

    [MirrorVerified("Release IL")]
    public MathNode EquationRoot
    {
        get => s__[0];
        set
        {
            h_ closure = new h_();
            closure.a_ = this;
            closure.b = value;
            if (closure.b == null)
            {
                throw new ArgumentNullException("value");
            }

            if (closure.b == s__.Children[0])
            {
                return;
            }

            if (CommandScope.CanUndoTreeOperations)
            {
                i_ command = new i_();
                command.b = closure;
                command.a_ = s__[0];
                CommandBuffer.Execute("Set Root Node", new DelegateFunction0<bool>(command.b.a), new Delegate0(command.a));
            }
            else
            {
                s__[0] = closure.b;
            }

            NavigatorState state = bq.c(Direction.Left, EquationRoot).f();
            FireExpressionValueChanged(state, true);
            q = state;
            HookupDescendantsMatrixFormatChanged();
            if (s__[0].Descriptor is MathNodeDescriptorPiggyback && RequestEvaluation != null)
            {
                RequestEvaluation(this);
            }
        }
    }

    [MirrorVerified("Release IL")]
    public EngineError CalculationError
    {
        get => z__;
        set
        {
            if (z__ == value)
            {
                return;
            }

            EngineError previous = z__;
            z__ = value;
            if (CalculationErrorChanged != null)
            {
                PropertyChangedEventArgs<EngineError> args = new PropertyChangedEventArgs<EngineError>("CalculationError", previous, value);
                CalculationErrorChanged(args);
            }
        }
    }

    private bool a8;

    [MirrorVerified("Release IL")]
    public bool ProhibitComboBox
    {
        get => a8;
        set
        {
            if (value)
            {
                if (DebugTools.DevAssert(!EquationRoot.ContainsOrIsComboBox, null).Failed)
                {
                    return;
                }
            }

            a8 = value;
        }
    }

    [MirrorVerified("Release IL")]
    public NumberFormat ResultNumberFormat
    {
        get => k__.DisplayNumberFormat.Clone();
        set
        {
            var closure = new ab_ { a_ = this, b_ = value.Clone() };
            var redo = new DelegateFunction0<bool>(closure.b);
            closure.c = ResultNumberFormat;
            var undo = new Delegate0(closure.a);
            CommandBuffer.Execute("ResultNumberFormat_Set", redo, undo);
        }
    }

    [MirrorVerified("Release IL")]
    public MatrixFormat ResultMatrixFormat
    {
        get => k__.ResultMatrixFormat.Clone();
        set
        {
            var closure = new ac_ { a_ = this, b_ = value.Clone() };
            var redo = new DelegateFunction0<bool>(closure.b);
            closure.c = ResultMatrixFormat;
            var undo = new Delegate0(closure.a);
            CommandBuffer.Execute("ResultMatrixFormat_Set", redo, undo);
        }
    }

    [MirrorVerified("Release IL")]
    public bool SetEquationSExpression(string sExpr, bool isUserOperation = true)
    {
        if (isUserOperation)
        {
            DebugTools.DevAssert(!IsRestrictedReadOnly, null);
        }

        if (sExpr == Root.SExpression)
        {
            return true;
        }

        return a(sExpr, false);
    }

    [MirrorVerified("Release IL")]
    [SkipLocalsInit] // Mathcad has .initlocals False
    public void ScopeResult()
    {
        if (DebugTools.DevAssert(EvaluationRoot != null && EvaluationRoot.DescriptorName == "EVALUATION", null).Passed)
        {
            ScopeNode(EvaluationRoot[1]);
        }
    }

    [MirrorVerified("Release IL")]
    public void Copy()
    {
        if (CanCopy())
        {
            o.a6();
        }
    }

    public void Cut()
    {
        new e_(this, o.a7, "Cut").a();
    }

    public bool Paste()
    {
        try
        {
            Mouse.OverrideCursor = Cursors.Wait;
            return new e_(this, o.aw, "Paste").a();
        }
        finally
        {
            Mouse.OverrideCursor = null;
        }
    }

    public void CloseParen()
    {
        new e_(this, o.n, "CloseParen").a();
    }

    public void ToggleGreek()
    {
        new e_(this, o.l, "Greek").a();
    }

    public void ConvertToOperator()
    {
        new e_(this, o.o, "Convert to operator").a();
    }

    [MirrorVerified("Release IL")]
    public void ScopeIdentifier(string idSexpr)
    {
        j_ closure = new j_();
        closure.a_ = idSexpr;
        MathNode nodeToScope = null;
        a(out MathNode node, out MathNode _);
        switch (node.DescriptorName)
        {
            case "FUNCTION_DEFINITION":
            case "IDENTIFIER":
                if (node.SExpression == closure.a_)
                {
                    nodeToScope = node;
                }

                break;
            case "MATRIX":
                nodeToScope = node.Children.LastOrDefault(closure.a);
                break;
            default:
                DebugTools.FailAssertion(node.DescriptorName, Array.Empty<object>());
                break;
        }

        ScopeNode(nodeToScope);
    }

    public void InsertString(string str)
    {
        new e_(this, () => o.z(str), "insert string").a();
    }

    public void InsertInputControl(InputControlTypes inputControlType)
    {
        new e_(this, () => o.y(inputControlType), "insert input control").a();
    }

    public void Delete(Direction deleteDirection)
    {
        if (IsEmpty)
        {
            if (RequestRemoveEquation != null)
            {
                RequestRemoveEquation(deleteDirection);
            }
            return;
        }
        new e_(this, () => o.j(deleteDirection), "Delete").a();
    }

    public void InsertOperator(string mathNodeName)
    {
        if (!DefaultDescriptorTable.Default.ContainsKey(mathNodeName))
        {
            KeyValuePair<string, MathNodeDescriptor> descriptor = DefaultDescriptorTable.Default.FirstOrDefault((KeyValuePair<string, MathNodeDescriptor> entry) => entry.Value.OperatorSExpName == mathNodeName);
            if (descriptor.Key != null)
            {
                mathNodeName = descriptor.Key;
            }
        }
        if (!e(mathNodeName))
        {
            return;
        }
        if (AllowExpressionsOnly && (mathNodeName == "DEFINITION" || mathNodeName == "GLOBAL_DEFINITION"))
        {
            if (CurrentOperatorMayBeReplaced)
            {
                PrevStepForMultiKeyOpFailed = true;
            }
            return;
        }
        if (mathNodeName == "STEPRANGE" && a(ref mathNodeName))
        {
            return;
        }
        if (mathNodeName == "SYMBOLIC_EVALUATION")
        {
            InsertSymbolicEvaluation();
            return;
        }
        new e_(this, () => o.u(mathNodeName), "insert operator").a();
    }

    partial class j_
    {
        [MirrorVerified("Release IL")]
        internal bool a(MathNode mathNode) => mathNode.SExpression == a_;
    }

    partial class n_
    {
        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.j(b);
    }

    partial class p_
    {
        [MirrorVerified("Release IL")]
        internal bool a(KeyValuePair<string, MathNodeDescriptor> pair) => pair.Value.OperatorSExpName == a_;

        [MirrorVerified("Release IL")]
        internal bool a() => b.o.u(a_);
    }

    partial class q_
    {
        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.z(b);
    }

    partial class r_
    {
        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.y(b);
    }

    private static partial class a_
    {
        internal static bool a(out MathNode definitionNode, out MathNode valueNode, MathNode node)
        {
            valueNode = null;
            definitionNode = null;
            if (node.DescriptorName == "DEFINITION" || node.DescriptorName == "GLOBAL_DEFINITION")
            {
                definitionNode = node[0];
                MathNode rightSide = node[1];
                valueNode = rightSide.DescriptorName == "EVALUATION" ? rightSide[0] : rightSide;
            }

            if (definitionNode != null)
            {
                return valueNode != null;
            }

            return false;
        }

        [SkipLocalsInit]
        internal static bool a(MathNode first, MathNode second)
        {
            if (first.DescriptorName == "MATRIX"
                && second.DescriptorName == "MATRIX"
                && ((MatrixNodeInfo)first.NodeInfo).FullSize == ((MatrixNodeInfo)second.NodeInfo).FullSize)
            {
                return a(first);
            }

            return false;
        }

        internal static List<MathNode> a((string Id, IdLabels? Label) identifier, MathNode node)
        {
            c closure = new c();
            closure.a_ = identifier;
            MathNode definitionNode;
            IEnumerable<MathNode> matches;
            MathNode valueNode;
            if (!a(out definitionNode, out valueNode, node))
            {
                if (node.Parent.DescriptorName == "SPEC_TABLE_HEADER")
                {
                    definitionNode = node;
                }
                else
                {
                    definitionNode = null;
                }
            }

            matches = b(definitionNode)?.Where(closure.a);
            try
            {
                return (matches != null ? matches.ToList() : null) ?? new List<MathNode>();
            }
            catch (NullReferenceException)
            {
                return new List<MathNode>();
            }
        }

        private static IEnumerable<MathNode> b(MathNode node)
        {
            if (node == null)
            {
                return null;
            }

            IEnumerable<MathNode> result = null;
            switch (node.DescriptorName)
            {
                case "IDENTIFIER":
                    result = new List<MathNode> { node };
                    break;
                case "MATRIX":
                    result = node.Children.SelectMany(
                        a__.a ?? (a__.a = new Func<MathNode, IEnumerable<MathNode>>(b)));
                    break;
                case "FUNCTION_DEFINITION":
                case "MATRIX_INDEX":
                case "MATRIX_ROW":
                case "MATRIX_COLUMN":
                    if (node[0].DescriptorName == "IDENTIFIER")
                    {
                        result = new List<MathNode> { node[0] };
                    }

                    break;
            }

            return result;
        }

        [MirrorStub]
        [MirrorBlocked("Explicit closure field access differs: Quire stfld a+e::a, Mathcad ldfld a+d::a; first difference at normalized IL instruction 19.")]
        internal static List<MathNode> a(string expression, MathNode node) =>
            throw global::Quire.Mirror.MirrorStub.NotImplemented();

        private static bool a(MathNode node)
        {
            return node.Children.All(b_.b ?? (b_.b = new Func<MathNode, bool>(b_.a_.a)));
        }

        [MirrorStub]
        [MirrorBlocked("Local slot differs: Quire stloc.s 4, Mathcad stloc.1 at normalized IL instruction 8.")]
        internal static IList<string> a(MathNode node, bool includeFunctionDefinition) =>
            throw global::Quire.Mirror.MirrorStub.NotImplemented();

        private sealed partial class b_
        {
            static b_() => a_ = new b_();

            internal bool a(MathNode node) => node.DescriptorName == "IDENTIFIER";
        }

        private sealed partial class c
        {
            internal bool a(MathNode node)
            {
                IdLabels? label = MathNode.Utilities.DisplayIdLabelOfNode(node);
                if (node.NodeInfoValueAsString == a_.Item1)
                {
                    if (!label.IsNullOrNone())
                    {
                        return a_.Item2 == label;
                    }

                    return true;
                }

                return false;
            }
        }

        private sealed partial class d
        {
            internal bool a(MathNode node) => node.SExpression == a_;
        }

        private sealed partial class e
        {
            internal MathNode a(MathNode node) => a_[node.IndexInParent];
        }
    }

    internal partial class c_
    {
        public c_(EquationModel model)
        {
            using (new CommandScope(new CompoundCommand()))
            {
                g = model.g__.d();
                if (model.u__ != null)
                {
                    a__ = model.u__.bp();
                }

                if (model.v__ != null)
                {
                    b = model.v__.Clone();
                }

                d = new global::Quire.Native.PtcEquationEditor.s(model.x__);
                if (model.Warnings.IsNotEmpty())
                {
                    e = new Dictionary<RedefinitionWarning, global::Quire.Native.PtcEquationEditor.s>();
                    model.Warnings.Each(a);
                }

                h = new List<string>(model.aa__);
                k = new br(model.q);
                l = new global::Quire.EquationEditor.Tree.Scoping.DetachedTypeoverState(model.p);
                j = model.o;
                i = model.EquationRoot.Clone();
                m = model.ResultNumberFormat;
            }
        }

        private void a((RedefinitionWarning parsedWarning, MathNode warningNode) item)
        {
            e.Add(item.parsedWarning, new global::Quire.Native.PtcEquationEditor.s(item.warningNode));
        }

        public void a(EquationModel model) => a(model, global::Quire.Native.PtcEquationEditor.s.a_);

        public void a(EquationModel model, global::Quire.Native.PtcEquationEditor.s insertionPoint)
        {
            a_ closure = new a_();
            closure.a__ = this;
            closure.b = model;
            using (new CommandScope(new CompoundCommand()))
            {
                MathNode root = i.Clone();
                root.CopyAlgorithm(closure.b.EquationRoot);
                bool isDefinition = root.DescriptorName == "DEFINITION" || root.DescriptorName == "GLOBAL_DEFINITION";
                bool hasEvaluation = closure.b.EvaluationRoot != null && closure.b.EvaluationRoot.DescriptorName == "EVALUATION";
                bool restoresEvaluation = root.DescriptorName == "EVALUATION"
                    || isDefinition && root[1].DescriptorName == "EVALUATION";
                if (!hasEvaluation & restoresEvaluation)
                {
                    closure.b.u__ = new global::Quire.Native.PtcEquationEditor.u();
                }

                if (closure.b.EvaluationRoot == null)
                {
                    MathNode symbolicEvaluation = null;
                    if (root.DescriptorName == "SYMBOLIC_EVALUATION")
                    {
                        symbolicEvaluation = root;
                    }
                    else if (isDefinition && root[1].DescriptorName == "SYMBOLIC_EVALUATION")
                    {
                        symbolicEvaluation = root[1];
                    }

                    if (symbolicEvaluation != null)
                    {
                        symbolicEvaluation[2] = global::Quire.Native.PtcEquationEditor.r.a_.a(
                            "RESULT",
                            Array.Empty<MathNode>());
                    }
                }

                closure.b.EquationRoot = root;
                if (e?.Count == closure.b.Warnings?.Count)
                {
                    try
                    {
                        closure.b.Warnings?.Each(closure.a);
                    }
                    catch (KeyNotFoundException)
                    {
                        closure.b.a((List<(RedefinitionWarning, MathNode)>)null);
                    }
                }
                else
                {
                    closure.b.a((List<(RedefinitionWarning, MathNode)>)null);
                }

                closure.b.x__ = d.b(closure.b.Root);
                closure.b.aa__.Clear();
                closure.b.aa__.AddRange(h);
                closure.b.a(true);
                closure.b.ResultNumberFormat = m;
                closure.b.a(false);
                closure.b.g__.a(g);
                closure.b.q = k.a();
                if (!insertionPoint.Equals(global::Quire.Native.PtcEquationEditor.s.a_))
                {
                    MathNode insertionNode = insertionPoint.b(closure.b.Root);
                    if (DebugTools.AssertNotNull(insertionNode, null).Passed)
                    {
                        closure.b.q = closure.b.q.ChangeCurrent(insertionNode);
                    }
                }

                closure.b.p = l.GetClosestTypeoverState();
                closure.b.o = j;
                closure.b.o.t();
                closure.b.a(closure.b.CurrentModeNavigatorState);

                global::Quire.Controls.Core.IFrameworkElementFacade service =
                    AppServiceRegistry.GetService<global::Quire.Controls.Core.IFrameworkElementFacade>();
                if (service != null)
                {
                    service.ExecuteInBackground(closure.b.FireRequestFocus, asynch: true);
                }
                else
                {
                    closure.b.FireRequestFocus();
                }
            }
        }

        [SkipLocalsInit]
        private static void a(MathNode evaluationNode, EquationModel model)
        {
            if (model.EquationRoot.DescriptorName != "EVALUATION")
            {
                model.ab__ = global::Quire.Native.PtcEquationEditor.r.a_.a("RESULT", Array.Empty<MathNode>());
            }

            if (evaluationNode.DescriptorName == "EVALUATION")
            {
                if (model.CalculationError == null || model.CalculationError.ErrorCode != string.Empty)
                {
                    model.ab__ = model.EquationRoot[1][0];
                }

                if (model.ab__ != null)
                {
                    evaluationNode[1][0] = model.ab__;
                }
            }
            else
            {
                model.ab__ = global::Quire.Native.PtcEquationEditor.r.a_.a("RESULT", Array.Empty<MathNode>());
            }
        }

        private sealed partial class a_
        {
            internal void a((RedefinitionWarning parsedWarning, MathNode warningNode) item)
            {
                item.warningNode = a__.e[item.parsedWarning].b(b.Root);
            }
        }
    }

    internal void a(List<(RedefinitionWarning, MathNode)> warnings)
    {
        bd = warnings;
        WarningsOccurred?.Invoke();
    }

    private void a(bool preserveExistingScaling) => bg = preserveExistingScaling;

    private partial class e_
    {
        [MirrorStub]
        [MirrorBlocked("IL stores f before the base constructor call; C# field initializers and assignments run after the base call")]
        public e_(global::Quire.EquationEditor.Equation.EquationModel model, global::Quire.DelegateFunction0<bool> doMethod, string name) { }

        [MirrorVerified("Release IL")]
        public e_(global::Quire.EquationEditor.Equation.EquationModel model, global::Quire.DelegateFunction0<bool> doMethod, string name, MathNode node)
            : this(model, doMethod, name)
        {
            f = DebugTools.DevAssert(node.RootNode == model.Root, null).Passed ? new global::Quire.Native.PtcEquationEditor.s(node) : global::Quire.Native.PtcEquationEditor.s.a_;
        }

        [MirrorVerified("Release IL")]
        public string Name => a_;

        [MirrorVerified("Release IL")]
        public bool Do()
        {
            bool result = d.Invoke();
            g = new CompoundCommand();
            using (CommandScope scope = new CommandScope(g))
            {
                c.y();
            }

            return result;
        }

        [MirrorVerified("Release IL")]
        public void Undo()
        {
            e.a(c, f);
            g.Undo();
        }

        [MirrorVerified("Release IL")]
        public void Redo()
        {
            b_.a(c, f);
            g.Redo();
        }

        [MirrorVerified("Release IL")]
        [SkipLocalsInit] // Mathcad has .initlocals False
        public virtual bool a() // virtual so call sites emit callvirt on the new instance as Mathcad does
        {
            e = new c_(c);
            if (!CommandBuffer.Execute(this, null))
            {
                return false;
            }

            if (!b())
            {
                c.j();
            }

            b_ = new c_(c);

            return true;
        }
    }

    private sealed partial class aa_
    {
        internal bool a() => a_.o.@as(b);
    }

    private sealed partial class ab_
    {
        internal bool b()
        {
            a_.k__.DisplayNumberFormat = b_;
            a_.o.ad();
            return true;
        }

        internal void a()
        {
            a_.k__.DisplayNumberFormat = c;
            a_.o.ad();
        }
    }

    private sealed partial class ac_
    {
        internal bool b()
        {
            a_.k__.ResultMatrixFormat = b_;
            a_.o.ad();
            return true;
        }

        internal void a()
        {
            a_.k__.ResultMatrixFormat = c;
            a_.o.ad();
        }
    }

    private sealed partial class ad_
    {
        internal LinkedListNode<global::Quire.EquationEditor.Tree.Parsing.MathNodeAnalysisHandle> a(
            LinkedListNode<global::Quire.EquationEditor.Tree.Parsing.MathNodeAnalysisHandle> node)
        {
            if (a_ != global::System.Windows.Documents.LogicalDirection.Forward)
            {
                return node.Previous;
            }

            return node.Next;
        }
    }

    private sealed partial class ae_
    {
        internal bool a() => a_.o.b(b);
    }

    private sealed partial class g_
    {
        [MirrorStub]
        [MirrorBlocked("Roslyn emits callvirt for AllowExpressionsOnly; Mathcad requires call.")]
        internal bool a() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

    private sealed partial class ag_
    {
        internal bool a() => a_.o.aa(b, c, d);
    }

    private sealed partial class ah_
    {
        internal bool a()
        {
            if (a_.o is global::Quire.Native.PtcEquationEditor.l navigator)
            {
                return navigator.a(b, c, d, e);
            }

            return false;
        }
    }

    public IEnumerable<string> VisualHistory
    {
        [IteratorStateMachine(typeof(aj_))]
        get => new aj_(-2) { d_ = this };
    }

    private sealed partial class aj_
    {
        public aj_(int state)
        {
            a_ = state;
            c = Environment.CurrentManagedThreadId;
        }

        void IDisposable.Dispose() => a_ = -2;

        void global::System.Collections.IEnumerator.Reset() => throw new NotSupportedException();

        IEnumerator<string> IEnumerable<string>.GetEnumerator()
        {
            aj_ iterator;
            if (a_ == -2 && c == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                iterator = this;
            }
            else
            {
                iterator = new aj_(0);
                iterator.d_ = d_;
            }

            return iterator;
        }

        [MirrorStub]
        [MirrorBlocked("Roslyn emits interface callvirt GetEnumerator; Mathcad requires a concrete call to aj::f.")]
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() =>
            throw global::Quire.Mirror.MirrorStub.NotImplemented();

        [MirrorStub]
        [MirrorBlocked("MoveNext branch targets differ from the idiomatic state-machine branches at normalized IL instruction 10.")]
        bool global::System.Collections.IEnumerator.MoveNext() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        string IEnumerator<string>.Current => b_;

        object global::System.Collections.IEnumerator.Current => b_;
    }

}
