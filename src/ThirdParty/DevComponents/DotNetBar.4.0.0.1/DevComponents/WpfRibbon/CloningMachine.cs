#nullable disable
using System;
using System.Collections;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Xml;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal static partial class CloningMachine
{
    [MirrorVerified("Release IL")]
    internal static ButtonDropDown Clone(ButtonDropDown source, bool deepCopy)
    {
        ButtonDropDown buttonDropDown = new ButtonDropDown();
        buttonDropDown.Name = source.Name;
        buttonDropDown.Role = source.Role;
        buttonDropDown.ColorClass = source.ColorClass;
        buttonDropDown.ExpandPosition = source.ExpandPosition;
        buttonDropDown.ExpandVisibility = source.ExpandVisibility;
        buttonDropDown.ImagePosition = source.ImagePosition;
        buttonDropDown.InputGestureText = source.InputGestureText;
        buttonDropDown.IsCheckable = source.IsCheckable;
        CopyBindingOrValue(source, buttonDropDown, ButtonDropDown.IsCheckedProperty);
        if (source.Command == null)
        {
            buttonDropDown.IsEnabled = source.IsEnabled;
        }
        buttonDropDown.PartVisibility = source.PartVisibility;
        buttonDropDown.PopupPlacement = source.PopupPlacement;
        buttonDropDown.PopupType = source.PopupType;
        buttonDropDown.Role = source.Role;
        buttonDropDown.ContentExpands = source.ContentExpands;
        buttonDropDown.InlineExpand = source.InlineExpand;
        buttonDropDown.ToolTip = source.ToolTip;
        buttonDropDown.Command = source.Command;
        CopyBindingOrValue(source, buttonDropDown, ButtonDropDown.CommandParameterProperty);
        CopyBindingOrValue(source, buttonDropDown, ButtonDropDown.CommandTargetProperty);
        if (!(buttonDropDown.Command is ButtonDropDownCommand))
        {
            buttonDropDown.Header = XamlClone(source.Header);
            buttonDropDown.Image = XamlClone(source.Image);
            buttonDropDown.ImageSmall = XamlClone(source.ImageSmall);
        }
        buttonDropDown.WrapLabel = source.WrapLabel;
        if (deepCopy)
        {
            CloneCollection(source.Items, buttonDropDown.Items);
        }
        RoutedEventHandlerCloner.CopyHandlers(source, buttonDropDown, ButtonDropDown.ClickEvent);
        RoutedEventHandlerCloner.CopyHandlers(source, buttonDropDown, ButtonDropDown.CheckedEvent);
        RoutedEventHandlerCloner.CopyHandlers(source, buttonDropDown, ButtonDropDown.UncheckedEvent);
        RoutedEventHandlerCloner.CopyHandlers(source, buttonDropDown, ButtonDropDown.PopupOpenedEvent);
        RoutedEventHandlerCloner.CopyHandlers(source, buttonDropDown, ButtonDropDown.PopupClosedEvent);
        return buttonDropDown;
    }

    [MirrorVerified("Release IL")]
    private static void CopyBindingOrValue(DependencyObject source, DependencyObject target, DependencyProperty property)
    {
        Binding binding = BindingOperations.GetBinding(source, property);
        if (binding != null)
        {
            BindingOperations.SetBinding(target, property, binding);
            return;
        }
        object obj = source.ReadLocalValue(property);
        if (obj != DependencyProperty.UnsetValue)
        {
            target.SetValue(property, obj);
        }
    }

    [MirrorVerified("Release IL")]
    internal static ButtonPanel Clone(ButtonPanel source, bool deepCopy)
    {
        ButtonPanel buttonPanel = new ButtonPanel();
        buttonPanel.Name = source.Name;
        buttonPanel.Orientation = source.Orientation;
        buttonPanel.FixedWidth = source.FixedWidth;
        buttonPanel.FixedHeight = source.FixedHeight;
        CloneCollection(source.Children, buttonPanel.Children);
        return buttonPanel;
    }

    [MirrorVerified("Release IL")]
    internal static GroupPanel Clone(GroupPanel source, bool deepCopy)
    {
        GroupPanel groupPanel = new GroupPanel();
        groupPanel.Name = source.Name;
        groupPanel.Orientation = source.Orientation;
        groupPanel.FixedWidth = source.FixedWidth;
        groupPanel.FixedHeight = source.FixedHeight;
        groupPanel.BorderBrush = source.BorderBrush;
        groupPanel.LightBorderBrush = source.LightBorderBrush;
        groupPanel.CornerRadius = source.CornerRadius;
        CloneCollection(source.Children, groupPanel.Children);
        return groupPanel;
    }

    [MirrorVerified("Release IL")]
    internal static StackPanel Clone(StackPanel source, bool deepCopy)
    {
        StackPanel stackPanel = new StackPanel();
        stackPanel.Name = source.Name;
        stackPanel.Orientation = source.Orientation;
        stackPanel.Width = source.ActualWidth;
        stackPanel.Height = source.ActualHeight;
        CloneCollection(source.Children, stackPanel.Children);
        return stackPanel;
    }

    [MirrorVerified("Release IL")]
    internal static object GetObjectCopy(object o, bool deepCopy)
    {
        if (o == null)
        {
            return null;
        }
        if (o is ButtonDropDown)
        {
            return Clone((ButtonDropDown)o, deepCopy);
        }
        if (o is GroupPanel)
        {
            return Clone((GroupPanel)o, deepCopy);
        }
        if (o is StackPanel)
        {
            return Clone((StackPanel)o, deepCopy);
        }
        if (o is ButtonPanel)
        {
            return Clone((ButtonPanel)o, deepCopy);
        }
        if (o is RibbonBar)
        {
            return Clone((RibbonBar)o, deepCopy);
        }
        if (o is string)
        {
            return o.ToString();
        }
        XmlReader reader = XmlReader.Create(new StringReader(XamlWriter.Save(o)));
        object result = null;
        try
        {
            result = XamlReader.Load(reader);
        }
        catch (Exception)
        {
            DebugTools.FailAssertion("the object does not have constructor without parameters.");
        }
        return result;
    }

    [MirrorVerified("Release IL")]
    internal static void CloneCollection(UIElementCollection source, UIElementCollection target)
    {
        foreach (UIElement item in source)
        {
            if (GetObjectCopy(item, deepCopy: true) is UIElement element)
            {
                target.Add(element);
            }
        }
    }

    [MirrorVerified("Release IL")]
    internal static void CloneCollection(ItemCollection source, ItemCollection target)
    {
        foreach (object item in (IEnumerable)source)
        {
            object objectCopy = GetObjectCopy(item, deepCopy: true);
            if (objectCopy != null)
            {
                target.Add(objectCopy);
            }
        }
    }

    [MirrorVerified("Release IL")]
    internal static object XamlClone(object source)
    {
        if (source == null)
        {
            return null;
        }
        if (source is string)
        {
            return source.ToString();
        }
        if (source.GetType().IsValueType)
        {
            return source;
        }
        return XamlReader.Load(XmlReader.Create(new StringReader(XamlWriter.Save(source))));
    }

    [MirrorVerified("Release IL")]
    internal static RibbonBar Clone(RibbonBar source, bool deepCopy)
    {
        RibbonBar ribbonBar = new RibbonBar();
        ribbonBar.Name = source.Name;
        ribbonBar.Header = XamlClone(source.Header);
        ribbonBar.DialogLauncherVisible = source.DialogLauncherVisible;
        ribbonBar.IsAutoSizeEnabled = source.IsAutoSizeEnabled;
        ribbonBar.ResizeOrderIndex = source.ResizeOrderIndex;
        ribbonBar.CollapsedHeader = XamlClone(source.CollapsedHeader);
        ribbonBar.CollapsedImage = XamlClone(source.CollapsedImage);
        ribbonBar.VerticalAlignment = source.VerticalAlignment;
        ribbonBar.HorizontalAlignment = source.HorizontalAlignment;
        ribbonBar.HorizontalContentAlignment = source.HorizontalContentAlignment;
        ribbonBar.VerticalContentAlignment = source.VerticalContentAlignment;
        RoutedEventHandlerCloner.CopyHandlers(source, ribbonBar, RibbonBar.LaunchDialogEvent);
        if (deepCopy)
        {
            CloneCollection(source.Items, ribbonBar.Items);
        }
        return ribbonBar;
    }
}
