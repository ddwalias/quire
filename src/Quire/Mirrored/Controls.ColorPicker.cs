using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Quire.DevComponents.WpfRibbon;
using Quire.MessageBoxes;

namespace Quire.Controls;

[TypeDescriptionProvider(typeof(ColorPickerTypeDescriptionProvider))]
public partial class ColorPicker
{
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register("SelectedColor", typeof(Brush), typeof(ColorPicker), new PropertyMetadata(OnSelectedColorChanged));

    public static readonly DependencyProperty DefaultColorProperty = DependencyProperty.Register("DefaultColor", typeof(Brush), typeof(ColorPicker), new PropertyMetadata(OnDefaultColorChanged));

    public static readonly DependencyProperty HasNoColorOptionProperty = DependencyProperty.Register("HasNoColorOption", typeof(bool), typeof(ColorPicker), new PropertyMetadata(false));

    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(ColorPicker), new PropertyMetadata((PropertyChangedCallback)null));

    public static readonly RoutedUICommand DisplayCustomColorPickerDialogCommand = new global::Quire.Wpf.RoutedUICommandWithFunctionalityKey("show customColorPicker in a dialog box", "DisplayCustomColorPickerDialog", typeof(ColorPicker), global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey.OpenCustomColorPicker);

    public event global::Quire.Delegate0 NoColorClicked = () =>
    {
    };

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Brush SelectedColor
    {
        get
        {
            return (Brush)GetValue(SelectedColorProperty);
        }
        set
        {
            SetValue(SelectedColorProperty, value);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Brush DefaultColor
    {
        get
        {
            return (Brush)GetValue(DefaultColorProperty);
        }
        set
        {
            SetValue(DefaultColorProperty, value);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool HasNoColorOption
    {
        get
        {
            return (bool)GetValue(HasNoColorOptionProperty);
        }
        set
        {
            SetValue(HasNoColorOptionProperty, value);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ICommand Command { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object CommandParameter
    {
        get
        {
            return GetValue(CommandParameterProperty);
        }
        set
        {
            SetValue(CommandParameterProperty, value);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Brush LastUsed
    {
        get
        {
            return _lastUsed;
        }
        private set
        {
            _lastUsed = value;
            FireProperyChanged("LastUsed");
        }
    }

    public ColorPicker()
    {
        CommandBindings.Add(new CommandBinding(DisplayCustomColorPickerDialogCommand, HandleDisplayCustomColorPickerDialog));
        InitializeComponent();
        NoColorCheckBox.IsChecked = true;
        ColorList.SelectionChanged += OnColorListSelectionChanged;
        NoColorCheckBox.Click += OnNoColorCheckBoxClicked;
        Loaded += (obj, e2) =>
        {
            DisableIfInQuickAccessToolbar();
        };
    }

    private Brush _lastUsed;

    private void DisableIfInQuickAccessToolbar()
    {
        DependencyObject element = this;
        ButtonDropDown dropDown = null;
        bool inQuickAccessToolbar = false;
        while (element != null)
        {
            if (element is ButtonDropDown candidate && dropDown == null)
            {
                dropDown = candidate;
            }

            if (element is Qat || element is QatPanel || element is QatOverflowPanel)
            {
                inQuickAccessToolbar = true;
                break;
            }

            DependencyObject parent = LogicalTreeHelper.GetParent(element);
            if (parent == null && element is Visual)
            {
                parent = VisualTreeHelper.GetParent(element);
            }

            element = parent;
        }

        if (inQuickAccessToolbar && dropDown != null)
        {
            dropDown.Visibility = Visibility.Collapsed;
        }
    }

    private void HandleDisplayCustomColorPickerDialog(object sender, ExecutedRoutedEventArgs e)
    {
        string caption = ((SuperToolTip)((Control)((Control)sender).Parent).ToolTip).Header.ToString();
        CustomColorPicker customColorPicker = new CustomColorPicker(SelectedColor);
        DialogWithOptions dialog = new DialogWithOptions(Application.Current.MainWindow, caption, customColorPicker, new string[2] { "Ok", "Cancel" });
        if (dialog.ShowDialog() == true)
        {
            HandleSelectedCustomColor(((CustomColorPickerViewModel)customColorPicker.DataContext).SelectedColor);
        }
    }

    protected void HandleSelectedCustomColor(Color color)
    {
        LastUsed = new SolidColorBrush(color);
        ApplySelection();
    }

    private void OnColorListSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplySelectionLastUsed();
    }

    private void OnColorListItemPreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (object.Equals(((FrameworkElement)sender).DataContext, ColorList.SelectedItem))
        {
            ApplySelectionLastUsed();
        }
    }

    private void ApplySelectionLastUsed()
    {
        LastUsed = ColorList.SelectedItem as Brush;
        ApplySelection();
    }

    private void ApplySelection()
    {
        if (Command != null)
        {
            Command.Execute(CommandParameter ?? LastUsed);
        }
        else
        {
            SelectedColor = LastUsed;
        }
    }

    private void OnNoColorCheckBoxClicked(object sender, RoutedEventArgs e)
    {
        ColorList.SelectionChanged -= OnColorListSelectionChanged;
        ColorList.SelectedItem = null;
        NoColorCheckBox.IsChecked = true;
        ColorList.SelectionChanged += OnColorListSelectionChanged;
        if (Command != null)
        {
            Command.Execute(null);
        }

        LastUsed = null;
        NoColorClicked?.Invoke();
        e.Handled = true;
    }

    private static void OnSelectedColorChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
    {
        if (target is ColorPicker colorPicker)
        {
            SolidColorBrush brush = colorPicker.SelectedColor != null && !global::Quire.Core.TextFormat.AreColorsEqual(colorPicker.SelectedColor, Brushes.Transparent) ? global::Quire.Controls.Core.ColorPickerHelper.FindClosestMatchingColorInPalette(colorPicker.SelectedColor as SolidColorBrush, colorPicker.ColorList.Items) : null;
            colorPicker.ColorList.SelectionChanged -= colorPicker.OnColorListSelectionChanged;
            colorPicker.ColorList.SelectedItem = brush;
            colorPicker.ColorList.SelectionChanged += colorPicker.OnColorListSelectionChanged;
            colorPicker.NoColorCheckBox.IsChecked = brush == null;
        }
    }

    private static void OnDefaultColorChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
    {
        if (target is ColorPicker colorPicker)
        {
            colorPicker.LastUsed = e.NewValue as Brush;
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    private void FireProperyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    internal ColorPicker _this;

    internal ButtonEx NoColorCheckBox;

    internal ButtonEx MoreColorsBtn;

    internal ListBox ColorList;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/controls/colorpicker.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (ColorPicker)target;
                break;
            case 3:
                NoColorCheckBox = (ButtonEx)target;
                break;
            case 4:
                MoreColorsBtn = (ButtonEx)target;
                break;
            case 5:
                ColorList = (ListBox)target;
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
            EventSetter eventSetter = new EventSetter();
            eventSetter.Event = PreviewMouseDownEvent;
            eventSetter.Handler = new MouseButtonEventHandler(OnColorListItemPreviewMouseDown);
            ((Style)target).Setters.Add(eventSetter);
        }
    }
}
