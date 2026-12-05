#nullable disable
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree;
using System.Collections.Generic;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bj
{
    partial class a_
    {
        [MirrorName("a")]
        public List<MathNode> a__;

        [MirrorName("b")]
        public List<MathNode> b_;

        [MirrorVerified("Release IL")]
        public a_() { }
    }

    partial class a_
    {
        [MirrorVerified("Release IL")]
        internal void b(MathNodeAnalysisHandle mathNodeAnalysisHandle) => a__.Add(mathNodeAnalysisHandle.Node);
    }

    partial class a_
    {
        [MirrorVerified("Release IL")]
        internal void a(MathNodeAnalysisHandle mathNodeAnalysisHandle) => b_.Add(mathNodeAnalysisHandle.Node);
    }

    private MathNode a(MathNode firstRoot, MathNode secondRoot, bool reverse)
    {
        a_ closure = new a_();
        LinkedList<MathNodeAnalysisHandle> firstHandles = h().b(firstRoot);
        LinkedList<MathNodeAnalysisHandle> secondHandles = h().b(secondRoot);
        closure.a__ = new List<MathNode>();
        firstHandles.Each(closure.b);
        closure.b_ = new List<MathNode>();
        secondHandles.Each(closure.a);
        if (reverse)
        {
            closure.a__.Reverse();
            closure.b_.Reverse();
        }

        int index = 0;
        while (index < closure.a__.Count)
        {
            if (index >= closure.b_.Count)
            {
                return closure.a__[index];
            }

            if (!closure.a__[index].IsEquivalentTo(closure.b_[index]))
            {
                return closure.a__[index];
            }

            index++;
        }

        return null;
    }
}
