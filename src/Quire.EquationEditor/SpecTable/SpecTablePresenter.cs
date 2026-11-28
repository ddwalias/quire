#nullable disable
using System;
using Quire.Controls.Core;
using Quire.EquationEditor.SpecTable.Model;
using System.Collections.Generic;
using System.Windows;
using Quire.Mirror;
using Quire.Services;
using Quire.Wpf;

namespace Quire.EquationEditor.SpecTable;

public partial class SpecTablePresenter
{
    [MirrorName("a")]
    private readonly ISpecTableView a_;

    [MirrorName("b")]
    private readonly ISpecTableModel b_;

    [MirrorName("c")]
    private readonly IEquationTriadBuilder c_;

    [MirrorName("d")]
    private readonly ISpecTableCellMap d_;

    [MirrorName("e")]
    private static IFrameworkElementFacade e_;

    protected static IFrameworkElementFacade FrameworkElementFacade => f();

    // Mathcad's FrameworkElementFacade getter is the obfuscated method f.
    protected static IFrameworkElementFacade f()
    {
        if (e_ == null || !e_.IsConnected)
        {
            return e_ = AppServiceRegistry.GetService<IFrameworkElementFacade>();
        }
        return e_;
    }

    public SpecTablePresenter(ISpecTableModel model, ISpecTableView view, IEquationTriadBuilder triadBuilder, ISpecTableCellMap cellMap)
    {
        if (model == null)
        {
            throw new ArgumentNullException("model");
        }
        if (view == null)
        {
            throw new ArgumentNullException("view");
        }
        a_ = view;
        b_ = model;
        c_ = triadBuilder;
        d_ = cellMap;
        e();
        b();
        foreach (ISpecTableColumn column in model.Columns)
        {
            foreach (IEquationModel item in column)
            {
                a(item);
            }
        }
        a();
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private void e()
    {
        a_.ShouldHideCell += a;
        a_.OnTraverseForward += c;
        a_.OnTraverseBackward += d;
        a_.NavigateToSpecTableFirstCell += b_.HandleNavigateToFirstCell;
        a_.NavigateToSpecTableLastCell += b_.HandleNavigateToLastCell;
        a_.InputTagChanged += b_.HandleInputTagChanged;
        if (!b_.IsRestrictedReadOnly)
        {
            d();
        }
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private void d()
    {
        a_.AddColumn += b;
        a_.AddRow += a;
        a_.DeleteColumn += b;
        a_.DeleteRow += a;
        a_.RequestRemove += e;
        a_.RequestRemoveSelection += a;
        a_.RequestClearActiveCell += f;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private void c()
    {
        a_.AddColumn -= b;
        a_.AddRow -= a;
        a_.DeleteColumn -= b;
        a_.DeleteRow -= a;
        a_.RequestRemove -= e;
        a_.RequestRemoveSelection -= a;
        a_.RequestClearActiveCell -= f;
    }

    private void f(IEquationControl A_0)
    {
        IEquationModel model = d_.GetAssociatedModel(A_0);
        b_.HandleClearActiveCell(model);
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private void b()
    {
        b_.CellAdded += a;
        b_.TableChanged += a;
        b_.RequestAddSelection += a;
        b_.RequestClearSelection += a_.ClearSelection;
        b_.RequestUpdateCellsVisibility += a_.UpdateCellsVisibility;
        b_.RestrictedReadonlyChanged += a;
    }

    private void a(bool A_0)
    {
        if (A_0)
        {
            c();
        }
        else
        {
            d();
        }
        a_.HandleRestrictedReadonlyChanged(A_0);
    }

    private void a(IEquationControl A_0, int A_1, int A_2, Direction A_3)
    {
        IEquationModel model = d_.GetAssociatedModel(A_0);
        b_.HandleRemoveOrClearSelection(model, A_1, A_2, A_3);
    }

    private void e(IEquationControl A_0)
    {
        IEquationModel model = d_.GetAssociatedModel(A_0);
        b_.HandleOnDelete(model);
    }

    private void d(IEquationControl A_0)
    {
        IEquationModel model = d_.GetAssociatedModel(A_0);
        b_.HandleOnTraverseBackward(model);
    }

    private void c(IEquationControl A_0)
    {
        IEquationModel model = d_.GetAssociatedModel(A_0);
        b_.HandleOnTraverseForward(model);
    }

    private void b(IEquationControl A_0, Direction A_1)
    {
        IEquationModel model = d_.GetAssociatedModel(A_0);
        b_.AddColumn(model, A_1);
    }

    private void a(IEquationControl A_0, Direction A_1)
    {
        IEquationModel model = d_.GetAssociatedModel(A_0);
        b_.AddRow(model, A_1);
    }

    private void b(IEquationControl A_0)
    {
        IEquationModel model = d_.GetAssociatedModel(A_0);
        b_.RemoveColumn(model);
    }

    private void a(IEquationControl A_0)
    {
        IEquationModel model = d_.GetAssociatedModel(A_0);
        b_.RemoveRow(model);
    }

    private void a()
    {
        a_.Clear();
        int column = 0;
        foreach (ISpecTableColumn specColumn in b_.Columns)
        {
            int row = 0;
            foreach (IEquationModel item in specColumn)
            {
                IEquationControl view = d_.GetAssociatedView(item);
                a_.AddChild(view, row, column);
                row++;
            }
            column++;
        }
    }

    [MirrorVerified("Release IL")]
    private void a(int valueValue, int valueValue2) => a_.SelectCells(valueValue, valueValue2);

    private void a(object A_0, ShouldHideCellEventArgs A_1)
    {
        IEquationModel model = d_.GetAssociatedModel(A_1.Cell);
        if (model == null)
        {
            return;
        }
        A_1.ShouldHideCell = b_.IsExtraDataCellOrEmptyScale(model);
    }

    private void a(IEquationModel A_0)
    {
        IEquationControl control = c_.BuildEquationControl(A_0);
        a_.SetDeserializedMathFormatData(control);
        DependencyObject target = control as DependencyObject;
        DebugTools.AssertNotNull(target, null);
        if (a_.MathFormat != null)
        {
            new MathFormatDobjController(target).SetPropertiesFrom(a_.MathFormat);
        }
        IDictionary<IdLabels, ExtendedFont> labeledIdFormat = f().GetLabeledIdFormatProperty(a_);
        if (labeledIdFormat != null)
        {
            target.SetValue(AttachedProperties.LabeledIdFormatProperty, labeledIdFormat);
        }
        target.SetValue(MathFormatAttachedProperties.OverrideLabelColorProperty, f().GetOverrideLabelColor(a_));
        d_.Map(A_0, control);
        a_.FireCellAdded(control);
    }
}
