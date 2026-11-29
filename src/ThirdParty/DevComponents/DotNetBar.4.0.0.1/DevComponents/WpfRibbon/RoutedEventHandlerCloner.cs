#nullable disable
using System;
using System.Reflection;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal static partial class RoutedEventHandlerCloner
{
    [MirrorVerified("Release IL")]
    internal static bool CopyHandlers(UIElement source, UIElement target, RoutedEvent eventToCopy)
    {
        Type type = ((object)source).GetType();
        MethodInfo method = type.GetMethod("EnsureEventHandlersStore", BindingFlags.Instance | BindingFlags.NonPublic);
        if (method == null)
        {
            return false;
        }
        method.Invoke(source, null);
        PropertyInfo property = type.GetProperty("EventHandlersStore", BindingFlags.Instance | BindingFlags.NonPublic);
        if (property == null)
        {
            return false;
        }
        object value = property.GetValue(source, null);
        if (value == null)
        {
            return false;
        }
        MethodInfo method2 = value.GetType().GetMethod("GetRoutedEventHandlers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (method2 == null)
        {
            return false;
        }
        if (!(method2.Invoke(value, new object[1] { eventToCopy }) is RoutedEventHandlerInfo[] array) || array.Length == 0)
        {
            return false;
        }
        foreach (RoutedEventHandlerInfo handlerInfo in array)
        {
            target.AddHandler(eventToCopy, handlerInfo.Handler, handlerInfo.InvokeHandledEventsToo);
        }
        return true;
    }
}
