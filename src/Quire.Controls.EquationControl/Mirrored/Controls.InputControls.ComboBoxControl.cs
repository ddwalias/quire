using Quire.Controls.Core;
using Quire.EquationEditor.View;
using Quire.FunctionalitiesLimitation;
using Quire.Services;
using Quire.Wpf;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System;
using System.Windows;
namespace Quire.Controls.InputControls;

public partial class ComboBoxControl
{

    private void OnCloseComboBoxDropDown(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        IsDropDownOpen = false;
    }

    public Quire.Controls.InputControls.EditableComboBoxViewModel CreatedEditableViewModel()
    {
        return _viewModel.CreatedEditableViewModel();
    }

    protected override void OnSelectionChanged(System.Windows.Controls.SelectionChangedEventArgs e)
    {
        e.Handled = true;
        base.OnSelectionChanged(e);
    }

    public void OnEditableComboBoxContentChanged()
    {
        RaiseEvent(new RoutedEventArgs(ContentChangedEvent));
        if (!IsEditModeActive)
        {
            RefreshItems(false);
        }
    }

    public Quire.Controls.InputControls.ComboBoxViewModel ViewModel => _viewModel;

    public Quire.EquationEditor.View.IEditableComboBoxVisualTable EditableComboBoxVisualTable => _comboBoxWidget.EditableComboBoxVisualTable;

    private readonly ComboBoxViewModel _viewModel;

    private ComboBoxControlWidget _comboBoxWidget;

    public static readonly Type TypeOfThis;

    public static readonly RoutedEvent ComboBoxEditingModeLostFocusEvent;

    public static readonly RoutedUICommand CloseComboBoxDropDownCommand;

    public static readonly RoutedEvent ContentChangedEvent;

    internal ComboBoxControl ComboBox;

    private bool _contentLoaded;

    public string SelectedItemValue
    {
        get
        {
            if (SelectedValue is string result)
            {
                return result;
            }
            DebugTools.FailAssertion(null, Array.Empty<object>());
            return null;
        }
    }

    public bool IsEditModeActive => _comboBoxWidget?.IsEditModeActive ?? false;

    private bool IsChangeSelectionFunctionalityEnabled => FunctionalityService.Instance.IsFunctionalityEnabled(EnumFunctionalityKey.ChangeComboBoxSelection);

    static ComboBoxControl()
    {
        TypeOfThis = typeof(ComboBoxControl);
        ComboBoxEditingModeLostFocusEvent = EventManager.RegisterRoutedEvent("ComboBoxEditingModeLostFocus", RoutingStrategy.Bubble, typeof(RoutedEventHandler), TypeOfThis);
        CloseComboBoxDropDownCommand = new RoutedUICommand();
        ContentChangedEvent = CommonRoutedEvents.ContentChangedEvent.AddOwner(TypeOfThis);
    }

    public ComboBoxControl()
    {
        _viewModel = new ComboBoxViewModel();
        DataContext = _viewModel;
        InitializeComponent();
        CommandBindings.Add(new CommandBinding(CloseComboBoxDropDownCommand, OnCloseComboBoxDropDown));
    }

    public void OpenEditingMode(EditableComboBoxTableCellsFontFormats cellsFontFormats, ExtendedFont operatorFormat)
    {
        if (DebugTools.DevAssert(IsEnabled, null).Passed)
        {
            if (_comboBoxWidget == null)
            {
                _comboBoxWidget = new ComboBoxControlWidget(this, cellsFontFormats, operatorFormat);
            }
            else
            {
                _comboBoxWidget.Refresh(cellsFontFormats, operatorFormat);
            }
            _comboBoxWidget.OpenEditingMode();
        }
    }

    public void EditingCompleted(bool shouldKeepFocus)
    {
        RefreshItems(shouldKeepFocus);
        if (!IsKeyboardFocusWithin)
        {
            RaiseEvent(new RoutedEventArgs(ComboBoxEditingModeLostFocusEvent, this));
        }
    }

    internal void SetSelectedIndex(int index)
    {
        if (IsChangeSelectionFunctionalityEnabled && DebugTools.DevAssert(0 <= index && index < Items.Count && IsEnabled, null).Passed)
        {
            SelectedIndex = index;
        }
    }

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        if (e.NewFocus == this)
        {
            e.Handled = true;
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (IsDropDownOpen)
        {
            e.Handled = true;
        }
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (IsDropDownOpen)
        {
            e.Handled = true;
        }
    }

    protected override void OnTextInput(TextCompositionEventArgs e)
    {
        base.OnTextInput(e);
        if (IsDropDownOpen)
        {
            e.Handled = true;
        }
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (!IsChangeSelectionFunctionalityEnabled && ((int)e.Key == 24 || (int)e.Key == 26 || (int)e.Key == 20 || (int)e.Key == 19))
        {
            FunctionalitiesLimitationCommands.DisplayFreemiumAboutBox.Execute(new DisplayFreemiumAboutBoxCommandParameter(this, EnumFunctionalityKey.ChangeComboBoxSelection), null);
            e.Handled = true;
        }
        else
        {
            base.OnPreviewKeyDown(e);
        }
    }

    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs mouseEventArgs)
    {
        if (!IsChangeSelectionFunctionalityEnabled)
        {
            FunctionalitiesLimitationCommands.DisplayFreemiumAboutBox.Execute(new DisplayFreemiumAboutBoxCommandParameter(this, EnumFunctionalityKey.ChangeComboBoxSelection), null);
            RaiseEvent(new CustomRoutedEventArgs<MouseButtonEventArgs>(CommonRoutedEvents.BlockedPreviewMouseDownEvent, mouseEventArgs));
            mouseEventArgs.Handled = true;
        }
        else
        {
            base.OnPreviewMouseLeftButtonDown(mouseEventArgs);
        }
    }

    private void RefreshItems(bool shouldKeepFocus)
    {
        DebugTools.DevAssert(shouldKeepFocus == IsKeyboardFocusWithin, null);
        _viewModel.RefreshDataItems();
    }

    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.Controls.EquationControl;component/inputcontrols/implementations/comboboxinputcontrol/comboboxcontrol.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    void IComponentConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 1)
        {
            ComboBox = (ComboBoxControl)target;
        }
        else
        {
            _contentLoaded = true;
        }
    }
}
