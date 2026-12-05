#nullable disable
using System;
using Quire;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.Undo;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bo
{
    partial class a_
    {
        [MirrorName("a")]
        public IdentifierNodeInfo a__;

        [MirrorName("b")]
        public FormattedString b_;

        public FormattedString c;

        [MirrorVerified("Release IL")]
        public a_() { }

        internal bool b()
        {
            a__.Value = b_;
            return true;
        }

        internal void a()
        {
            a__.Value = c;
        }
    }

    protected override NavigatorState bq()
    {
        a_ closure = new a_();
        closure.a__ = a__.NodeInfo as IdentifierNodeInfo;
        if (closure.a__ == null && d.GetSubscriptDepthAtPosition(0) != 0)
        {
            throw new InvalidOperationException(string.Format("Logic Error: Cannot insert a subscript into a {0} math node", a__.DescriptorName));
        }

        if (closure.a__ == null)
        {
            return a();
        }

        closure.c = closure.a__.Value;
        closure.b_ = closure.c.Clone();
        closure.b_.Remove(b, c - b);
        closure.b_.Insert(b, d.Text, d.GetSubscriptDepthAtPosition(0));
        DelegateFunction0<bool> apply = new DelegateFunction0<bool>(closure.b);
        if (CommandBuffer.CurrentInstance != null && CommandScope.CanUndoTreeOperations)
        {
            Delegate0 undo = new Delegate0(closure.a);
            CommandBuffer.Execute("set node value", apply, undo);
        }
        else
        {
            apply.Invoke();
        }

        if (!a__.IsValid)
        {
            return NavigatorState.Empty;
        }

        if (closure.b_.Equals(closure.c))
        {
            return NavigatorState.Empty;
        }

        MathNode node = a__;
        if (!d().a(ref node, b_, null, false))
        {
            return NavigatorState.Empty;
        }

        if (node != a__)
        {
            throw new NotImplementedException("The value node being edited was replaced, but doing that has not yet been implemented because nothing yet would do that.");
        }

        Quire.Native.PtcEquationEditor.bq navigator = Quire.Native.PtcEquationEditor.bq.c(Direction.Left, a__);
        int valueLength = b + d.Length;
        if (valueLength > closure.a__.Value.Length)
        {
            valueLength = closure.a__.Value.Length;
        }

        NavigatorState state = navigator.f();
        if (state.Current != null && state.Current.CarriesValue)
        {
            state = state.ChangeValueRangeAndInsertionType(
                valueLength,
                d.GetSubscriptDepthAtPosition(0) == 0 ? CaretInsertionTypes.Normal : CaretInsertionTypes.Subscript);
        }

        return state;
    }
}
