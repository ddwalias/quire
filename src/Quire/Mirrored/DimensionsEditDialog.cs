using System.ComponentModel;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Quire.Controls.Core;

namespace Quire;

public partial class DimensionsEditDialog
{
    private DimensionEditDialogViewModel ViewModel { get; }

    public DimensionsEditDialog(DimensionEditDialogViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        DataContext = viewModel;
        lbDimension.ScrollIntoView(viewModel.DimensionSelectedItem);
        lbUnit.ScrollIntoView(viewModel.UnitSelectedItem);
        Title = (string)FindResource("Ptc.Controls.DimensionsEditDialog.Title." + viewModel.Action.ToString());
    }

    protected new void OnOkButtonClick(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }

    internal DimensionsEditDialog _this;

    internal ListBox lbDimension;

    internal ListBox lbUnit;

    internal Button OkButton;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/systemunit/dimensionseditdialog.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (DimensionsEditDialog)target;
                break;
            case 2:
                lbDimension = (ListBox)target;
                break;
            case 3:
                lbUnit = (ListBox)target;
                break;
            case 4:
                OkButton = (Button)target;
                OkButton.Click += OnOkButtonClick;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
