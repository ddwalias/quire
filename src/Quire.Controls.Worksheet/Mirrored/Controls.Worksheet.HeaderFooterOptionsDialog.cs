using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Quire.Controls.Core;

namespace Quire.Controls.Worksheet;

public partial class HeaderFooterOptionsDialog
{
    public HeaderFooterOptionsViewModel ViewModel { get; set; }

    private HeaderFooterOptionsDialog(IWorksheetViewModel worksheetViewModel)
    {
        InitializeComponent();
        HeaderFooterOptionsViewModel headerFooterOptionsViewModel = new HeaderFooterOptionsViewModel(worksheetViewModel)
        {
            InvalidTotalPagesMessage = (string)TryFindResource("InvalidTotalPagesNumber")
        };
        DataContext = (ViewModel = headerFooterOptionsViewModel);
        BindNumericUpDownActions();
    }

    private void BindNumericUpDownActions()
    {
        PageNumberNumericUpDown.NumberChangedAction = (int value) =>
        {
            ViewModel.HandlePageNumberChanged(PageNumberNumericUpDown, PageNumberNumericUpDown, TotalPagesNumericUpDown);
        };
        TotalPagesNumericUpDown.NumberChangedAction = (int value) =>
        {
            ViewModel.HandlePageNumberChanged(TotalPagesNumericUpDown, PageNumberNumericUpDown, TotalPagesNumericUpDown);
        };
    }

    public static bool ShowHeaderFooterOptionsDialog(Window owner, IWorksheetViewModel worksheetViewModel)
    {
        HeaderFooterOptionsDialog headerFooterOptionsDialog = new HeaderFooterOptionsDialog(worksheetViewModel);
        if (owner != null)
        {
            headerFooterOptionsDialog.Owner = owner;
        }
        return headerFooterOptionsDialog.ShowDialog() == true;
    }

    protected new void OnOkButtonClick(object sender, RoutedEventArgs e)
    {
        base.OnOkButtonClick(sender, e);
        ViewModel.StartingPageNumber = PageNumberNumericUpDown.NumberValue;
        ViewModel.TotalPagesNumber = TotalPagesNumericUpDown.NumberValue;
        ViewModel.IsFirstPageHeaderFooterDifferent = DifferentFirstPageCheckBox.IsChecked == true;
    }

    private void TotalPagesNumericUpDown_OnLostFocus(object sender, RoutedEventArgs e)
    {
        if (TotalPagesNumericUpDown.IsTextBoxEmpty())
        {
            int value = ViewModel.CalculateDefaultTotalPages(PageNumberNumericUpDown.NumberValue);
            ViewModel.UpdateTotalPagesValue(TotalPagesNumericUpDown, value);
        }
    }

    internal Label StartingPageNumberLabel;

    internal NumericUpDown PageNumberNumericUpDown;

    internal Label TotalPagesNumberLabel;

    internal NumericUpDownWatermark TotalPagesNumericUpDown;

    internal CheckBox DifferentFirstPageCheckBox;

    internal Button OkButton;

    private bool _contentLoaded;

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.Controls.Worksheet;component/headerfooteroptionsdialog.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
        case 1:
            StartingPageNumberLabel = (Label)target;
            break;
        case 2:
            PageNumberNumericUpDown = (NumericUpDown)target;
            break;
        case 3:
            TotalPagesNumberLabel = (Label)target;
            break;
        case 4:
            TotalPagesNumericUpDown = (NumericUpDownWatermark)target;
            TotalPagesNumericUpDown.LostFocus += TotalPagesNumericUpDown_OnLostFocus;
            break;
        case 5:
            DifferentFirstPageCheckBox = (CheckBox)target;
            break;
        case 6:
            OkButton = (Button)target;
            OkButton.Click += OnOkButtonClick;
            break;
        default:
            _contentLoaded = true;
            break;
        }
    }
}
