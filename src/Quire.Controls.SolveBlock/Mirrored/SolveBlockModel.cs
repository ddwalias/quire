using System.Collections.Generic;

namespace Quire.Controls;

// Members follow Mathcad's metadata token order. The lambda ordinals in <Method>b__N_M names count
// members in this order, so the order below is load-bearing. Unfinished members are unmarked
// placeholders in the same slots so that the closures keep their Mathcad ordinals.
internal partial class SolveBlockModel
{
    private readonly global::System.Collections.Generic.IDictionary<global::Quire.Calculation.Core.ICalculatable, global::Quire.Controls.ISolveBlockCalculatable> _solveBlockCalculatableMap =
        new global::System.Collections.Generic.Dictionary<global::Quire.Calculation.Core.ICalculatable, global::Quire.Controls.ISolveBlockCalculatable>();
    private global::Quire.Controls.ISolverAggregate _solver;

    private const uint GuessValuesSectionIndex = 0;
    private const uint ConstraintSectionIndex = 1;
    private const uint SolverSectionIndex = 2;
    private const int SectionCount = 3;

    public SolveBlockModel()
        : base(null)
    {
    }

    public event global::System.Action ChildCalcErrorChanged;

    private global::Quire.Controls.SolveBlockChildManager SBChildManager =>
        (global::Quire.Controls.SolveBlockChildManager)_childManager;

    public global::Quire.Controls.Core.IWhiteboardItem SolverItem { get; private set; }

    public global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> GuessValueItems =>
        from item in WhiteboardItems.TakeWhile((global::Quire.Controls.Core.IWhiteboardItem item) => item != SolverItem)
            .Union(new global::Quire.Controls.Core.IWhiteboardItem[1] { SolverItem })
        where MatchEquationType(item, global::Quire.Controls.SolveBlockEquationTypes.Definition)
        select item;

    public global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> ConstraintItems =>
        from item in WhiteboardItems.TakeWhile((global::Quire.Controls.Core.IWhiteboardItem item) => item != SolverItem)
            .Union(new global::Quire.Controls.Core.IWhiteboardItem[1] { SolverItem })
        where MatchEquationType(item, global::Quire.Controls.SolveBlockEquationTypes.Constraint)
        select item;

    public override object Clone()
    {
        var clone = new SolveBlockModel();
        CopyStateTo(clone);
        return clone;
    }

    protected override void AddItems(IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> items)
    {
        base.AddItems(items);
        UpdateWhichItemIsSolver();
    }

    protected override void RemoveItems(IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> items)
    {
        base.RemoveItems(items);
        UpdateWhichItemIsSolver();
    }

    protected override void MoveItems(
        global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> items) =>
        base.MoveItems(items);

    public override global::System.Collections.Generic.IEnumerable<global::Quire.Calculation.Core.ICalculatable>
        CalculatableChildren => base.CalculatableChildren;

    public int ChildErrorCountTotal =>
        (from sbCalc in CalculatableChildren.OfType<global::Quire.Controls.ISolveBlockCalculatable>()
         select sbCalc.WrappedCalculatable).OfType<global::Quire.Calculation.Core.ICalculatableInfo>()
        .Sum((global::Quire.Calculation.Core.ICalculatableInfo cinfo) => cinfo.ErrorCount);

    public override string Rl
    {
        get
        {
            if (Solver == null || global::System.String.IsNullOrEmpty(Solver.DefinedRl))
                return "nil";

            return global::System.String.Format(
                "(define {0} {1})", Solver.DefinedRl, SolverResultIdName);
        }
    }

    internal global::Quire.Controls.ISolverAggregate Solver
    {
        get => _solver;
        private set
        {
            _solver = value;
            SolverItem = _solver != null ? GetWhiteboardItemThatOwnsCalculatable(Solver) : null;
        }
    }

    private global::System.Collections.Generic.IEnumerable<global::Quire.Calculation.Core.ICalculatable> CalculatableChildrenAboveSolver =>
        CalculatableChildren.TakeWhile((global::Quire.Calculation.Core.ICalculatable child) => child != Solver);

    private global::Quire.Calculation.Core.Support.SimpleCalculatable SolverResultDefinition { get; set; }

    private global::Quire.Controls.Core.IWhiteboardItem GetWhiteboardItemThatOwnsCalculatable(
        global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        global::Quire.Calculation.Core.ICalculatable wrappedCalculatable = GetWrappedCalculatable(calculatable);
        foreach (global::Quire.Controls.Core.IWhiteboardItem whiteboardItem in WhiteboardItems)
        {
            if (whiteboardItem == wrappedCalculatable)
                return whiteboardItem;
            if (whiteboardItem is global::Quire.Calculation.Core.ICalculatableContainer container &&
                !(container is global::Quire.Calculation.Core.ICalculatableAggregate) &&
                container.CalculatableChildren.Contains(wrappedCalculatable))
                return whiteboardItem;
        }

        return null;
    }

    public IEnumerable<global::Quire.Controls.ISolveBlockCalculatable> AllCalculatables =>
        _solveBlockCalculatableMap.Values;

    public override int BlockSectionCount => SectionCount;

    public override IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> GetBlockSectionItems(uint sectionIdx)
    {
        switch (sectionIdx)
        {
            case GuessValuesSectionIndex:
                return GuessValueItems;
            case ConstraintSectionIndex:
                return ConstraintItems;
            case SolverSectionIndex:
                if (SolverItem != null)
                    return new global::Quire.Controls.Core.IWhiteboardItem[] { SolverItem };
                return null;
            default:
                throw new global::System.IndexOutOfRangeException("solve block contains 3 sections");
        }
    }

    public override string GetBlockSectionName(uint sectionIdx)
    {
        // Release IL returns directly from each case rather than sharing a switch-expression return.
        switch (sectionIdx)
        {
            case GuessValuesSectionIndex:
                return (string)Resources["SolveBlock.GuessValues.Text.Key"];
            case ConstraintSectionIndex:
                return (string)Resources["SolveBlock.Constraints.Text.Key"];
            case SolverSectionIndex:
                return (string)Resources["SolveBlock.Solver.Text.Key"];
            default:
                throw new global::System.IndexOutOfRangeException("solve block contains 3 sections");
        }
    }

    public override double GetBlockSectionMinHeightRatio(uint sectionIdx)
    {
        switch (sectionIdx)
        {
            case GuessValuesSectionIndex:
            case ConstraintSectionIndex:
                return 0.36;
            case SolverSectionIndex:
                return 0.18;
            default:
                throw new global::System.IndexOutOfRangeException("solve block contains 3 sections");
        }
    }

    protected override void FireCalculatableAdded(global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        ListenForErrorChanges(calculatable);
        base.FireCalculatableAdded(calculatable);
        global::System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(
            (global::System.Windows.Threading.DispatcherPriority)4,
            (global::System.Delegate)new global::System.Action(FireSectionsMaybeChanged));
        if (calculatable == Solver)
            Solver.CommitAllChildren();

        global::Quire.Calculation.Core.ICalculatable calculatableToAddToSolverAggregate =
            GetCalculatableToAddToSolverAggregate(calculatable);
        // Release IL branches to mirroring when a target exists, then falls through to return.
        if (calculatableToAddToSolverAggregate != null)
            goto MirrorChild;
        return;

    MirrorChild:
        MirrorChildInSolverAggregate(calculatableToAddToSolverAggregate);
    }

    protected override void FireCalculatableRemoved(global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        if (calculatable == null)
            throw new global::System.InvalidOperationException(
                "Logic error: attempting to remove 'null' calculatable should never happen.");
        StopListeningForErrorChanges(calculatable);
        base.FireCalculatableRemoved(calculatable);
        if (Solver != null)
            Solver.RemoveChild(GetWrappedCalculatable(calculatable));
        FireSectionsMaybeChanged();
    }

    protected override void FireCalculatableMoved(global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        base.FireCalculatableMoved(calculatable);
        if (Solver != null)
            UpdateTheSolverIfNeededToReflectMovedCalculatable(calculatable);
        FireSectionsMaybeChanged();
    }

    private void ListenForErrorChanges(global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        if (calculatable is not global::Quire.Controls.ISolveBlockCalculatable solveBlockCalculatable)
            return;
        if (solveBlockCalculatable.WrappedCalculatable is not global::Quire.Calculation.Core.ICalculatableInfo wrappedCalculatable)
            return;
        wrappedCalculatable.PropertyChanged += HandleWrappedCalcPropertyChanged;
    }

    private void StopListeningForErrorChanges(global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        if (calculatable is not global::Quire.Controls.ISolveBlockCalculatable solveBlockCalculatable)
            return;
        if (solveBlockCalculatable.WrappedCalculatable is not global::Quire.Calculation.Core.ICalculatableInfo wrappedCalculatable)
            return;
        wrappedCalculatable.PropertyChanged -= HandleWrappedCalcPropertyChanged;
    }

    private void HandleEquationControlCommitted(global::Quire.Calculation.Core.ICalculatable calc)
    {
        // Release IL branches directly to the removal body after the shared early return.
        if (calc != null && calc.Equals(Solver?.WrappedCalculatable))
            goto RemoveChild;
        return;

    RemoveChild:
        Solver?.RemoveChild(calc);
    }

    private void HandleWrappedCalcPropertyChanged(
        object sender, global::System.ComponentModel.PropertyChangedEventArgs e)
    {
        string propertyName = e.PropertyName;
        // Release IL branches directly to the selected event body.
        if (propertyName == "Error")
            goto ErrorChanged;

        if (propertyName == "IsCommitted")
            goto Committed;
        return;

    ErrorChanged:
        FireChildCalcErrorChanged();
        return;

    Committed:
        HandleEquationControlCommitted(sender as global::Quire.Calculation.Core.ICalculatable);
    }

    private void FireChildCalcErrorChanged()
    {
        if (ChildCalcErrorChanged != null)
            ChildCalcErrorChanged();
    }

    private void UpdateWhichItemIsSolver()
    {
        SolveBlockCalculatable solveBlockCalculatable = CalculatableChildren.OfType<SolveBlockCalculatable>()
            .FirstOrDefault((SolveBlockCalculatable sbCalc) => sbCalc.EquationType == SolveBlockEquationTypes.Solver);
        if (solveBlockCalculatable == Solver)
            return;

        // Release IL puts the else-branch local in the first slot, so it is declared before the null branch.
        global::Quire.Calculation.Core.ICalculatable solverWrappedCalculatable;
        if (solveBlockCalculatable == null)
        {
            global::Quire.Calculation.Core.ICalculatable wrappedCalculatable = Solver.WrappedCalculatable;
            SBChildManager.Rewrap(Solver);
            _solveBlockCalculatableMap[wrappedCalculatable].Commit();
        }
        else if (Solver == null)
        {
            SBChildManager.Rewrap(solveBlockCalculatable);
            Solver?.Commit();
        }
        else
        {
            solverWrappedCalculatable = Solver.WrappedCalculatable;
            SBChildManager.Rewrap(solveBlockCalculatable, Solver);
            Solver.Commit();
            _solveBlockCalculatableMap[solverWrappedCalculatable].Commit();
        }
    }

    private bool MatchEquationType(global::Quire.Controls.Core.IWhiteboardItem item, global::Quire.Controls.SolveBlockEquationTypes eqType)
    {
        if (item is global::Quire.Calculation.Core.ICalculationHideableChild hideableChild &&
            hideableChild.HideFromCalculationContext)
            return eqType == global::Quire.Controls.SolveBlockEquationTypes.Unknown;
        if (item is global::Quire.Calculation.Core.ICalculatable key && _solveBlockCalculatableMap.ContainsKey(key))
            return _solveBlockCalculatableMap[key].EquationType == eqType;
        if (!(item is global::Quire.Calculation.Core.ICalculatableContainer calculatableContainer) ||
            calculatableContainer is global::Quire.Calculation.Core.ICalculatableAggregate)
            return false;
        foreach (global::Quire.Calculation.Core.ICalculatable calculatableChild in calculatableContainer.CalculatableChildren)
        {
            if (_solveBlockCalculatableMap.TryGetValue(calculatableChild, out var value) && value.EquationType == eqType)
                return true;
        }

        return false;
    }

    private void UpdateTheSolverIfNeededToReflectMovedCalculatable(
        global::Quire.Calculation.Core.ICalculatable movedCalc)
    {
        if (movedCalc == Solver)
        {
            TheSolverMoved();
            return;
        }

        global::Quire.Calculation.Core.ICalculatable wrappedCalculatable = GetWrappedCalculatable(movedCalc);
        if (!IsChildAboveSolver(movedCalc))
        {
            Solver.RemoveChild(wrappedCalculatable);
        }
        else if (Solver.IsChild(wrappedCalculatable))
        {
            global::Quire.Calculation.Core.ICalculatable moveBefore =
                FindSolverChildAfterModelChild(wrappedCalculatable);
            Solver.MoveChildBefore(moveBefore, wrappedCalculatable);
        }
        else if (IsSolverAggregateChildType(movedCalc))
        {
            MirrorChildInSolverAggregate(wrappedCalculatable);
            // Release IL requires a distinct terminal ret after this branch.
            return;
        }
    }

    private void TheSolverMoved()
    {
        global::Quire.Calculation.Core.ICalculatable matchingLastChild = FindModelChildWhichMatchesSolverChild(Solver.LastChild);
        global::System.Collections.Generic.IEnumerable<global::Quire.Calculation.Core.ICalculatable> enumerable;
        if (matchingLastChild == null || IsChildAboveSolver(matchingLastChild))
        {
            enumerable = CalculatableChildren;
            if (matchingLastChild != null)
            {
                enumerable = enumerable.SkipWhile(calc => calc != matchingLastChild).Skip(1);
            }

            foreach (global::Quire.Calculation.Core.ICalculatable item in enumerable)
            {
                if (item == Solver)
                {
                    break;
                }

                if (IsSolverAggregateChildType(item))
                {
                    MirrorChildInSolverAggregate(GetWrappedCalculatable(item));
                }
            }
        }
        else
        {
            Solver.Children
                .SkipWhile(solverChild => IsChildAboveSolver(FindModelChildWhichMatchesSolverChild(solverChild)))
                .ToList()
                .Each(child => Solver.RemoveChild(child));
        }
    }

    private global::Quire.Calculation.Core.ICalculatable FindSolverChildAfterModelChild(global::Quire.Calculation.Core.ICalculatable modelChild)
    {
        global::Quire.Calculation.Core.ICalculatable wrappedCalc = GetWrappedCalculatable(modelChild);
        return CalculatableChildren
            .TakeWhile((global::Quire.Calculation.Core.ICalculatable calc) => calc != Solver)
            .Collect((global::Quire.Calculation.Core.ICalculatable calc) => GetWrappedCalculatable(calc))
            .SkipWhile((global::Quire.Calculation.Core.ICalculatable calc) => calc != wrappedCalc)
            .Skip(1)
            .FirstOrDefault((global::Quire.Calculation.Core.ICalculatable calc) => Solver.IsChild(calc));
    }

    private global::Quire.Calculation.Core.ICalculatable GetCalculatableToAddToSolverAggregate(global::Quire.Calculation.Core.ICalculatable calcAddedToModel)
    {
        if (Solver == null)
            return null;
        if (!CalculatableChildren.TakeWhile((global::Quire.Calculation.Core.ICalculatable child) => child != Solver).Contains(calcAddedToModel))
            return null;
        if (!(calcAddedToModel is global::Quire.Controls.ISolveBlockCalculatable solveBlockCalculatable))
            return calcAddedToModel;
        if (solveBlockCalculatable.EquationType == global::Quire.Controls.SolveBlockEquationTypes.Constraint ||
            solveBlockCalculatable.EquationType == global::Quire.Controls.SolveBlockEquationTypes.Definition)
            return solveBlockCalculatable.WrappedCalculatable;
        return null;
    }

    private global::Quire.Controls.ISolveBlockCalculatable CreateCalculatableWrapper(global::Quire.Calculation.Core.ICalculatable calc, bool forceNotHideable)
    {
        if (_solveBlockCalculatableMap.ContainsKey(calc))
        {
            throw new global::System.ArgumentException("Logic Error: Attempting to add a calculatable wrapper which already exists.", "calc");
        }

        global::Quire.Controls.ISolveBlockCalculatable solveBlockCalculatable;
        bool isHidden = calc is global::Quire.Calculation.Core.ICalculationHideableChild hideableChild && hideableChild.HideFromCalculationContext;
        if (calc is global::Quire.Controls.EquationControl equationControl)
        {
            equationControl.IsWithinSolveBlock = true;
        }

        if (isHidden || global::Quire.Controls.SolveBlockCalculatable.GetEquationTypeOfCalc(calc) != global::Quire.Controls.SolveBlockEquationTypes.Solver || Solver != null)
        {
            global::Quire.Calculation.Core.ICalculatableAggregate calculatableAggregate = calc as global::Quire.Calculation.Core.ICalculatableAggregate;
            if (!forceNotHideable && calc is global::Quire.Calculation.Core.ICalculationHideableChild)
            {
                if (calculatableAggregate != null)
                {
                    solveBlockCalculatable = new global::Quire.Controls.HideableSolveBlockCalculatableAggregate(calculatableAggregate);
                }
                else
                {
                    solveBlockCalculatable = new global::Quire.Controls.HideableSolveBlockCalculatable(calc);
                }
            }
            else if (calculatableAggregate != null)
            {
                solveBlockCalculatable = new global::Quire.Controls.SolveBlockCalculatableAggregate(calculatableAggregate);
            }
            else
            {
                solveBlockCalculatable = new global::Quire.Controls.SolveBlockCalculatable(calc);
            }

            _solveBlockCalculatableMap[calc] = solveBlockCalculatable;
        }
        else
        {
            if (!forceNotHideable && calc is global::Quire.Calculation.Core.ICalculationHideableChild)
            {
                solveBlockCalculatable = new global::Quire.Controls.HideableSolverAggregate(calc);
            }
            else
            {
                solveBlockCalculatable = new global::Quire.Controls.SolverAggregate(calc);
            }

            _solveBlockCalculatableMap[calc] = solveBlockCalculatable;
            solveBlockCalculatable.RequestEvaluation += HandleSolverRequestEvaluation;
            Solver = (global::Quire.Controls.ISolverAggregate)solveBlockCalculatable;
            CalculatableChildrenAboveSolver.Each(child =>
            {
                global::Quire.Calculation.Core.ICalculatable calculatable = child;
                global::Quire.Controls.ISolveBlockCalculatable solveBlockCalculatable2 = child as global::Quire.Controls.ISolveBlockCalculatable;
                global::Quire.Controls.SolveBlockEquationTypes eqType;
                if (solveBlockCalculatable2 == null)
                {
                    eqType = global::Quire.Controls.SolveBlockCalculatable.GetEquationTypeOfCalc(calculatable);
                }
                else
                {
                    eqType = solveBlockCalculatable2.EquationType;
                    calculatable = solveBlockCalculatable2.WrappedCalculatable;
                }

                if (IsSolverAggregateChildType(eqType))
                {
                    Solver.AddChild(calculatable);
                }
            });
        }

        solveBlockCalculatable.PropertyChanged += HandleChildWrapperPropertyChanged;
        return solveBlockCalculatable;
    }

    private void RemoveCalculatableWrapper(global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        global::Quire.Controls.ISolveBlockCalculatable wrapper = _solveBlockCalculatableMap[calculatable];
        wrapper.PropertyChanged -= HandleChildWrapperPropertyChanged;
        if (wrapper == Solver)
        {
            if (calculatable.Equals(Solver?.WrappedCalculatable) &&
                calculatable is global::Quire.Controls.EquationControl equationControl)
            {
                equationControl.IsWithinSolveBlock = false;
                if (equationControl.ContainsSymbolicEvaluation && equationControl.CalculatableChildren.Count() > 1)
                    HandleEquationControlCommitted(calculatable);
            }

            Solver.RequestEvaluation -= HandleSolverRequestEvaluation;
            Solver = null;
            SolverIsNotInADefinition();
        }

        FireSectionsMaybeChanged();
        wrapper.Dispose();
        _solveBlockCalculatableMap.Remove(calculatable);
    }

    private global::Quire.Controls.ISolveBlockCalculatable LookupCalculatableWrapper(
        global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        if (calculatable == null)
            return null;
        if (_solveBlockCalculatableMap.TryGetValue(calculatable, out var wrapper))
            return wrapper;
        return null;
    }

    private void HandleChildCalcHiddenStateChanged(
        global::Quire.Calculation.Core.ICalculatable calc,
        bool hideFromCalculationContext)
    {
        if (calc is global::Quire.Controls.ISolveBlockCalculatable wrapper)
        {
            FireCalculatableHiddenStatusChanged(
                wrapper.WrappedCalculatable as global::Quire.Calculation.Core.ICalculationHideableChild);
            if (wrapper.EquationType == SolveBlockEquationTypes.Solver)
                UpdateWhichItemIsSolver();
        }
    }

    private void HandleContainerChildrenChanged()
    {
        UpdateWhichItemIsSolver();
    }

    protected override global::Quire.Calculation.Core.ICalculatable GetWrappedCalculatable(
        global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        if (!(calculatable is global::Quire.Controls.ISolveBlockCalculatable))
            return calculatable;
        return (calculatable as global::Quire.Controls.ISolveBlockCalculatable).WrappedCalculatable;
    }

    // Placed in Mathcad token order: the lambda ordinal must be b__70_0 as in Release IL.
    private bool IsChildAboveSolver(global::Quire.Calculation.Core.ICalculatable child) =>
        CalculatableChildren.TakeWhile(calc => calc != Solver).Contains(child);

    private static bool IsSolverAggregateChildType(SolveBlockEquationTypes eqType)
    {
        if (eqType != SolveBlockEquationTypes.Definition)
            return eqType == SolveBlockEquationTypes.Constraint;
        return true;
    }

    private static bool IsSolverAggregateChildType(global::Quire.Calculation.Core.ICalculatable modelCalcChild)
    {
        global::Quire.Controls.ISolveBlockCalculatable wrapper =
            modelCalcChild as global::Quire.Controls.ISolveBlockCalculatable;
        SolveBlockEquationTypes equationType;
        if (wrapper != null)
            equationType = wrapper.EquationType;
        else
            equationType = SolveBlockCalculatable.GetEquationTypeOfCalc(modelCalcChild);
        return IsSolverAggregateChildType(equationType);
    }

    private global::Quire.Calculation.Core.ICalculatable FindModelChildWhichMatchesSolverChild(
        global::Quire.Calculation.Core.ICalculatable solverChild)
    {
        global::Quire.Controls.ISolveBlockCalculatable wrapper = LookupCalculatableWrapper(solverChild);
        if (wrapper != null)
            return wrapper;
        if (CalculatableChildren.Contains(solverChild))
            return solverChild;
        return null;
    }

    private void HandleChildWrapperPropertyChanged(
        object sender, global::System.ComponentModel.PropertyChangedEventArgs args)
    {
        if (args.PropertyName == "EquationType")
        {

            var eventArgs =
                (global::Quire.Wpf.PropertyChangedEventArgs<global::Quire.Controls.SolveBlockEquationTypes>)args;
            global::Quire.Controls.ISolveBlockCalculatable wrapper =
                (global::Quire.Controls.ISolveBlockCalculatable)sender;
            if (eventArgs.NewValue == global::Quire.Controls.SolveBlockEquationTypes.Solver)
            {
                global::Quire.Calculation.Core.ICalculatable wrappedCalculatable = wrapper.WrappedCalculatable;
                UpdateWhichItemIsSolver();
                if (Solver == null || wrappedCalculatable != Solver.WrappedCalculatable)
                    wrappedCalculatable.Commit();
            }
            else if (eventArgs.OldValue == global::Quire.Controls.SolveBlockEquationTypes.Solver)
            {
                if (wrapper == Solver)
                    UpdateWhichItemIsSolver();
            }
            else if (!IsSolverAggregateChildType(eventArgs.OldValue) &&
                     IsSolverAggregateChildType(eventArgs.NewValue))
            {
                if (Solver != null && IsChildAboveSolver(wrapper))
                    MirrorChildInSolverAggregate(wrapper);
                wrapper.WrappedCalculatable.Commit();
            }
            else if (IsSolverAggregateChildType(eventArgs.OldValue) &&
                     !IsSolverAggregateChildType(eventArgs.NewValue))
            {
                if (Solver != null && IsChildAboveSolver(wrapper))
                    Solver.RemoveChild(GetWrappedCalculatable(wrapper));
                wrapper.WrappedCalculatable.Commit();
            }

            FireSectionsMaybeChanged();
        }
    }

    private void HandleSolverRequestEvaluation(global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        if (calculatable != Solver)
            throw new global::System.InvalidOperationException(
                "logic error: a handler only for the active solver got called by some other calculatable.");

        if (Solver.IsSolverOfSymbolicContainsFind(Solver.Rl) &&
            GetWrappedCalculatable(calculatable) is global::Quire.Controls.EquationControl
            {
                ContainsSymbolicEvaluation: not false
            } equationControl && equationControl.CalculatableChildren.Count() > 1)
        {
            Solver.AddChildAggregate(equationControl, this);
        }

        if (!string.IsNullOrEmpty(Solver.DefinedRl))
        {
            if (SolverResultDefinition == null)
            {
                SolverResultDefinition = new global::Quire.Calculation.Core.Support.SimpleCalculatable();
                FireCalculatableAdded(SolverResultDefinition);
            }

            // Release IL uses the literal format call instead of interpolated-string lowering.
            SolverResultDefinition.Rl = global::System.String.Format(
                "(define {0} {1})", SolverResultIdName, Solver.DefinedRl);
            FireSolverResultDefinitionEvaluation();
        }
        else
        {
            SolverIsNotInADefinition();
        }
    }

    private void FireSolverResultDefinitionEvaluation()
    {
        SolverResultDefinition.Commit();
        FireRequestEvaluation();
    }

    private void SolverIsNotInADefinition()
    {
        // Release IL branches to the cleanup body when the result definition exists.
        if (SolverResultDefinition != null)
            goto RemoveResultDefinition;
        return;

    RemoveResultDefinition:
        FireCalculatableRemoved(SolverResultDefinition);
        SolverResultDefinition = null;
        FireRequestEvaluation();
    }

    private void MirrorChildInSolverAggregate(global::Quire.Calculation.Core.ICalculatable newSolverChild)
    {
        global::Quire.Calculation.Core.ICalculatable insertBefore = FindSolverChildAfterModelChild(newSolverChild);
        Solver.InsertChildBefore(insertBefore, GetWrappedCalculatable(newSolverChild));
    }


    public global::System.Windows.ResourceDictionary Resources { get; set; }

    protected override global::Quire.Calculation.Core.Support.CalculatableChildHider InitializeChildManager()
    {
        return new SolveBlockChildManager(
            WhiteboardItems,
            FireCalculatableAdded,
            FireCalculatableRemoved,
            FireCalculatableMoved,
            CreateCalculatableWrapper,
            LookupCalculatableWrapper,
            RemoveCalculatableWrapper,
            HandleChildCalcHiddenStateChanged,
            HandleContainerChildrenChanged);
    }

    public SolveBlockEquationTypes GetSolveBlockEquationType(global::Quire.Controls.Core.IWhiteboardItem item)
    {
        if (GuessValueItems.Contains(item))
            return SolveBlockEquationTypes.Definition;
        if (ConstraintItems.Contains(item))
            return SolveBlockEquationTypes.Constraint;
        if (SolverItem != null && SolverItem.Equals(item))
            return SolveBlockEquationTypes.Solver;
        return SolveBlockEquationTypes.Unknown;
    }

    public string GetBlockEquationTypeAttributeName(global::Quire.Controls.Core.IWhiteboardItem item)
    {
        switch (GetSolveBlockEquationType(item))
        {
            case SolveBlockEquationTypes.Constraint:
                return global::Quire.PersistentDataObjects.solveBlockRegionTypeSolveblockcategory.constraint.ToString();
            case SolveBlockEquationTypes.Definition:
                return global::Quire.PersistentDataObjects.solveBlockRegionTypeSolveblockcategory.guessvalue.ToString();
            case SolveBlockEquationTypes.Solver:
                return global::Quire.PersistentDataObjects.solveBlockRegionTypeSolveblockcategory.solver.ToString();
            default:
                return null;
        }
    }

    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    public global::Quire.Controls.ISolveBlockCalculatable UnitTest_GetSolveBlockCalculatableWrapper(
        global::Quire.Calculation.Core.ICalculatable calculatable)
    {
        if (_solveBlockCalculatableMap.TryGetValue(calculatable, out var wrapper))
            return wrapper;
        return null;
    }

    static SolveBlockModel()
    {
        RlFormat = "{0} (subscript %0 mc_ORIGIN) {1}";
        RlOdeFormat = "{0} %0 {1}";
        SolverResultIdName = "ui_solver_result";
    }
}
