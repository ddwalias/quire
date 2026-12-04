#nullable disable
using System.Collections.Generic;
using Quire.EquationEditor.Tree;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial struct s
{
    [MirrorVerified("Release IL")]
    public s(MathNode A_0)
        : this(A_0, A_0 == null ? null : A_0.RootNode)
    {
    }

    [MirrorVerified("Release IL")]
    public s(MathNode A_0, MathNode A_1)
    {
        b_ = A_1;
        if (A_0 != null && A_1 != null)
        {
            c = new List<int>(A_0.PathFromAncestor(b_));
        }
        else
        {
            c = null;
        }
    }

    [MirrorVerified("Release IL")]
    public MathNode b() => b(b_);

    [MirrorVerified("Release IL")]
    public MathNode a() => a(b_);

    [MirrorVerified("Release IL")]
    public MathNode b(MathNode A_0)
    {
        if (A_0 == null || c == null)
        {
            return null;
        }

        return A_0.NodeFromPath(c);
    }

    [MirrorVerified("Release IL")]
    public MathNode a(MathNode A_0)
    {
        if (A_0 == null || c == null)
        {
            return null;
        }

        MathNode mathNode = A_0;
        for (int i = 0; i < c.Count; i++)
        {
            int index = c[i];
            if (index > mathNode.ChildCount - 1)
            {
                break;
            }

            mathNode = mathNode[index];
        }

        return mathNode;
    }

    [MirrorVerified("Release IL")]
    public void a(params int[] A_0)
    {
        if (c != null)
        {
            c.InsertRange(0, A_0);
        }
    }

    [MirrorVerified("Release IL")]
    public void a(List<int> A_0, List<int> A_1)
    {
        if (c.Count < A_0.Count)
        {
            return;
        }

        for (int i = 0; i < A_0.Count; i++)
        {
            if (c[i] != A_0[i])
            {
                return;
            }
        }

        c.RemoveRange(0, A_0.Count);
        c.InsertRange(0, A_1);
    }
}
