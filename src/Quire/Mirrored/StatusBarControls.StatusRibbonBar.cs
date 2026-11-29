using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls.Core;
using Quire.Controls.Worksheet;

namespace Quire.StatusBarControls;

public partial class StatusRibbonBar
{
    public static readonly DependencyProperty PageCountProperty = DependencyProperty.Register("PageCount", typeof(int), typeof(StatusRibbonBar));

    public static readonly DependencyProperty CurrentPageProperty = DependencyProperty.Register("CurrentPage", typeof(int), typeof(StatusRibbonBar), new PropertyMetadata(OnCurrentPageChanged));

    public static readonly DependencyProperty EnableEditCurrentPageProperty = DependencyProperty.Register("EnableEditCurrentPage", typeof(bool), typeof(StatusRibbonBar), new PropertyMetadata(OnEnableEditCurrentPageChanged));

    public static readonly DependencyProperty ActiveDocumentProperty = DependencyProperty.Register("ActiveDocument", typeof(IEngineeringDocument), typeof(StatusRibbonBar));

    private TextBox _tbHead;

    private const string Escape = "\u001b";

    private const int GotoPageMaxLength = 4;

    private int _gotoPage;

    public event PropertyChangedEventHandler PropertyChanged;

    public StatusRibbonBar()
    {
        InitializeComponent();
    }

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public int PageCount
    {
        get
        {
            return (int)GetValue(PageCountProperty);
        }
        set
        {
            SetValue(PageCountProperty, value);
        }
    }

    public int CurrentPage
    {
        get
        {
            return (int)GetValue(CurrentPageProperty);
        }
        set
        {
            SetValue(CurrentPageProperty, value);
        }
    }

    public bool EnableEditCurrentPage
    {
        get
        {
            return (bool)GetValue(EnableEditCurrentPageProperty);
        }
        set
        {
            SetValue(EnableEditCurrentPageProperty, value);
        }
    }

    public int GoToPage
    {
        get
        {
            return _gotoPage;
        }
        set
        {
            _gotoPage = value;
            OnPropertyChanged("GoToPage");
        }
    }

    public IEngineeringDocument ActiveDocument
    {
        get
        {
            return (IEngineeringDocument)GetValue(ActiveDocumentProperty);
        }
        set
        {
            SetValue(ActiveDocumentProperty, value);
        }
    }

    private static void OnEnableEditCurrentPageChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
    {
        if ((bool)e.NewValue)
        {
            ((StatusRibbonBar)target)._tbHead.IsEnabled = true;
            ((StatusRibbonBar)target)._tbHead.Focus();
            ((StatusRibbonBar)target)._tbHead.CaretIndex = GotoPageMaxLength;
        }
    }

    private static void OnCurrentPageChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
    {
        ((StatusRibbonBar)target).GoToPage = (int)e.NewValue;
    }

    private void CurrentPageTextBox_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (e.Text != Escape || ActiveDocument == null)
        {
            return;
        }

        GoToPage = CurrentPage;
        IInputElement inputElement = ActiveDocument.Worksheet as IInputElement;
        IInputElement activeItem = (IInputElement)((IWorksheetControl)inputElement)?.ActiveItem;
        if (activeItem != null && activeItem.IsKeyboardFocused)
        {
            inputElement = activeItem;
        }
        else
        {
            ((IWorksheetViewModel)((Control)inputElement)?.DataContext)?.HandleGoToPage(CurrentPage);
        }

        Keyboard.Focus(inputElement);
        e.Handled = true;
    }

    private void CurrentPageTextBox_OnLostFocus(object sender, RoutedEventArgs e)
    {
        GoToPage = CurrentPage;
        ((TextBox)sender).IsEnabled = false;
        EnableEditCurrentPage = false;
    }

    private void TbHeader_OnLoaded(object sender, RoutedEventArgs e)
    {
        _this._tbHead = (TextBox)sender;
    }

    internal StatusRibbonBar _this;

    internal ButtonDropDown btCurrentPage;

    internal TextBlock tbPageCount;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/statusbarcontrols/statusribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (StatusRibbonBar)target;
                break;
            case 3:
                btCurrentPage = (ButtonDropDown)target;
                break;
            case 4:
                tbPageCount = (TextBlock)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IStyleConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 2)
        {
            ((TextBox)target).Loaded += TbHeader_OnLoaded;
            ((TextBox)target).PreviewTextInput += CurrentPageTextBox_OnPreviewTextInput;
            ((TextBox)target).LostKeyboardFocus += CurrentPageTextBox_OnLostFocus;
        }
    }
}
