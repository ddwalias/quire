#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Windows.Markup;

namespace Quire.XamlGeneratedNamespace;

public sealed partial class GeneratedInternalTypeHelper
{
    [DebuggerNonUserCode]
    [EditorBrowsable(EditorBrowsableState.Never)]
    protected override object CreateInstance(Type type, CultureInfo culture)
    {
        return Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, culture);
    }

    protected override object GetPropertyValue(PropertyInfo propertyInfo, object target, CultureInfo culture)
    {
        return propertyInfo.GetValue(target, BindingFlags.Default, null, null, culture);
    }

    protected override void SetPropertyValue(PropertyInfo propertyInfo, object target, object value, CultureInfo culture)
    {
        propertyInfo.SetValue(target, value, BindingFlags.Default, null, null, culture);
    }

    protected override Delegate CreateDelegate(Type delegateType, object target, string handler)
    {
        return (Delegate)target.GetType().InvokeMember("_CreateDelegate", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, target, new object[2] { delegateType, handler }, null);
    }

    protected override void AddEventHandler(EventInfo eventInfo, object target, Delegate handler)
    {
        eventInfo.AddEventHandler(target, handler);
    }
}
