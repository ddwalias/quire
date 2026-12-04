#nullable disable
using System;
using System.Collections.Generic;
using Quire.EquationEditor.Tree;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial struct av
{
    [MirrorVerified("Release IL")]
    public readonly bool b;

    [MirrorVerified("Release IL")]
    public readonly au[] c;

    static av()
    {
        a_ = new av(true, new au[0]);
    }

    [MirrorVerified("Release IL")]
    public av(bool flag, params au[] secondItems)
    {
        b = flag;
        c = secondItems;
    }

    [MirrorVerified("Release IL")]
    public av(bool flag, params MathNode[] nodes)
        : this(flag, a(nodes))
    {
    }

    [MirrorVerified("Release IL")]
    public static au[] a(IList<MathNode> nodes)
    {
        au[] array = new au[nodes.Count];
        for (int i = 0; i < nodes.Count; i++)
        {
            array[i] = new au(nodes[i], null);
        }

        return array;
    }

    [MirrorVerified("Release IL")]
    public static av a(av first, av second)
    {
        bool bothEmpty = first.b && second.b;
        if (bothEmpty)
        {
            return a_;
        }

        if (first.b)
        {
            return second;
        }

        if (second.b)
        {
            return first;
        }

        int firstLength = first.c.Length;
        int secondLength = second.c.Length;
        au[] combined = new au[firstLength + secondLength];
        Array.Copy(first.c, combined, firstLength);
        Array.Copy(second.c, 0, combined, firstLength, secondLength);
        return new av(false, combined);
    }
}
