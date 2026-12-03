#nullable disable
using System;
using System.Globalization;
using System.Reflection;
using Quire.Mirror;

namespace Quire.XamlGeneratedNamespace;

public partial class GeneratedInternalTypeHelper
{
    [MirrorVerified("Release IL")]
    protected override object CreateInstance(Type type, CultureInfo culture) => Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, culture);

    [MirrorVerified("Release IL")]
    protected override object GetPropertyValue(PropertyInfo propertyInfo, object target, CultureInfo culture) => propertyInfo.GetValue(target, BindingFlags.Default, null, null, culture);

    [MirrorVerified("Release IL")]
    protected override void SetPropertyValue(PropertyInfo propertyInfo, object target, object value, CultureInfo culture) => propertyInfo.SetValue(target, value, BindingFlags.Default, null, null, culture);

    [MirrorVerified("Release IL")]
    protected override Delegate CreateDelegate(Type delegateType, object target, string handler)
    {
        return (Delegate)target.GetType().InvokeMember("_CreateDelegate", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, target, new object[2] { delegateType, handler }, null);
    }

    [MirrorVerified("Release IL")]
    protected override void AddEventHandler(EventInfo eventInfo, object target, Delegate handler) => eventInfo.AddEventHandler(target, handler);

    [MirrorVerified("Release IL")]
    public GeneratedInternalTypeHelper() { }
}
