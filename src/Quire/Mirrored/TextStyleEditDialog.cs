#nullable disable

using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Quire.Controls.Core;

namespace Quire;

public partial class TextStyleEditDialog
{
    public static readonly DependencyProperty TextStyleNamesProperty = DependencyProperty.Register("TextStyleNames", typeof(string), typeof(TextStyleEditDialogViewModel));

    public const int IndentJumps = 20;

    private readonly global::System.Collections.Hashtable _controlsInError;

    internal TextStyleEditDialog _this;

    internal TextBox _tbName;

    internal FontFamilyComboBox _cbFontFamily;

    internal FontSizeComboBox fontSizeDropDown;

    internal global::Quire.Controls.ColorPicker FontColorPicker;

    internal global::Quire.Controls.ColorPicker HighlightColorPicker;

    internal global::Quire.DevComponents.WpfRibbon.ButtonEx Part_TextAndRegionFormatRibbonBar_ToggleNumbering;

    internal global::Quire.DevComponents.WpfRibbon.ButtonEx Part_TextAndRegionFormatRibbonBar_IncreaseIndentation;

    internal global::Quire.DevComponents.WpfRibbon.ButtonEx Part_TextAndRegionFormatRibbonBar_DecreaseIndentation;

    internal global::Quire.DevComponents.WpfRibbon.ButtonEx AlignLeft;

    internal global::Quire.DevComponents.WpfRibbon.ButtonEx AlignCenter;

    internal global::Quire.DevComponents.WpfRibbon.ButtonEx AlignRight;

    internal global::Quire.DevComponents.WpfRibbon.ButtonEx AlignJustify;

    internal RichTextBox MyRichTextBox;

    internal Button OkButton;

    private bool _contentLoaded;

    public string TextStyleNames
    {
        get
        {
            return (string)GetValue(TextStyleNamesProperty);
        }
        set
        {
            SetValue(TextStyleNamesProperty, value);
        }
    }

    private TextStyleEditDialogViewModel ViewModel { get; }

    public static bool ShowTextStyleEditDialog(ITextStyle textStyle, StyleActionTypeEnum action, ITextStylesManager textStylesManager, SpiritMainWindow owner)
    {
        TextStyleEditDialogViewModel viewModel = new TextStyleEditDialogViewModel(textStyle, action, textStylesManager);
        if (DebugTools.AssertNotNull(viewModel, null).Failed)
        {
            return false;
        }

        TextStyleEditDialog dialog = new TextStyleEditDialog(viewModel);
        if (owner != null)
        {
            dialog.CommandBindings.Add(owner.HelpCommandBinding);
            dialog.Owner = owner;
        }

        return dialog.ShowDialog() == true;
    }

    private TextStyleEditDialog(TextStyleEditDialogViewModel viewModel)
    {
        ViewModel = viewModel;
        TextStyleNames = viewModel.TextStyleNames;
        _controlsInError = new global::System.Collections.Hashtable();
        InitializeComponent();
        InitPreviewWindow();
        DataContext = viewModel;
    }

    protected override void OnClosed(EventArgs e)
    {
        RemoveHandler(Validation.ErrorEvent, new RoutedEventHandler(ValidationErrorEvent));
        base.OnClosed(e);
    }

    private void InitPreviewWindow()
    {
        ViewModel.PreviewBox = MyRichTextBox;
        ViewModel.TextStyleBasedOnKeyNoneLocalized = (string)Resources["BasedOnNoneLocalized"];
        ViewModel.TextStyleNameNewLocalized = (string)Resources["TextStyleNameNewLocalized"];
        MyRichTextBox.SelectAll();
        ViewModel.UpdateMarkerStyle();
        AddHandler(Validation.ErrorEvent, new RoutedEventHandler(ValidationErrorEvent), handledEventsToo: true);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad calls ValidationErrorEventArgs.get_Action with call, Roslyn emits callvirt")]
    private void ValidationErrorEvent(object sender, RoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected void OnOkButtonClick(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }

    private void IncreaseFontSize(object sender, RoutedEventArgs e)
    {
        if (ViewModel.FontSize < 999)
        {
            ViewModel.FontSize = ViewModel.FontSize.GetValueOrDefault() + 1.0;
        }
    }

    private void DecreaseFontSize(object sender, RoutedEventArgs e)
    {
        if (ViewModel.FontSize > 1)
        {
            ViewModel.FontSize -= 1;
        }
    }

    private void IncreaseIndentation(object sender, RoutedEventArgs e)
    {
        ViewModel.TextIndent = ViewModel.TextIndent.GetValueOrDefault() + 20.0;
    }

    private void DecreaseIndentation(object sender, RoutedEventArgs e)
    {
        double indent = ViewModel.TextIndent.GetValueOrDefault() - 20.0;
        if (indent >= 0.0)
        {
            ViewModel.TextIndent = indent;
        }
    }

    private void HighlightColorOnNoColorClicked()
    {
        if (ViewModel.BackgroundColor.Color != Colors.Transparent)
        {
            ViewModel.BackgroundColor = new SolidColorBrush(Colors.Transparent);
        }
    }

    private void FontColorOnNoColorClicked()
    {
        ViewModel.ForegroundColor = null;
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/textstyleeditdialog.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (TextStyleEditDialog)target;
                return;
            case 2:
                _tbName = (TextBox)target;
                return;
            case 3:
                _cbFontFamily = (FontFamilyComboBox)target;
                return;
            case 4:
                fontSizeDropDown = (FontSizeComboBox)target;
                return;
            case 5:
                FontColorPicker = (global::Quire.Controls.ColorPicker)target;
                return;
            case 6:
                HighlightColorPicker = (global::Quire.Controls.ColorPicker)target;
                return;
            case 7:
                ((global::Quire.DevComponents.WpfRibbon.ButtonEx)target).Click += IncreaseFontSize;
                return;
            case 8:
                ((global::Quire.DevComponents.WpfRibbon.ButtonEx)target).Click += DecreaseFontSize;
                return;
            case 9:
                Part_TextAndRegionFormatRibbonBar_ToggleNumbering = (global::Quire.DevComponents.WpfRibbon.ButtonEx)target;
                return;
            case 10:
                Part_TextAndRegionFormatRibbonBar_IncreaseIndentation = (global::Quire.DevComponents.WpfRibbon.ButtonEx)target;
                Part_TextAndRegionFormatRibbonBar_IncreaseIndentation.Click += IncreaseIndentation;
                return;
            case 11:
                Part_TextAndRegionFormatRibbonBar_DecreaseIndentation = (global::Quire.DevComponents.WpfRibbon.ButtonEx)target;
                Part_TextAndRegionFormatRibbonBar_DecreaseIndentation.Click += DecreaseIndentation;
                return;
            case 12:
                AlignLeft = (global::Quire.DevComponents.WpfRibbon.ButtonEx)target;
                return;
            case 13:
                AlignCenter = (global::Quire.DevComponents.WpfRibbon.ButtonEx)target;
                return;
            case 14:
                AlignRight = (global::Quire.DevComponents.WpfRibbon.ButtonEx)target;
                return;
            case 15:
                AlignJustify = (global::Quire.DevComponents.WpfRibbon.ButtonEx)target;
                return;
            case 16:
                MyRichTextBox = (RichTextBox)target;
                return;
            case 17:
                OkButton = (Button)target;
                OkButton.Click += OnOkButtonClick;
                return;
        }

        _contentLoaded = true;
    }
}
