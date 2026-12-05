using System;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bh
{
    private readonly NavigatorState d;
    private readonly Direction e;
    private readonly ap f;
    public MathNode g;

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public bh(a5 analysis, NavigatorState currentPosition, Direction deleteDirection)
        : base(analysis)
    {
        if (currentPosition.Current == null)
        {
            throw new ArgumentException("Cannot delete a null reference silly", "currentPosition");
        }

        if (deleteDirection == Direction.Indeterminate)
        {
            throw new ArgumentException("Centrists are not welcome.  Pick left or right", "deleteDirection");
        }

        d = currentPosition;
        e = deleteDirection;
        f = new ap(base.c_);
    }

    protected override bool br()
    {
        if (d.Current == null)
        {
            a(new ar());
            return false;
        }

        ao state = new ao();
        state.h = base.b_;
        state.a_ = d;
        state.b = d;
        state.c = e;
        state.f = false;
        string originalExpression = d.Current.EquationRootNode.SExpression;
        if (f.a(state))
        {
            return false;
        }

        f.an(state);
        NavigatorState result = state.d;
        g = state.g;
        if (result.Current == null
            || result.Current.EquationRootNode.SExpression == originalExpression
            || !result.Current.EquationRootNode.e().b)
        {
            a(new ar());
            return false;
        }

        a(new ar(result));
        return true;
    }

    protected override void bs()
    {
        ao state = new ao();
        state.b = d;
        state.c = e;
        state.f = false;
        f.am(state);
        if (state.a() != null)
        {
            a(new ar(state.a()));
        }
    }
}
