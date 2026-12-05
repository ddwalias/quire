using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Quire.Core;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree;

public partial class ComboBoxInputControlData
{
    [MirrorName("a")]
    private readonly ComboBoxMathCreator a__ = ComboBoxMathCreator.Default;

    [MirrorName("b")]
    private readonly int b__;

    private int d;

    private List<MathNode> e;

    public int Rows => b__;

    public int SelectedRowId
    {
        get => d;
        [System.Runtime.CompilerServices.SkipLocalsInit]
        set => d = DebugTools.DevAssert(value >= 0 && value < Rows, null).Failed ? (value % Rows + Rows) % Rows : value;
    }

    public IList<string> Titles => e.Select(a_.f_ ?? (a_.f_ = a_.a__.i)).ToList();

    public IList<ValueTuple<string, IList<string>>> GroupByRows => Titles.Select(new Func<string, int, ValueTuple<string, IList<string>>>(a)).ToList();

    IList<string> IComboBoxInputControlDataAdapter.Units => Units?.Select(a_.h_ ?? (a_.h_ = a_.a__.g)).ToList();

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public ComboBoxInputControlData()
        : this(1, 1, 0, null, string.Empty.Yield(), string.Empty.Yield(), string.Empty.Yield())
    {
        DebugTools.DevAssert(IsValid(), null);
    }

    private ComboBoxInputControlData(int rows, int cols, int selectedId, string tableTitle, IEnumerable<string> titles, IEnumerable<string> units, IEnumerable<string> values, IStringToComboBoxMathTransformer transformer = null)
    {
        if (DebugTools.DevAssert(Math.Max(rows, cols) < int.MaxValue, $"{rows},  {cols}").Failed)
        {
            return;
        }

        if (transformer != null)
        {
            a__ = new ComboBoxMathCreator(transformer);
        }

        b__ = rows;
        c = cols;
        e = titles == null ? new List<MathNode>() : titles.Select(a__.CreateStringMathNode).ToList();
        f = values.IsNullOrEmpty() ? new List<MathNode>() : values.Select(a__.CreateValueMath).ToList();
        g = units.IsNullOrEmpty() ? new List<MathNode>() : units.Select(a__.CreateUnitMath).ToList();
        SelectedRowId = selectedId;
        h = tableTitle ?? string.Empty;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public ComboBoxInputControlData(ComboBoxInputControlData other)
        : this(other.Rows, other.Cols, other.SelectedRowId, other.TableTitle, other.e.ToList(), other.Units.ToList(), other.Values.ToList())
    {
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public ComboBoxInputControlData(IComboBoxInputControlDataAdapter data)
    {
        b__ = data.GroupByRows.Count;
        c = data.Units.Count;
        e = data.GroupByRows.Select(b).ToList();
        f = data.GroupByRows.SelectMany(a).ToList();
        g = data.Units.Select(a__.CreateUnitMath).ToList();
        SelectedRowId = data.SelectedValueRow;
        h = data.TableTitle;
    }

    private ComboBoxInputControlData(int rows, int cols, int selectedId, string tableTitle, IEnumerable<MathNode> titles, IEnumerable<MathNode> units, IEnumerable<MathNode> values)
    {
        if (DebugTools.DevAssert(Math.Max(rows, cols) < int.MaxValue, $"{rows},  {cols}").Failed)
        {
            return;
        }

        b__ = rows;
        c = cols;
        e = titles == null ? new List<MathNode>() : titles.ToList();
        f = values == null ? new List<MathNode>() : values.ToList();
        g = units == null ? new List<MathNode>() : units.ToList();
        SelectedRowId = selectedId;
        h = tableTitle ?? string.Empty;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private bool b()
    {
        return Units.All(a_.b_ ?? (a_.b_ = a_.a__.l))
            && Values.All(a_.c_ ?? (a_.c_ = a_.a__.k));
    }

    public bool IsValid()
    {
        return Cols > 0 && Rows > 0 && TableTitle != null && 0 <= SelectedRowId && SelectedRowId < Rows
            && Values.Count == Cols * Rows && e?.Count == Rows && Units?.Count == Cols;
    }

    public string GetMatrixSExprFromSelection(DiscreteRect selectedRect)
    {
        var nodes = new List<MathNode>();
        var rows = selectedRect.Bottom - selectedRect.Top + 1;
        var cols = selectedRect.Right - selectedRect.Left + 1;
        for (var row = selectedRect.Top - 1; row < selectedRect.Bottom; row++)
        {
            for (var col = selectedRect.Left - 1; col < selectedRect.Right; col++)
            {
                var node = GetValueByRowCol(row, col);
                if (node != null)
                {
                    nodes.Add(node);
                }
            }
        }

        return r.a_.a(rows, cols, nodes.ToArray())?.SExpression;
    }

    public IEnumerable<(MathNode value, MathNode unit)> GetUnitedValuesForSelectedRowRl()
    {
        var values = a().ToList();
        if (Cols == 1 && values.All(a_.d_ ?? (a_.d_ = a_.a__.j)))
        {
            values = e.ToList();
        }

        DebugTools.DevAssert(values.Count == Units.Count, null);
        return values.Zip(Units, a_.e_ ?? (a_.e_ = a_.a__.a));
    }

    private IEnumerable<MathNode> a()
    {
        return a(SelectedRowId);
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public MathNode GetValueByRowCol(int row, int col)
    {
        if (DebugTools.DevAssert(0 <= row && row < Rows && 0 <= col && col < Cols, null).Failed)
        {
            return null;
        }

        return Values[Cols * row + col];
    }

    internal IEnumerable<MathNode> a(int row)
    {
        return new b_(-2) { d_ = this, f_ = row };
    }

    public override bool IsEquivalentTo(IInputControlData other)
    {
        return other is ComboBoxInputControlData data
            && Rows == data.Rows
            && Cols == data.Cols
            && d == data.SelectedRowId
            && TableTitle == data.TableTitle
            && a(Units, data.Units)
            && Titles.SequenceEqual(data.Titles)
            && a(Values, data.Values);
    }

    private static bool a(IList<MathNode> left, IList<MathNode> right)
    {
        if (left == null && right == null)
        {
            return true;
        }

        if (left == null || right == null)
        {
            return false;
        }

        if (left.Count != right.Count)
        {
            return false;
        }

        var equivalent = true;
        for (var index = 0; (index < left.Count) & equivalent; index++)
        {
            equivalent = left[index].IsEquivalentTo(right[index]);
        }

        return equivalent;
    }

    public static ComboBoxInputControlData CreateComboBoxInputControlData(int rows, int cols, int selectedId, string tableName, IList<string> titlesList, IList<string> unitsList, IList<string> valuesList, StringToComboBoxMathTransformer transformer)
    {
        var units = unitsList ?? Enumerable.Repeat(string.Empty, cols).ToList();
        var titles = titlesList ?? Enumerable.Repeat(string.Empty, rows).ToList();
        var values = valuesList ?? Enumerable.Repeat(string.Empty, cols * rows).ToList();
        var data = new ComboBoxInputControlData(rows, cols, selectedId, tableName, titles, units, values, transformer);
        if (!DebugTools.DevAssert(data.IsValid(), null).Passed)
        {
            return null;
        }

        return data;
    }

    internal static ComboBoxInputControlData a(int rows, int cols, int selectedId, string tableTitle, IList<string> titles, IList<MathNode> units, IList<MathNode> values, bool validateCells = false)
    {
        var unitNodes = units ?? Enumerable.Repeat(ComboBoxMathCreator.Default.CreateUnitMath(null), cols).ToList();
        var titleNodes = (titles ?? Enumerable.Repeat(string.Empty, rows)).Select(ComboBoxMathCreator.Default.CreateStringMathNode).ToList();
        var valueNodes = values ?? Enumerable.Repeat(ComboBoxMathCreator.Default.CreateValueMath(null), cols * rows).ToList();
        var data = new ComboBoxInputControlData(rows, cols, selectedId, tableTitle, titleNodes, unitNodes, valueNodes);
        if (!data.IsValid() || (validateCells && !data.b()))
        {
            return null;
        }

        return data;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public void MakeReadOnly()
    {
        Values.Each(a_.i_ ?? (a_.i_ = a_.a__.f));
        Units.Each(a_.j_ ?? (a_.j_ = a_.a__.e));
        e.Each(a_.k_ ?? (a_.k_ = a_.a__.d));
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public void MakeEditable()
    {
        Values.Each(a_.l_ ?? (a_.l_ = a_.a__.c));
        Units.Each(a_.m ?? (a_.m = a_.a__.b));
        e.Each(a_.n ?? (a_.n = a_.a__.a));
    }

    private ValueTuple<string, IList<string>> a(string title, int index)
    {
        return new ValueTuple<string, IList<string>>(title, a(index).Select(a_.g_ ?? (a_.g_ = a_.a__.h)).ToList());
    }

    private MathNode b(ValueTuple<string, IList<string>> row)
    {
        return a__.CreateStringMathNode(row.Item1);
    }

    private IEnumerable<MathNode> a(ValueTuple<string, IList<string>> row)
    {
        return row.Item2.Select(a__.CreateValueMath);
    }

    partial class a_
    {
        static a_()
        {
            a__ = new a_();
        }

        internal bool l(MathNode mathNode) => mathNode.TransformToUnitViewString() != null;

        internal bool k(MathNode mathNode) => mathNode.TransformToValueViewString() != null;

        internal bool j(MathNode mathNode) => mathNode.Descriptor.IsPlaceholder;
    }

    partial class b_
    {
        public b_(int state)
        {
            a_ = state;
            c = Environment.CurrentManagedThreadId;
        }

        void IDisposable.Dispose()
        {
            a_ = -2;
        }

        bool IEnumerator.MoveNext()
        {
            var state = a_;
            var data = d_;
            // Mathcad's iterator state machine: state 1 resumes at the loop increment, which C# reaches only with goto.
            switch (state)
            {
                case 0:
                    goto Start; // iterator state machine: Mathcad resumes state 1 at the loop increment
                case 1:
                    goto Resume; // iterator state machine: Mathcad resumes state 1 at the loop increment
                default:
                    return false;
            }

        Start: // iterator state machine: Mathcad resumes state 1 at the loop increment
            a_ = -1;
            g_ = data.Cols * (e + 1);
            if (DebugTools.DevAssert(e <= data.Rows && g_ <= data.Values.Count, null).Failed)
            {
                return false;
            }

            h = g_ - data.Cols;
            goto Condition; // iterator state machine: Mathcad resumes state 1 at the loop increment

        Body: // iterator state machine: Mathcad resumes state 1 at the loop increment
            b__ = data.Values[h];
            a_ = 1;
            return true;

        Resume: // iterator state machine: Mathcad resumes state 1 at the loop increment
            a_ = -1;
            var previous = h;
            h = previous + 1;

        Condition: // iterator state machine: Mathcad resumes state 1 at the loop increment
            if (h < g_)
            {
                goto Body; // iterator state machine: Mathcad resumes state 1 at the loop increment
            }

            return false;
        }

        MathNode IEnumerator<MathNode>.Current => b__;

        void IEnumerator.Reset()
        {
            throw new NotSupportedException();
        }

        object IEnumerator.Current => b__;

        IEnumerator<MathNode> IEnumerable<MathNode>.GetEnumerator()
        {
            b_ iterator;
            if (a_ == -2 && c == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                iterator = this;
            }
            else
            {
                iterator = new b_(0);
                iterator.d_ = d_;
            }

            iterator.e = f_;
            return iterator;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable<MathNode>)this).GetEnumerator();
        }
    }
}
