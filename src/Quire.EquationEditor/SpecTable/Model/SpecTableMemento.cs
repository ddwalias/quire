#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using Quire.Mirror;

namespace Quire.EquationEditor.SpecTable.Model;

public partial class SpecTableMemento
{
    // The backing list keeps Mathcad's field name; the accessors are the private methods a() and a(List), not properties.
    [MirrorName("a")]
    private List<IColumnMemento> a__;

    [MirrorVerified("Release IL")]
    public SpecTableMemento(IEnumerable<ISpecTableColumn> columns)
    {
        a(columns.Select(a_.b ?? (a_.b = a_.a__.a)).ToList());
    }

    [MirrorVerified("Release IL")]
    public IEnumerable<ISpecTableColumn> RestoreData() => a().Select(a_.c ?? (a_.c = a_.a__.a));

    [MirrorVerified("Release IL")]
    public void Restore(ISpecTableModel model) => model.RestoreMemento(this);

    [MirrorVerified("Release IL")]
    private List<IColumnMemento> a() => a__;

    [MirrorVerified("Release IL")]
    private void a(List<IColumnMemento> value) => a__ = value;

    partial class a_
    {
        [MirrorName("a")]
        public static readonly a_ a__ = new a_();

        public static Func<ISpecTableColumn, IColumnMemento> b;

        public static Func<IColumnMemento, ISpecTableColumn> c;

        [MirrorVerified("Release IL")]
        public a_() { }

        [MirrorVerified("Release IL")]
        internal IColumnMemento a(ISpecTableColumn specTableColumn) => specTableColumn.CreateMemento();

        [MirrorVerified("Release IL")]
        internal ISpecTableColumn a(IColumnMemento columnMemento) => columnMemento.RestoreData();
    }
}
