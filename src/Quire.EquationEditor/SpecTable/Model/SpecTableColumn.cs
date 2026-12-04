#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Quire.Core;
using Quire.EquationEditor.Equation;
using Quire.EquationEditor.Tree;
using Quire.Mirror;
using Quire.Undo;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.SpecTable.Model;

// The whole SpecTableColumn layout in Mathcad IL order: fields, then methods and accessors, then the nested classes.
// Unfinished members are placeholders with [MirrorStub] and [MirrorBlocked], which the gate reports as unfinished.
public partial class SpecTableColumn
{
    [MirrorVerified("Release IL")]
    [MirrorName("a")]
    private readonly IEquationModel a__;

    [MirrorVerified("Release IL")]
    [MirrorName("b")]
    private readonly IEquationModel b__;

    [MirrorVerified("Release IL")]
    [MirrorName("c")]
    private readonly List<IEquationModel> c__;

    [MirrorVerified("Release IL")]
    [MirrorName("d")]
    private readonly Delegate1<IEquationModel> d__;

    [MirrorVerified("Release IL")]
    private List<Pair<IEquationModel, uint>> e;

    [MirrorVerified("Release IL")]
    private bool f;

    [MirrorVerified("Release IL")]
    private IEquationModel g;

    [MirrorVerified("Release IL")]
    private bool h;

    [MirrorVerified("Release IL")]
    public SpecTableColumn() : this(null, 1, false) { }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: constructor stores before the base call")]
    public SpecTableColumn(Delegate1<IEquationModel> cellCreatedCallback, int dataCells, bool inCustomInitialization = false) { }

    [MirrorVerified("Release IL")]
    public IColumnMemento CreateMemento() => new ColumnMemento(this);

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished")]
    public void RestoreMemento(ColumnMemento columnMemento) => throw MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished")]
    private void a(IList<IEquationModel> cells) => throw MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    public string GetHeaderSExpression() => a__.EquationSExpression;

    [MirrorVerified("Release IL")]
    public string GetScaleSExpression() => b__.EquationSExpression;

    [MirrorVerified("Release IL")]
    public string GetDataSExpression()
    {
        string[] array = new string[c__.Count];
        for (int i = 0; i < c__.Count; i++)
        {
            array[i] = c__[i].EquationSExpression;
        }
        return string.Join(" ", array);
    }

    [MirrorVerified("Release IL")]
    public IEquationModel Header => a__;

    [MirrorVerified("Release IL")]
    public IEquationModel ScalingFactor => b__;

    [MirrorVerified("Release IL")]
    public IEnumerable<IEquationModel> Data => c__;

    [MirrorVerified("Release IL")]
    public int CellCount => c__.Count + 2;

    [MirrorVerified("Release IL")]
    public string Rl => SpecTableColumnToRlTransform.Default.Transform(this, out e);

    [MirrorVerified("Release IL")]
    public int DataCellCount => c__.Count;

    [MirrorVerified("Release IL")]
    public static string GetSExpression(ISpecTableColumn column)
    {
        if (column == null)
        {
            throw new ArgumentNullException(nameof(column));
        }
        return column.SExpression;
    }

    // Mathcad formats these with string.Format; an interpolated string would call DefaultInterpolatedStringHandler.
    [MirrorVerified("Release IL")]
    public string SExpression => string.Format("(:= {0} {1})", Header.EquationSExpression, GetAllValuesScaledSExpression);

    [MirrorVerified("Release IL")]
    public string GetAllValuesScaledSExpression
    {
        get
        {
            int count = c__.Count;
            string arg = count == 1 ? c__[0].EquationSExpression : string.Format("(@MATRIX {0} 1 {1})", count, GetDataSExpression());
            return string.Format("(@SCALE {0} {1})", arg, GetScaleSExpression());
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished")]
    public XmlNode EquationXmlNode { get => throw MirrorStub.NotImplemented(); set => throw MirrorStub.NotImplemented(); }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished")]
    private void a(XmlNode node, XmlNamespaceManager namespaces) => throw MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished")]
    private XmlNode a(string namespaceUri) => throw MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    public void SetRestrictedReadonly(bool isRestrictedReadonly)
    {
        Header.IsRestrictedReadOnly = isRestrictedReadonly;
        ScalingFactor.IsRestrictedReadOnly = isRestrictedReadonly;
        foreach (IEquationModel cell in Data)
        {
            cell.IsRestrictedReadOnly = isRestrictedReadonly;
        }
    }

    [MirrorVerified("Release IL")]
    public bool IsEmpty => this.All(c_.c ?? (c_.c = c_.a_.b));

    [MirrorVerified("Release IL")]
    public void AddCell() => InsertDataCell(c__.Count);

    [MirrorVerified("Release IL")]
    private void c()
    {
        for (int i = DataCellCount - 1; i >= 0; i--)
        {
            a(i);
        }
    }

    [MirrorVerified("Release IL")]
    public IEquationModel GetCell(int index)
    {
        if (index < 0 || index >= CellCount)
        {
            return null;
        }
        switch (index)
        {
            case 0:
                return a__;
            case 1:
                return b__;
            default:
                return c__[index - 2];
        }
    }

    [MirrorVerified("Release IL")]
    public IEquationModel GetDataCell(int index) => c__[index];

    [MirrorVerified("Release IL")]
    public void InsertDataCell(int indexToInsert)
    {
        if (indexToInsert < 0 || indexToInsert > c__.Count)
        {
            throw new ArgumentOutOfRangeException("indexToInsert");
        }

        CommandBuffer.Execute(new a_(this, indexToInsert));
    }

    [MirrorVerified("Release IL")]
    public void RemoveDataCell(int index)
    {
        if (index < 0 || index >= DataCellCount)
        {
            throw new ArgumentOutOfRangeException("index");
        }

        CommandBuffer.Execute(new b_(this, index));
    }

    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    private void c(IEquationModel cell)
    {
        if (d__ != null)
        {
            d__.Invoke(cell);
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: iterator")]
    public IEnumerator<IEquationModel> GetEnumerator() => throw MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished")]
    IEnumerator IEnumerable.GetEnumerator() => throw MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    public bool IsExpressionValueModified
    {
        [System.Runtime.CompilerServices.SkipLocalsInit]
        get
        {
            if (b() || Header.IsExpressionValueModified || ScalingFactor.IsExpressionValueModified)
            {
                return true;
            }

            if (c__.Find(c_.d ?? (c_.d = c_.a_.a)) != null)
            {
                return true;
            }

            return false;
        }
    }

    [MirrorVerified("Release IL")]
    public void ClearIsExpressionValueModified()
    {
        a(false);
        Header.IsExpressionValueModified = false;
        ScalingFactor.IsExpressionValueModified = false;
        foreach (IEquationModel datum in Data)
        {
            datum.IsExpressionValueModified = false;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    public IEquationModel ErrorCell => g;

    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    private void b(IEquationModel value) => g = value;

    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    private bool b() => f;

    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    private void a(bool value)
    {
        if (value)
        {
            a();
        }
        f = value;
    }

    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    private void a()
    {
        if (ErrorCell != null)
        {
            ErrorCell.HandleError(null, 0);
        }
        b(null);
    }

    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    public void HandleError(Quire.Calculation.Core.EngineError calculationError)
    {
        a();
        if (calculationError != null)
        {
            if (calculationError.NodeHandle < 1 || calculationError.NodeHandle > e.Count)
            {
                return;
            }
            b(e[(int)calculationError.NodeHandle - 1].First);
            uint second = e[(int)calculationError.NodeHandle - 1].Second;
            if (ErrorCell.FindChildWithMatchingId(second) == null)
            {
                b(null);
            }
            if (ErrorCell != null)
            {
                calculationError.NodeHandle = second;
                ErrorCell.HandleError(calculationError, 0);
            }
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    private void a(IEquationModel cell, int index)
    {
        cell.ExpressionValueChanged += a;
        a(true);
        c__.Insert(index, cell);
        c(cell);
    }

    [MirrorVerified("Release IL")]
    private IEquationModel a(int index)
    {
        IEquationModel equationModel = c__[index];
        a(true);
        equationModel.ExpressionValueChanged -= a;
        c__.RemoveAt(index);
        return equationModel;
    }

    [MirrorVerified("Release IL")]
    public void Dispose()
    {
        a__.ExpressionValueChanged -= a;
        b__.ExpressionValueChanged -= a;
        c();
    }

    [MirrorVerified("Release IL")]
    public bool InCustomInitialization
    {
        get
        {
            DebugTools.DevAssert(Data == null || Data.All(a), null);
            return h;
        }
        set
        {
            // Release IL reads the captured value through the closure at every use, so the closure is the only source here.
            d_ closure = new d_();
            closure.a_ = value;
            if (h == closure.a_)
            {
                return;
            }

            h = closure.a_;
            if (Header != null)
            {
                Header.InCustomInitialization = closure.a_;
            }

            if (ScalingFactor != null)
            {
                ScalingFactor.InCustomInitialization = closure.a_;
            }

            if (Data != null)
            {
                Data.Each(closure.a);
            }
        }
    }

    [MirrorVerified("Release IL")]
    private void a(int index, IEquationModel equationModel) => a(equationModel, index);

    [MirrorVerified("Release IL")]
    private bool a(IEquationModel cell) => cell.InCustomInitialization == h;

    private partial class a_ : global::Quire.Undo.IUndoableCommand
    {
        [MirrorVerified("Release IL")]
        private readonly SpecTableColumn a;

        [MirrorVerified("Release IL")]
        private readonly int b;

        [MirrorVerified("Release IL")]
        private IEquationModel c;

        [MirrorVerified("Release IL")]
        public string Name => "Insert Data Cell into Spec Table";

        [MirrorVerified("Release IL")]
        public a_(SpecTableColumn column, int index)
        {
            a = column;
            b = index;
        }

        [MirrorVerified("Release IL")]
        public bool Do()
        {
            if (c == null)
            {
                IEquationModel equationModel = new EquationModel
                {
                    AllowExpressionsOnly = true,
                    IsMathFormatHandledLocally = false,
                    InCustomInitialization = a.InCustomInitialization
                };
                equationModel.Root.Descriptor = DefaultDescriptorTable.Default["SPEC_TABLE_CELL"];
                c = equationModel;
            }

            a.a(c, b);
            return true;
        }

        [MirrorVerified("Release IL")]
        public void Undo() => c = a.a(b);

        [MirrorVerified("Release IL")]
        public void Redo() => Do();
    }

    private partial class b_ : global::Quire.Undo.IUndoableCommand
    {
        [MirrorVerified("Release IL")]
        private readonly SpecTableColumn a;

        [MirrorVerified("Release IL")]
        private readonly int b;

        [MirrorVerified("Release IL")]
        private IEquationModel c;

        // Release IL calls string.Format with a boxed index; an interpolated string compiles to a handler instead.
        [MirrorVerified("Release IL")]
        public string Name => string.Format("Remove spec table data cell at index {0}", b);

        [MirrorVerified("Release IL")]
        public b_(SpecTableColumn column, int index)
        {
            a = column;
            b = index;
        }

        [MirrorVerified("Release IL")]
        public bool Do()
        {
            c = a.a(b);
            return true;
        }

        [MirrorVerified("Release IL")]
        public void Undo() => a.a(c, b);

        [MirrorVerified("Release IL")]
        public void Redo() => Do();
    }

    private sealed partial class c_
    {
        [MirrorVerified("Release IL")]
        [MirrorName("a")]
        public static readonly c_ a_ = new c_();

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorName("b")]
        public static Func<Quire.Native.PtcEquationEditor.k, IEquationModel> b_;

        [global::Quire.Mirror.MirrorStub]
        public static Func<IEquationModel, bool> c;

        [global::Quire.Mirror.MirrorStub]
        public static Predicate<IEquationModel> d;

        [MirrorVerified("Release IL")]
        public c_() { }

        [MirrorVerified("Release IL")]
        internal IEquationModel a(k first) => first.a();

        [MirrorVerified("Release IL")]
        internal bool b(IEquationModel cell) => cell.EquationRoot.IsPlaceholder;

        [MirrorVerified("Release IL")]
        internal bool a(IEquationModel equationModel) => equationModel.IsExpressionValueModified;
    }

    private sealed partial class d_
    {
        [MirrorVerified("Release IL")]
        public d_() { }

        [MirrorName("a")]
        [MirrorVerified("Release IL")]
        public bool a_;

        [MirrorVerified("Release IL")]
        internal void a(IEquationModel cell)
        {
            cell.InCustomInitialization = a_;
        }
    }

    private sealed partial class e_
    {
        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorName("a")]
        private int a_;

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorName("b")]
        private IEquationModel b_;

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorName("c")]
        public SpecTableColumn c_;

        [global::Quire.Mirror.MirrorStub]
        private IEnumerator<IEquationModel> d;

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("unfinished: iterator")]
        public e_(int state) { }

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("unfinished")]
        void IDisposable.Dispose() => throw MirrorStub.NotImplemented();

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("unfinished: iterator")]
        bool IEnumerator.MoveNext() => throw MirrorStub.NotImplemented();

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("unfinished")]
        private void a() => throw MirrorStub.NotImplemented();

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("unfinished")]
        void IEnumerator.Reset() => throw MirrorStub.NotImplemented();

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("unfinished")]
        IEquationModel IEnumerator<IEquationModel>.Current => throw MirrorStub.NotImplemented();

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("unfinished")]
        object IEnumerator.Current => throw MirrorStub.NotImplemented();
    }
}
