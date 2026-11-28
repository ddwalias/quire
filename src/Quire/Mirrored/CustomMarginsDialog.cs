using System.ComponentModel;
using System;
using System.Windows.Markup;
using Quire.Wpf;

using System.Windows;
using System.Windows.Controls;
using Quire.Controls.Core;

namespace Quire;

public partial class CustomMarginsDialog
{
    private readonly CustomMarginsViewModel _viewModel;

    private SpiritMainWindow _ownerWindow;

    public Thickness NewPageMargin => _viewModel.NewPageMargin;

    public static void ShowDialog(SpiritMainWindow owner, FrameworkElement positionProvider, WorksheetPageLayout pageLayout)
    {
        CustomMarginsDialog dialog = new CustomMarginsDialog(owner, pageLayout, new FrameworkElementPositionWrapper(positionProvider));
        if (dialog.ShowDialog() == true)
        {
            pageLayout.SetPageMarginInPageSizeUnits(dialog.NewPageMargin);
            if (pageLayout.MarginType == PageMarginType.Custom)
            {
                dialog._ownerWindow.LastCustomMarginValueSetting = pageLayout.PageMargin;
            }
        }
    }

    private void MarginTextBox_TextChanged(object sender, TextChangedEventArgs args)
    {
        _viewModel.ValidateInput();
    }

    private void OkButton_Click(object sender, RoutedEventArgs args)
    {
        if (_viewModel.HasErrors)
        {
            _viewModel.FixPageMargins();
        }
        else
        {
            DialogResult = true;
        }
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        // Release IL tests SizeToContent with bne.un and skips to the return, so the guard is nested.
        if (SizeToContent == SizeToContent.WidthAndHeight)
        {
            if (sizeInfo.NewSize.Width.IsGreaterThanOrEqual(MinWidth) && sizeInfo.NewSize.Height.IsGreaterThanOrEqual(MinHeight))
            {
                SizeToContent = SizeToContent.Manual;
                DebugTools.DevAssert(sizeInfo.PreviousSize == default, null);
            }
        }
    }

    private CustomMarginsDialog(SpiritMainWindow owner, WorksheetPageLayout currentPageLayout, IPositionProvider positionProvider)
    {
        _ownerWindow = owner;
        Owner = owner;
        PositionProvider = positionProvider;
        _viewModel = new CustomMarginsViewModel(currentPageLayout);
        DataContext = _viewModel;
        InitializeComponent();
    }

    internal TextBox LeftMarginTextBox;

    internal TextBox RightMarginTextBox;

    internal TextBox TopMarginTextBox;

    internal TextBox BottomMarginTextBox;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/custommarginsdialog.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                LeftMarginTextBox = (TextBox)target;
                LeftMarginTextBox.TextChanged += MarginTextBox_TextChanged;
                break;
            case 2:
                RightMarginTextBox = (TextBox)target;
                RightMarginTextBox.TextChanged += MarginTextBox_TextChanged;
                break;
            case 3:
                TopMarginTextBox = (TextBox)target;
                TopMarginTextBox.TextChanged += MarginTextBox_TextChanged;
                break;
            case 4:
                BottomMarginTextBox = (TextBox)target;
                BottomMarginTextBox.TextChanged += MarginTextBox_TextChanged;
                break;
            case 5:
                ((Button)target).Click += OkButton_Click;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
