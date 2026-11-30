#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls.Core;
using Quire.Controls.Worksheet;
using Quire.FunctionalitiesLimitation;
using Quire.Wpf;

namespace Quire;

public partial class TextStylesRibbonBar
{
    private const int NumberOfStylesPerLine = 6;

    private const int ContextMenuDeleteItemIndex = 1;

    public static readonly RoutedUICommand EditTextStyleCommand = new RoutedUICommandWithFunctionalityKey("Open Text Style Dialog for Editing", "EditTextStyle", typeof(TextStylesRibbonBar), EnumFunctionalityKey.EditTextStyle);

    public static readonly RoutedUICommand CreateTextStyleCommand = new RoutedUICommandWithFunctionalityKey("Open Text Style Dialog for Creation", "CreateTextStyle", typeof(TextStylesRibbonBar), EnumFunctionalityKey.CreateTextStyle);

    public static readonly RoutedUICommand DeleteTextStyleCommand = new RoutedUICommandWithFunctionalityKey("Open Text Style Dialog for Creation", "CreateTextStyle", typeof(TextStylesRibbonBar), EnumFunctionalityKey.DeleteTextStyle);

    private void ButtonDropDown_OnChecked(object sender, RoutedEventArgs e)
    {
        int num = ((Collection<TextStyleData>)Gallery.ItemsSource).IndexOf(((ButtonEx)sender).CommandParameter);
        Gallery.GalleryScrollViewer.BringIntoView((double)(num / 6) * ((ButtonEx)sender).Height);
    }

    public void HandleEditTextStyle(object sender, ExecutedRoutedEventArgs e)
    {
        SpiritMainWindow spiritMainWindow = Application.Current.MainWindow as SpiritMainWindow;
        if (!(spiritMainWindow?.ActiveDocument.Worksheet is WorksheetControl worksheetControl))
        {
            return;
        }
        TextStyleData textStyleData = e.Parameter as TextStyleData;
        TextStyle textStyle = new TextStyle(textStyleData);
        if (TextStyleEditDialog.ShowTextStyleEditDialog(textStyle, StyleActionTypeEnum.Edit, worksheetControl.TextStylesManager, spiritMainWindow))
        {
            ChangeTextStyleCommand command = new ChangeTextStyleCommand(new TextStyleData(textStyleData.StyleName, textStyleData.StyleKey, textStyleData.Style, textStyleData.BaseOnKey), new TextStyleData(textStyle.Name, textStyle.StyleKey, textStyle.Style, textStyle.BasedOnKey), worksheetControl.TextStylesManager);
            command.Execute();
        }
    }

    public void HandleDeleteTextStyle(object sender, ExecutedRoutedEventArgs e)
    {
        TextStyleData deleteTextStyleData = e.Parameter as TextStyleData;
        WorksheetControl worksheetControl = (Application.Current.MainWindow as SpiritMainWindow)?.ActiveDocument.Worksheet as WorksheetControl;
        DeleteTextStyleCommand command = new DeleteTextStyleCommand(deleteTextStyleData, worksheetControl.TextStylesManager);
        command.Execute();
    }

    public void HandleCreateTextStyle(object sender, ExecutedRoutedEventArgs e)
    {
        SpiritMainWindow spiritMainWindow = Application.Current.MainWindow as SpiritMainWindow;
        if (spiritMainWindow?.ActiveDocument.Worksheet is not WorksheetControl worksheetControl)
        {
            return;
        }

        TextStyle textStyle = new TextStyle(StyleActionTypeEnum.New.ToString());
        if (TextStyleEditDialog.ShowTextStyleEditDialog(textStyle, StyleActionTypeEnum.New, worksheetControl.TextStylesManager, spiritMainWindow))
        {
            worksheetControl.TextStylesManager.CreateAndAddStyle(textStyle.Name, textStyle.StyleKey.Replace(StyleActionTypeEnum.New.ToString(), textStyle.Name), textStyle.Style, textStyle.BasedOnKey);
        }
    }

    private void StyleButtonOnContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        ButtonEx buttonEx = (ButtonEx)sender;
        if (buttonEx.DataContext is TextStyleData textStyleData && TextStylesDictionary.Instance.Contains(textStyleData.StyleKey))
        {
            ((MenuItem)buttonEx.ContextMenu.Items[1]).IsEnabled = false;
        }
    }

    internal Gallery Gallery;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/textstylesribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 2)
        {
            Gallery = (Gallery)target;
        }
        else
        {
            _contentLoaded = true;
        }
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IStyleConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 1)
        {
            ((ButtonEx)target).ContextMenuOpening += StyleButtonOnContextMenuOpening;
            ((ButtonEx)target).Checked += ButtonDropDown_OnChecked;
        }
    }
}
