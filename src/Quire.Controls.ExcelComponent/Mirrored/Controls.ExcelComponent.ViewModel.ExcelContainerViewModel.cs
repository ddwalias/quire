using System;
using System.Windows;
using Microsoft.Office.Interop.Excel;
using Quire.Controls.Core;
using Quire.Controls.Core.AttachedBehavior;
using Quire.Controls.Core.Ole;
using Quire.Controls.ExcelComponent.Model;
using Quire.PersistentData;
using Quire.Core;
using Quire.Wpf;

namespace Quire.Controls.ExcelComponent.ViewModel;

public partial class ExcelContainerViewModel
{
    private Size _cachedSize = Size.Empty;

    private static Size _initialSize = Size.Empty;

    private Size? _cachedMinimalSize;

    protected override void PostCreationWindowless()
    {
        base.PostCreationWindowless();
        Model.HideOleObject();
    }

    protected override bool IsStrictMinSize => false;

    public Size Measure(Size constraint)
    {
        Size val = EstablishInitialSize();
        if (val != Size.Empty)
        {
            if (_cachedSize == Size.Empty)
            {
                constraint = val;
            }
            else
            {
                if (double.IsInfinity(constraint.Width))
                {
                    constraint.Width = _cachedSize.Width;
                }
                if (double.IsInfinity(constraint.Height))
                {
                    constraint.Height = _cachedSize.Height;
                }
            }
            _cachedSize = constraint;
        }
        return constraint;
    }

    public override Size EstablishInitialSize()
    {
        if (Size.Empty == _initialSize)
        {
            Workbook safeWorkBook = Model.GetSafeWorkBook(forceRun: false);
            if (safeWorkBook != null)
            {
                try
                {
                    Microsoft.Office.Interop.Excel.Range range = ((_Worksheet)(Worksheet)safeWorkBook.ActiveSheet).get_Range("A1", "G6");
                    _initialSize = new Size(WpfUtils.PointsToDips((double)range.Width), WpfUtils.PointsToDips((double)range.Height));
                }
                catch
                {
                }
            }
        }
        if (!(_initialSize != Size.Empty))
        {
            return new Size(0.0, 0.0);
        }
        return _initialSize;
    }

    private Size? RecalculateMinimalSize()
    {
        Workbook safeWorkBook = Model.GetSafeWorkBook(forceRun: false);
        try
        {
            Worksheet activeSheet = safeWorkBook.ActiveSheet;
            Microsoft.Office.Interop.Excel.Range range = ((_Worksheet)activeSheet).get_Range("A1", Type.Missing);
            return new Size(WpfUtils.PointsToDips((double)range.Width), WpfUtils.PointsToDips((double)range.Height));
        }
        catch (InvalidCastException)
        {
            return Size.Empty;
        }
        catch
        {
            return null;
        }
    }

    // Declared here, not first: the dynamic call-site containers of the two methods above take Mathcad's member ordinals 7 and 8.
    public ExcelContainerViewModel(ExcelContainerModel model)
        : base(model, new Size(67.2, 19.2))
    {
    }

    public override bool IsResizing
    {
        get
        {
            return base.IsResizing;
        }
        protected internal set
        {
            if (value == IsResizing)
            {
                return;
            }
            base.IsResizing = value;
            if (value)
            {
                MinSize = RecalculateMinimalSize().GetValueOrDefault();
            }
        }
    }

    protected override void RunAndCheckAvailabilityOnResizing()
    {
        if (Model.CheckServerAvailable(forceRun: true, OleContainerMessageKeysDict.ResizeMessageKeys) && Model.IsExcelCalculationManualModel() != true && Model.HasAttachedInputsOrOutputs(checkOutputOnly: true))
        {
            Model.SetMessage(MessageCategory.UnsynchronizedResults, NodeMessageAdornerType.Warning, "server_was_started_warning");
        }
    }

    protected override void OnOleSavedSync()
    {
        _cachedMinimalSize = RecalculateMinimalSize();
        base.OnOleSavedSync();
    }

    protected override bool MustTakeLockOnUserDeactivation => false;

    protected override void OnOleSavedAsync()
    {
        if (DebugTools.AssertNotNull(_cachedMinimalSize, null).Passed)
        {
            if (_cachedMinimalSize.Value != Size.Empty)
            {
                MinSize = _cachedMinimalSize.Value;
            }
            _cachedMinimalSize = null;
        }
        base.OnOleSavedAsync();
    }

    public bool? IsAsIcon
    {
        get
        {
            return Model.IsAsIcon;
        }
        set
        {
            Model.IsAsIcon = value;
        }
    }

    public string GetExcelSelectionOrDefault(bool isInput)
    {
        string selection = Selection;
        string format = isInput ? "{0}" : "{0}:{0}";
        if (string.IsNullOrEmpty(selection))
        {
            return string.Format(format, "A1");
        }
        return selection;
    }

    public string Selection => Model.GetSelection();

    public bool Select(string rangeAddress, bool forceRun)
    {
        return Model.Select(rangeAddress, forceRun);
    }

    public bool? GetExcelVersionInstalled(bool forceRun)
    {
        return Model.GetExcelVersionInstalled(forceRun);
    }
}
