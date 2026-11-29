#nullable disable
using System;
using Quire.Controls.Core;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree;

public abstract partial class InputControlNodeInfo
{
    public InputControlTypes InputControlType
    {
        get
        {
            if (!(Value is IInputScriptableControlData data))
            {
                return InputControlTypes.EmptyControl;
            }
            return data.InputControlType;
        }
    }

    IInputControlDataCalculatedValue IInputControlNodeInfo.Value
    {
        get => (IInputControlDataCalculatedValue)Value;
        set
        {
            a_ closure = new a_();
            closure.a__ = this;
            closure.b = value;
            closure.c = false;
            RequestUndoableCommandExecution?.Invoke(closure.a, "Change input control Value");
            if (!closure.c)
            {
                Value = closure.b;
            }
        }
    }

    public event Action<DelegateFunction0<bool>, string> RequestUndoableCommandExecution;

    public event Action ValueChanged;

    public event EventHandler<RequestRestoreInsertionPointEventArgs> RequestRestoreInsertionPoint;

    public override bool IsEquivalentTo(INodeInfo other)
    {
        if (other is IInputControlNodeInfo info)
        {
            return a(info);
        }
        return false;
    }

    protected bool a(IInputControlNodeInfo A_0)
    {
        if (A_0 != null)
        {
            return ((IInputControlData)Value).IsEquivalentTo(A_0.Value);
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

    partial class a_
    {
        [MirrorName("a")]
        public InputControlNodeInfo a__;

        public IInputControlDataCalculatedValue b;

        public bool c;

        [MirrorStub]
        [MirrorBlocked("Mathcad calls the non-virtual Value setter on a field receiver with call, which Roslyn emits as callvirt")]
        internal bool a() => throw MirrorStub.NotImplemented();
    }
}
