using System;
using System.Reflection;

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quire.Controls.Core;
using Quire.Core;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;
using Quire.Undo;

namespace Quire.EquationEditor.Tree;

public partial class MathNode
{
    [MirrorName("f")]
    protected bool f__;

    [MirrorName("c")]
    private string c__ = string.Empty;
    [MirrorName("e")]
    private string e__ = string.Empty;
    [MirrorName("g")]
    private AlgorithmOptions g__;

    internal MathNode(MathNodeDescriptor descriptor, INodeInfo nodeInfo, params MathNode[] children)
    {
        MathNode[] childNodes = new MathNode[children.Length];
        for (int index = 0; index < children.Length; index++)
        {
            childNodes[index] = children[index];
        }
        b__ = new a_(this, childNodes);
        b__.a(this);
        d__ = descriptor;
        f__ = d__.IsEvaluation;
        NodeInfo = CreateNodeInfo(descriptor.InfoType, nodeInfo);
        g__ = new AlgorithmOptions();
    }

    internal MathNode(MathNodeDescriptor descriptor, INodeInfo nodeInfo, string algorithm, params MathNode[] children)
        : this(descriptor, nodeInfo, children)
    {
        e__ = algorithm;
    }
    public MathNode this[int index]
    {
        get => Children[index];
        set => Children[index] = value;
    }

    public MathNode AdjacentSubexpressionRoot
    {
        get
        {
            MathNode mathNode = this;
            if (mathNode.Parent.Associativity != Associativity.Right)
            {
                while (mathNode.RightAdjacentSubexpression(false) != null)
                {
                    mathNode = mathNode.RightAdjacentSubexpression(false);
                }
                if (mathNode.LeftAdjacentSubexpression(false) != null)
                {
                    return mathNode.Parent;
                }
                return null;
            }
            while (mathNode.LeftAdjacentSubexpression(false) != null)
            {
                mathNode = mathNode.LeftAdjacentSubexpression(false);
            }
            if (mathNode.RightAdjacentSubexpression(false) != null)
            {
                return mathNode.Parent;
            }
            return null;
        }
    }

    public IMathNodeList Children => b__;

    public virtual MathNode ContainerRoot
    {
        get
        {
            if (IsEquationRoot || Parent.IsContainerSlot(IndexInParent))
            {
                return this;
            }
            return Parent.ContainerRoot;
        }
    }

    public MathNode EquationRootNode
    {
        get
        {
            if (IsEquationRoot || IsRoot)
            {
                return this;
            }
            return Parent.EquationRootNode;
        }
    }

    public string Algorithm
    {
        get => e__;
        set => e__ = value;
    }

    public string AlgorithmSExpression => Algorithm + AlgorithmOptions.ToSExpression();

    public AlgorithmOptions AlgorithmOptions
    {
        get => g__;
        set => g__ = value;
    }

    public int IndexInParent
    {
        get
        {
            if (a__ != null)
            {
                return a__.Children.IndexOf(this);
            }
            return -1;
        }
    }

    public bool IsEquationRoot
    {
        get
        {
            if (!(Parent is RootMathNode))
            {
                return Parent == null;
            }
            return true;
        }
    }

    public bool IsInContainerSlot
    {
        get
        {
            if (Parent != null)
            {
                return Parent.IsContainerSlot(IndexInParent);
            }
            return true;
        }
    }

    public bool IsReadonly
    {
        get
        {
            if (IsRoot)
            {
                return false;
            }
            if (!Parent.IsReadonlySlot(IndexInParent))
            {
                return Parent.IsReadonly;
            }
            return true;
        }
    }

    public bool IsAssociativeChildAContainerSlot
    {
        get
        {
            if (ChildCount == 0)
            {
                throw new InvalidOperationException("Logic Error: Leaf nodes do not have children");
            }
            switch (Descriptor.Associativity)
            {
                case Associativity.None:
                case Associativity.Left:
                    return Descriptor.IsContainerSlot(0);
                case Associativity.Right:
                    return Descriptor.IsContainerSlot(1);
                default:
                    throw new InvalidOperationException("Logic Error: Unknown Associativity");
            }
        }
    }

    public bool IsRoot => a__ == null;

    public bool IsRooted => RootNode is RootMathNode;

    public virtual bool IsScopeRoot => this == ScopeRoot;

    public bool IsValid => b(out _, IndexInParent);

    public string Label
    {
        get => c__;
        set
        {
            a(value);
            c__ = value;
        }
    }

    public INodeInfo NodeInfo
    {
        get => h__;
        set
        {
            if (h__ == value)
            {
                return;
            }
            if (h__ is INodeInfoNotifyModel oldNodeInfo)
                {
                oldNodeInfo.ValueChanged -= i;
                oldNodeInfo.RequestUndoableCommandExecution -= a;
                oldNodeInfo.RequestRestoreInsertionPoint -= a;
                }
            if (value is INodeInfoNotifyModel newNodeInfo)
            {
                newNodeInfo.ValueChanged += i;
                newNodeInfo.RequestUndoableCommandExecution += a;
                newNodeInfo.RequestRestoreInsertionPoint += a;
            }
            h__ = value;
        }
    }

    private void a(object sender, RequestRestoreInsertionPointEventArgs args)
    {
        if (RootNode is IRootMathNode rootMathNode)
        {
            rootMathNode.DelegateRequestRestoreInsertionPoint(args);
        }
    }

    private void a(DelegateFunction0<bool> command, string description)
    {
        if (RootNode is IRootMathNode rootMathNode)
        {
            rootMathNode.DispatchRequestUndoableCommandExecution(command, description, this);
        }
    }

    private void i()
    {
        if (RootNode is IRootMathNode rootMathNode)
        {
            rootMathNode.RequestNotifySubTreeNodeValueChanged(this);
        }
    }
    public string NodeInfoValueAsString => NodeInfoExtensions.ValueAsString(NodeInfo, ValueType);

    public int NodeInfoValueLength => NodeInfoExtensions.ValueLength(NodeInfo, ValueType);

    public MathNode Parent => a__;

    private void a(MathNode parent)
    {
        f_ command = new f_
        {
            a_ = this,
            b_ = parent,
            c = a__
        };
        DelegateFunction0<bool> apply = new DelegateFunction0<bool>(command.b);
        Delegate0 undo = new Delegate0(command.a);
        if (CommandScope.CanUndoTreeOperations)
        {
            CommandBuffer.Execute("Set node parent", apply, undo);
        }
        else
        {
            apply();
        }
    }
    public int RLID
    {
        get => i__;
    }

    private void b(int value) => i__ = value;

    public void SetRlidForTree()
    {
        int index = 0;
        foreach (MathNode node in RootNode.f())
        {
            if ((long)index == 65535)
            {
                break;
            }
            node.b(index);
            index++;
        }
    }

    [MirrorVerified("Release IL")]
    public void SetConstantRlIdDownTheTree(int rlId)
    {
        e_ closure = new e_();
        closure.a_ = rlId;
        RootNode.f().Each(closure.a);
    }

    public MathNode SplitNode(int index)
    {
        int remainingCount = ChildCount - index;
        MathNode[] splitChildren = new MathNode[remainingCount];
        for (int childIndex = index; childIndex < ChildCount; childIndex++)
        {
            splitChildren[childIndex - index] = this[childIndex];
        }
        RemoveChildren(index, remainingCount);
        return r.a_.a(DescriptorName, splitChildren);
    }

    public MathNode RootNode
    {
        get
        {
            if (IsRoot)
            {
                return this;
            }
            return Parent.RootNode;
        }
    }

    public virtual MathNode ScopeRoot
    {
        get
        {
            if (Parent == null || Parent.IsScopingBoundary || IsEquationRoot)
            {
                return this;
            }
            return Parent.ScopeRoot;
        }
    }

    public Direction[] PrimalChildTypeoverExtendDirections => d__.PrimalChildTypeoverExtendDirections;

    public string DescriptorName => d__.DescriptorName;

    public Fixity Fixity => d__.Fixity;

    public Associativity Associativity => d__.Associativity;

    public bool IsInfix => d__.IsInfix;

    public bool IsUnary => d__.IsUnary;

    public int Precedence => d__.Precedence;

    public Type InfoType => d__.InfoType;

    public char? OperatorSymbol => d__.OperatorSymbol;

    public SymbolMargin OperatorSymbolMargin => d__.OperatorSymbolMargin;

    public string OperatorSExpName => d__.OperatorSExpName;

    public string OperatorVisualRepresentation => d__.OperatorVisualRepresentation;

    public string RLFormat => d__.RLFormat;

    public string XMLFormat => d__.XMLFormat;

    public string SplitOposite => d__.SplitOposite;

    public bool IsLineSplit => d__.LineSpan == LineSpan.SplitLine;

    public bool IsMonoLine => d__.LineSpan == LineSpan.MonoLine;

    public LineSpan LineSpan => d__.LineSpan;

    public string[] Alternates => d__.Alternates;

    public NodeValueType ValueType => d__.ValueType;

    public bool CarriesValue => d__.CarriesValue;

    public bool HasCaretPositions => d__.HasCaretPositions;

    public int ChildCount
    {
        get
        {
            if (IsNary || IsPairNary)
            {
                return Children.Count;
            }
            return d__.ChildCount;
        }
    }

    public int[] ChildrenToRemoveOnDelete => d__.ChildrenToRemoveOnDelete;

    public int[] ContainerSlots
    {
        get
        {
            if (AllChildSlotsAreContainerSlots)
            {
                int[] slots = new int[ChildCount];
                for (int i = 0; i < ChildCount; i++)
                {
                    slots[i] = i;
                }
                return slots;
            }
            return d__.ContainerSlots;
        }
    }

    public bool AllChildSlotsAreContainerSlots => d__.AllChildSlotsAreContainerSlots;

    public bool IgnoreOperandsOnOvertype => d__.IgnoreOperandsOnOvertype;

    public bool IsPlaceholder => d__.IsPlaceholder;

    public bool IsEvaluatable => d__.IsEvaluatable;

    public bool IsEvaluation
    {
        get
        {
            if (d__ is MathNodeDescriptorPiggyback)
            {
                return f__;
            }
            return d__.IsEvaluation;
        }
        set => f__ = value;
    }

    public bool IsNary => d__.IsNary;

    public bool IsLinearNary => d__.IsLinearNary;

    public bool IsScopable
    {
        get
        {
            if (d__.IsScopable && IsLinearNary && !HasVisualRepresentation && ChildCount == 1)
            {
                return false;
            }
            return d__.IsScopable;
        }
    }

    public bool IsScopingBoundary => d__.IsScopingBoundary;

    public bool JumpThrough => d__.JumpThrough;

    public Regex ValidValueRegex => d__.ValidValueRegex;

    public Regex MatchRegex => d__.MatchRegex;

    public IValueCleaner ValueFixer => d__.ValueFixer;

    public bool AlsoRemoveParent => d__.AlsoRemoveParent;

    public bool HasVisualRepresentation => d__.HasVisualRepresentation;

    public bool AllowCaretOnLeft => d__.AllowCaretOnLeft;

    public bool AllowCaretOnRight => d__.AllowCaretOnRight;

    public bool RestrictFromNavigation => d__.RestrictFromNavigation;

    public bool RestrictsDescendants => d__.RestrictsDescendants;

    public bool ProhibitsDescendants => d__.ProhibitsDescendants;

    public bool RestrictsAncestors => d__.RestrictsAncestors;

    public bool DeleteParentInsteadOfNode => d__.DeleteParentInsteadOfNode;

    public bool Temporal => d__.Temporal;

    public bool MustScopeParent => d__.MustScopeParent;

    public bool ShowOnlyWhenFocused => d__.ShowOnlyWhenFocused;

    public bool IsSkipGenerateVisual => d__.IsSkipGenerateVisual;

    public int? ReplaceWithChildOnDelete => d__.ReplaceWithChildOnDelete;

    public IDictionary<int, string> DefaultNodeOverrides => d__.DefaultNodeOverrides;

    public bool IsImplicit => d__.IsImplicit;

    public string SExpFormat => d__.SExpFormat;

    public bool DistinctNodeEdges => d__.DistinctNodeEdges;

    public bool ExplicitValue => d__.ExplicitValue;

    public OperatorFamily? Family => d__.Family;

    public MathNodeGroups? Group => d__.Group;

    public bool IsLiteral => d__.IsLiteral;

    public bool IsIdentifier => d__.IsIdentifier;

    public bool NoLogicOnlyVisual => d__.NoLogicOnlyVisual;

    public bool PreFenceNavigatable => d__.PreFenceNavigatable;

    public bool PostFenceNavigatable => d__.PostFenceNavigatable;

    public int NavigablePartCount
    {
        get
        {
            if (IsPairNary)
            {
                int count = 0;
                int elementsCount = ElementsCount;
                count += FirstElementDescriptor.NavigablePartCount;
                elementsCount--;
                if (HasLastElement)
                {
                    count += LastElementDescriptor.NavigablePartCount;
                    elementsCount--;
                }
                count += ActualMiddleElementDescriptor.NavigablePartCount * elementsCount;
                return count;
            }
            return d__.NavigablePartCount;
        }
    }

    public int[] NavigablePartPositions
    {
        get
        {
            if (IsPairNary)
            {
                int[] positions = new int[NavigablePartCount];
                int count = 0;
                for (int childIndex = 0; childIndex < ChildCount; childIndex++)
                {
                    MathNodeDescriptor descriptor = d__;
                    int position = a(childIndex, ref descriptor);
                    if (Array.IndexOf(descriptor.NavigablePartPositions, position) >= 0)
                    {
                        positions[count++] = childIndex;
                    }
                }
                return positions;
            }
            return d__.NavigablePartPositions;
        }
    }

    public int? PrimalChildPosition => d__.PrimalChildPosition;

    public bool AllowVerticalNavigation => d__.AllowVerticalNavigation;

    public bool IsLeafOperator => d__.IsLeafOperator;

    public int[] InherentChildren
    {
        get
        {
            if (IsPairNary)
            {
                List<int> children = new();
                for (int childIndex = 0; childIndex < ChildCount; childIndex++)
                {
                    MathNodeDescriptor descriptor = d__;
                    int position = a(childIndex, ref descriptor);
                    if (Array.IndexOf(descriptor.InherentChildren, position) >= 0)
                    {
                        children.Add(childIndex);
                    }
                }
                return children.ToArray();
            }
            return d__.InherentChildren;
        }
    }

    public bool JumpIntoChildren => d__.JumpIntoChildren;

    public int[] NavigatablePartRows
    {
        get
        {
            if (IsPairNary)
            {
                int[] rows = new int[NavigablePartCount];
                int index = 0;
                int rowOffset = 0;
                for (int elementIndex = 0; elementIndex < ElementsCount; elementIndex++)
                {
                    if (elementIndex == 0)
                    {
                        for (int partIndex = 0; partIndex < FirstElementDescriptor.NavigablePartCount; partIndex++)
                        {
                            rows[partIndex] = FirstElementDescriptor.NavigatablePartRows[partIndex];
                        }
                        index += FirstElementDescriptor.NavigablePartCount;
                        rowOffset += FirstElementDescriptor.RowCount;
                    }
                    else if (HasLastElement && elementIndex == ElementsCount - 1)
                    {
                        for (int partIndex = 0; partIndex < LastElementDescriptor.NavigablePartCount; partIndex++)
                        {
                            rows[index + partIndex] = rowOffset + LastElementDescriptor.NavigatablePartRows[partIndex];
                        }
                    }
                    else
                    {
                        for (int partIndex = 0; partIndex < ActualMiddleElementDescriptor.NavigablePartCount; partIndex++)
                        {
                            rows[index + partIndex] = rowOffset + ActualMiddleElementDescriptor.NavigatablePartRows[partIndex];
                        }
                        index += ActualMiddleElementDescriptor.NavigablePartCount;
                        rowOffset += ActualMiddleElementDescriptor.RowCount;
                    }
                }
                return rows;
            }
            return d__.NavigatablePartRows;
        }
    }

    public int[] ChildrenRows
    {
        get
        {
            if (IsPairNary)
            {
                int[] rows = new int[ChildCount];
                int index = 0;
                int rowOffset = 0;
                for (int elementIndex = 0; elementIndex < ElementsCount; elementIndex++)
                {
                    if (elementIndex == 0)
                    {
                        for (int childIndex = 0; childIndex < FirstElementDescriptor.ChildCount; childIndex++)
                        {
                            rows[childIndex] = FirstElementDescriptor.ChildrenRows[childIndex];
                        }
                        index += FirstElementDescriptor.ChildCount;
                        rowOffset += FirstElementDescriptor.RowCount;
                    }
                    else if (HasLastElement && elementIndex == ElementsCount - 1)
                    {
                        for (int childIndex = 0; childIndex < LastElementDescriptor.ChildCount; childIndex++)
                        {
                            rows[index + childIndex] = rowOffset + LastElementDescriptor.ChildrenRows[childIndex];
                        }
                    }
                    else
                    {
                        for (int childIndex = 0; childIndex < ActualMiddleElementDescriptor.ChildCount; childIndex++)
                        {
                            rows[index + childIndex] = rowOffset + ActualMiddleElementDescriptor.ChildrenRows[childIndex];
                        }
                        index += ActualMiddleElementDescriptor.ChildCount;
                        rowOffset += ActualMiddleElementDescriptor.RowCount;
                    }
                }
                return rows;
            }
            return d__.ChildrenRows;
        }
    }

    public int[] ProhibitedAutoLabelIdDescendants => d__.ProhibitedAutoLabelIdDescendants;

    public int GetFirstChildIndexOfRow(int row)
    {
        for (int index = 0; index < ChildrenRows.Length; index++)
        {
            if (ChildrenRows[index] == row)
            {
                return index;
            }
        }
        return -1;
    }

    public int GetFirstChildIndexOfFollowingRow(int row, Direction direction)
    {
        int rowStep = direction == Direction.Up ? -1 : 1;
        while (row >= ChildrenRows[0] && row <= ChildrenRows[ChildCount - 1])
        {
            int childIndex = GetFirstChildIndexOfRow(row);
            if (childIndex >= 0)
            {
                return childIndex;
            }
            row += rowStep;
        }
        return -1;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public bool PairNaryNodeCoincideWithMiddleSubOperator(string descriptorName)
    {
        if (!IsPairNary)
        {
            return false;
        }
        if (descriptorName != MiddleElementDescriptorName && descriptorName != AlternateMiddleElementDescriptorName)
        {
            return false;
        }
        if (ChildCount <= FirstElementDescriptor.ChildCount + LastElementDescriptor.ChildCount)
        {
            return true;
        }
        if (!IsAlternateFormPairNary)
        {
            return descriptorName == MiddleElementDescriptorName;
        }
        return descriptorName == AlternateMiddleElementDescriptorName;
    }
    public int RowCount
    {
        get
        {
            if (IsPairNary)
            {
                int count = 0;
                int elementsCount = ElementsCount;
                count += FirstElementDescriptor.RowCount;
                elementsCount--;
                if (HasLastElement)
                {
                    count += LastElementDescriptor.RowCount;
                    elementsCount--;
                }
                count += ActualMiddleElementDescriptor.RowCount * elementsCount;
                return count;
            }
            return d__.RowCount;
        }
    }

    public bool HasContainerSlot => ContainerSlots.Length > 0;

    public bool IsFullContainer
    {
        get
        {
            if (AllChildSlotsAreContainerSlots)
            {
                return true;
            }
            return d__.IsFullContainer;
        }
    }

    public bool IsPairNary => d__.IsPairNary;

    public string FirstElementDescriptorName => d__.FirstElementDescriptorName;

    public string MiddleElementDescriptorName => d__.MiddleElementDescriptorName;

    public string LastElementDescriptorName => d__.LastElementDescriptorName;

    public string AlternateMiddleElementDescriptorName => d__.AlternateMiddleElementDescriptorName;

    public string AlternateOperatorSExpName => d__.AlternateOperatorSExpName;

    public bool IsPairNarySubElement => d__.IsPairNarySubElement;

    public string ParentPairNaryDescriptorName => d__.ParentPairNaryDescriptorName;

    public string OperatorText => d__.OperatorText;

    public bool IsBinOctHexModeOn => d__.BinOctHexModeOn;

    public string LeftNeighborSExp
    {
        get
        {
            if (!IsInfix)
            {
                return null;
            }
            MathNode[] neighbors = LeftNeighbors;
            MathNode firstNeighbor = neighbors[0];
            MathNode lastNeighbor = neighbors[^1];
            MathNode containerRoot = firstNeighbor.ContainerRoot;
            s first = new s(firstNeighbor, containerRoot);
            s last = new s(lastNeighbor, containerRoot);
            MathNode containerClone = containerRoot.Clone();
            new RootMathNode(containerClone);
            aw analysis = new aw();
            LinkedList<MathNodeAnalysisHandle> handles = analysis.b(containerClone);
            LinkedList<MathNodeAnalysisHandle> neighborsToTransform = analysis.a(handles, first.b(containerClone), last.b(containerClone));
            return a4.b_.a(neighborsToTransform).SExpression;
        }
    }

    public MathNode[] LeftNeighbors
    {
        get
        {
            if (!IsEffectiveInfix)
            {
                return null;
            }
            MathNode firstNeighbor = Children[ChildCount - 1].LeftAdjacentSubexpression(true) ?? Children[0];
            aw analysis = new aw();
            LinkedList<MathNodeAnalysisHandle> handles = analysis.b(firstNeighbor.ContainerRoot);
            MathNode firstNode = null;
            MathNode lastNode = null;
            LinkedListNode<MathNodeAnalysisHandle> current = handles.First;
            do
            {
                MathNode node = current.Value.Node;
                if (node == this)
                {
                    break;
                }
                if (firstNode == null && node.IsDescendentOf(firstNeighbor))
                {
                    firstNode = node;
                }
                lastNode = node;
                current = current.Next;
            }
            while (current != null);
            if (firstNode == null)
            {
                firstNode = firstNeighbor;
            }
            if (lastNode == null)
            {
                lastNode = firstNeighbor;
            }
            LinkedList<MathNodeAnalysisHandle> selectedHandles = analysis.a(handles, firstNode, lastNode);
            MathNode[] neighbors = new MathNode[selectedHandles.Count];
            LinkedListNode<MathNodeAnalysisHandle> selected = selectedHandles.First;
            for (int index = 0; index < selectedHandles.Count; index++)
            {
                neighbors[index] = selected.Value.Node;
                selected = selected.Next;
            }
            return neighbors;
        }
    }
    public MathNodeDescriptor FirstElementDescriptor => DefaultDescriptorTable.Default[FirstElementDescriptorName];

    public MathNodeDescriptor MiddleElementDescriptor => DefaultDescriptorTable.Default[MiddleElementDescriptorName];

    public MathNodeDescriptor LastElementDescriptor => DefaultDescriptorTable.Default[LastElementDescriptorName];

    public MathNodeDescriptor AlternateMiddleElementDescriptor => DefaultDescriptorTable.Default[AlternateMiddleElementDescriptorName];

    public MathNodeDescriptor ActualMiddleElementDescriptor
    {
        get
        {
            if (!IsAlternateFormPairNary)
            {
                return MiddleElementDescriptor;
            }
            return AlternateMiddleElementDescriptor;
        }
    }

    public bool IsAlternateFormPairNary
    {
        get
        {
            if (!IsPairNary)
            {
                return false;
            }
            if (ChildCount <= FirstElementDescriptor.ChildCount + LastElementDescriptor.ChildCount)
            {
                return false;
            }
            return j_;
        }
        set => j_ = value;
    }

    public bool HasLastElement
    {
        get
        {
            if (IsPairNary)
            {
                return (ChildCount - FirstElementDescriptor.ChildCount) % ActualMiddleElementDescriptor.ChildCount != 0;
            }
            return false;
        }
    }

    public int ElementsCount
    {
        get
        {
            if (IsPairNary)
            {
                int num = 1;
                num += (ChildCount - FirstElementDescriptor.ChildCount) / ActualMiddleElementDescriptor.ChildCount;
                if (HasLastElement)
                {
                    num++;
                }
                return num;
            }
            return -1;
        }
    }

    public bool IsEffectiveInfix
    {
        get
        {
            if (IsInfix)
            {
                return true;
            }
            if (Fixity == Fixity.Special)
            {
                return global::Quire.Native.PtcEquationEditor.aw.a(this) == Fixity.Infix;
            }
            return false;
        }
    }

    public bool IsEquivalentTo(MathNode other)
    {
        if (other == null)
        {
            return false;
        }
        if (this == other)
        {
            return true;
        }
        if (DescriptorName != other.DescriptorName || ChildCount != other.ChildCount || Children.Count != other.Children.Count)
        {
            return false;
        }
        if (NodeInfo == null)
        {
            if (other.NodeInfo != null)
            {
                return false;
            }
        }
        else if (!NodeInfo.IsEquivalentTo(other.NodeInfo))
        {
            return false;
        }
        for (int index = 0; index < Children.Count; index++)
        {
            if (!Children[index].IsEquivalentTo(other.Children[index]))
            {
                return false;
            }
        }
        return true;
    }
    public MathNode AdjacentSubexpression(Direction dir)
    {
        if (dir == Direction.Left)
        {
            return LeftAdjacentSubexpression(false);
        }
        if (dir == Direction.Right)
        {
            return RightAdjacentSubexpression(false);
        }
        return null;
    }

    public void CopyAlgorithm(MathNode original)
    {
        int num = Math.Min(ChildCount, original.ChildCount);
        for (int i = 0; i < num; i++)
        {
            Children[i].CopyAlgorithm(original.Children[i]);
        }
        if (original.Algorithm != string.Empty)
        {
            Algorithm = original.Algorithm;
        }
        if (original.AlgorithmOptions.HasAnyOption)
        {
            AlgorithmOptions = original.AlgorithmOptions.Clone();
        }
    }

    public MathNode DescendentFromPath(params int[] path)
    {
        IList<int> list = new List<int>(path);
        return DescendentFromPath(list);
    }

    public MathNode DescendentFromPath(IList<int> path)
    {
        MathNode mathNode = this;
        for (int i = 0; i < path.Count; i++)
        {
            if (mathNode.ChildCount <= path[i])
            {
                return null;
            }
            mathNode = mathNode.Children[path[i]];
        }
        return mathNode;
    }

    public bool HasAdjacentSub(MathNode test, Direction direction)
    {
        if (test == this)
        {
            throw new ArgumentException("Cannot be same as this math node", "test");
        }
        if (direction == Direction.Indeterminate)
        {
            throw new ArgumentException("Cannot be indeterminate", "direction");
        }
        MathNode mathNode = this;
        while (mathNode != null)
        {
            mathNode = mathNode.AdjacentSubexpression(direction);
            if (mathNode == test)
            {
                return true;
            }
        }
        return false;
    }

    public bool IsDescendentOf(MathNode node)
    {
        if (Parent == node)
        {
            return true;
        }
        if (Parent == null)
        {
            return false;
        }
        return Parent.IsDescendentOf(node);
    }

    public MathNode GetNearestAncestor(Func<MathNode, bool> matchCriteria)
    {
        for (MathNode parent = Parent; parent != null; parent = parent.Parent)
        {
            if (matchCriteria(parent))
            {
                return parent;
            }
        }
        return null;
    }

    public MathNode GetNearestEvaluationAncestor()
    {
        for (MathNode parent = Parent; parent != null; parent = parent.Parent)
        {
            if (parent.IsEvaluation)
            {
                return parent;
            }
        }
        return null;
    }

    public MathNode GetNearestAncestor(string descriptorName)
    {
        for (MathNode parent = Parent; parent != null; parent = parent.Parent)
        {
            if (parent.DescriptorName == descriptorName)
            {
                return parent;
            }
        }
        return null;
    }

    public MathNode GetNearestAncestor(OperatorFamily family)
    {
        for (MathNode parent = Parent; parent != null; parent = parent.Parent)
        {
            if (parent.Family == family)
            {
                return parent;
            }
        }
        return null;
    }

    public MathNode GetNearestVerticalNavigatableAncestor()
    {
        for (MathNode parent = Parent; parent != null; parent = parent.Parent)
        {
            if (parent.AllowVerticalNavigation)
            {
                return parent;
            }
        }
        return null;
    }

    public MathNode GetNearestNaryAncestor()
    {
        for (MathNode parent = Parent; parent != null; parent = parent.Parent)
        {
            if (parent.IsNary)
            {
                return parent;
            }
        }
        return null;
    }

    public MathNode GetNearestLinearNaryAncestor()
    {
        for (MathNode parent = Parent; parent != null; parent = parent.Parent)
        {
            if (parent.IsLinearNary)
            {
                return parent;
            }
        }
        return null;
    }

    public bool AreAllChildrenEmpty()
    {
        for (int i = 0; i < ChildCount; i++)
        {
            MathNode mathNode = this[i];
            if (!mathNode.IsPlaceholder)
            {
                if (mathNode.IsInherentChildOfParent)
                {
                    if (mathNode.AreAllChildrenEmpty())
                    {
                        continue;
                    }
                    return false;
                }
                return false;
            }
        }
        return true;
    }

    public bool AreAllNonPrimalChildrenEmpty()
    {
        for (int index = 0; index < ChildCount; index++)
        {
            int childIndex = index;
            MathNodeDescriptor childDescriptor = Descriptor;
            childIndex = a(childIndex, ref childDescriptor);
            if ((childDescriptor.PrimalChildPosition.HasValue ? (childIndex != childDescriptor.PrimalChildPosition) : childDescriptor.IsContainerSlot(childIndex)) && !this[index].IsPlaceholder)
            {
                return false;
            }
        }
        return true;
    }

    public MathNode PrimalChild()
    {
        if (PrimalChildPosition.HasValue)
        {
            return this[PrimalChildPosition.Value];
        }
        Fixity? fixity = null;
        if (Fixity == Fixity.Special)
        {
            fixity = global::Quire.Native.PtcEquationEditor.aw.a(this);
            if (fixity == Fixity.Prefix)
            {
                return this[ChildCount - 1];
            }
            if (fixity == Fixity.Suffix)
            {
                return this[0];
            }
        }
        return null;
    }
    public MathNode LeftAdjacentSubexpression(bool considerAssociativity)
    {
        if (!Parent.IsEffectiveInfix)
        {
            return null;
        }
        int firstChildIndex = 0;
        int lastChildIndex = Parent.ChildCount - 1;
        if (IndexInParent != firstChildIndex && IndexInParent != lastChildIndex)
        {
            return null;
        }
        if (Parent.IsContainerSlot(firstChildIndex) || Parent.IsContainerSlot(lastChildIndex))
        {
            return null;
        }
        MathNode firstChild = Parent[firstChildIndex];
        if (this == firstChild)
        {
            MathNode samePrecedenceAncestor = null;
            MathNode parent = Parent;
            int precedence = Parent.Precedence;
            while (parent != null && parent.Precedence == precedence)
            {
                if (parent.IsInContainerSlot)
                {
                    break;
                }
                if (parent.IndexInParent == parent.Parent.ChildCount - 1 && parent.Parent.Precedence == precedence)
                {
                    samePrecedenceAncestor = parent.Parent;
                    break;
                }
                parent = parent.Parent;
            }
            if (samePrecedenceAncestor == null || samePrecedenceAncestor.IsContainerSlot(0))
            {
                return null;
            }
            return samePrecedenceAncestor[0];
        }
        if (!firstChild.IsEffectiveInfix)
        {
            return firstChild;
        }
        if (firstChild.IsContainerSlot(firstChild.ChildCount - 1) || firstChild.Precedence > Parent.Precedence)
        {
            return firstChild;
        }
        MathNode candidate = firstChild;
        if (considerAssociativity)
        {
            while (candidate.Precedence == Parent.Precedence && candidate.Associativity == Associativity.Left)
            {
                candidate = candidate[0];
            }
        }
        if (candidate.IsEffectiveInfix && candidate.Precedence <= Parent.Precedence)
        {
            return candidate[candidate.ChildCount - 1];
        }
        return firstChild;
    }

    public MathNode RightAdjacentSubexpression(bool considerAssociativity)
    {
        if (!Parent.IsEffectiveInfix)
        {
            return null;
        }
        int firstChildIndex = 0;
        int lastChildIndex = Parent.ChildCount - 1;
        if (IndexInParent != firstChildIndex && IndexInParent != lastChildIndex)
        {
            return null;
        }
        if (Parent.IsContainerSlot(firstChildIndex) || Parent.IsContainerSlot(lastChildIndex))
        {
            return null;
        }
        if (this == Parent[firstChildIndex])
        {
            if (IsEffectiveInfix && Precedence < Parent.Precedence && !IsContainerSlot(ChildCount - 1))
            {
                return null;
            }
            MathNode lastChild = Parent[lastChildIndex];
            if (!considerAssociativity && lastChild.Precedence == Parent.Precedence && lastChild.Associativity == Associativity.Right)
            {
                lastChild = lastChild[0];
            }
            return lastChild;
        }
        MathNode samePrecedenceAncestor = null;
        MathNode parent = Parent;
        int precedence = Parent.Precedence;
        while (parent != null && parent.Precedence == precedence)
        {
            if (parent.IsInContainerSlot)
            {
                break;
            }
            if (parent.IndexInParent == 0 && parent.Parent.Precedence == precedence)
            {
                samePrecedenceAncestor = parent.Parent;
                break;
            }
            parent = parent.Parent;
        }
        if (samePrecedenceAncestor == null || samePrecedenceAncestor.IsContainerSlot(samePrecedenceAncestor.ChildCount - 1))
        {
            return null;
        }
        return samePrecedenceAncestor[samePrecedenceAncestor.ChildCount - 1];
    }
    public MathNode NodeFromPath(IList<int> path)
    {
        return DescendentFromPath(path);
    }

    public IList<int> PathFromAncestor(MathNode root)
    {
        List<int> list = new List<int>();
        for (MathNode mathNode = this; mathNode != root; mathNode = mathNode.Parent)
        {
            if (mathNode.IsRoot)
            {
                throw new ArgumentException("Argument node is not an ancestor", "root");
            }
            list.Add(mathNode.IndexInParent);
        }
        list.Reverse();
        return list;
    }

    public IList<int> PathFromEquationRoot()
    {
        return PathFromAncestor(EquationRootNode);
    }

    public static INodeInfo CreateNodeInfo(Type infoType, object initialInfo)
    {
        if (infoType == null)
        {
            return null;
        }
        object[] parameters = new object[1];
        parameters[0] = initialInfo;
        if (initialInfo != null)
        {
            Type[] parameterTypes = new Type[1];
            parameterTypes[0] = initialInfo.GetType();
            ConstructorInfo constructor = infoType.GetConstructor(parameterTypes);
            if (constructor == null && infoType.IsInstanceOfType(initialInfo))
            {
                parameterTypes[0] = infoType;
                constructor = infoType.GetConstructor(parameterTypes);
            }
            if (constructor != null)
            {
                return constructor.Invoke(parameters) as INodeInfo;
            }
        }
        return infoType.GetConstructor(Type.EmptyTypes).Invoke(null) as INodeInfo;
    }
    public bool IsInSameFamily(MathNode longLostCousin)
    {
        if (longLostCousin == null)
        {
            return false;
        }
        if (longLostCousin.DescriptorName == DescriptorName)
        {
            return true;
        }
        if (Family.HasValue)
        {
            return Family == longLostCousin.Family;
        }
        return false;
    }

    public bool IsInEvaluationResult
    {
        get
        {
            MathNode nearestEvaluationAncestor = GetNearestEvaluationAncestor();
            if (nearestEvaluationAncestor != null && PathFromAncestor(nearestEvaluationAncestor)[0] == 1)
            {
                return true;
            }
            return false;
        }
    }

    public bool IsInNumericPartOfEvaluationResult
    {
        get
        {
            MathNode nearestAncestor = GetNearestAncestor("RSCALE");
            if (nearestAncestor != null && PathFromAncestor(nearestAncestor)[0] == 0)
            {
                return true;
            }
            return false;
        }
    }

    public bool IsInSymbolicResult
    {
        get
        {
            MathNode nearestAncestor = GetNearestAncestor("SYMBOLIC_EVALUATION");
            if (nearestAncestor != null && PathFromAncestor(nearestAncestor)[0] == 2)
            {
                return true;
            }
            return false;
        }
    }

    public bool ConsiderAsPrefixInInsertion
    {
        get
        {
            if (Fixity == Fixity.Special && NavigablePartCount == 1 && NavigablePartPositions[0] == 0 && IsNary)
            {
                return true;
            }
            return false;
        }
    }

    public bool ChildNotPrimal(int childIndex)
    {
        if (PrimalChildPosition.HasValue)
        {
            return PrimalChildPosition != childIndex;
        }
        return false;
    }

    public bool IsInherentChildOfParent => Array.IndexOf(Parent.InherentChildren, IndexInParent) >= 0;

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public MathNode GetContainerRoot(bool nonPrimalChildAsContainer)
    {
        if (!nonPrimalChildAsContainer)
        {
            return ContainerRoot;
        }
        if (IsEquationRoot || Parent.IsContainerSlot(IndexInParent) || Parent.ChildNotPrimal(IndexInParent))
        {
            return this;
        }
        return Parent.GetContainerRoot(true);
    }

    public int ElementIndexOfChild(int childIndex)
    {
        if (childIndex < FirstElementDescriptor.ChildCount)
        {
            return 0;
        }
        return (childIndex - FirstElementDescriptor.ChildCount) / ActualMiddleElementDescriptor.ChildCount + 1;
    }

    private bool HasNonLabeledIdDescendants
    {
        get
        {
            if (InfoType == typeof(IdentifierNodeInfo) && !(NodeInfo as IdentifierNodeInfo).IdLabel.HasValue)
            {
                return true;
            }
            foreach (MathNode child in Children)
            {
                if (child.HasNonLabeledIdDescendants)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public bool IsNonLabeledIdDescendantAllowed
    {
        get
        {
            int indexInParent = IndexInParent;
            MathNode parent = Parent;
            do
            {
                if (!parent.Descriptor.IsNonLabeledIdDescendantAllowed(indexInParent))
                {
                    return false;
                }
                indexInParent = parent.IndexInParent;
                parent = parent.Parent;
            }
            while (parent != null);
            return true;
        }
    }

    protected bool IsNonLabeledId
    {
        get
        {
            if (InfoType == typeof(IdentifierNodeInfo) && !(NodeInfo as IdentifierNodeInfo).IdLabel.HasValue)
            {
                return true;
            }
            return false;
        }
    }
    public bool IsContainerSlot(int slotIndex)
    {
        if (AllChildSlotsAreContainerSlots && slotIndex < ChildCount)
        {
            return true;
        }
        return d__.IsContainerSlot(slotIndex);
    }

    public bool IsReadonlySlot(int slotIndex) => d__.IsReadonlySlot(slotIndex);

    public bool IsChildAllowed(string childName, int childIndex)
    {
        MathNodeDescriptor descriptor = d__;
        childIndex = a(childIndex, ref descriptor);
        return descriptor.IsChildAllowed(childName, childIndex);
    }

    public bool AllowCaretOn(Direction direction) => d__.AllowCaretOn(direction);

    public bool IsParentAllowed(string parentName, int indexInParent)
    {
        MathNodeDescriptor descriptor = Parent.Descriptor;
        indexInParent = Parent.a(indexInParent, ref descriptor);
        return d__.IsParentAllowed(descriptor.DescriptorName, indexInParent);
    }

    public bool IsDescendentAllowed(string descendantAllowed, int childIndex) => d__.IsDescendentAllowed(descendantAllowed, childIndex);

    public bool IsAncestorTreeAllowed(IEnumerable<Pair<string, int>> ancestors) => d__.IsAncestorTreeAllowed(ancestors);

    public Panacea MediateAncestorRestriction(IEnumerable<Pair<string, int>> ancestors) => d__.MediateAncestorRestriction(ancestors);

    public Panacea MitigateChildPatternProhibition(IList<string> children) => d__.MitigateChildPatternProhibition(children);

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private int a(int childIndex, ref MathNodeDescriptor descriptor)
    {
        if (IsPairNary)
        {
            if (childIndex < FirstElementDescriptor.ChildCount)
            {
                descriptor = FirstElementDescriptor;
                return childIndex;
            }
            if (childIndex == ChildCount - 1 && (childIndex + 1 - FirstElementDescriptor.ChildCount) % ActualMiddleElementDescriptor.ChildCount != 0)
            {
                descriptor = LastElementDescriptor;
                return 0;
            }
            descriptor = ActualMiddleElementDescriptor;
            return childIndex % 2;
        }
        descriptor = Descriptor;
        return childIndex;
    }

    public void MakeEditable()
    {
        foreach (MathNode child in Children)
        {
            child.MakeEditable();
        }
        if (NodeInfo != null)
        {
            NodeInfo.MakeEditable();
        }
    }

    public void MakeReadOnly()
    {
        foreach (MathNode child in Children)
        {
            child.MakeReadOnly();
        }
        if (NodeInfo != null)
        {
            NodeInfo.MakeReadOnly();
        }
    }

    [MirrorVerified("Release IL")]
    internal MathNode(MathNodeDescriptor mathNodeDescriptor, params MathNode[] mathNodes) : this(mathNodeDescriptor, null, mathNodes) { }

    public bool IsPrimalChild(int index)
    {
        if (IsPairNary)
        {
            MathNodeDescriptor descriptor = d__;
            return a(index, ref descriptor) == descriptor.PrimalChildPosition;
        }
        return index == PrimalChildPosition;
    }

    public int GetBranchIndexInAncestor(MathNode ancestor)
    {
        if (ancestor != null && IsDescendentOf(ancestor))
        {
            return PathFromAncestor(ancestor)[0];
        }
        return -1;
    }
    [MirrorVerified("Release IL")]
    public int GetMatrixCellIndex(MathNode matrixAncestor) => GetBranchIndexInAncestor(matrixAncestor);

    [MirrorVerified("Release IL")]
    public MathNode LeftNeighbor => null;

    [MirrorVerified("Release IL")]
    public virtual string SExpression => MathNodeToSExpressionTransform.Default.Transform(this);

    [System.Runtime.CompilerServices.IteratorStateMachine(typeof(i_))]
    private IEnumerable<MathNode> f() => new i_(-2) { d_ = this };

    [MirrorVerified("Release IL")]
    public bool ContainsOrIsComboBox => ContainsOrIs("ComboBoxControl");

    partial class b_
    {
        [MirrorVerified("Release IL")]
        public b_() { }
    }

    partial class c_
    {
        [MirrorVerified("Release IL")]
        public c_() { }
    }

    partial class d_
    {
        [MirrorVerified("Release IL")]
        public d_() { }
    }

    partial class e_
    {
        [MirrorName("a")]
        public int a_;

        [MirrorVerified("Release IL")]
        public e_() { }

        [MirrorVerified("Release IL")]
        internal void a(MathNode node) => node.b(a_);
    }

    partial class f_
    {
        [MirrorVerified("Release IL")]
        public f_() { }
    }

    partial class a_
    {
        partial class a__
        {
            [System.Runtime.CompilerServices.SkipLocalsInit]
            internal bool b()
            {
                if (a_ == b_)
                {
                    return true;
                }
                if (a_ != null)
                {
                    a_.a__ = null;
                    c.a___[d] = null;
                }
                if (b_ != null)
                {
                    if (b_.a__ != null)
                    {
                        b_.a__.b__.a___[e] = null;
                    }
                    b_.a__ = null;
                    c.a___[d] = b_;
                    b_.a__ = c.b;
                }
                return true;
            }

            [MirrorStub]
            [MirrorBlocked("Mathcad calls a(int) on captured collection field c, while Roslyn emits callvirt for this reference receiver; see docs/mirror/work/equationeditor-callvirt-finding.md and docs/mirror/work/dotfuscator-evidence.md")]
            internal void a() => throw MirrorStub.NotImplemented();
            [MirrorVerified("Release IL")]
            public a__() { }
        }
    }
}

public partial class MathNode
{
    public static partial class Utilities
    {
        internal static MathNode c(MathNode node, int index) =>
            System.Linq.Enumerable.ElementAtOrDefault(node.g(), index);

        internal static MathNode b(MathNode node, int index)
        {
            if (node is null || !node.IsRooted)
            {
                return null;
            }

            var child = System.Linq.Enumerable.ElementAtOrDefault(node.RootNode.f(), index);
            if (child is null || child.RLID != index)
            {
                return null;
            }

            return child;
        }

        internal static void a(MathNode node, r descriptorFactory)
        {
            if (node == null)
            {
                return;
            }

            if (!new string[4] { "IF", "WHILE_LOOP", "FOR_LOOP", "TRY" }.Contains(node.DescriptorName))
            {
                return;
            }

            for (int childIndex = 0; childIndex < node.ChildCount; childIndex++)
            {
                MathNode child = node[childIndex];
                bool needsBody = false;
                if (node.DescriptorName == "TRY")
                {
                    needsBody = true;
                }

                if (childIndex == node.ChildCount - 1)
                {
                    needsBody = true;
                }

                if (node.DescriptorName == "IF" && childIndex % 2 == 1)
                {
                    needsBody = true;
                }

                if (needsBody && child.DescriptorName != "BODY")
                {
                    if (child.DescriptorName == "PROGRAM")
                    {
                        child.Descriptor = descriptorFactory.c("BODY");
                    }
                    else
                    {
                        InsertAsParent(child, descriptorFactory.a("BODY", Array.Empty<MathNode>()), 0);
                    }
                }
            }
        }
    }

    private sealed partial class a_
    {
        [System.Runtime.CompilerServices.IteratorStateMachine(typeof(b_))]
        System.Collections.Generic.IEnumerator<MathNode> System.Collections.Generic.IEnumerable<MathNode>.GetEnumerator()
            => new b_(0) { c = this };

        public MathNode this[int index]
        {
            get => a___[index];
            set => a(value, index);
        }

        public int Count => a___.Count;

        public int IndexOf(MathNode item) => a___.IndexOf(item);

        public MathNode[] ToArray() => a___.ToArray();

        public System.Collections.IEnumerator GetEnumerator() => a___.GetEnumerator();
    }
}

public partial class MathNode
{
    private sealed partial class a_
    {
        [MirrorStub]
        [MirrorBlocked("Mathcad stores the creator-bound a__ closure in a local before its first field assignment; Release Roslyn keeps the closure on the evaluation stack with dup, and no source-only form found here reproduces the local spill (first IL difference #1)")]
        internal void a(MathNode node, int index) => throw MirrorStub.NotImplemented();

        public a_(MathNode parent, params MathNode[] children)
        {
            b = parent;
            a___ = new List<MathNode>(new MathNode[children.Length]);
            for (int index = 0; index < children.Length; index++)
            {
                a(children[index], index);
            }
        }

        internal void a(MathNode parent)
        {
            b = parent;
            foreach (MathNode child in a___)
            {
                if (child != null)
                {
                    child.a(b);
                }
            }
        }

        public void InsertRange(int index, MathNode[] newNodes)
        {
            if (index >= a___.Count)
            {
                a___.AddRange(new MathNode[index - a___.Count + newNodes.Length]);
            }
            else
            {
                a___.InsertRange(index, new MathNode[newNodes.Length]);
            }
            for (int itemIndex = 0; itemIndex < newNodes.Length; itemIndex++)
            {
                a(newNodes[itemIndex], index + itemIndex);
            }
        }

        public void RemoveRange(int index, int count)
        {
            for (int itemIndex = index; itemIndex < index + count; itemIndex++)
            {
                a(null, itemIndex);
            }
            a___.RemoveRange(index, count);
        }

        [System.Runtime.CompilerServices.SkipLocalsInit]
        private void a(int index)
        {
            if (b == null || b.Descriptor == null || !b.IsNary)
            {
                return;
            }
            if (index < a___.Count)
            {
                return;
            }
            a___.AddRange(new MathNode[index - a___.Count + 1]);
        }

        private sealed partial class b_
        {
            [System.Diagnostics.DebuggerHidden]
            public b_(int state)
            {
                a_ = state;
            }

            bool System.Collections.IEnumerator.MoveNext()
            {
                int state = a_;
                MathNode.a_ list = c;
                if (state != 0)
                {
                    if (state == 1)
                    {
                        // Mathcad branches state 1 to its increment block.
                        goto Resume;
                    }

                    return false;
                }

                a_ = -1;
                d_ = 0;
                // Mathcad initializes the index before entering its bottom-tested count check.
                goto Check;

                // Mathcad emits the item load before the bottom-tested list-count branch.
                Yield:
                    b__ = list.a___[d_];
                    a_ = 1;
                    return true;

                // Mathcad resumes by incrementing the saved index before the count check.
                Resume:
                    a_ = -1;
                    int nextIndex = d_ + 1;
                    d_ = nextIndex;

                // Mathcad places the count check after the item body.
                Check:
                    if (d_ < list.a___.Count)
                    {
                        // Mathcad branches back to the item load while the index is in range.
                        goto Yield;
                    }

                return false;
            }

            [System.Diagnostics.DebuggerHidden]
            void System.IDisposable.Dispose() => a_ = -2;

            [System.Diagnostics.DebuggerHidden]
            void System.Collections.IEnumerator.Reset() => throw new NotSupportedException();

            [System.Diagnostics.DebuggerHidden]
            MathNode System.Collections.Generic.IEnumerator<MathNode>.Current => b__;

            [System.Diagnostics.DebuggerHidden]
            object System.Collections.IEnumerator.Current => b__;
        }
    }
}

public partial class MathNode
{
    public void AutoLabelIdDescendants(Quire.Controls.Core.IdLabels idLabel)
    {
        if (InfoType == typeof(IdentifierNodeInfo))
        {
            IdentifierNodeInfo identifierNodeInfo = NodeInfo as IdentifierNodeInfo;
            if (!identifierNodeInfo.IdLabel.HasValue)
            {
                identifierNodeInfo.IdLabel = idLabel;
            }
            return;
        }
        for (int childIndex = 0; childIndex < Children.Count; childIndex++)
        {
            if (Array.IndexOf(ProhibitedAutoLabelIdDescendants, childIndex) >= 0)
            {
                Children[childIndex].ForceUnlabeledIdDescendantsToHaveLabelNone();
            }
            else
            {
                Children[childIndex].AutoLabelIdDescendants(idLabel);
            }
        }
    }

    public void AllowIdDescendantsLabelNoneBasedOnContext()
    {
        for (int childIndex = 0; childIndex < Children.Count; childIndex++)
        {
            if (!Descriptor.IsNonLabeledIdDescendantAllowed(childIndex))
            {
                Children[childIndex].ForceUnlabeledIdDescendantsToHaveLabelNone();
            }
            else
            {
                Children[childIndex].AllowIdDescendantsLabelNoneBasedOnContext();
            }
        }
    }

    public void ForceUnlabeledIdDescendantsToHaveLabelNone()
    {
        if (NodeInfo is IdentifierNodeInfo { IdLabel: null } identifierNodeInfo)
        {
            identifierNodeInfo.IdLabel = Quire.Controls.Core.IdLabels.None;
        }
        foreach (MathNode child in Children)
        {
            child.ForceUnlabeledIdDescendantsToHaveLabelNone();
        }
    }

    public Panacea MediateParentRestriction(string parentName, int indexInParent)
    {
        MathNodeDescriptor descriptor = Parent.Descriptor;
        indexInParent = Parent.a(indexInParent, ref descriptor);
        return d__.MediateParentRestriction(descriptor.DescriptorName, indexInParent);
    }

    public void InsertChildren(int index, params MathNode[] newNodes)
    {
        Children.InsertRange(index, newNodes);
    }

    public void RemoveChildren(int index, int count)
    {
        Children.RemoveRange(index, count);
    }

    public void UpdateChildren(int index, int count, params MathNode[] newNodes)
    {
        RemoveChildren(index, count);
        InsertChildren(index, newNodes);
    }

    public void MergeNode(MathNode anotherNode)
    {
        InsertChildren(ChildCount, anotherNode.Children.ToArray());
    }

    private void a(string label)
    {
        if (label == null || (!Quire.Native.PtcEquationEditor.e.b.IsMatch(label) && label != string.Empty))
        {
            throw new MathNodeInvalidLabelException("Labels must conform to the Euclid I mean Spirit identifier rules", "value");
        }
    }

    private bool b(out Panacea panacea, int indexInParent)
    {
        panacea = null;
        if (d() && a(out panacea, indexInParent) && d(out panacea) && b(out panacea) && c(out panacea))
        {
            return c();
        }
        return false;
    }

    private bool d()
    {
        if (!CarriesValue || ValidValueRegex == null)
        {
            return true;
        }
        if (ValidValueRegex.IsMatch(NodeInfoValueAsString))
        {
            return true;
        }
        if (ValueFixer != null)
        {
            StringValueNodeInfo stringValueNodeInfo = (StringValueNodeInfo)NodeInfo;
            string cleanedValue = ValueFixer.CleanValue(stringValueNodeInfo.Value);
            if (ValidValueRegex.IsMatch(cleanedValue))
            {
                stringValueNodeInfo.Value = cleanedValue;
                return true;
            }
        }
        return false;
    }

    private bool d(out Panacea panacea)
    {
        panacea = null;
        List<string> childNames = new List<string>();
        foreach (MathNode child in Children)
        {
            if (child == null)
            {
                return false;
            }
            childNames.Add(child.DescriptorName);
        }
        panacea = MitigateChildPatternProhibition(childNames);
        if (panacea != null)
        {
            return false;
        }
        for (int childIndex = 0; childIndex < childNames.Count; childIndex++)
        {
            if (!IsChildAllowed(childNames[childIndex], childIndex))
            {
                panacea = MediateChildInsertionDispute(childNames[childIndex], childIndex);
                return false;
            }
        }
        return a(out panacea);
    }

    private bool a(out Panacea panacea, int indexInParent)
    {
        panacea = null;
        if (Parent == null)
        {
            return true;
        }
        if (!IsParentAllowed(Parent.DescriptorName, indexInParent))
        {
            panacea = MediateParentRestriction(Parent.DescriptorName, indexInParent);
            return false;
        }
        return true;
    }

    private bool c()
    {
        if (!Descriptor.RestrictsDescendants && !Descriptor.ProhibitsDescendants)
        {
            return true;
        }
        for (int childIndex = 0; childIndex < Children.Count; childIndex++)
        {
            if (!Children[childIndex].a(childIndex, Descriptor))
            {
                return false;
            }
        }
        return true;
    }

    private bool c(out Panacea panacea)
    {
        panacea = null;
        if (!Descriptor.RestrictsAncestors)
        {
            return true;
        }
        IList<Pair<string, int>> ancestors = new List<Pair<string, int>>();
        int indexInParent = IndexInParent;
        MathNode parent = Parent;
        while (!parent.IsRoot)
        {
            ancestors.Add(new Pair<string, int>(parent.DescriptorName, indexInParent));
            indexInParent = parent.IndexInParent;
            parent = parent.Parent;
        }
        if (!Descriptor.IsAncestorTreeAllowed(ancestors))
        {
            panacea = MediateAncestorRestriction(ancestors);
            return false;
        }
        return true;
    }

    private bool b(out Panacea panacea)
    {
        panacea = null;
        if (!MathNodeSettings.Instance.AutoLabelIds)
        {
            return true;
        }
        for (int childIndex = 0; childIndex < Children.Count; childIndex++)
        {
            if (!Descriptor.IsNonLabeledIdDescendantAllowed(childIndex) && Children[childIndex].b())
            {
                panacea = Descriptor.MediateNonLabeledIdDescendantProhibition(childIndex);
                return false;
            }
        }
        return true;
    }

    private bool a(out Panacea panacea)
    {
        panacea = null;
        for (int childIndex = 0; childIndex < Children.Count; childIndex++)
        {
            if (!Descriptor.IsNonLabeledIdChildAllowed(childIndex) && Children[childIndex].a() &&
                DefaultDescriptorTable.Default.IDLabelMapDictionary.ContainsKey((Children[childIndex].NodeInfo as IdentifierNodeInfo).Value.Text))
            {
                panacea = Descriptor.MediateNonLabeledIdChildProhibition(childIndex);
                return false;
            }
        }
        return true;
    }

    private bool b()
    {
        if (InfoType == typeof(IdentifierNodeInfo) && !(NodeInfo as IdentifierNodeInfo).IdLabel.HasValue)
        {
            return true;
        }
        foreach (MathNode child in Children)
        {
            if (child.b())
            {
                return true;
            }
        }
        return false;
    }

    protected bool a()
    {
        if (InfoType == typeof(IdentifierNodeInfo) && !(NodeInfo as IdentifierNodeInfo).IdLabel.HasValue)
        {
            return true;
        }
        return false;
    }

    private bool a(int childIndex, MathNodeDescriptor descriptor)
    {
        if (!descriptor.IsDescendentAllowed(Descriptor.DescriptorName, childIndex))
        {
            return false;
        }
        foreach (MathNode child in Children)
        {
            if (!child.a(childIndex, descriptor))
            {
                return false;
            }
        }
        return true;
    }

    public MathNodeDescriptor Descriptor
    {
        get => d__;
        set
        {
            DelegateFunction0<bool> apply = () =>
            {
                d__ = value;
                NodeInfo = CreateNodeInfo(d__.InfoType, NodeInfo);
                return true;
            };
            if (CommandScope.CanUndoTreeOperations)
            {
                MathNodeDescriptor oldDescriptor = d__;
                INodeInfo oldNodeInfo = h__;
                Delegate0 undo = () =>
                {
                    d__ = oldDescriptor;
                    NodeInfo = oldNodeInfo;
                };
                CommandBuffer.Execute("Set node descriptor", apply, undo);
            }
            else
            {
                apply();
            }
        }
    }

    public MathNode Clone()
    {
        MathNode[] children = new MathNode[Children.Count];
        for (int index = 0; index < children.Length; index++)
        {
            children[index] = Children[index].Clone();
        }
        return new MathNode(Descriptor, children)
        {
            Label = Label,
            NodeInfo = (INodeInfo)(NodeInfo == null ? null : NodeInfo.Clone()),
            Algorithm = Algorithm,
            AlgorithmOptions = AlgorithmOptions.Clone(),
            IsAlternateFormPairNary = IsAlternateFormPairNary
        };
    }

    object ICloneable.Clone() => Clone();

    private sealed partial class f_
    {
        internal bool b()
        {
            a_.a__ = b_;
            return true;
        }

        internal void a() => a_.a__ = c;
    }
}

public partial class MathNode
{
    partial class d_
    {
        [MirrorName("a")]
        public string a_;

        internal bool a(MathNode node) => node.DescriptorName == a_;
    }
}

public partial class MathNode
{
    [MirrorVerified("Release IL")]
    public bool ContainsOrIs(string mathNodeName)
    {
        d_ closure = new d_();
        closure.a_ = mathNodeName;
        return WalkSubTree().Any(closure.a);
    }

    [MirrorVerified("Release IL")]
    public void AutoLabelID()
    {
        if (InfoType == typeof(IdentifierNodeInfo))
        {
            IdentifierNodeInfo identifierNodeInfo = NodeInfo as IdentifierNodeInfo;
            if (!identifierNodeInfo.IdLabel.HasValue)
            {
                IDictionary<string, IdLabels> idLabelMap = DefaultDescriptorTable.Default.IDLabelMapDictionary;
                string identifierText = identifierNodeInfo.Value.Text;
                if (idLabelMap.ContainsKey(identifierText))
                {
                    identifierNodeInfo.IdLabel = idLabelMap[identifierText];
                }
            }
        }
    }

    [MirrorVerified("Release IL")]
    public Panacea MediateChildInsertionDispute(string childName, int childIndex)
    {
        MathNodeDescriptor descriptor = d__;
        int normalizedChildIndex = a(childIndex, ref descriptor);
        Panacea panacea = descriptor.MediateChildInsertionDispute(childName, normalizedChildIndex);
        if (panacea is IChildHandlerPanacea childHandler && childHandler.ChildIndex != childIndex)
        {
            childHandler = childHandler.Clone();
            childHandler.ChildIndex = childIndex;
            panacea = childHandler as Panacea;
        }
        return panacea;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    [MirrorVerified("Release IL")]
    public bool CheckIsMultiline(bool stopAtMonoline)
    {
        // Materialize the boolean condition so Roslyn emits Mathcad's ceq before the short-circuit merge.
        if (((stopAtMonoline && d__.LineSpan == LineSpan.MonoLine) || d__.LineSpan == LineSpan.None) is true)
        {
            return false;
        }
        if (LineSpan == LineSpan.SplitLine)
        {
            return true;
        }
        if (!Children[0].CheckIsMultiline(stopAtMonoline))
        {
            return Children[1].CheckIsMultiline(stopAtMonoline);
        }
        return true;
    }

    [MirrorVerified("Release IL")]
    public override string ToString()
    {
        string expression;
        try
        {
            expression = SExpression;
        }
        catch (Exception)
        {
            expression = string.Format("No S-exp; label = {0}", Label);
        }
        return string.Format("{0}: SExpression = {1}", DescriptorName, expression);
    }

    [MirrorVerified("Release IL")]
    internal av e() => a(IndexInParent);

    [MirrorVerified("Release IL")]
    internal av a(int childIndex)
    {
        av result = av.a_;
        int childCount = Children.Count;
        Panacea panacea;
        for (int currentIndex = 0; currentIndex < childCount; currentIndex++)
        {
            MathNode child = Children[currentIndex];
            if (child != null)
            {
                result = av.a(result, child.a(currentIndex));
            }
        }
        if (!b(out panacea, childIndex))
        {
            result = av.a(result, new av(false, new au[] { new au(this, panacea) }));
        }
        return result;
    }

    [MirrorVerified("Release IL")]
    internal int h()
    {
        int index = 0;
        foreach (MathNode node in RootNode.g())
        {
            if (node == this)
            {
                return index;
            }
            index++;
        }
        throw new InvalidOperationException("Logic Error: somehow this node was not in the tree list of the root of this node!");
    }

    [System.Runtime.CompilerServices.IteratorStateMachine(typeof(h_))]
    private IEnumerable<MathNode> g() => new h_(-2) { d_ = this };

    [System.Runtime.CompilerServices.IteratorStateMachine(typeof(g_))]
    public IEnumerable<MathNode> WalkSubTree() => new g_(-2) { d_ = this };

    private sealed partial class g_
    {
        [MirrorStub]
        [MirrorBlocked("Mathcad calls MathNode.get_Children on captured field d with call; Roslyn emits callvirt for the reference receiver; see docs/mirror/work/equationeditor-callvirt-finding.md and docs/mirror/work/dotfuscator-evidence.md")]
        bool System.Collections.IEnumerator.MoveNext() => throw MirrorStub.NotImplemented();

        void System.IDisposable.Dispose()
        {
            int state = a_;
            if (unchecked((uint)(state - -4)) <= 1u || state == 2)
            {
                try
                {
                    if (state != -4 && state != 2)
                    {
                        // The IL leaves past the inner finally for states other than -4 and 2.
                        goto Clear; // lint-ok: Mathcad leaves past the inner finally for intermediate states.
                    }

                    try
                    {
                    }
                    finally
                    {
                        a();
                    }
                }
                finally
                {
                    b();
                }
            }

        Clear: // lint-ok: Mathcad resets the iterator after both cleanup finally blocks.
            e = null;
            f_ = null;
            a_ = -2;
        }

        [System.Diagnostics.DebuggerHidden]
        public g_(int state)
        {
            a_ = state;
            c_ = Environment.CurrentManagedThreadId;
        }

        private void b()
        {
            a_ = -1;
            if (e != null)
            {
                e.Dispose();
            }
        }

        private void a()
        {
            a_ = -3;
            if (f_ != null)
            {
                f_.Dispose();
            }
        }

        [System.Diagnostics.DebuggerHidden]
        void System.Collections.IEnumerator.Reset() => throw new NotSupportedException();

        [System.Diagnostics.DebuggerHidden]
        IEnumerator<MathNode> IEnumerable<MathNode>.GetEnumerator()
        {
            g_ enumerator;
            if (a_ == -2 && c_ == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                enumerator = this;
            }
            else
            {
                enumerator = new g_(0);
                enumerator.d_ = d_;
            }
            return enumerator;
        }

        // Mathcad's non-generic enumerator calls this factory directly with call.
        private IEnumerator<MathNode> h()
        {
            g_ enumerator;
            if (a_ == -2 && c_ == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                enumerator = this;
            }
            else
            {
                enumerator = new g_(0);
                enumerator.d_ = d_;
            }
            return enumerator;
        }

        [System.Diagnostics.DebuggerHidden]
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => h();

        [System.Diagnostics.DebuggerHidden]
        MathNode System.Collections.Generic.IEnumerator<MathNode>.Current => b_;

        [System.Diagnostics.DebuggerHidden]
        object System.Collections.IEnumerator.Current => b_;
    }

    private sealed partial class h_
    {
        [MirrorStub]
        [MirrorBlocked("Mathcad calls MathNode.get_Children on captured field d with call; Roslyn emits callvirt for the reference receiver; see docs/mirror/work/equationeditor-callvirt-finding.md and docs/mirror/work/dotfuscator-evidence.md")]
        bool System.Collections.IEnumerator.MoveNext() => throw MirrorStub.NotImplemented();

        void System.IDisposable.Dispose()
        {
            int state = a_;
            if (unchecked((uint)(state - -4)) <= 1u || state == 2)
            {
                try
                {
                    if (state != -4 && state != 2)
                    {
                        // The IL leaves past the inner finally for states other than -4 and 2.
                        goto Clear; // lint-ok: Mathcad leaves past the inner finally for intermediate states.
                    }

                    try
                    {
                    }
                    finally
                    {
                        a();
                    }
                }
                finally
                {
                    b();
                }
            }

        Clear: // lint-ok: Mathcad resets the iterator after both cleanup finally blocks.
            e = null;
            f_ = null;
            a_ = -2;
        }

        [System.Diagnostics.DebuggerHidden]
        public h_(int state)
        {
            a_ = state;
            c_ = Environment.CurrentManagedThreadId;
        }

        private void b()
        {
            a_ = -1;
            if (e != null)
            {
                e.Dispose();
            }
        }

        private void a()
        {
            a_ = -3;
            if (f_ != null)
            {
                f_.Dispose();
            }
        }

        [System.Diagnostics.DebuggerHidden]
        void System.Collections.IEnumerator.Reset() => throw new NotSupportedException();

        [System.Diagnostics.DebuggerHidden]
        IEnumerator<MathNode> IEnumerable<MathNode>.GetEnumerator()
        {
            h_ enumerator;
            if (a_ == -2 && c_ == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                enumerator = this;
            }
            else
            {
                enumerator = new h_(0);
                enumerator.d_ = d_;
            }
            return enumerator;
        }

        // Mathcad's non-generic enumerator calls this factory directly with call.
        private IEnumerator<MathNode> h()
        {
            h_ enumerator;
            if (a_ == -2 && c_ == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                enumerator = this;
            }
            else
            {
                enumerator = new h_(0);
                enumerator.d_ = d_;
            }
            return enumerator;
        }

        [System.Diagnostics.DebuggerHidden]
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => h();

        [System.Diagnostics.DebuggerHidden]
        [MirrorVerified("Release IL")]
        MathNode System.Collections.Generic.IEnumerator<MathNode>.Current => b_;

        object System.Collections.IEnumerator.Current => b_;
    }

    private sealed partial class i_
    {
        [MirrorStub]
        [MirrorBlocked("Mathcad calls MathNode.get_Children on captured field d with call; Roslyn emits callvirt for this reference receiver; see docs/mirror/work/equationeditor-callvirt-finding.md and docs/mirror/work/dotfuscator-evidence.md")]
        bool System.Collections.IEnumerator.MoveNext() => throw MirrorStub.NotImplemented();

        void System.IDisposable.Dispose()
        {
            int state = a_;
            if (unchecked((uint)(state - -4)) <= 1u || state == 2)
            {
                try
                {
                    if (state != -4 && state != 2)
                    {
                        // The IL leaves past the inner finally for states other than -4 and 2.
                        goto Clear; // lint-ok: Mathcad leaves past the inner finally for intermediate states.
                    }

                    try
                    {
                    }
                    finally
                    {
                        a();
                    }
                }
                finally
                {
                    b();
                }
            }

        Clear: // lint-ok: Mathcad resets the iterator after both cleanup finally blocks.
            e = null;
            f_ = null;
            a_ = -2;
        }

        [System.Diagnostics.DebuggerHidden]
        public i_(int state)
        {
            a_ = state;
            c_ = Environment.CurrentManagedThreadId;
        }

        private void b()
        {
            a_ = -1;
            if (e != null)
            {
                e.Dispose();
            }
        }

        private void a()
        {
            a_ = -3;
            if (f_ != null)
            {
                f_.Dispose();
            }
        }
        [System.Diagnostics.DebuggerHidden]
        void System.Collections.IEnumerator.Reset() => throw new NotSupportedException();

        [System.Diagnostics.DebuggerHidden]
        IEnumerator<MathNode> IEnumerable<MathNode>.GetEnumerator()
        {
            i_ enumerator;
            if (a_ == -2 && c_ == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                enumerator = this;
            }
            else
            {
                enumerator = new i_(0);
                enumerator.d_ = d_;
            }
            return enumerator;
        }

        // Mathcad's non-generic enumerator calls this factory directly with call.
        private IEnumerator<MathNode> h()
        {
            i_ enumerator;
            if (a_ == -2 && c_ == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                enumerator = this;
            }
            else
            {
                enumerator = new i_(0);
                enumerator.d_ = d_;
            }
            return enumerator;
        }

        [System.Diagnostics.DebuggerHidden]
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => h();

        [System.Diagnostics.DebuggerHidden]
        MathNode System.Collections.Generic.IEnumerator<MathNode>.Current => b_;

        [System.Diagnostics.DebuggerHidden]
        object System.Collections.IEnumerator.Current => b_;
    }
}
