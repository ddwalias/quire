#nullable disable
using System;
using Quire.Controls.Core;
using Quire.Mirror;
using Quire.Undo;

namespace Quire.EquationEditor.Tree;

public partial class InputScriptableWithInputNodeInfo
{
    [MirrorName("a")]
    private object a__;

    [MirrorVerified("Release IL")]
    private object[] b;

    public bool IsInputsAreaShown
    {
        get => ((InputScriptableControlDataWithInputs)Value).IsInputsAreaShown;
        set => ((InputScriptableControlDataWithInputs)Value).IsInputsAreaShown = value;
    }

    public bool IsInputsExists
    {
        get => ((InputScriptableControlDataWithInputs)Value).IsInputsExists;
        set => ((InputScriptableControlDataWithInputs)Value).IsInputsExists = value;
    }

    [MirrorVerified("Release IL")]
    public object[] InputsToRestore { get => b; set => b = value; }

    public IInputControlDataCalculatedValue Value
    {
        get => (IInputControlDataCalculatedValue)a__;
        set
        {
            a_ closure = new a_();
            closure.a__ = this;
            closure.b = value;
            if (object.Equals(a__, closure.b))
            {
                return;
            }
            if (CommandBuffer.CurrentInstance != null && CommandScope.CanUndoTreeOperations)
            {
                b_ undo = new b_();
                undo.b = closure;
                undo.a_ = a__;
                CommandBuffer.Execute("set node value", undo.b.a, undo.a);
            }
            else
            {
                closure.a();
            }
        }
    }

    public string ValueSExpression
    {
        get
        {
            if (!(Value is IInputScriptableControlData data))
            {
                return string.Empty;
            }
            return data.ValueSExpression;
        }
    }

    public InputControlTypes InputControlType
    {
        get
        {
            IInputControlData data = Value;
            if (data == null)
            {
                return InputControlTypes.EmptyControl;
            }
            return data.InputControlType;
        }
    }

    public event Action<DelegateFunction0<bool>, string> RequestUndoableCommandExecution;

    public event Action ValueChanged;

    public event EventHandler<RequestRestoreInsertionPointEventArgs> RequestRestoreInsertionPoint;

    public InputScriptableWithInputNodeInfo()
        : base(new TableSize(1, 1), 0, new TableCoordinate(0, 0), new TableSize(1, 1), isInResult: false, showResultMatrixIndices: false)
    {
    }

    public InputScriptableWithInputNodeInfo(IInputControlNodeInfo other)
    {
        Value = other.Value;
    }

    public InputScriptableWithInputNodeInfo(string mathNodeName, InputControlTypes inputControlType)
    {
        Value = (IInputControlDataCalculatedValue)InputControlDataCreator.Create(mathNodeName, inputControlType);
    }

    public InputScriptableWithInputNodeInfo(IInputControlData data)
    {
        Value = (IInputControlDataCalculatedValue)data;
    }

    public InputScriptableWithInputNodeInfo(IInputControlDataCalculatedValue value, TableSize size, int origin, TableCoordinate offset, TableSize totalSize, bool isInResult, bool showResultMatrixIndices)
        : base(size, origin, offset, totalSize, isInResult, showResultMatrixIndices)
    {
        Value = value;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public override MatrixNodeInfo Clone()
    {
        return new InputScriptableWithInputNodeInfo(Value, ViewportSize, Origin, ViewportOffset, FullSize, IsInResult, ShowIndices)
        {
            InputsToRestore = a((InputScriptableControlDataWithInputs)Value)
        };
    }

    private object[] a(InputScriptableControlDataWithInputs A_0)
    {
        object[] inputs = null;
        if (A_0.InputsResultValue != null)
        {
            inputs = new object[((IInputScriptableControlDataWithInputs)A_0).InputsResultValue.Length];
            Array.Copy(((IInputScriptableControlDataWithInputs)A_0).InputsResultValue, inputs, inputs.Length);
        }
        return inputs;
    }

    [MirrorVerified("Release IL")]
    protected object a() => new InputScriptableWithInputNodeInfo(this);

    public void NotifyValueChanged()
    {
        ValueChanged?.Invoke();
    }

    [MirrorVerified("Release IL")]
    public void DelegateRequestRestoreInsertionPoint(RequestRestoreInsertionPointEventArgs source) { }

    partial class a_
    {
        [MirrorName("a")]
        public InputScriptableWithInputNodeInfo a__;

        public IInputControlDataCalculatedValue b;

        [MirrorVerified("Release IL")]
        public a_() { }

        internal bool a()
        {
            a__.a__ = b;
            INodeInfoNotifyModel node = a__;
            if (node != null)
            {
                node.NotifyValueChanged();
            }
            return true;
        }
    }

    partial class b_
    {
        [MirrorName("a")]
        public object a_;

        public InputScriptableWithInputNodeInfo.a_ b;

        [MirrorVerified("Release IL")]
        public b_() { }

        internal void a()
        {
            b.a__.a__ = a_;
            INodeInfoNotifyModel node = b.a__;
            if (node != null)
            {
                node.NotifyValueChanged();
            }
        }
    }
}
