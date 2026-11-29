#nullable disable
using System;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree;

public partial class ComboBoxControlNodeInfo
{
    private ComboBoxInputControlData a() => (ComboBoxInputControlData)Value;

    public override string ValueSExpression => ComboBoxInputControlDataToSExpressionTransform.Transform(a());

    ComboBoxInputControlData IComboBoxControlNodeInfo.Value
    {
        get => a();
        set
        {
            a_ closure = new a_();
            closure.a__ = this;
            closure.b = value;
            closure.c = false;
            RequestUndoableCommandExecution?.Invoke(closure.a, "Change ComboBox Value");
            if (!closure.c)
            {
                Value = closure.b;
            }
        }
    }

    public event Action<DelegateFunction0<bool>, string> RequestUndoableCommandExecution;

    public event Action ValueChanged;

    public event EventHandler<RequestRestoreInsertionPointEventArgs> RequestRestoreInsertionPoint;

    public ComboBoxControlNodeInfo()
    {
        Value = new ComboBoxInputControlData();
    }

    public ComboBoxControlNodeInfo(IComboBoxControlNodeInfo other)
    {
        Value = other.Value?.Clone();
    }

    public ComboBoxControlNodeInfo(IInputControlData data)
    {
        Value = data;
    }

    public override bool IsEquivalentTo(INodeInfo other)
    {
        if (other is ComboBoxControlNodeInfo info)
        {
            return IsEquivalentTo(info);
        }
        return false;
    }

    public bool IsEquivalentTo(IComboBoxControlNodeInfo other)
    {
        if (other != null)
        {
            return a().IsEquivalentTo(other.Value);
        }
        return false;
    }

    public void NotifyValueChanged()
    {
        ValueChanged?.Invoke();
    }

    public void DelegateRequestRestoreInsertionPoint(RequestRestoreInsertionPointEventArgs args)
    {
        RequestRestoreInsertionPoint?.Invoke(this, args);
    }

    [MirrorVerified("Release IL")]
    protected override object bk() => new ComboBoxControlNodeInfo(this);

    partial class a_
    {
        [MirrorName("a")]
        public ComboBoxControlNodeInfo a__;

        public ComboBoxInputControlData b;

        public bool c;

        [MirrorVerified("Release IL")]
        public a_() { }

        [MirrorStub]
        [MirrorBlocked("Mathcad calls the non-virtual Value setter on a field receiver with call, which Roslyn emits as callvirt")]
        internal bool a() => throw MirrorStub.NotImplemented();
    }
}
