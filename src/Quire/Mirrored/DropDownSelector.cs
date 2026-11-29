using System.ComponentModel;
using Quire.DevComponents.WpfRibbon;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using Quire.Xml;

namespace Quire;

public partial class DropDownSelector
{
    public DropDownSelector()
    {
        InitializeComponent();
        ItemContainerGenerator.StatusChanged += OnItemContainerGeneratorOnStatusChanged;
        UpdateHeader = true;
    }

    private void SubscribeElementToClickEvent(DropDownSelectorItem element)
    {
        if (element != null)
        {
            element.Click -= SelectionChanged;
            element.Click += SelectionChanged;
        }
    }

    protected virtual void UpdateHeaderFromChildItem(IDropDownSelectorItem item)
    {
        if (_headerDict != null && DebugTools.DevAssert(_headerDict.TryGetValue(item, out object value), null).Passed)
        {
            DebugTools.DevAssert(UpdateHeader, null);
            Header = value;
        }
    }

    protected virtual void SelectionChanged(object sender, RoutedEventArgs e)
    {
        if (sender is IDropDownSelectorItem item)
        {
            CheckedValue = item.Value;
            Binding binding = BindingOperations.GetBinding(this, CurrentValueProperty);
            if (binding != null && binding.Mode == BindingMode.TwoWay)
            {
                CurrentValue = CheckedValue;
            }

            Command?.Execute(CommandParameter);
        }
    }

    public static readonly DependencyProperty CurrentValueProperty = DependencyProperty.Register(
        "CurrentValue",
        typeof(object),
        typeof(DropDownSelector),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, HandleCurrentValueChange));

    public static readonly DependencyProperty CheckedValueProperty = DependencyProperty.Register(
        "CheckedValue",
        typeof(object),
        typeof(DropDownSelector),
        new FrameworkPropertyMetadata(null));

    protected Dictionary<IDropDownSelectorItem, object> _headerDict;

    public EmptyDropDownSelectorItem[] EmptyItems { get; set; } = new EmptyDropDownSelectorItem[1]
    {
        new EmptyDropDownSelectorItem()
    };

    public object CurrentValue
    {
        get
        {
            return GetValue(CurrentValueProperty);
        }
        set
        {
            SetValue(CurrentValueProperty, value);
        }
    }

    public object CheckedValue
    {
        get
        {
            return GetValue(CheckedValueProperty);
        }
        set
        {
            SetValue(CheckedValueProperty, value);
        }
    }

    public bool UpdateHeader { get; set; }

    protected IEnumerable<IDropDownSelectorItem> DropDownItems => Items.OfType<IDropDownSelectorItem>();

    private void OnItemContainerGeneratorOnStatusChanged(object sender, EventArgs e)
    {
        if (ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
        {
            return;
        }

        DropDownItems.Select(GetElement).Each(SubscribeElementToClickEvent);
    }

    public override void EndInit()
    {
        SaveHeaders();
        foreach (IDropDownSelectorItem dropDownItem in DropDownItems)
        {
            SubscribeElementToClickEvent(GetElement(dropDownItem));
            if ((dropDownItem.Value == null && CurrentValue == null) || (dropDownItem.Value != null && dropDownItem.Value.Equals(CurrentValue)))
            {
                dropDownItem.IsChecked = true;
            }

            if (dropDownItem.IsChecked)
            {
                UpdateHeaderFromChildItem(dropDownItem);
            }
        }

        base.EndInit();
    }

    private DropDownSelectorItem GetElement(object item)
    {
        if (IsItemItsOwnContainer(item))
        {
            return item as DropDownSelectorItem;
        }

        if (ItemContainerGenerator.ContainerFromItem(item) is UIElement uIElement)
        {
            if (VisualTreeHelper.GetChildrenCount(uIElement) == 0)
            {
                uIElement.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            }

            if (DebugTools.DevAssert(VisualTreeHelper.GetChildrenCount(uIElement) > 0, null).Passed)
            {
                return VisualTreeHelper.GetChild(uIElement, 0) as DropDownSelectorItem;
            }
        }

        return null;
    }

    private void SaveHeaders()
    {
        if (!UpdateHeader)
        {
            _headerDict = null;
        }
        else
        {
            if (Items.Count == 0)
            {
                return;
            }

            _headerDict = new Dictionary<IDropDownSelectorItem, object>(Items.Count + EmptyItems.Length);
            double maxWidth = 0.0;
            foreach (IDropDownSelectorItem item in DropDownItems.Concat(EmptyItems))
            {
                AddMeasuredDuplicateElemToHeaderDict(item, ref maxWidth);
            }

            SetHeadersMinimumWidth(maxWidth);
        }
    }

    protected void SetHeadersMinimumWidth(double maxWidth)
    {
        if (DebugTools.DevAssert(maxWidth > 0.0, null).Passed && DebugTools.AssertNotNull(_headerDict, null).Passed)
        {
            foreach (FrameworkElement item in _headerDict.Values.OfType<FrameworkElement>())
            {
                item.MinWidth = maxWidth;
            }
        }
    }

    protected void AddMeasuredDuplicateElemToHeaderDict(IDropDownSelectorItem item, ref double maxWidth)
    {
        if (DebugTools.AssertNotNull(_headerDict, null).Failed)
        {
            return;
        }

        object duplicate = Duplicate(item.Header);
        _headerDict.Add(item, duplicate);
        if (duplicate is FrameworkElement frameworkElement)
        {
            frameworkElement.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double width = frameworkElement.DesiredSize.Width;
            if (width > maxWidth)
            {
                maxWidth = width;
            }
        }
    }

    protected static void HandleCurrentValueChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        DropDownSelector obj = d as DropDownSelector;
        DebugTools.DevAssert(obj != null, null);
        obj.UpdateChildrenToValue(e.NewValue);
    }

    protected void UpdateChildrenToValue(object newValue)
    {
        EnsureItemHeader(newValue);
        IDropDownSelectorItem dropDownSelectorItem = null;
        foreach (IDropDownSelectorItem dropDownItem in DropDownItems)
        {
            if (MatchValueToItem(dropDownItem, newValue))
            {
                dropDownItem.IsChecked = true;
                dropDownSelectorItem = dropDownItem;
            }
            else
            {
                dropDownItem.IsChecked = false;
            }
        }

        if (dropDownSelectorItem == null)
        {
            EmptyDropDownSelectorItem[] emptyItems = EmptyItems;
            foreach (EmptyDropDownSelectorItem emptyDropDownSelectorItem in emptyItems)
            {
                if (MatchValueToItem(emptyDropDownSelectorItem, newValue))
                {
                    dropDownSelectorItem = emptyDropDownSelectorItem;
                    break;
                }
            }
        }

        UpdateHeaderFromChildItem(dropDownSelectorItem ?? EmptyItems[0]);
    }

    protected virtual void EnsureItemHeader(object newValue)
    {
    }

    protected static bool MatchValueToItem(IDropDownSelectorItem childItem, object value)
    {
        object childValue = childItem.Value;
        if (value != null && childValue != null)
        {
            return value.ToString().Equals(childValue.ToString());
        }

        return value == childValue;
    }

    private static object Duplicate(object obj)
    {
        if (obj != null)
        {
            if (!(obj is string text))
            {
                return XmlHelper.CreateXamlCopy(obj);
            }

            return new TextBlock
            {
                Text = text
            };
        }

        return null;
    }

    public DropDownSelector()
    {
        InitializeComponent();
        ItemContainerGenerator.StatusChanged += OnItemContainerGeneratorOnStatusChanged;
        UpdateHeader = true;
    }

    static DropDownSelector()
    {
    }

    private void SubscribeElementToClickEvent(DropDownSelectorItem element)
    {
        if (element != null)
        {
            element.Click -= SelectionChanged;
            element.Click += SelectionChanged;
        }
    }

    protected virtual void UpdateHeaderFromChildItem(IDropDownSelectorItem item)
    {
        if (_headerDict != null && DebugTools.DevAssert(_headerDict.TryGetValue(item, out var value), null).Passed)
        {
            DebugTools.DevAssert(UpdateHeader, null);
            Header = value;
        }
    }

    protected virtual void SelectionChanged(object sender, RoutedEventArgs e)
    {
        if (sender is IDropDownSelectorItem dropDownSelectorItem)
        {
            CheckedValue = dropDownSelectorItem.Value;
            Binding binding = BindingOperations.GetBinding((DependencyObject)this, CurrentValueProperty);
            if (binding != null && binding.Mode == BindingMode.TwoWay)
            {
                CurrentValue = CheckedValue;
            }
            Command?.Execute(CommandParameter);
        }
    }

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/dropdownselector.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        _contentLoaded = true;
    }
}
