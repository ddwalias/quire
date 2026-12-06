using System;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;
using Quire.Undo;

namespace Quire.EquationEditor.Tree;

public partial class IdentifierNodeInfo
{
    public string algorithm = string.Empty;

    private IdLabels? b;

    private IdLabels c;

    public IdLabels? IdLabel
    {
        get => b;
        [MirrorStub]
        [MirrorBlocked("Mathcad's undo closure method is named a and the nested class is a, so Quire's a__ ldftn does not match")]
        set => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

    public new FormattedString Value
    {
        get => (FormattedString)base.Value;
        set => base.Value = value;
    }

    public override string ValueSExpression => InlineToSExpressionTransform.Default.Transform(Value.WpfTextBlock.Inlines.FirstInline);

    public bool HasNoLabel => IdLabel.IsNullOrNone();

    public IdLabels ResolvedIdLabel
    {
        get => c;
        set => c = value;
    }

    public IdLabels IdLabelForDisplay
    {
        get
        {
            if (!HasNoLabel)
            {
                return IdLabel.Value;
            }
            return ResolvedIdLabel;
        }
    }

    public IdentifierNodeInfo()
    {
        Value = FormattedString.CreateEditable();
        ResolvedIdLabel = IdLabels.None;
    }

    public IdentifierNodeInfo(FormattedString value)
    {
        Value = value;
        ResolvedIdLabel = IdLabels.None;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public IdentifierNodeInfo(IdentifierNodeInfo other)
    {
        Value = other.Value.Clone();
        IdLabel = other.IdLabel;
        ResolvedIdLabel = other.ResolvedIdLabel;
        algorithm = other.algorithm;
    }

    public IdentifierNodeInfo(StringValueNodeInfo other)
    {
        Value = FormattedString.CreateEditable(other.Value);
        ResolvedIdLabel = IdLabels.None;
    }

    public IdentifierNodeInfo Clone()
    {
        return new IdentifierNodeInfo
        {
            Value = Value,
            IdLabel = IdLabel,
            ResolvedIdLabel = ResolvedIdLabel
        };
    }

    public override bool IsEquivalentTo(INodeInfo other)
    {
        if (!(other is IdentifierNodeInfo))
        {
            return false;
        }
        return IsEquivalentTo((IdentifierNodeInfo)other);
    }

    public bool IsEquivalentTo(IdentifierNodeInfo other)
    {
        if (other == null)
        {
            return false;
        }
        IdLabels? label = IdLabel;
        IdLabels? otherLabel = other.IdLabel;
        // Release IL evaluates both comparisons (non-short-circuit `and`), so `&` is kept.
        if (!(label.GetValueOrDefault() == otherLabel.GetValueOrDefault() & label.HasValue == otherLabel.HasValue))
        {
            return false;
        }
        return base.IsEquivalentTo(other);
    }

    [MirrorVerified("Release IL")]
    protected override object bk() => Clone();

    partial class a
    {
        [MirrorName("a")]
        public IdentifierNodeInfo a_;

        [MirrorName("b")]
        public IdLabels? b_;

        public IdLabels? c;

        [MirrorVerified("Release IL")]
        public a() { }

        [MirrorVerified("Release IL")]
        internal bool b()
        {
            a_.b = b_;
            return true;
        }

        [MirrorName("a")]
        [MirrorVerified("Release IL")]
        internal void a__()
        {
            a_.b = c;
        }
    }
}
