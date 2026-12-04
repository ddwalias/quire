#nullable disable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Quire.Calculation.Core;
using Quire.EquationEditor.Tree;
using Quire.Mirror;
using Quire.Undo;

namespace Quire.EquationEditor.SpecTable.Model;

public partial class SpecTableCalculatableWrapper
{
    [MirrorVerified("Release IL")]
    public void RestoreResult() => throw new NotImplementedException();

    [MirrorVerified("Release IL")]
    public void SetResult(IResultNode result) { }

    [MirrorVerified("Release IL")]
    public void SetIdentifierLabels(IDictionary<ResolvedId, string[]> idLabelMap) { }

    [MirrorVerified("Release IL")]
    public void SetAutoSelectAlgorithm(IDictionary<int, string> autoAlgorithmMap) { }

    [MirrorVerified("Release IL")]
    public bool CanHideFromCalculationContext => true;

    [MirrorName("a")]
    private ISpecTableColumn a__;

    [MirrorVerified("Release IL")]
    private SynchronizationStatus f = SynchronizationStatus.Synchronized;

    [MirrorVerified("Release IL")]
    public SynchronizationStatus SynchronizationStatus => f;

    [MirrorVerified("Release IL")]
    private CalculatingStatus g = CalculatingStatus.Idle;

    private bool h;

    [MirrorVerified("Release IL")]
    public CalculatingStatus CalculatingStatus => g;

    [MirrorVerified("Release IL")]
    private EngineResult i;

    [MirrorVerified("Release IL")]
    public EngineResult EngineResult { get => i; set => i = value; }

    [MirrorVerified("Release IL")]
    public bool InterceptAndUpdateResult => true;

    [MirrorVerified("Release IL")]
    public bool UseICalculatableToRestoreResult => true;

    [MirrorVerified("Release IL")]
    public string ErrorText => throw new NotImplementedException();

    [MirrorVerified("Release IL")]
    public EngineError CurrentError => Error;

    public ISpecTableColumn Column => a__;

    public string Rl => Column.Rl;

    [MirrorVerified("Release IL")]
    public bool HideFromCalculationContext
    {
        get => h;
        set
        {
            b_ closure = new b_();
            closure.a_ = this;
            closure.b__ = value;
            bool changed = h != closure.b__;
            if (changed)
            {
                DelegateFunction0<bool> doMethod = closure.b;
                Delegate0 undoMethod = closure.a;
                CommandBuffer.Execute(new UndoableCommand("Change HideFromCalculationContext", doMethod, undoMethod));
            }
        }
    }

    public int ErrorCount => (Error != null) ? 1 : 0;

    public string ErrorSExpression
    {
        get
        {
            IEquationModel errorCell = Column.ErrorCell;
            if (errorCell != null && errorCell.ErrorNode != null)
            {
                return errorCell.ErrorNode.SExpression;
            }
            return "";
        }
    }

    public string ErrorCode
    {
        get
        {
            EngineError error = Error;
            if (error != null && !string.IsNullOrEmpty(error.ErrorCode))
            {
                return error.ErrorCode;
            }
            return "";
        }
    }

    public bool IsCommitted => !Column.IsExpressionValueModified;

    public EngineError Error
    {
        get
        {
            IEquationModel errorCell = Column.ErrorCell;
            return (errorCell == null) ? null : errorCell.CalculationError;
        }
    }

    public event Action<ICalculatable> RequestEvaluation;

    public event Func<ICalculatable, string, IResultNode> GetValueOfIdentifierBefore;

    public event Action<ICalculatable> TreatAsUpToDate;

    public event PropertyChangedEventHandler PropertyChanged;

    public event EventHandler<RequestShowErrorEventArgs> RequestShowError = a_.b ?? (a_.b = new EventHandler<RequestShowErrorEventArgs>(a_.a__.a));

    // Mathcad's private Column setter is the obfuscated method a.
    private void a(ISpecTableColumn value) => a__ = value;

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public SpecTableCalculatableWrapper(ISpecTableColumn column)
    {
        a(column);
        column.Header.WarningsOccurred += a;
    }

    private void a()
    {
        EngineResult engineResult = EngineResult;
        EngineResult = new EngineResult(engineResult, Column.Header.Warnings?.CollectAsList(a_.c ?? (a_.c = new Func<(RedefinitionWarning parsedWarning, MathNode warningNode), EngineRedefInfo>(a_.a__.a))));
    }

    public void Commit()
    {
        Column.ClearIsExpressionValueModified();
        if (RequestEvaluation != null)
        {
            RequestEvaluation(this);
        }
    }

    public void SetStatusSynchronized()
    {
        if (TreatAsUpToDate != null)
        {
            TreatAsUpToDate(this);
        }
    }

    public void SetSynchronizationStatus(SynchronizationStatus syncStatus)
    {
        f = syncStatus;
        a(SyncStatusChangedEventArgs.GetArgs());
    }

    public void SetCalculatingStatus(CalculatingStatus computingStatus)
    {
        g = computingStatus;
        a(CalculatingStatusChangedEventArgs.GetArgs());
    }

    public void SetError(EngineError error)
    {
        EngineError previous = Error;
        Column.HandleError(error);
        if (error != previous)
        {
            a(ErrorChangedEventArgs.GetArgs());
        }
    }

    public void SetRedefinitionWarnings(IList<EngineRedefInfo> warnings)
    {
        Column.Header.SetRedefinitionWarnings(warnings);
    }

    private void a(string A_0)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(A_0));
        }
    }

    private void a(PropertyChangedEventArgs A_0)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, A_0);
        }
    }

    public bool ContainsError(EngineError error)
    {
        if (Equals(error.ErrorSource))
        {
            return true;
        }
        return false;
    }

    public void ShowError(EngineError error)
    {
        RequestShowError(this, new RequestShowErrorEventArgs(error));
    }

    partial class a_
    {
        [MirrorName("a")]
        public static readonly a_ a__;

        public static EventHandler<RequestShowErrorEventArgs> b;

        public static Func<(RedefinitionWarning parsedWarning, MathNode warningNode), EngineRedefInfo> c;

        static a_()
        {
            a__ = new a_();
        }

        [MirrorVerified("Release IL")]
        public a_() { }

        [MirrorVerified("Release IL")]
        internal void a(object valueArg, RequestShowErrorEventArgs requestShowErrorEventArgs) { }

        [MirrorVerified("Release IL")]
        internal EngineRedefInfo a(ValueTuple<RedefinitionWarning, MathNode> valueTuple) => valueTuple.Item1.Original;
    }

    partial class b_
    {
        [MirrorName("a")]
        public SpecTableCalculatableWrapper a_;

        [MirrorName("b")]
        public bool b__;

        [MirrorVerified("Release IL")]
        public b_() { }

        [MirrorStub]
        [MirrorBlocked("Mathcad calls a(string) with a non-virtual call on a field receiver, which Roslyn does not emit")]
        internal bool b() => throw MirrorStub.NotImplemented();

        [MirrorStub]
        [MirrorBlocked("Mathcad calls a(string) with a non-virtual call on a field receiver, which Roslyn does not emit")]
        internal void a() => throw MirrorStub.NotImplemented();
    }
}
