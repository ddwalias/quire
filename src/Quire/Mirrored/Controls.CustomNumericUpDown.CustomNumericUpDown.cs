using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Quire.Controls.CustomNumericUpDown;

public partial class CustomNumericUpDown
{
    public static readonly DependencyProperty TargetObjectProperty = DependencyProperty.Register("TargetObject", typeof(global::Quire.Controls.Core.IPropertyAggregate), typeof(CustomNumericUpDown));

    public static readonly DependencyProperty BaseCommandProperty = DependencyProperty.Register("BaseCommand", typeof(ICommand), typeof(CustomNumericUpDown));

    public static readonly DependencyProperty PropertyNameProperty = DependencyProperty.Register("PropertyName", typeof(string), typeof(CustomNumericUpDown));

    public static readonly DependencyProperty NumberValueProperty = DependencyProperty.Register("NumberValue", typeof(int), typeof(CustomNumericUpDown), new PropertyMetadata(-1, OnNumberValueChanged));

    public static readonly DependencyProperty LabelTextProperty = DependencyProperty.Register("LabelText", typeof(string), typeof(CustomNumericUpDown));

    public static readonly DependencyProperty MinimumValueProperty = DependencyProperty.Register("MinimumValue", typeof(int), typeof(CustomNumericUpDown), new PropertyMetadata(int.MinValue));

    public static readonly DependencyProperty MaximumValueProperty = DependencyProperty.Register("MaximumValue", typeof(int), typeof(CustomNumericUpDown), new PropertyMetadata(int.MaxValue));

    public static readonly DependencyProperty ShownValueProperty = DependencyProperty.Register("ShownValue", typeof(string), typeof(CustomNumericUpDown), new PropertyMetadata(""));

    public static readonly DependencyProperty FunctionalityKeyProperty = DependencyProperty.Register("FunctionalityKey", typeof(global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey), typeof(CustomNumericUpDown), new PropertyMetadata(global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey.GlobalCategory, OnFunctionalityKeyChanged));

    public static readonly DependencyProperty CurrentElementOriginProperty = DependencyProperty.RegisterAttached("CurrentElementOrigin", typeof(DependencyObject), typeof(CustomNumericUpDown), new PropertyMetadata(null, CurrentElementChanged));

    public const string Increase = "increase";

    public const string Decrease = "decrease";

    public const int DefaultNumberValue = -1;

    public RoutedUICommand PropertyChangingWrappingCommand;

    public global::Quire.Controls.Core.IPropertyAggregate TargetObject
    {
        get
        {
            return (global::Quire.Controls.Core.IPropertyAggregate)GetValue(TargetObjectProperty);
        }
        set
        {
            SetValue(TargetObjectProperty, value);
        }
    }

    public ICommand BaseCommand
    {
        get
        {
            return (ICommand)GetValue(BaseCommandProperty);
        }
        set
        {
            SetValue(BaseCommandProperty, value);
        }
    }

    public string PropertyName
    {
        get
        {
            return (string)GetValue(PropertyNameProperty);
        }
        set
        {
            SetValue(PropertyNameProperty, value);
        }
    }

    public int NumberValue
    {
        get
        {
            return (int)GetValue(NumberValueProperty);
        }
        set
        {
            SetValue(NumberValueProperty, value);
        }
    }

    public string LabelText
    {
        get
        {
            return (string)GetValue(LabelTextProperty);
        }
        set
        {
            SetValue(LabelTextProperty, value);
        }
    }

    public int MinimumValue
    {
        get
        {
            return (int)GetValue(MinimumValueProperty);
        }
        set
        {
            SetValue(MinimumValueProperty, value);
        }
    }

    public int MaximumValue
    {
        get
        {
            return (int)GetValue(MaximumValueProperty);
        }
        set
        {
            SetValue(MaximumValueProperty, value);
        }
    }

    public string ShownValue
    {
        get
        {
            return (string)GetValue(ShownValueProperty);
        }
        set
        {
            if (int.TryParse(value, out var result) && result < 0)
            {
                value = "";
            }

            SetValue(ShownValueProperty, value);
        }
    }

    public global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey FunctionalityKey
    {
        get
        {
            return (global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey)GetValue(FunctionalityKeyProperty);
        }
        set
        {
            SetValue(FunctionalityKeyProperty, value);
            PropertyChangingWrappingCommand = new global::Quire.Wpf.RoutedUICommandWithFunctionalityKey("Execute base command with extracted value", "PropertyChangingWrappingCommand", typeof(CustomNumericUpDown), FunctionalityKey);
            CommandBindings.Add(new CommandBinding(PropertyChangingWrappingCommand, ExecuteWrappingCommandHandler, CanExecuteWrappingCommandHandler));
        }
    }

    public DependencyObject CurrentElementOrigin
    {
        get
        {
            return (DependencyObject)GetValue(CurrentElementOriginProperty);
        }
        set
        {
            SetValue(CurrentElementOriginProperty, value);
        }
    }

    private void CanExecuteWrappingCommandHandler(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = false;
    }

    public CustomNumericUpDown()
    {
        InitializeComponent();
        DataContext = this;
        PropertyChangingWrappingCommand = new RoutedUICommand("Execute base command with extracted value", "PropertyChangingWrappingCommand", typeof(CustomNumericUpDown));
        CommandBindings.Add(new CommandBinding(PropertyChangingWrappingCommand, ExecuteWrappingCommandHandler));
        global::Quire.License.LicenseManager.Instance.LicenseTypeChanged += OnLicenseTypeChanged;
    }

    public bool IsFunctionalityEnabled => global::Quire.Services.FunctionalityService.Instance.IsFunctionalityEnabled(FunctionalityKey);

    private void OnLicenseTypeChanged(object sender, EventArgs e)
    {
        LockImage.GetBindingExpression(UIElement.VisibilityProperty)?.UpdateTarget();
        Label.GetBindingExpression(Control.FontStyleProperty)?.UpdateTarget();
        Label.GetBindingExpression(Control.ForegroundProperty)?.UpdateTarget();
        ValueTextBox.GetBindingExpression(Control.FontStyleProperty)?.UpdateTarget();
        ValueTextBox.GetBindingExpression(Control.ForegroundProperty)?.UpdateTarget();
    }

    private static void OnNumberValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((CustomNumericUpDown)d).UpdateShownValue();
    }

    private static void OnFunctionalityKeyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        CustomNumericUpDown customNumericUpDown = (CustomNumericUpDown)d;
        customNumericUpDown.PropertyChangingWrappingCommand = new global::Quire.Wpf.RoutedUICommandWithFunctionalityKey("Execute base command with extracted value", "PropertyChangingWrappingCommand", typeof(CustomNumericUpDown), (global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey)e.NewValue);
        switch (customNumericUpDown.PropertyName)
        {
            case "ExponentialThreshold":
                global::Quire.Controls.Core.NumberFormat.SetNumberFormatExponentialThresholdCommand = customNumericUpDown.PropertyChangingWrappingCommand;
                global::Quire.Controls.Core.NumberFormat.ExponentialThresholdControl = customNumericUpDown;
                break;
            case "ZeroThreshold":
                global::Quire.Controls.Core.NumberFormat.SetNumberFormatZeroThresholdCommand = customNumericUpDown.PropertyChangingWrappingCommand;
                global::Quire.Controls.Core.NumberFormat.ZeroThresholdControl = customNumericUpDown;
                break;
            case "ComplexThreshold":
                global::Quire.Controls.Core.NumberFormat.SetNumberFormatComplexThresholdCommand = customNumericUpDown.PropertyChangingWrappingCommand;
                global::Quire.Controls.Core.NumberFormat.ComplexThresholdControl = customNumericUpDown;
                break;
        }

        customNumericUpDown.CommandBindings.Add(new CommandBinding(customNumericUpDown.PropertyChangingWrappingCommand, customNumericUpDown.ExecuteWrappingCommandHandler));
    }

    private static void CurrentElementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        CustomNumericUpDown customNumericUpDown = (CustomNumericUpDown)d;
        if (customNumericUpDown.IsPlotControls())
        {
            customNumericUpDown.SetIsEnabledToElements(isEnabled: false);
            if (customNumericUpDown.PropertyName.Equals("ComplexThreshold") || customNumericUpDown.PropertyName.Equals("ZeroThreshold") || customNumericUpDown.PropertyName.Equals("ExponentialThreshold"))
            {
                customNumericUpDown.ShownValue = customNumericUpDown.PropertyName.Equals("ExponentialThreshold") ? 3.ToString() : "";
            }
        }
        else
        {
            customNumericUpDown.SetIsEnabledToElements(customNumericUpDown.IsEnabled);
        }
    }

    private void SetIsEnabledToElements(bool isEnabled)
    {
        isEnabled = isEnabled && IsFunctionalityEnabled;
        ValueTextBox.IsEnabled = isEnabled;
        Label.IsEnabled = isEnabled;
        UpButton.IsEnabled = isEnabled;
        DownButton.IsEnabled = isEnabled;
        if (isEnabled || !IsFunctionalityEnabled)
        {
            UpdateShownValue();
        }
    }

    private bool IsPlotControls()
    {
        bool isPlot = CurrentElementOrigin is global::Quire.Controls.Core.IPlotRegionCommonProperties;
        if (!isPlot && CurrentElementOrigin is global::Quire.Controls.Core.RegionCollectionWithProperty collection && collection.AtLeastOneItemImplementsIPlotRegionCommonProperties)
        {
            isPlot = collection.Regions.All(region => region is global::Quire.Controls.Core.IPlotRegionCommonProperties);
        }

        return isPlot;
    }

    private void UpdateShownValue()
    {
        if (!(CurrentElementOrigin is global::Quire.Controls.Plots.View.PlotControlBase))
        {
            ShownValue = NumberValue.ToString();
        }
    }

    public void DisableAndSetTemporaryValue(string value)
    {
    }

    private bool IsValidNumberValue(object value)
    {
        if (value is int num)
        {
            if (num >= MinimumValue)
            {
                return num <= MaximumValue;
            }

            return false;
        }

        return false;
    }

    private void UpButton_Click(object sender, RoutedEventArgs e)
    {
        if (!CheckIfFreemiumAndShowAboutBox())
        {
            CallWrappingCommand(NumberValue, Increase);
        }
    }

    private void DownButton_Click(object sender, RoutedEventArgs e)
    {
        if (!CheckIfFreemiumAndShowAboutBox())
        {
            CallWrappingCommand(NumberValue, Decrease);
        }
    }

    private void CallWrappingCommand(int dependencyPropVal, string userData = null)
    {
        if (IsFunctionalityEnabled)
        {
            global::Quire.Controls.Core.SetPropertyValueCommandParameter parameter = GenerateParameterObjectForWrappingCommand(dependencyPropVal, userData);
            if (PropertyChangingWrappingCommand.CanExecute(parameter, this))
            {
                PropertyChangingWrappingCommand.Execute(parameter, this);
            }
        }
    }

    private global::Quire.Controls.Core.SetPropertyValueCommandParameter GenerateParameterObjectForWrappingCommand(int dependencyPropVal, string userData = null)
    {
        return new global::Quire.Controls.Core.SetPropertyValueCommandParameter(TargetObject, PropertyName, dependencyPropVal, userData);
    }

    private void ExecuteBaseCommand(global::Quire.Controls.Core.SetPropertyValueCommandParameter commandParameters)
    {
        BaseCommand?.Execute(commandParameters);
    }

    public void ExecuteWrappingCommandHandler(object sender, ExecutedRoutedEventArgs args)
    {
        if (!IsFunctionalityEnabled)
        {
            return;
        }

        global::Quire.Controls.Core.SetPropertyValueCommandParameter parameter = (global::Quire.Controls.Core.SetPropertyValueCommandParameter)args.Parameter;
        if (parameter.DependencyPropVal.Equals(-1) && parameter.UserData != null)
        {
            parameter.DependencyPropVal = null;
            ExecuteBaseCommand(parameter);
            return;
        }

        if (parameter.DependencyPropVal is int number)
        {
            string userData = parameter.UserData;
            switch (userData)
            {
                case Increase:
                    parameter.DependencyPropVal = Math.Min(MaximumValue, number + 1);
                    break;
                case Decrease:
                    parameter.DependencyPropVal = Math.Max(MinimumValue, number - 1);
                    break;
            }

            if (IsValidNumberValue(parameter.DependencyPropVal) && parameter.TargetObject != null && (!(parameter.TargetObject.GetValueByName(parameter.PropertyName) is int current) || !current.Equals(parameter.DependencyPropVal)))
            {
                ExecuteBaseCommand(parameter);
            }
        }
    }

    private void CustomNumericUpDownPreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is CustomNumericUpDown)
        {
            string text = ValueTextBox.Text;
            if (int.TryParse(text, out int result) && IsValidNumberValue(result))
            {
                if (!text.Equals(result.ToString()))
                {
                    ValueTextBox.Text = result.ToString();
                }

                CallWrappingCommand(result);
            }
            else
            {
                UpdateShownValue();
                ValueTextBox.Text = ShownValue;
            }
        }
    }

    private void CustomNumericUpDownPreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is CustomNumericUpDown)
        {
            CheckIfFreemiumAndShowAboutBox();
        }
    }

    private bool CheckIfFreemiumAndShowAboutBox()
    {
        bool flag = false;
        _ = FunctionalityKey;
        if (!IsFunctionalityEnabled)
        {
            flag = true;
            global::Quire.AppCommands.DisplayFreemiumAboutBox.Execute(new global::Quire.FunctionalitiesLimitation.DisplayFreemiumAboutBoxCommandParameter(this, FunctionalityKey), null);
        }

        ValueTextBox.IsReadOnly = flag;
        return flag;
    }

    private void ValueTextBox_OnGotFocus(object sender, RoutedEventArgs e)
    {
        SelectAllTextInValueTextBox();
    }

    private void ValueTextBox_OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        SelectAllTextInValueTextBox();
    }

    private void SelectAllTextInValueTextBox()
    {
        Dispatcher.BeginInvoke((Action)(() =>
        {
            ValueTextBox.SelectAll();
        }), DispatcherPriority.Input);
    }

    private void CustomNumericUpDownOnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is CustomNumericUpDown && e != null && ((int)e.Key == 6 || (int)e.Key == 6))
        {
            Keyboard.Focus(null);
            e.Handled = true;
        }
    }

    private void ValueTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (sender is TextBox element)
        {
            Keyboard.Focus(element);
        }
    }

    internal global::System.Windows.Controls.Label Label;

    internal global::System.Windows.Controls.Image LockImage;

    internal global::System.Windows.Controls.TextBox ValueTextBox;

    internal global::Quire.DevComponents.WpfRibbon.ButtonDropDown UpButton;

    internal global::Quire.DevComponents.WpfRibbon.ButtonDropDown DownButton;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/controls/customnumericupdown/customnumericupdown.xaml", UriKind.Relative);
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
                ((CustomNumericUpDown)target).PreviewLostKeyboardFocus += CustomNumericUpDownPreviewLostKeyboardFocus;
                ((CustomNumericUpDown)target).PreviewGotKeyboardFocus += CustomNumericUpDownPreviewGotKeyboardFocus;
                ((CustomNumericUpDown)target).PreviewKeyDown += CustomNumericUpDownOnPreviewKeyDown;
                break;
            case 2:
                Label = (Label)target;
                break;
            case 3:
                LockImage = (Image)target;
                break;
            case 4:
                ValueTextBox = (TextBox)target;
                ValueTextBox.GotKeyboardFocus += ValueTextBox_OnGotFocus;
                ValueTextBox.PreviewMouseLeftButtonDown += ValueTextBox_OnPreviewMouseLeftButtonDown;
                ValueTextBox.AddHandler(DataObject.PastingEvent, new DataObjectPastingEventHandler(ValueTextBox_Pasting));
                break;
            case 5:
                UpButton = (global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target;
                UpButton.Click += UpButton_Click;
                break;
            case 6:
                DownButton = (global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target;
                DownButton.Click += DownButton_Click;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
