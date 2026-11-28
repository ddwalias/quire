#nullable disable
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal partial class Utility
{
    [MirrorVerified("Release IL")]
    public Utility() { }

    public static bool ContainsName(IEnumerable items, string name)
    {
        foreach (object item in items)
        {
            if (item is FrameworkElement element && element.Name == name)
            {
                return true;
            }
        }
        return false;
    }

    public static int IndexOfName(IList items, string name)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] is FrameworkElement element && element.Name == name)
            {
                return i;
            }
        }
        return -1;
    }

    public static FrameworkElement FindByName(IEnumerable collection, string name)
    {
        foreach (object item in collection)
        {
            FrameworkElement element = item as FrameworkElement;
            if (element != null && element.Name == name)
            {
                return element;
            }
            if (element is ItemsControl)
            {
                FrameworkElement found = FindByName(((ItemsControl)element).Items, name);
                if (found != null)
                {
                    return found;
                }
            }
            else if (element is Panel)
            {
                FrameworkElement found = FindByName(((Panel)element).Children, name);
                if (found != null)
                {
                    return found;
                }
            }
            else if (element is HeaderedContentControl)
            {
                HeaderedContentControl headered = (HeaderedContentControl)element;
                if (headered.Content is ItemsControl)
                {
                    FrameworkElement found = FindByName(((ItemsControl)headered.Content).Items, name);
                    if (found != null)
                    {
                        return found;
                    }
                }
                else if (headered.Content is Panel)
                {
                    FrameworkElement found = FindByName(((Panel)headered.Content).Children, name);
                    if (found != null)
                    {
                        return found;
                    }
                }
            }
        }
        return null;
    }
}
