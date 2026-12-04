#nullable disable
using System;
using Quire.EquationEditor.Tree;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class al
{
    [MirrorName("d")]
    private Direction d_ = Direction.Indeterminate;

    [MirrorVerified("Release IL")]
    public al(al source) : this(source.LeftNode, source.RightNode, source.c()) { }

    [MirrorVerified("Release IL")]
    public al(MathNode mathNode, Direction direction) : this(mathNode, mathNode, direction) { }

    [MirrorVerified("Release IL")]
    public al(MathNode leftNode, MathNode rightNode, Direction direction) : base(leftNode, rightNode)
    {
        if (direction == Direction.Indeterminate)
        {
            throw new ArgumentException("must be anchored on one side or the other", "anchorSide");
        }

        d_ = direction;
    }

    [MirrorVerified("Release IL")]
    public override bool Equals(object obj)
    {
        if (obj is not al other)
        {
            return false;
        }

        if (other == this)
        {
            return true;
        }

        if (LeftNode == other.LeftNode && RightNode == other.RightNode)
        {
            return c() == other.c();
        }

        return false;
    }

    [MirrorVerified("Release IL")]
    public override int GetHashCode()
    {
        string leftHash = LeftNode == null ? string.Empty : LeftNode.GetHashCode().ToString();
        string rightHash = RightNode == null ? string.Empty : RightNode.GetHashCode().ToString();
        string direction = c().ToString();
        return (leftHash + rightHash + direction).GetHashCode();
    }

    [MirrorVerified("Release IL")]
    public bool e() => SegmentIsSingleNode;

    [MirrorVerified("Release IL")]
    public Direction d() => DirectionOps.Opposite(d_);

    [MirrorVerified("Release IL")]
    public Direction c() => d_;

    [MirrorVerified("Release IL")]
    public void a(Direction value)
    {
        if (value == Direction.Indeterminate)
        {
            throw new ArgumentException("must be anchored on one side or the other", "value");
        }

        d_ = value;
    }

    [MirrorVerified("Release IL")]
    public bool b() => LeftNode.IsInEvaluationResult || RightNode.IsInEvaluationResult;

    [MirrorVerified("Release IL")]
    public new al a() => new al(LeftNode, RightNode, c());

    [MirrorVerified("Release IL")]
    public al b(MathNode node)
    {
        s leftSegment = new s(LeftNode);
        s rightSegment = new s(RightNode);
        return new al(leftSegment.b(node), rightSegment.b(node), c());
    }

    [MirrorVerified("Release IL")]
    internal void a(MathNode node)
    {
        LeftNode = node;
        RightNode = node;
    }
}
