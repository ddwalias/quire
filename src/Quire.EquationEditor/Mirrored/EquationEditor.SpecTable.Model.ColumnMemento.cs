#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.SpecTable.Model;

public partial class ColumnMemento
{
    [MirrorName("a")]
    private ISpecTableColumn a__;

    [MirrorName("b")]
    private k b__;

    [MirrorName("c")]
    private k c__;

    [MirrorName("d")]
    private IList<k> d__;

    internal ISpecTableColumn Column => d();

    internal k HeaderMemento => c();

    internal k ScalingMemento => b();

    internal IList<k> DataCells => a();

    // Mathcad's property getters are the obfuscated methods d, c, b and a.
    internal ISpecTableColumn d() => a__;

    internal k c() => b__;

    internal k b() => c__;

    internal IList<k> a() => d__;

    // Mathcad's private property setters are the obfuscated methods a and b.
    private void a(ISpecTableColumn value) => a__ = value;

    private void b(k value) => b__ = value;

    private void a(k value) => c__ = value;

    private void a(IList<k> value) => d__ = value;

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public ColumnMemento(ISpecTableColumn column)
    {
        a(column);
        b(k.b(column.Header));
        a(k.b(column.ScalingFactor));
        a(column.Data.Select(a_.a ?? (a_.a = new Func<IEquationModel, k>(k.b))).ToList());
    }

    public ISpecTableColumn RestoreData()
    {
        d().RestoreMemento(this);
        return d();
    }

    private static partial class a_
    {
        public static Func<IEquationModel, k> a;
    }
}
