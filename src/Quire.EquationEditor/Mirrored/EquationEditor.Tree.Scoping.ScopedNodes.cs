using System;
using System.Collections.Generic;
using System.Linq;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree.Scoping;

public partial class ScopedNodes
{
    private readonly IList<IList<MathNode>> a;

    private readonly bool b;

    public ScopedNodes(IList<IList<MathNode>> scopedNodesByLines, bool scopeAsSingleBlock = false)
    {
        a = scopedNodesByLines;
        b = scopeAsSingleBlock;
        if (scopeAsSingleBlock)
        {
            DebugTools.DevAssert(scopedNodesByLines.Count == 1);
        }
    }

    public IList<IList<MathNode>> ScopedLines => a;

    public MathNode GetFirstScopedNode
    {
        get
        {
            if (ScopedLines.Count == 0)
            {
                return null;
            }
            var firstLine = ScopedLines[0];
            if (firstLine.Count > 0)
            {
                return firstLine[0];
            }
            DebugTools.DevAssert(ScopedLines.Count == 1);
            return null;
        }
    }

    public bool ScopeAsSingleBlock => b;

    public MathNode GetLastScopedNode
    {
        get
        {
            if (ScopedLines.Count == 0)
            {
                return null;
            }
            var lastLine = ScopedLines[ScopedLines.Count - 1];
            if (lastLine.Count > 0)
            {
                return lastLine[lastLine.Count - 1];
            }
            DebugTools.DevAssert(ScopedLines.Count == 1);
            return null;
        }
    }

    public bool All(Func<MathNode, bool> predicate)
    {
        a_ closure = new a_();
        closure.a__ = predicate;
        return ScopedLines.All(closure.a);
    }

    public bool Any(Func<MathNode, bool> predicate)
    {
        b_ closure = new b_();
        closure.a_ = predicate;
        return ScopedLines.Any(closure.a);
    }

    public MathNode FirstOrDefault(Func<MathNode, bool> predicate)
    {
        MathNode result = null;
        for (int i = 0; i < ScopedLines.Count && result == null; i++)
        {
            result = ScopedLines[i].FirstOrDefault(predicate);
        }

        return result;
    }

    partial class a_
    {
        [MirrorVerified("Release IL")]
        public a_() { }

        [MirrorVerified("Release IL")]
        internal bool a(IList<MathNode> list) => list.All(a__);
    }

    partial class b_
    {
        [MirrorVerified("Release IL")]
        public b_() { }

        [MirrorVerified("Release IL")]
        internal bool a(IList<MathNode> iList) => Enumerable.Any<MathNode>(iList, a_);
    }
}
