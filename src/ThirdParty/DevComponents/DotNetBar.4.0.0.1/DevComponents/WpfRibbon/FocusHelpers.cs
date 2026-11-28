using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace Quire.DevComponents.WpfRibbon;

internal static partial class FocusHelpers
{
    internal static bool FocusFirstChild(ItemsControl ic)
    {
        foreach (object item in (IEnumerable)ic.Items)
        {
            if (item is UIElement { IsVisible: not false, IsEnabled: not false, Focusable: not false } element)
            {
                return element.Focus();
            }
        }
        return false;
    }

    internal static bool FocusFirstChild(Panel p)
    {
        foreach (UIElement child in p.Children)
        {
            if (child.IsVisible && child.IsEnabled && child.Focusable)
            {
                return child.Focus();
            }
        }
        return false;
    }
}
