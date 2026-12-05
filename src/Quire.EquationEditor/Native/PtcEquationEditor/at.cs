#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;

using MatchDelegate = Quire.Delegate2<System.Collections.Generic.LinkedListNode<Quire.EquationEditor.Tree.Parsing.MathNodeAnalysisHandle>, Quire.Native.PtcEquationEditor.aq>;

namespace Quire.Native.PtcEquationEditor;

internal partial class at
{
    partial class c_
    {
        [MirrorVerified("Release IL")]
        public c_(int state)
        {
            a_ = state;
            c = Environment.CurrentManagedThreadId;
        }

        [MirrorVerified("Release IL")]
        void IDisposable.Dispose()
        {
            a_ = -2;
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad calls at.a(string) with call on the captured owner; a non-this receiver is emitted as callvirt. Switch layout, shared delegate path and ldftn order match before that call")]
        bool IEnumerator.MoveNext() => throw MirrorStub.NotImplemented();

        [MirrorVerified("Release IL")]
        void IEnumerator.Reset() => throw new NotSupportedException();

        [MirrorVerified("Release IL")]
        Delegate2<LinkedListNode<MathNodeAnalysisHandle>, aq> IEnumerator<Delegate2<LinkedListNode<MathNodeAnalysisHandle>, aq>>.Current => b_;

        [MirrorVerified("Release IL")]
        object IEnumerator.Current => b_;

        [MirrorVerified("Release IL")]
        IEnumerator<Delegate2<LinkedListNode<MathNodeAnalysisHandle>, aq>> IEnumerable<Delegate2<LinkedListNode<MathNodeAnalysisHandle>, aq>>.GetEnumerator()
        {
            c_ iterator;
            if (a_ == -2 && c == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                iterator = this;
            }
            else
            {
                iterator = new c_(0);
                iterator.d_ = d_;
            }

            iterator.e = f_;
            return iterator;
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad calls its own explicit typed GetEnumerator with call on this; C# reaches an explicit implementation only through the interface, which is callvirt (same as TypeoverState d_)")]
        IEnumerator IEnumerable.GetEnumerator() => throw MirrorStub.NotImplemented();
    }

    partial class b_
    {
        [MirrorVerified("Release IL")]
        public b_() { }
    }
}
