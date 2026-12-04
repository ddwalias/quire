#nullable disable
using Quire.Core;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class a4
{
    [MirrorVerified("Release IL")]
    private void g(ref LinkedListNode<MathNodeAnalysisHandle> linkedListNode) => throw new ApplicationException("Bad right operand");

    [MirrorVerified("Release IL")]
    private void f(ref LinkedListNode<MathNodeAnalysisHandle> linkedListNode) => throw new ApplicationException("Bad left operand");

    [MirrorVerified("Release IL")]
    private void e(ref LinkedListNode<MathNodeAnalysisHandle> linkedListNode) => linkedListNode = null;

    [MirrorVerified("Release IL")]
    private void c(ref LinkedListNode<MathNodeAnalysisHandle> linkedListNode) => linkedListNode = linkedListNode.Next;

    [MirrorVerified("Release IL")]
    private void a(ref LinkedListNode<MathNodeAnalysisHandle> linkedListNode)
    {
        DebugTools.FailAssertion("The linear tree ended up attempting to apply one node with a fixity of None to another, and that isn't supported.");
        linkedListNode = null;
    }
}
