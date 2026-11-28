using Quire.Mirror;
using Quire.Undo;

namespace Quire.EquationEditor.Tree;

public abstract partial class ValueNodeInfo
{
    private object a;

    public object Value
    {
        get => a;
        set
        {
            a_ closure = new a_();
            closure.a__ = this;
            closure.b = value;
            if (object.Equals(a, closure.b))
            {
                return;
            }
            if (CommandBuffer.CurrentInstance != null && CommandScope.CanUndoTreeOperations)
            {
                b undo = new b();
                undo.b_ = closure;
                undo.a_ = a;
                CommandBuffer.Execute("set node value", undo.b_.a, undo.a);
            }
            else
            {
                closure.a();
            }
        }
    }

    protected ValueNodeInfo()
    {
    }

    protected ValueNodeInfo(ValueNodeInfo other)
    {
        if (other.Value is global::System.ICloneable cloneable)
        {
            Value = cloneable.Clone();
        }
        else
        {
            Value = other.Value;
        }
    }

    public object Clone()
    {
        return bk();
    }

    partial class a_
    {
        [MirrorName("a")]
        public ValueNodeInfo a__;

        public object b;

        [MirrorVerified("Release IL")]
        public a_() { }

        internal bool a()
        {
            a__.a = b;
            if (a__ is INodeInfoNotifyModel model)
            {
                model.NotifyValueChanged();
            }
            return true;
        }
    }

    partial class b
    {
        [MirrorName("a")]
        public object a_;

        [MirrorName("b")]
        public ValueNodeInfo.a_ b_;

        [MirrorVerified("Release IL")]
        public b() { }

        internal void a()
        {
            b_.a__.a = a_;
            if (b_.a__ is INodeInfoNotifyModel model)
            {
                model.NotifyValueChanged();
            }
        }
    }
}
